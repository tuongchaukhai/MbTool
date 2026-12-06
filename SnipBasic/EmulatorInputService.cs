using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace SnipBasic
{
    internal enum EmulatorWindowMatch
    {
        ProcessName,
        WindowTitle
    }

    internal sealed class EmulatorTarget
    {
        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public EmulatorWindowMatch Match { get; private set; }
        public string Identifier { get; private set; }
        public string FallbackTitle { get; private set; }

        public EmulatorTarget(string id, string displayName, EmulatorWindowMatch match, string identifier, string fallbackTitle = null)
        {
            Id = id;
            DisplayName = displayName;
            Match = match;
            Identifier = identifier;
            FallbackTitle = fallbackTitle;
        }
    }

    internal sealed class EmulatorWindowInfo
    {
        public EmulatorTarget Target { get; set; }
        public IntPtr Handle { get; set; }
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string Title { get; set; }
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

        private static readonly EmulatorTarget[] Targets =
        {
            new EmulatorTarget("memu", "MEmu", EmulatorWindowMatch.ProcessName, Setting.ProcessName, "MEmu"),
            new EmulatorTarget("ldplayer", "LDPlayer", EmulatorWindowMatch.ProcessName, "dnplayer"),
            new EmulatorTarget("nox", "Nox", EmulatorWindowMatch.WindowTitle, "Nox")
        };

        public static IList<EmulatorWindowInfo> FindEmulatorWindows()
        {
            var found = new List<EmulatorWindowInfo>();
            EnumWindows(delegate(IntPtr hwnd, IntPtr data)
            {
                if (!IsWindowVisible(hwnd)) return true;
                var titleLength = GetWindowTextLength(hwnd);
                if (titleLength == 0) return true;
                var titleBuilder = new StringBuilder(titleLength + 1);
                GetWindowText(hwnd, titleBuilder, titleBuilder.Capacity);
                var title = titleBuilder.ToString();
                GetWindowThreadProcessId(hwnd, out var pid);
                if (pid == 0) return true;

                string processName;
                try { processName = Process.GetProcessById((int)pid).ProcessName; }
                catch { return true; }

                foreach (var target in Targets)
                {
                    var processMatch = target.Match == EmulatorWindowMatch.ProcessName &&
                        processName.Equals(target.Identifier, StringComparison.OrdinalIgnoreCase);
                    var titleMatch = target.Match == EmulatorWindowMatch.WindowTitle &&
                        title.IndexOf(target.Identifier, StringComparison.OrdinalIgnoreCase) >= 0;
                    var fallbackMatch = !String.IsNullOrEmpty(target.FallbackTitle) &&
                        title.IndexOf(target.FallbackTitle, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (processMatch || titleMatch || fallbackMatch)
                    {
                        found.Add(new EmulatorWindowInfo
                        {
                            Target = target,
                            Handle = hwnd,
                            ProcessId = (int)pid,
                            ProcessName = processName,
                            Title = title
                        });
                        break;
                    }
                }
                return true;
            }, IntPtr.Zero);

            return found.GroupBy(window => window.Handle).Select(group => group.First()).ToList();
        }

        public static bool IsWindowAlive(IntPtr hwnd)
        {
            return hwnd != IntPtr.Zero && IsWindow(hwnd);
        }

        public static void Click(IntPtr topLevelWindow, int x, int y)
        {
            if (!IsWindow(topLevelWindow)) return;
            if (!GetClientRect(topLevelWindow, out var clientRect)) return;
            if (x < 0 || y < 0 || x >= clientRect.Right || y >= clientRect.Bottom) return;

            var childX = x;
            var childY = y;
            var targetWindow = ResolveChildWindow(topLevelWindow, ref childX, ref childY);
            var lParam = MakeLParam(childX, childY);

            // Use the same background-window strategy as EmulatorClickBench.
            PostMessage(targetWindow, WmMouseMove, new IntPtr(MkLeftButton), lParam);
            PostMessage(targetWindow, WmLeftButtonDown, new IntPtr(MkLeftButton), lParam);
            PostMessage(targetWindow, WmLeftButtonUp, IntPtr.Zero, lParam);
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
        [DllImport("user32.dll")] private static extern IntPtr ChildWindowFromPointEx(IntPtr hwnd, NativePoint point, uint flags);
        [DllImport("user32.dll")] private static extern int MapWindowPoints(IntPtr from, IntPtr to, ref NativePoint point, uint count);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
    }
}
