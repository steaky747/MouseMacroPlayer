using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    public class MacroPlayer
    {
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;
        private const int MOUSEEVENTF_RIGHTDOWN = 0x08;
        private const int MOUSEEVENTF_RIGHTUP = 0x10;
        private const int MOUSEEVENTF_MIDDLEDOWN = 0x20;
        private const int MOUSEEVENTF_MIDDLEUP = 0x40;
        private const int MOUSEEVENTF_MOVE = 0x01;
        private const int MOUSEEVENTF_ABSOLUTE = 0x8000;

        private bool isPlaying;
        private CancellationTokenSource cancellationTokenSource;

        public bool IsPlaying => isPlaying;

        public MacroPlayer()
        {
        }

        public async Task PlayMacro(List<MacroEvent> events, int repeatCount = 1, double speedMultiplier = 1.0, int repeatDelay = 1000)
        {
            if (isPlaying || events == null || events.Count == 0)
                return;

            isPlaying = true;
            cancellationTokenSource = new CancellationTokenSource();

            try
            {
                for (int i = 0; i < repeatCount; i++)
                {
                    if (cancellationTokenSource.Token.IsCancellationRequested)
                        break;

                    await PlayMacroOnce(events, speedMultiplier, cancellationTokenSource.Token);

                    if (i < repeatCount - 1 && repeatDelay > 0)
                    {
                        await Task.Delay(repeatDelay, cancellationTokenSource.Token);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                isPlaying = false;
                cancellationTokenSource?.Dispose();
                cancellationTokenSource = null;
            }
        }

        public void StopPlaying()
        {
            if (isPlaying && cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }
        }

        private async Task PlayMacroOnce(List<MacroEvent> events, double speedMultiplier, CancellationToken token)
        {
            long previousTimestamp = 0;

            foreach (var macroEvent in events)
            {
                if (token.IsCancellationRequested)
                    break;

                long delay = macroEvent.Timestamp - previousTimestamp;
                if (delay > 0)
                {
                    int adjustedDelay = (int)(delay / speedMultiplier);
                    await Task.Delay(adjustedDelay, token);
                }

                ExecuteEvent(macroEvent);
                previousTimestamp = macroEvent.Timestamp;
            }
        }

        private void ExecuteEvent(MacroEvent macroEvent)
        {
            switch (macroEvent.EventType)
            {
                case EventType.MouseClick:
                    SimulateMouseClick(macroEvent.X, macroEvent.Y, macroEvent.Button);
                    break;
                case EventType.KeyPress:
                    SimulateKeyPress(macroEvent.KeyCode, true);
                    break;
                case EventType.KeyRelease:
                    SimulateKeyPress(macroEvent.KeyCode, false);
                    break;
            }
        }

        private void SimulateMouseClick(int x, int y, MouseButton button)
        {
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;
            int absoluteX = (int)((x * 65535.0) / (screenWidth - 1));
            int absoluteY = (int)((y * 65535.0) / (screenHeight - 1));

            mouse_event(MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE, absoluteX, absoluteY, 0, 0);
            Thread.Sleep(10);

            int downFlag = 0;
            int upFlag = 0;

            switch (button)
            {
                case MouseButton.Left:
                    downFlag = MOUSEEVENTF_LEFTDOWN;
                    upFlag = MOUSEEVENTF_LEFTUP;
                    break;
                case MouseButton.Right:
                    downFlag = MOUSEEVENTF_RIGHTDOWN;
                    upFlag = MOUSEEVENTF_RIGHTUP;
                    break;
                case MouseButton.Middle:
                    downFlag = MOUSEEVENTF_MIDDLEDOWN;
                    upFlag = MOUSEEVENTF_MIDDLEUP;
                    break;
            }

            mouse_event(downFlag, 0, 0, 0, 0);
            Thread.Sleep(10);
            mouse_event(upFlag, 0, 0, 0, 0);
        }

        private void SimulateKeyPress(int keyCode, bool isDown)
        {
            keybd_event((byte)keyCode, 0, isDown ? 0u : 2u, 0);
        }

        [DllImport("user32.dll")]
        private static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);
    }
}
