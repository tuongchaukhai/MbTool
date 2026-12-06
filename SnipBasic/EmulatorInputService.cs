using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace SnipBasic
{
    internal sealed class EmulatorTarget
    {
        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public string ProcessName { get; private set; }
        public string TitleContains { get; private set; }
        public string ExecutablePath { get; private set; }

        public EmulatorTarget(string id, string displayName, string processName, string titleContains, string executablePath)
        {
            Id = id;
            DisplayName = displayName;
            ProcessName = processName;
            TitleContains = titleContains;
            ExecutablePath = executablePath;
        }
    }

    internal sealed class EmulatorWindowInfo
    {
        public EmulatorTarget Target { get; set; }
        public IntPtr Handle { get; set; }
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string Title { get; set; }
        public string ExecutablePath { get; set; }
        public string DisplayText { get { return (Target == null ? "[unconfigured] " : "[" + Target.DisplayName + "] ") + ProcessName + " | " + (String.IsNullOrWhiteSpace(Title) ? "(no title)" : Title) + " | PID " + ProcessId + " | HWND 0x" + Handle.ToInt64().ToString("X"); } }
    }

    /// <summary>
    /// Centralizes emulator identification, HWND discovery, child-window coordinate mapping,
    /// and background mouse-message posting. It never moves the physical cursor.
    /// </summary>
    internal static class EmulatorInputService
    {
        private const uint WmMouseMove = 0x0200;
        private const uint WmLeftButtonDown = 0x0201;
        private const uint WmLeftButtonUp = 0x0202;
        private const uint WmMouseWheel = 0x020A;
        private const uint MkLeftButton = 0x0001;
        private const uint SkipInvisible = 0x0001;
        private const uint SkipDisabled = 0x0002;
        private const uint SkipTransparent = 0x0004;

        private static EmulatorTarget[] Targets = new EmulatorTarget[0];

        public static void ReloadTargets()
        {
            var settings = ToolSettingsStore.Load();
            Targets = (settings.Targets ?? new List<EmulatorTargetSetting>())
                .Select(target => new EmulatorTarget(target.Id, target.DisplayName, target.ProcessName, target.TitleContains, target.ExecutablePath))
                .ToArray();
        }

        public static IList<EmulatorWindowInfo> FindEmulatorWindows()
        {
            return EnumerateWindows(false);
        }

        public static IList<EmulatorWindowInfo> FindVisibleWindows()
        {
            return EnumerateWindows(true);
        }

        private static IList<EmulatorWindowInfo> EnumerateWindows(bool includeUnmatched)
        {
            if (!targetsLoaded)
            {
                ReloadTargets();
                targetsLoaded = true;
            }
            var targets = Targets;
            var hasPathTargets = targets.Any(target => !String.IsNullOrWhiteSpace(target.ExecutablePath));
            var processCache = new Dictionary<int, ProcessSnapshot>();
            var found = new List<EmulatorWindowInfo>();
            EnumWindows(delegate(IntPtr hwnd, IntPtr data)
            {
                if (!IsWindowVisible(hwnd)) return true;
                var titleLength = GetWindowTextLength(hwnd);
                var titleBuilder = new StringBuilder(Math.Max(titleLength + 1, 2));
                if (titleLength > 0) GetWindowText(hwnd, titleBuilder, titleBuilder.Capacity);
                var title = titleBuilder.ToString();
                GetWindowThreadProcessId(hwnd, out var pid);
                if (pid == 0) return true;  

                var processId = (int)pid;
                ProcessSnapshot processInfo;
                if (!processCache.TryGetValue(processId, out processInfo))
                {
                    try
                    {
                        using (var process = Process.GetProcessById(processId))
                            processInfo = new ProcessSnapshot { ProcessName = process.ProcessName };
                    }
                    catch { return true; }
                    processCache.Add(processId, processInfo);
                }

                EmulatorTarget matchedTarget = null;
                foreach (var target in targets)
                {
                    var processMatch = !String.IsNullOrWhiteSpace(target.ProcessName) &&
                        NormalizeProcessName(processInfo.ProcessName).Equals(NormalizeProcessName(target.ProcessName), StringComparison.OrdinalIgnoreCase);
                    var titleMatch = !String.IsNullOrWhiteSpace(target.TitleContains) &&
                        title.IndexOf(target.TitleContains, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (processMatch || titleMatch)
                    {
                        matchedTarget = target;
                        break;
                    }
                }
                if (matchedTarget == null && hasPathTargets)
                    matchedTarget = targets.FirstOrDefault(target => PathsEqual(target.ExecutablePath, GetExecutablePath(processId, processInfo)));
                if (matchedTarget == null && !includeUnmatched) return true;

                var executablePath = includeUnmatched ? GetExecutablePath(processId, processInfo) : null;
                found.Add(new EmulatorWindowInfo { Target = matchedTarget, Handle = hwnd, ProcessId = processId, ProcessName = processInfo.ProcessName, Title = title, ExecutablePath = executablePath });
                return true;
            }, IntPtr.Zero);

            return found.GroupBy(window => window.Handle).Select(group => group.First()).ToList();
        }

        private sealed class ProcessSnapshot
        {
            public string ProcessName;
            public string ExecutablePath;
            public bool PathLoaded;
        }

        private static string GetExecutablePath(int processId, ProcessSnapshot snapshot)
        {
            if (!snapshot.PathLoaded)
            {
                snapshot.PathLoaded = true;
                try { using (var process = Process.GetProcessById(processId)) snapshot.ExecutablePath = process.MainModule.FileName; }
                catch { snapshot.ExecutablePath = String.Empty; }
            }
            return snapshot.ExecutablePath;
        }

        private static bool targetsLoaded;

        private static string NormalizeProcessName(string name)
        {
            return System.IO.Path.GetFileNameWithoutExtension(name ?? String.Empty).Trim();
        }

        private static bool PathsEqual(string left, string right)
        {
            if (String.IsNullOrWhiteSpace(left) || String.IsNullOrWhiteSpace(right)) return false;
            try { return String.Equals(System.IO.Path.GetFullPath(left), System.IO.Path.GetFullPath(right), StringComparison.OrdinalIgnoreCase); }
            catch { return String.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase); }
        }

        public static bool IsWindowAlive(IntPtr hwnd)
        {
            return hwnd != IntPtr.Zero && IsWindow(hwnd);
        }

        public static void Click(IntPtr topLevelWindow, int x, int y)
        {
            string ignored;
            TryClick(topLevelWindow, x, y, out ignored);
        }

        public static bool TryClick(IntPtr topLevelWindow, int x, int y, out string result)
        {
            if (!IsWindow(topLevelWindow)) { result = "HWND không còn tồn tại."; return false; }
            if (!GetClientRect(topLevelWindow, out var clientRect)) { result = "Không lấy được client rect."; return false; }
            if (x < 0 || y < 0 || x >= clientRect.Right || y >= clientRect.Bottom)
            { result = "Tọa độ ngoài vùng client (kích thước " + clientRect.Right + "x" + clientRect.Bottom + ")."; return false; }

            var childX = x;
            var childY = y;
            var targetWindow = ResolveChildWindow(topLevelWindow, ref childX, ref childY);
            var lParam = MakeLParam(childX, childY);

            // Use the same background-window strategy as EmulatorClickBench.
            var moveOk = PostMessage(targetWindow, WmMouseMove, new IntPtr(MkLeftButton), lParam);
            var moveError = Marshal.GetLastWin32Error();
            var downOk = PostMessage(targetWindow, WmLeftButtonDown, new IntPtr(MkLeftButton), lParam);
            var downError = Marshal.GetLastWin32Error();
            var upOk = PostMessage(targetWindow, WmLeftButtonUp, IntPtr.Zero, lParam);
            var upError = Marshal.GetLastWin32Error();
            result = "Top HWND=0x" + topLevelWindow.ToInt64().ToString("X") + ", target HWND=0x" + targetWindow.ToInt64().ToString("X") + ". " +
                "Move=" + MessageResult(moveOk, moveError) + "; Down=" + MessageResult(downOk, downError) + "; Up=" + MessageResult(upOk, upError) + ".";
            return moveOk && downOk && upOk;
        }

        private static string MessageResult(bool ok, int error) { return ok ? "OK" : "FAIL Win32=" + error; }

        public static bool TryScreenToClient(IntPtr hwnd, int screenX, int screenY, out int x, out int y)
        {
            var point = new NativePoint { X = screenX, Y = screenY };
            var ok = ScreenToClient(hwnd, ref point);
            x = point.X; y = point.Y;
            return ok;
        }

        public static bool TryGetCursorPosition(out int x, out int y)
        {
            var point = new NativePoint();
            var ok = GetCursorPos(out point);
            x = point.X; y = point.Y;
            return ok;
        }

        public static void ScrollDown(IntPtr topLevelWindow, int x, int y, IntPtr wParam)
        {
            if (!IsWindow(topLevelWindow)) return;
            var point = new NativePoint { X = x, Y = y };
            if (!ClientToScreen(topLevelWindow, ref point)) return;
            PostMessage(topLevelWindow, WmMouseWheel, wParam, MakeLParam(point.X, point.Y));
        }

        private static IntPtr ResolveChildWindow(IntPtr topLevelWindow, ref int x, ref int y)
        {
            var current = topLevelWindow;
            for (var depth = 0; depth < 8; depth++)
            {
                var point = new NativePoint { X = x, Y = y };
                var child = ChildWindowFromPointEx(current, point, SkipInvisible | SkipDisabled | SkipTransparent);
                if (child == IntPtr.Zero || child == current) break;
                MapWindowPoints(current, child, ref point, 1);
                x = point.X;
                y = point.Y;
                current = child;
            }
            return current;
        }

        private static IntPtr MakeLParam(int x, int y)
        {
            return new IntPtr((y << 16) | (x & 0xffff));
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint { public int X, Y; }

        private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr data);

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int maxCount);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowTextLength(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hwnd, out NativeRect rect);
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hwnd, ref NativePoint point);
        [DllImport("user32.dll")] private static extern bool ScreenToClient(IntPtr hwnd, ref NativePoint point);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out NativePoint point);
        [DllImport("user32.dll")] private static extern IntPtr ChildWindowFromPointEx(IntPtr hwnd, NativePoint point, uint flags);
        [DllImport("user32.dll")] private static extern int MapWindowPoints(IntPtr from, IntPtr to, ref NativePoint point, uint count);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
    }
}
