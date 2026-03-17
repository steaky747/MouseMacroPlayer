using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    public class MacroRecorder
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MOUSEMOVE = 0x0200;

        private IntPtr keyboardHookID = IntPtr.Zero;
        private IntPtr mouseHookID = IntPtr.Zero;
        private LowLevelKeyboardProc keyboardProc;
        private LowLevelMouseProc mouseProc;
        private List<MacroEvent> events;
        private Stopwatch stopwatch;
        private bool isRecording;

        public bool IsRecording => isRecording;
        public List<MacroEvent> Events => events;

        public MacroRecorder()
        {
            events = new List<MacroEvent>();
            stopwatch = new Stopwatch();
            keyboardProc = KeyboardHookCallback;
            mouseProc = MouseHookCallback;
        }

        public void StartRecording()
        {
            if (isRecording)
                return;

            events.Clear();
            stopwatch.Restart();
            isRecording = true;

            keyboardHookID = SetWindowsHookEx(WH_KEYBOARD_LL, keyboardProc, IntPtr.Zero, 0);
            mouseHookID = SetWindowsHookEx(WH_MOUSE_LL, mouseProc, IntPtr.Zero, 0);
        }

        public void StopRecording()
        {
            if (!isRecording)
                return;

            isRecording = false;

            if (keyboardHookID != IntPtr.Zero)
            {
                UnhookWindowsHookEx(keyboardHookID);
                keyboardHookID = IntPtr.Zero;
            }

            if (mouseHookID != IntPtr.Zero)
            {
                UnhookWindowsHookEx(mouseHookID);
                mouseHookID = IntPtr.Zero;
            }

            stopwatch.Stop();

            RemoveRecentEvents();
        }

        private void RemoveRecentEvents()
        {
            if (events.Count == 0)
                return;

            for (int i = events.Count - 1; i >= 0; i--)
            {
                if (events[i].EventType == EventType.MouseClick)
                {
                    events.RemoveAt(i);
                    break;
                }
            }
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isRecording)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                long timestamp = stopwatch.ElapsedMilliseconds;

                if (wParam == (IntPtr)WM_KEYDOWN)
                {
                    events.Add(new MacroEvent(EventType.KeyPress, vkCode, timestamp));
                }
                else if (wParam == (IntPtr)WM_KEYUP)
                {
                    events.Add(new MacroEvent(EventType.KeyRelease, vkCode, timestamp));
                }
            }

            return CallNextHookEx(keyboardHookID, nCode, wParam, lParam);
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isRecording)
            {
                MSLLHOOKSTRUCT hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                long timestamp = stopwatch.ElapsedMilliseconds;

                if (wParam == (IntPtr)WM_LBUTTONDOWN)
                {
                    events.Add(new MacroEvent(EventType.MouseClick, hookStruct.pt.x, hookStruct.pt.y, MouseButton.Left, timestamp));
                }
                else if (wParam == (IntPtr)WM_RBUTTONDOWN)
                {
                    events.Add(new MacroEvent(EventType.MouseClick, hookStruct.pt.x, hookStruct.pt.y, MouseButton.Right, timestamp));
                }
                else if (wParam == (IntPtr)WM_MBUTTONDOWN)
                {
                    events.Add(new MacroEvent(EventType.MouseClick, hookStruct.pt.x, hookStruct.pt.y, MouseButton.Middle, timestamp));
                }
            }

            return CallNextHookEx(mouseHookID, nCode, wParam, lParam);
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
    }
}
