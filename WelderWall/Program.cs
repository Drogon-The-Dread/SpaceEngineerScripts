using Sandbox.Game.EntityComponents;
using Sandbox.ModAPI.Ingame;
using Sandbox.ModAPI.Interfaces;
using SpaceEngineers.Game.ModAPI.Ingame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using VRage;
using VRage.Collections;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.ObjectBuilders.Definitions;
using VRageMath;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        // This file contains your actual script.
        //
        // You can either keep all your code here, or you can create separate
        // code files to make your program easier to navigate while coding.
        //
        // Go to:
        // https://github.com/malware-dev/MDK-SE/wiki/Quick-Introduction-to-Space-Engineers-Ingame-Scripts
        //
        // to learn more about ingame scripts.

        public Program()
        {
            // The constructor, called only once every session and
            // always before any other method is called. Use it to
            // initialize your script. 
            //     
            // The constructor is optional and can be removed if not
            // needed.
            // 
            // It's recommended to set Runtime.UpdateFrequency 
            // here, which will allow your script to run itself without a 
            // timer block.
            Runtime.UpdateFrequency = UpdateFrequency.Update100;
            // initialize groups
            _initialized = false;
        }

        // internal state
        private bool _initialized;
        private List<IMyTerminalBlock> _welderBlocks = new List<IMyTerminalBlock>();
        private List<IMyTerminalBlock> _warningLights = new List<IMyTerminalBlock>();
        private List<IMyPistonBase> _pistons = new List<IMyPistonBase>();
        private const string WelderGroupName = "Welder Wall Welders";
        private const string WarningLightsGroupName = "Welder Wall Warning Lights";
        private const string PistonsGroupName = "Welder Wall Pistons";

        enum SequenceState { Idle, Extending, Welding, Retracting, Done }
        SequenceState _seqState = SequenceState.Idle;

        public void Save()
        {
            // Called when the program needs to save its state. Use
            // this method to save your state to the Storage field
            // or some other means. 
            // 
            // This method is optional and can be removed if not
            // needed.
            Storage = _seqState.ToString();
        }

        void LoadState()
        {
            try
            {
                if (string.IsNullOrEmpty(Storage)) { _seqState = SequenceState.Idle; return; }
                SequenceState s;
                if (Enum.TryParse(Storage.Trim(), out s)) _seqState = s; else _seqState = SequenceState.Idle;
            }
            catch { _seqState = SequenceState.Idle; }
        }

        public void Main(string argument, UpdateType updateSource)
        {
            if (!_initialized)
            {
                InitializeBlocks();
                _initialized = true;
                LoadState();
                WriteLog("Initialized. Welder group: " + (GridTerminalSystem.GetBlockGroupWithName(WelderGroupName) != null ? "Found" : "Missing")
                    + ", Lights group: " + (GridTerminalSystem.GetBlockGroupWithName(WarningLightsGroupName) != null ? "Found" : "Missing")
                    + ", Pistons group: " + (GridTerminalSystem.GetBlockGroupWithName(PistonsGroupName) != null ? "Found" : "Missing")
                    + ", State=" + _seqState);
            }
            // Sequence state machine
            switch (_seqState)
            {
                case SequenceState.Idle:
                    // If user ran the PB (terminal run) or passed argument "start", begin sequence
                    if (updateSource == UpdateType.Terminal || (argument != null && argument.Equals("start", StringComparison.OrdinalIgnoreCase)))
                    {
                        StartExtending();
                    }
                    break;
                case SequenceState.Extending:
                    // check if all pistons reached their max
                    if (_pistons.Count > 0 && _pistons.All(p => p.CurrentPosition >= p.MaxLimit - 0.01))
                    {
                        // start welding and begin slow retract
                        SetWeldersOn(true);
                        SetWarningLights(true);
                        foreach (var p in _pistons) { try { p.Velocity = -0.3f; } catch { } }
                        _seqState = SequenceState.Retracting;
                        Save();
                        WriteLog("Reached extension: starting retract and welding ON");
                    }
                    break;
                case SequenceState.Retracting:
                    // check if all pistons at or below zero
                    if (_pistons.Count == 0 || _pistons.All(p => p.CurrentPosition <= 0.01))
                    {
                        // stop pistons and turn welders off
                        foreach (var p in _pistons) { try { p.Velocity = 0f; } catch { } }
                        SetWeldersOn(false);
                        SetWarningLights(false);
                        _seqState = SequenceState.Done;
                        Save();
                        WriteLog("Retract complete: welding OFF");
                        // stop automatic updates
                        Runtime.UpdateFrequency = UpdateFrequency.None;
                    }
                    break;
                case SequenceState.Done:
                    // nothing to do
                    break;
            }
        }

        void StartExtending()
        {
            // start pistons forward at 4 m/s
            foreach (var p in _pistons)
            {
                try { p.Enabled = true; p.Velocity = 4f; } catch { }
            }
            _seqState = SequenceState.Extending;
            Runtime.UpdateFrequency = UpdateFrequency.Update10;
            Save();
            WriteLog("Started extending pistons at 4m/s");
        }

        void SetWeldersOn(bool on)
        {
            foreach (var b in _welderBlocks.OfType<IMyFunctionalBlock>())
            {
                try { b.Enabled = on; } catch { }
            }
        }

        void SetWarningLights(bool on)
        {
            var color = on ? new Color(255, 140, 0) : new Color(0, 0, 0);
            foreach (var b in _warningLights)
            {
                try
                {
                    var interior = b as IMyInteriorLight;
                    if (interior != null)
                    {
                        interior.Enabled = on;
                        if (on) { interior.Color = color; interior.Intensity = 1f; }
                        continue;
                    }
                    var lighting = b as IMyLightingBlock;
                    if (lighting != null)
                    {
                        lighting.Enabled = on;
                        if (on)
                        {
                            try { lighting.Color = color; } catch { }
                            try { lighting.SetValue("Color", color); } catch { }
                            try { lighting.SetValueFloat("Intensity", 1f); } catch { }
                        }
                        continue;
                    }
                    try { b.SetValue("OnOff", on); } catch { }
                    try { b.SetValue("Enabled", on); } catch { }
                    if (on) { try { b.SetValue("Color", color); } catch { } }
                }
                catch { }
            }
        }

        private void WriteLog(string message)
        {
            // Echo to the PB output
            Echo(message);

            // Try to write to the PB's first text surface (large LCD) if available
            try
            {
                var surface = Me.GetSurface(0);
                if (surface != null)
                {
                    surface.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
                    surface.WriteText(message + "\n", true);
                }
            }
            catch
            {
                // ignore any surface write errors (e.g., not available in some PBs)
            }
        }

        private void InitializeBlocks()
        {
            _welderBlocks.Clear();
            _warningLights.Clear();
            _pistons.Clear();

            var welderGroup = GridTerminalSystem.GetBlockGroupWithName(WelderGroupName);
            if (welderGroup != null)
            {
                welderGroup.GetBlocks(_welderBlocks);
            }

            var lightsGroup = GridTerminalSystem.GetBlockGroupWithName(WarningLightsGroupName);
            if (lightsGroup != null)
            {
                var temp = new List<IMyTerminalBlock>();
                lightsGroup.GetBlocks(temp);
                foreach (var b in temp)
                {
                    // Accept any terminal block; we'll try runtime casts when controlling
                    _warningLights.Add(b);
                    WriteLog("Found light block: " + b.CustomName + " (Type: " + b.GetType().Name + ")");
                }
            }

            var pistonGroup = GridTerminalSystem.GetBlockGroupWithName(PistonsGroupName);
            if (pistonGroup != null)
            {
                var temp = new List<IMyTerminalBlock>();
                pistonGroup.GetBlocks(temp);
                foreach (var b in temp)
                {
                    var p = b as IMyPistonBase;
                    if (p != null)
                    {
                        _pistons.Add(p);
                        WriteLog("Found piston: " + p.CustomName + " limits: " + p.MinLimit + ".." + p.MaxLimit);
                    }
                }
            }
        }
    }
}
