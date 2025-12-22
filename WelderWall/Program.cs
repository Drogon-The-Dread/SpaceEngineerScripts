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
        private const string WelderGroupName = "Welder Wall Welders";
        private const string WarningLightsGroupName = "Welder Wall Warning Lights";

        public void Save()
        {
            // Called when the program needs to save its state. Use
            // this method to save your state to the Storage field
            // or some other means. 
            // 
            // This method is optional and can be removed if not
            // needed.
        }

        public void Main(string argument, UpdateType updateSource)
        {
            if (!_initialized)
            {
                InitializeBlocks();
                _initialized = true;
                WriteLog("Initialized. Welder group: " + (GridTerminalSystem.GetBlockGroupWithName(WelderGroupName) != null ? "Found" : "Missing")
                    + ", Lights group: " + (GridTerminalSystem.GetBlockGroupWithName(WarningLightsGroupName) != null ? "Found" : "Missing"));
            }

            bool anyWelderOn = _welderBlocks.OfType<IMyFunctionalBlock>().Any(b => b.Enabled);

            // Set warning lights color to orange when any welder is on, otherwise turn off
            var color = anyWelderOn ? new Color(255, 140, 0) : new Color(0, 0, 0);
            foreach (var b in _warningLights)
            {
                try
                {
                    var interior = b as IMyInteriorLight;
                    if (interior != null)
                    {
                        interior.Enabled = anyWelderOn;
                        if (anyWelderOn)
                        {
                            interior.Color = color;
                            interior.Intensity = 1f;
                        }
                        continue;
                    }

                    var lighting = b as IMyLightingBlock;
                    if (lighting != null)
                    {
                        lighting.Enabled = anyWelderOn;
                        if (anyWelderOn)
                        {
                            // Some lighting blocks expose Color via SetValue
                            try { lighting.Color = color; } catch { }
                            try { lighting.SetValue("Color", color); } catch { }
                            try { lighting.SetValueFloat("Intensity", 1f); } catch { }
                        }
                        continue;
                    }

                    // Fallback: try to use generic SetValue for DLC or other types
                    try
                    {
                        b.SetValue("OnOff", anyWelderOn);
                    }
                    catch { }
                    try
                    {
                        b.SetValue("Enabled", anyWelderOn);
                    }
                    catch { }
                    if (anyWelderOn)
                    {
                        try { b.SetValue("Color", color); } catch { }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog("Error controlling light " + b.CustomName + ": " + ex.Message);
                }
            }

            WriteLog("AnyWelderOn=" + anyWelderOn + ", WelderCount=" + _welderBlocks.Count + ", LightsCount=" + _warningLights.Count);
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
        }
    }
}
