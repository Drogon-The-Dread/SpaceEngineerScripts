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

        const string TAG = "AUTOORED";

        enum ProgramRole { Unknown, Drone, Base }

        ProgramRole Role = ProgramRole.Unknown;

        IMyBroadcastListener _listener;
        HashSet<string> _foundSet = new HashSet<string>(StringComparer.Ordinal);
        class FoundEntry { public Vector3D Pos; public DateTime Time; public string Drone; }
        List<FoundEntry> _found = new List<FoundEntry>();
        // grid cells (base only)
        class GridCell { public string Id; public Vector3D Pos; public string Status; public DateTime Time; public string Drone; public int Row; public int Col; }
        List<GridCell> _grid = new List<GridCell>();
        // drone-side task queue
        List<string> _taskQueueIds = new List<string>();
        Dictionary<string,Vector3D> _taskQueue = new Dictionary<string,Vector3D>();
        string _currentTaskId = null;
        // persistent logs
        List<string> _logEntries = new List<string>();
        // logging
        const string DEFAULT_LOG_PANEL = "AutoOreLog";
        IMyTerminalBlock _logPanelBlock;
        string _logPanelName = DEFAULT_LOG_PANEL;

        public Program()
        {
            Runtime.UpdateFrequency = UpdateFrequency.None;
            LoadState();

            // find a named text panel for logging (optional)
            var tmp = new List<IMyTerminalBlock>();
            GridTerminalSystem.SearchBlocksOfName(_logPanelName, tmp);
            if (tmp.Count > 0) _logPanelBlock = tmp[0];
            Log("Program started. Role=" + (Me.CustomData ?? "(unset)"));

            var cd = (Me.CustomData ?? string.Empty).Trim();
            if (cd.IndexOf("role=base", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Role = ProgramRole.Base;
                try
                {
                    _listener = IGC.RegisterBroadcastListener(TAG);
                    _listener.SetMessageCallback(TAG);
                }
                catch
                {
                }
                Runtime.UpdateFrequency = UpdateFrequency.Update100;
            }
            else
            {
                Role = ProgramRole.Drone;
                Runtime.UpdateFrequency = UpdateFrequency.None;
                // drones should listen for TASK messages
                try
                {
                    _listener = IGC.RegisterBroadcastListener(TAG);
                    _listener.SetMessageCallback(TAG);
                }
                catch
                {
                }
            }
        }

        public void Save()
        {
            // store both grid and found entries; prefix lines with G| or F|
            var lines = new List<string>();
            foreach (var g in _grid)
            {
                // G|id|x,y,z|status|timestamp|drone|row|col
                lines.Add(string.Format("G|{0}|{1:F0},{2:F0},{3:F0}|{4}|{5}|{6}|{7}", g.Id, g.Pos.X, g.Pos.Y, g.Pos.Z, g.Status ?? "?", (g.Time == DateTime.MinValue ? string.Empty : g.Time.ToUniversalTime().ToString("o")), g.Drone ?? string.Empty, g.Row, g.Col));
            }
            foreach (var e in _found)
            {
                lines.Add(string.Format("F|{0}|{1:o}|{2}", string.Format("{0:F0},{1:F0},{2:F0}", e.Pos.X, e.Pos.Y, e.Pos.Z), e.Time.ToUniversalTime(), e.Drone));
            }
            // append logs (L|timestamp|message)
            var keep = 100;
            var recent = _logEntries.Skip(Math.Max(0, _logEntries.Count - keep)).ToList();
            foreach (var l in recent) lines.Add("L|" + l);
            Storage = string.Join("\n", lines);
        }

        public void Main(string argument, UpdateType updateSource)
        {
            if (!string.IsNullOrEmpty(argument)) argument = argument.Trim();

            // Re-evaluate role from CustomData so role changes take effect immediately
            try
            {
                var cdNow = (Me.CustomData ?? string.Empty).Trim();
                if (cdNow.IndexOf("role=base", StringComparison.OrdinalIgnoreCase) >= 0 && Role != ProgramRole.Base)
                {
                    Role = ProgramRole.Base;
                    try { _listener = IGC.RegisterBroadcastListener(TAG); _listener.SetMessageCallback(TAG); } catch { }
                    Runtime.UpdateFrequency = UpdateFrequency.Update100;
                    Log("Role switched to Base (dynamic)");
                }
                else if (cdNow.IndexOf("role=drone", StringComparison.OrdinalIgnoreCase) >= 0 && Role != ProgramRole.Drone)
                {
                    Role = ProgramRole.Drone;
                    try { _listener = IGC.RegisterBroadcastListener(TAG); _listener.SetMessageCallback(TAG); } catch { }
                    Runtime.UpdateFrequency = UpdateFrequency.None;
                    Log("Role switched to Drone (dynamic)");
                }
            }
            catch { }

            // Always accept any pending IGC messages early so run-next/list see queued tasks
            try { AcceptAllMessages(); } catch { }

            // Allow some commands regardless of role (grid-start helps remote initialization)
            if (!string.IsNullOrEmpty(argument) && argument.StartsWith("grid-start", StringComparison.OrdinalIgnoreCase))
            {
                var parts0 = argument.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int rows0 = 5, cols0 = 5; double spacing0 = 30; double alt0 = 5;
                if (parts0.Length >= 5)
                {
                    int.TryParse(parts0[1], out rows0);
                    int.TryParse(parts0[2], out cols0);
                    double.TryParse(parts0[3], out spacing0);
                    double.TryParse(parts0[4], out alt0);
                }
                CreateGrid(rows0, cols0, spacing0, alt0);
                Save();
                WriteToDisplays();
                Log("Grid started (global): " + rows0 + "x" + cols0 + " spacing=" + spacing0 + " alt=" + alt0);
                // if drone, broadcast tasks automatically
                if (Role == ProgramRole.Drone)
                {
                    foreach (var g in _grid)
                    {
                        var payload = string.Format("TASK|{0}|{1:F0},{2:F0},{3:F0}", g.Id, g.Pos.X, g.Pos.Y, g.Pos.Z);
                        IGC.SendBroadcastMessage(TAG, payload);
                    }
                    Log("Broadcasted all TASKs (global grid-start): " + _grid.Count);
                }
                return;
            }

            if (!string.IsNullOrEmpty(argument) && argument.StartsWith("role:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = argument.Split(new[] { ':' }, 2);
                if (parts.Length == 2)
                {
                    var wanted = parts[1].Trim().ToLowerInvariant();
                    if (wanted == "drone")
                    {
                        Me.CustomData = "role=drone";
                        Echo("Role set to drone. Re-run to apply.");
                        return;
                    }
                    if (wanted == "base")
                    {
                        Me.CustomData = "role=base";
                        Echo("Role set to base. Re-run to apply.");
                        return;
                    }
                }
            }

            if (Role == ProgramRole.Drone)
            {
                if (!string.IsNullOrEmpty(argument) && argument.StartsWith("mark", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = argument.Split(new[] { ' ' }, 2);
                    var yn = "Y";
                    if (parts.Length >= 2) yn = parts[1].Trim().ToUpperInvariant();
                    var id = _currentTaskId ?? string.Empty;
                    var ts = DateTime.UtcNow;
                    var drone = Me.CustomName ?? "unknown";
                    var payload = string.Format("RESULT|{0}|{1}|{2:o}|{3}", id, yn, ts.ToUniversalTime(), drone);
                    IGC.SendBroadcastMessage(TAG, payload);
                    Log("Sent RESULT: " + payload);
                    return;
                }
                if (string.Equals(argument, "run-next", StringComparison.OrdinalIgnoreCase))
                {
                    if (_taskQueueIds.Count == 0)
                    {
                        Log("No tasks queued");
                        return;
                    }
                    var id = _taskQueueIds[0];
                    _taskQueueIds.RemoveAt(0);
                    _currentTaskId = id;
                    var pos = _taskQueue[id];
                    Log("Next task: " + id + " -> " + string.Format("{0:F0},{1:F0},{2:F0}", pos.X, pos.Y, pos.Z));
                    Echo("Next task: " + id);
                    return;
                }
                if (string.Equals(argument, "help", StringComparison.OrdinalIgnoreCase))
                {
                    Echo("Drone commands: mark [Y|N] | run-next | help");
                    return;
                }
                return;
            }

            if (Role == ProgramRole.Base)
            {
                if ((updateSource & UpdateType.IGC) != 0)
                {
                    AcceptAllMessages();
                }

                if (!string.IsNullOrEmpty(argument) && argument.StartsWith("grid-start", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = argument.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    int rows = 5, cols = 5; double spacing = 30; double alt = 5;
                    if (parts.Length >= 5)
                    {
                        int.TryParse(parts[1], out rows);
                        int.TryParse(parts[2], out cols);
                        double.TryParse(parts[3], out spacing);
                        double.TryParse(parts[4], out alt);
                    }
                    CreateGrid(rows, cols, spacing, alt);
                    Save();
                    WriteToDisplays();
                    Log("Grid started: " + rows + "x" + cols + " spacing=" + spacing + " alt=" + alt);
                    // if drone, broadcast tasks automatically
                    if (Role == ProgramRole.Drone)
                    {
                        foreach (var g in _grid)
                        {
                            var payload = string.Format("TASK|{0}|{1:F0},{2:F0},{3:F0}", g.Id, g.Pos.X, g.Pos.Y, g.Pos.Z);
                            IGC.SendBroadcastMessage(TAG, payload);
                        }
                        Log("Drone broadcasted all TASKs: " + _grid.Count);
                    }
                    return;
                }
                if (!string.IsNullOrEmpty(argument) && argument.Equals("grid-broadcast all", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var g in _grid)
                    {
                        var payload = string.Format("TASK|{0}|{1:F0},{2:F0},{3:F0}", g.Id, g.Pos.X, g.Pos.Y, g.Pos.Z);
                        IGC.SendBroadcastMessage(TAG, payload);
                    }
                    Log("Broadcasted all grid tasks: " + _grid.Count);
                    return;
                }
                if (!string.IsNullOrEmpty(argument) && argument.Equals("grid-next", StringComparison.OrdinalIgnoreCase))
                {
                    var next = _grid.FirstOrDefault(x => x.Status == null || x.Status == "?");
                    if (next == null)
                    {
                        Log("No untested grid cells");
                        return;
                    }
                    var payload = string.Format("TASK|{0}|{1:F0},{2:F0},{3:F0}", next.Id, next.Pos.X, next.Pos.Y, next.Pos.Z);
                    IGC.SendBroadcastMessage(TAG, payload);
                    Log("Broadcasted TASK " + next.Id);
                    return;
                }
                if (!string.IsNullOrEmpty(argument) && argument.Equals("grid-list", StringComparison.OrdinalIgnoreCase))
                {
                    WriteToDisplays();
                    return;
                }

                if (string.Equals(argument, "list", StringComparison.OrdinalIgnoreCase))
                {
                    WriteToDisplays();
                    Echo("Wrote list to displays.");
                    return;
                }
                if (string.Equals(argument, "clear", StringComparison.OrdinalIgnoreCase))
                {
                    _found.Clear();
                    _foundSet.Clear();
                    Save();
                    Log("Cleared stored entries");
                    WriteToDisplays();
                    Echo("Cleared stored coordinates.");
                    return;
                }
                if (string.Equals(argument, "help", StringComparison.OrdinalIgnoreCase))
                {
                    Echo("Base commands: list | clear");
                    return;
                }

                if ((updateSource & UpdateType.Update100) != 0)
                {
                    AcceptAllMessages();
                    WriteToDisplays();
                }
            }
        }

        void AcceptAllMessages()
        {
            if (_listener == null) return;
            while (_listener.HasPendingMessage)
            {
                var msg = _listener.AcceptMessage();
                var data = msg.Data as string;
                if (string.IsNullOrEmpty(data)) continue;
                // message format: coordX,coordY,coordZ|timestampIso|droneName
                var parts = data.Split(new[] { '|' }, 5);
                if (parts.Length > 0)
                {
                    var kind = parts[0];
                    if (kind == "TASK")
                    {
                        // TASK|id|x,y,z
                        if (parts.Length >= 3)
                        {
                            var id = parts[1];
                            var coord = parts[2];
                            var v = ParseVector(coord);
                            if (v == null) continue;
                            if (Role == ProgramRole.Drone)
                            {
                                if (!_taskQueueIds.Contains(id))
                                {
                                    _taskQueueIds.Add(id);
                                    _taskQueue[id] = v.Value;
                                    Log("Queued TASK " + id);
                                }
                            }
                            // base may ignore incoming TASKs
                        }
                    }
                    else if (kind == "RESULT")
                    {
                        // RESULT|id|Y|timestamp|droneName
                        if (parts.Length >= 5)
                        {
                            var id = parts[1];
                            var yn = parts[2];
                            DateTime parsed;
                            DateTime ts = DateTime.UtcNow;
                            if (DateTime.TryParse(parts[3], out parsed)) ts = parsed.ToUniversalTime();
                            var drone = parts[4];
                            // update grid if present
                            var cell = _grid.FirstOrDefault(x => x.Id == id);
                            if (cell != null)
                            {
                                cell.Status = yn;
                                cell.Time = ts;
                                cell.Drone = drone;
                                Save();
                                WriteToDisplays();
                                Log("Result received for " + id + " = " + yn + " by " + drone);
                            }
                            else
                            {
                                Log("Received RESULT for unknown id " + id);
                            }
                        }
                    }
                    else
                    {
                        // legacy: treat as coordinate-only messages
                        var coordKey = parts[0];
                        if (_foundSet.Contains(coordKey)) continue;
                        var v = ParseVector(coordKey);
                        if (v == null) continue;
                        DateTime ts = DateTime.UtcNow;
                        string drone = "unknown";
                        if (parts.Length >= 2)
                        {
                            DateTime tmp;
                            if (DateTime.TryParse(parts[1], out tmp)) ts = tmp.ToUniversalTime();
                        }
                        if (parts.Length >= 3) drone = parts[2];
                        _foundSet.Add(coordKey);
                        _found.Add(new FoundEntry { Pos = v.Value, Time = ts, Drone = drone });
                        Save();
                    }
                }
            }
        }

        void WriteToDisplays()
        {
            var panels = new List<IMyTextPanel>();
            GridTerminalSystem.GetBlocksOfType(panels, p => p.CubeGrid == Me.CubeGrid && p.IsFunctional);
            var sb = new StringBuilder();
            if (_grid != null && _grid.Count > 0)
            {
                // build ascii grid from rows/cols
                var maxRow = _grid.Max(g => g.Row);
                var maxCol = _grid.Max(g => g.Col);
                sb.AppendLine(string.Format("Grid {0}x{1}", maxRow + 1, maxCol + 1));
                for (int r = 0; r <= maxRow; r++)
                {
                    var line = new StringBuilder();
                    for (int c = 0; c <= maxCol; c++)
                    {
                        var cell = _grid.FirstOrDefault(x => x.Row == r && x.Col == c);
                        if (cell == null) line.Append(" . ");
                        else if (cell.Status == null || cell.Status == "?") line.Append(" ? ");
                        else if (cell.Status.StartsWith("Y")) line.Append(" Y ");
                        else line.Append(" N ");
                    }
                    sb.AppendLine(line.ToString());
                }
            }
            else
            {
                sb.AppendLine("Discovered Ore Positions:");
                foreach (var e in _found)
                {
                    sb.AppendLine(string.Format("{0}  {1:u}  ({2})", string.Format("{0:F0},{1:F0},{2:F0}", e.Pos.X, e.Pos.Y, e.Pos.Z), e.Time.ToLocalTime(), e.Drone));
                }
            }
            if (panels.Count > 0)
            {
                foreach (var p in panels)
                {
                    try { p.WriteText(sb.ToString(), false); } catch { }
                }
                Log("Wrote grid to " + panels.Count + " displays");
            }
            else
            {
                // fallback: write to this programmable block's first surface
                try
                {
                    var text = sb.ToString();
                    var surface = Me.GetSurface(0);
                    surface.WriteText(text, false);
                    Log("Wrote grid to PB surface");
                }
                catch
                {
                    Log("No displays found to write grid");
                }
            }
        }

        void Log(string msg)
        {
            try
            {
                Echo(msg);
                var entry = DateTime.UtcNow.ToString("u") + " - " + msg;
                _logEntries.Add(entry);
                // write to named log panel if available
                if (_logPanelBlock != null)
                {
                    var tp = _logPanelBlock as IMyTextPanel;
                    if (tp != null)
                    {
                        var existing = tp.GetText();
                        tp.WriteText(entry + "\n" + existing, false);
                    }
                }
                // also write to any text panels on the same construct called AutoOreLog* (prefix)
                var panels = new List<IMyTextPanel>();
                GridTerminalSystem.GetBlocksOfType(panels, p => p.IsSameConstructAs(Me) && p.CustomName != null && p.CustomName.StartsWith("AutoOreLog"));
                foreach (var p in panels)
                {
                    try { p.WriteText(entry + "\n" + p.GetText(), false); } catch { }
                }
                // persist logs to Storage
                Save();
            }
            catch
            {
            }
        }

        static Vector3D? ParseVector(string s)
        {
            var parts = s.Split(',');
            if (parts.Length < 3) return null;
            double x, y, z;
            if (!double.TryParse(parts[0], out x)) return null;
            if (!double.TryParse(parts[1], out y)) return null;
            if (!double.TryParse(parts[2], out z)) return null;
            return new Vector3D(x, y, z);
        }

        void LoadState()
        {
            _found.Clear();
            _foundSet.Clear();
            _grid.Clear();
            if (string.IsNullOrEmpty(Storage)) return;
            var lines = Storage.Split('\n');
            foreach (var l in lines)
            {
                var t = l.Trim();
                if (string.IsNullOrEmpty(t)) continue;
                // lines prefixed with G| or F|
                var parts = t.Split(new[] { '|' }, 8);
                if (parts.Length == 0) continue;
                if (parts[0] == "G")
                {
                    // G|id|x,y,z|status|timestamp|drone|row|col
                    if (parts.Length < 8) continue;
                    var id = parts[1];
                    var coord = parts[2];
                    var status = parts[3];
                    DateTime ts = DateTime.MinValue;
                    if (!string.IsNullOrEmpty(parts[4])) DateTime.TryParse(parts[4], out ts);
                    var drone = parts[5];
                    int row = 0, col = 0;
                    int.TryParse(parts[6], out row);
                    int.TryParse(parts[7], out col);
                    var v = ParseVector(coord);
                    if (v == null) continue;
                    _grid.Add(new GridCell { Id = id, Pos = v.Value, Status = status, Time = ts, Drone = drone, Row = row, Col = col });
                }
                else if (parts[0] == "F")
                {
                    // F|coord|timestamp|drone
                    if (parts.Length < 4) continue;
                    var coord = parts[1];
                    var v = ParseVector(coord);
                    if (v == null) continue;
                    DateTime ts = DateTime.UtcNow;
                    DateTime parsed;
                    if (DateTime.TryParse(parts[2], out parsed)) ts = parsed.ToUniversalTime();
                    var drone = parts[3];
                    _found.Add(new FoundEntry { Pos = v.Value, Time = ts, Drone = drone });
                    _foundSet.Add(coord);
                }
                else if (parts[0] == "L")
                {
                    // L|timestamp - message
                    if (parts.Length >= 2) _logEntries.Add(parts[1]);
                }
            }
        }

        void CreateGrid(int rows, int cols, double spacing, double alt)
        {
            _grid.Clear();
            var origin = Me.GetPosition();
            int idn = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var x = origin.X + (c - cols/2.0) * spacing;
                    var y = origin.Y + alt;
                    var z = origin.Z + (r - rows/2.0) * spacing;
                    var gid = "G_" + r + "_" + c;
                    _grid.Add(new GridCell { Id = gid, Pos = new Vector3D(x,y,z), Status = "?", Time = DateTime.MinValue, Drone = string.Empty, Row = r, Col = c });
                    idn++;
                }
            }
        }
    }
}
