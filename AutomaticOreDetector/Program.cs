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
        const string TAG = "AUTOORED";

        class GridCell { public string Id; public Vector3D Pos; public string Status; public DateTime Time; public string Drone; public int Row; public int Col; }
        List<GridCell> _grid = new List<GridCell>();

        // local task queue
        List<string> _taskQueueIds = new List<string>();
        Dictionary<string, Vector3D> _taskQueue = new Dictionary<string, Vector3D>();
        string _currentTaskId = null;

        // logs
        List<string> _logEntries = new List<string>();

        IMyBroadcastListener _listener;

        public Program()
        {
            Runtime.UpdateFrequency = UpdateFrequency.None;
            LoadState();
            // listen for IGC TASK messages from other blocks (optional)
            try { _listener = IGC.RegisterBroadcastListener(TAG); _listener.SetMessageCallback(TAG); } catch { }
            Log("Drone script started");
        }

        public void Save()
        {
            var lines = new List<string>();
            foreach (var g in _grid)
            {
                lines.Add(string.Format("G|{0}|{1:F0},{2:F0},{3:F0}|{4}|{5}|{6}|{7}", g.Id, g.Pos.X, g.Pos.Y, g.Pos.Z, g.Status ?? "?", (g.Time == DateTime.MinValue ? string.Empty : g.Time.ToUniversalTime().ToString("o")), g.Drone ?? string.Empty, g.Row, g.Col));
            }
            foreach (var l in _logEntries) lines.Add("L|" + l);
            Storage = string.Join("\n", lines);
        }

        public void Main(string argument, UpdateType updateSource)
        {
            if (!string.IsNullOrEmpty(argument)) argument = argument.Trim();
            // process IGC messages first
            try { AcceptAllMessages(); } catch { }

            if (!string.IsNullOrEmpty(argument))
            {
                var a = argument.Split(new[] { ' ' }, 2);
                var cmd = a[0].ToLowerInvariant();
                var rest = a.Length > 1 ? a[1] : string.Empty;
                if (cmd == "grid-start")
                {
                    var parts = rest.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    int rows = 5, cols = 5; double spacing = 30, alt = 2;
                    if (parts.Length >= 4)
                    {
                        int.TryParse(parts[0], out rows);
                        int.TryParse(parts[1], out cols);
                        double.TryParse(parts[2], out spacing);
                        double.TryParse(parts[3], out alt);
                    }
                    CreateGrid(rows, cols, spacing, alt);
                    // populate local queue
                    _taskQueueIds.Clear(); _taskQueue.Clear();
                    foreach (var g in _grid) { _taskQueueIds.Add(g.Id); _taskQueue[g.Id] = g.Pos; }
                    Save();
                    WriteToDisplays();
                    Log(string.Format("Grid {0}x{1} created, spacing={2}, alt={3}", rows, cols, spacing, alt));
                    return;
                }
                if (cmd == "run-next")
                {
                    if (_taskQueueIds.Count == 0) { Log("No tasks queued"); return; }
                    var id = _taskQueueIds[0]; _taskQueueIds.RemoveAt(0); _currentTaskId = id;
                    var pos = _taskQueue[id];
                    Echo("Next: " + id + " -> " + string.Format("{0:F0},{1:F0},{2:F0}", pos.X, pos.Y, pos.Z));
                    Log("Run-next selected " + id);
                    return;
                }
                if (cmd == "mark")
                {
                    var yn = (rest ?? "Y").Trim().ToUpperInvariant();
                    var id = _currentTaskId ?? string.Empty;
                    var ts = DateTime.UtcNow; var drone = Me.CustomName ?? "drone";
                    if (!string.IsNullOrEmpty(id))
                    {
                        var cell = _grid.FirstOrDefault(x => x.Id == id);
                        if (cell != null) { cell.Status = yn; cell.Time = ts; cell.Drone = drone; Save(); WriteToDisplays(); }
                    }
                    var payload = string.Format("RESULT|{0}|{1}|{2:o}|{3}", id, yn, ts.ToUniversalTime(), drone);
                    try { IGC.SendBroadcastMessage(TAG, payload); } catch { }
                    Log("Marked " + id + " = " + yn);
                    return;
                }
                if (cmd == "help") { Echo("Commands: grid-start R C SP ALT | run-next | mark [Y|N] | help"); return; }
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
                var parts = data.Split(new[] { '|' }, 3);
                if (parts.Length == 0) continue;
                if (parts[0] == "TASK")
                {
                    if (parts.Length >= 3)
                    {
                        var id = parts[1]; var coord = parts[2]; var v = ParseVector(coord); if (v == null) continue;
                        if (!_taskQueueIds.Contains(id)) { _taskQueueIds.Add(id); _taskQueue[id] = v.Value; Log("Queued TASK " + id); }
                    }
                }
            }
        }

        void WriteToDisplays()
        {
            var sb = new StringBuilder();
            if (_grid != null && _grid.Count > 0)
            {
                var maxRow = _grid.Max(g => g.Row); var maxCol = _grid.Max(g => g.Col);
                sb.AppendLine(string.Format("Grid {0}x{1}", maxRow + 1, maxCol + 1));
                // header
                var header = new StringBuilder(); header.Append("   ");
                for (int c = 0; c <= maxCol; c++) header.AppendFormat(" {0,2}", c+1);
                sb.AppendLine(header.ToString());
                for (int r = 0; r <= maxRow; r++)
                {
                    var line = new StringBuilder(); line.AppendFormat("{0,2}|", r+1);
                    for (int c = 0; c <= maxCol; c++)
                    {
                        var cell = _grid.FirstOrDefault(x => x.Row == r && x.Col == c);
                        var ch = cell == null ? " ." : (cell.Status == null || cell.Status == "?" ? " ?" : (cell.Status.StartsWith("Y") ? " Y" : " N"));
                        line.AppendFormat(" {0}", ch);
                    }
                    sb.AppendLine(line.ToString());
                }
            }
            else sb.AppendLine("No grid defined. Run: grid-start R C SP ALT");

            // write to PB surface
            try { Me.GetSurface(0).WriteText(sb.ToString(), false); } catch { }
        }

        void Log(string msg)
        {
            var entry = DateTime.UtcNow.ToString("u") + " - " + msg;
            _logEntries.Add(entry);
            // also show on terminal
            Echo(msg);
            Save();
        }

        static Vector3D? ParseVector(string s)
        {
            var parts = s.Split(','); if (parts.Length < 3) return null;
            double x, y, z; if (!double.TryParse(parts[0], out x)) return null; if (!double.TryParse(parts[1], out y)) return null; if (!double.TryParse(parts[2], out z)) return null; return new Vector3D(x, y, z);
        }

        void LoadState()
        {
            _grid.Clear(); _taskQueueIds.Clear(); _taskQueue.Clear(); _logEntries.Clear();
            if (string.IsNullOrEmpty(Storage)) return;
            var lines = Storage.Split('\n');
            foreach (var l in lines)
            {
                var t = l.Trim(); if (string.IsNullOrEmpty(t)) continue;
                var parts = t.Split(new[] { '|' }, 8);
                if (parts.Length == 0) continue;
                if (parts[0] == "G" && parts.Length >= 8)
                {
                    var id = parts[1]; var coord = parts[2]; var status = parts[3]; DateTime ts = DateTime.MinValue; if (!string.IsNullOrEmpty(parts[4])) DateTime.TryParse(parts[4], out ts); var drone = parts[5]; int row = 0, col = 0; int.TryParse(parts[6], out row); int.TryParse(parts[7], out col);
                    var v = ParseVector(coord); if (v == null) continue; _grid.Add(new GridCell { Id = id, Pos = v.Value, Status = status, Time = ts, Drone = drone, Row = row, Col = col });
                }
                else if (parts[0] == "L" && parts.Length >= 2) _logEntries.Add(parts[1]);
            }
            // populate queue from grid if empty
            foreach (var g in _grid) { if (!_taskQueueIds.Contains(g.Id)) { _taskQueueIds.Add(g.Id); _taskQueue[g.Id] = g.Pos; } }
        }
    }
}
