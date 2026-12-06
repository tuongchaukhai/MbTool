using System;
using System.Collections.Generic;
using System.Drawing;

namespace SnipBasic
{
    internal sealed class RuntimeLogEntry
    {
        public DateTime Time { get; set; }
        public string Target { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
    }

    internal static class RuntimeLogService
    {
        private static readonly object Gate = new object();
        private static Action<RuntimeLogEntry> sink;
        private static readonly Dictionary<IntPtr, string> Targets = new Dictionary<IntPtr, string>();
        private static readonly HashSet<string> Detected = new HashSet<string>();
        private static readonly Dictionary<string, DateTime> LastFound = new Dictionary<string, DateTime>();
        private static readonly Dictionary<string, DateTime> LastOutput = new Dictionary<string, DateTime>();
        public static bool IsActive { get { return sink != null; } }

        public static void Attach(Action<RuntimeLogEntry> receiver)
        {
            lock (Gate) { Detected.Clear(); LastFound.Clear(); LastOutput.Clear(); sink = receiver; }
            Write("System", "Live log", "Đã bắt đầu ghi log phiên hiện tại.");
        }
        public static void Detach(Action<RuntimeLogEntry> receiver)
        {
            lock (Gate) { if (sink == receiver) sink = null; Detected.Clear(); LastFound.Clear(); LastOutput.Clear(); }
        }
        public static void RegisterWindow(IntPtr hwnd, string name) { lock (Gate) Targets[hwnd] = name; }
        public static void UnregisterWindow(IntPtr hwnd) { lock (Gate) Targets.Remove(hwnd); }
        public static void ImageMissed(IntPtr hwnd, string image, Rectangle rect)
        {
            if (!IsActive) return;
            lock (Gate) Detected.Remove(Key(hwnd, image, rect));
        }
        public static void ImageFound(IntPtr hwnd, string image, Rectangle rect, Point point, double score)
        {
            if (!IsActive) return;
            string key = Key(hwnd, image, rect); DateTime now = DateTime.Now; string target;
            lock (Gate)
            {
                if (!Detected.Add(key)) return;
                LastFound.TryGetValue(hwnd + "|" + image, out var previous);
                LastFound[hwnd + "|" + image] = now;
                target = Target(hwnd);
                var idle = previous == default(DateTime) ? "" : "; nghỉ " + Math.Max(0, (now - previous).TotalSeconds).ToString("0.0") + " giây";
                Emit(new RuntimeLogEntry { Time = now, Target = target, Type = "Phát hiện ảnh", Message = image + " tại vùng " + rect + ", tâm (" + point.X + ", " + point.Y + "), score " + score.ToString("0.000") + idle });
            }
        }
        public static void Click(IntPtr hwnd, int x, int y, bool success, string details)
        {
            if (!IsActive) return;
            string key = "click|" + hwnd + "|" + x + "|" + y; DateTime now = DateTime.Now;
            lock (Gate)
            {
                if (LastOutput.TryGetValue(key, out var last) && (now - last).TotalSeconds < 1) return;
                LastOutput[key] = now;
                Emit(new RuntimeLogEntry { Time = now, Target = Target(hwnd), Type = success ? "Click gửi" : "Lỗi click", Message = "Tọa độ (" + x + ", " + y + ")" + (String.IsNullOrWhiteSpace(details) ? "" : " · " + details) });
            }
        }
        public static void State(string target, string message) { Write(target, "Trạng thái", message); }
        public static void Error(string target, string source, string message)
        {
            if (!IsActive) return;
            var key = "error|" + target + "|" + source + "|" + message;
            lock (Gate) { var now = DateTime.Now; if (LastOutput.TryGetValue(key, out var last) && (now - last).TotalSeconds < 10) return; LastOutput[key] = now; Emit(new RuntimeLogEntry { Time = now, Target = target, Type = "Lỗi · " + source, Message = message }); }
        }
        private static void Write(string target, string type, string message)
        { lock (Gate) { if (sink != null) Emit(new RuntimeLogEntry { Time = DateTime.Now, Target = target, Type = type, Message = message }); } }
        private static void Emit(RuntimeLogEntry entry) { var current = sink; if (current != null) current(entry); }
        private static string Target(IntPtr hwnd) { return Targets.TryGetValue(hwnd, out var name) ? name : "HWND " + hwnd.ToInt64().ToString("X"); }
        private static string Key(IntPtr hwnd, string image, Rectangle rect) { return hwnd + "|" + image + "|" + rect; }
    }
}
