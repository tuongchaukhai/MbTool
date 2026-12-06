using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SnipBasic
{
    internal sealed class EmulatorTargetSetting
    {
        public string Id { get; set; }
        public string DisplayName { get; set; }
        public string ProcessName { get; set; }
        public string ExecutablePath { get; set; }
        public string TitleContains { get; set; }
        public EmulatorTargetSetting Clone() { return new EmulatorTargetSetting { Id = Id, DisplayName = DisplayName, ProcessName = ProcessName, ExecutablePath = ExecutablePath, TitleContains = TitleContains }; }
    }

    internal sealed class ToolSettings
    {
        public List<EmulatorTargetSetting> Targets { get; set; }
        public static ToolSettings Defaults()
        {
            return new ToolSettings { Targets = new List<EmulatorTargetSetting>
            {
                new EmulatorTargetSetting { Id = "memu", DisplayName = "MEmu", ProcessName = "memu", TitleContains = "MEmu" },
                new EmulatorTargetSetting { Id = "ldplayer", DisplayName = "LDPlayer", ProcessName = "dnplayer", TitleContains = "LDPlayer" },
                new EmulatorTargetSetting { Id = "nox", DisplayName = "Nox", ProcessName = "", TitleContains = "Nox" }
            }};
        }
    }

    internal static class ToolSettingsStore
    {
        private static string SettingsPath { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".settings", "EmulatorTargets.ini"); } }
        public static ToolSettings Load()
        {
            if (!File.Exists(SettingsPath))
            {
                var defaults = ToolSettings.Defaults();
                try { Save(defaults); } catch { }
                return defaults;
            }
            try
            {
                var settings = new ToolSettings { Targets = new List<EmulatorTargetSetting>() };
                EmulatorTargetSetting current = null;
                foreach (var raw in File.ReadAllLines(SettingsPath))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                    if (line.StartsWith("[Target:", StringComparison.OrdinalIgnoreCase) && line.EndsWith("]"))
                    {
                        current = new EmulatorTargetSetting { Id = line.Substring(8, line.Length - 9).Trim() };
                        settings.Targets.Add(current);
                        continue;
                    }
                    var split = line.IndexOf('=');
                    if (current == null || split <= 0) continue;
                    var key = line.Substring(0, split).Trim();
                    var value = line.Substring(split + 1).Trim();
                    if (key.Equals("DisplayName", StringComparison.OrdinalIgnoreCase)) current.DisplayName = value;
                    else if (key.Equals("ProcessName", StringComparison.OrdinalIgnoreCase)) current.ProcessName = value;
                    else if (key.Equals("ExecutablePath", StringComparison.OrdinalIgnoreCase)) current.ExecutablePath = value;
                    else if (key.Equals("TitleContains", StringComparison.OrdinalIgnoreCase)) current.TitleContains = value;
                }
                return settings;
            }
            catch { return ToolSettings.Defaults(); }
        }
        public static void Save(ToolSettings settings)
        {
            var directory = Path.GetDirectoryName(SettingsPath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            var lines = new List<string> { "# Emulator targets. Each [Target:id] section is configurable in Tool Settings." };
            foreach (var target in settings.Targets ?? new List<EmulatorTargetSetting>())
            {
                lines.Add(""); lines.Add("[Target:" + (target.Id ?? "") + "]");
                lines.Add("DisplayName=" + Clean(target.DisplayName));
                lines.Add("ProcessName=" + Clean(target.ProcessName));
                lines.Add("ExecutablePath=" + Clean(target.ExecutablePath));
                lines.Add("TitleContains=" + Clean(target.TitleContains));
            }
            File.WriteAllLines(SettingsPath, lines, new UTF8Encoding(false));
        }
        private static string Clean(string value) { return (value ?? "").Replace("\r", " ").Replace("\n", " ").Trim(); }
    }
}
