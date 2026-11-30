using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace RDPShadow.Native
{
    public static class InputSimulator
    {
        private const byte VK_SHIFT = 0x10;
        private const byte VK_CONTROL = 0x11;
        private const byte VK_MENU = 0x12; // Alt
        private const byte VK_RETURN = 0x0D;

        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_UNICODE = 0x0004;
        private const uint INPUT_KEYBOARD = 1;

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public MOUSEKEYBDHARDWAREINPUT mkhi;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct MOUSEKEYBDHARDWAREINPUT
        {
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [DllImport("user32.dll")]
        private static extern short VkKeyScan(char ch);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>
        /// Sends hardware scan code keystrokes directly into the active remote session window.
        /// Handles physical modifier release, accurate Shift translation, inter-key delay,
        /// and continuous foreground focus verification to prevent typing into foreign windows.
        /// </summary>
        public static async Task SendTextAsync(string text, bool pressEnter = true)
        {
            if (string.IsNullOrEmpty(text)) return;

            // 1. Wait up to 350ms for user to release physical Ctrl and Shift
            int waitMs = 0;
            while ((GetAsyncKeyState(VK_CONTROL) < 0 || GetAsyncKeyState(VK_SHIFT) < 0) && waitMs < 350)
            {
                await Task.Delay(40);
                waitMs += 40;
            }

            // Explicitly force release Ctrl and Shift keys at OS driver level
            keybd_event(VK_CONTROL, 0x1D, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_SHIFT, 0x2A, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_MENU, 0x38, KEYEVENTF_KEYUP, UIntPtr.Zero);

            await Task.Delay(60);

            uint expectedPid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;

            // 2. Type character-by-character with hardware scan codes
            foreach (char c in text)
            {
                // Continuous Safety Check: If foreground focus changes to another process mid-typing, abort!
                IntPtr currentFg = GetForegroundWindow();
                if (currentFg != IntPtr.Zero)
                {
                    GetWindowThreadProcessId(currentFg, out uint fgPid);
                    if (fgPid != expectedPid)
                    {
                        keybd_event(VK_SHIFT, 0x2A, KEYEVENTF_KEYUP, UIntPtr.Zero);
                        return; // Abort typing immediately
                    }
                }

                short res = VkKeyScan(c);
                if (res != -1)
                {
                    byte vk = (byte)(res & 0xFF);
                    byte shiftState = (byte)((res >> 8) & 0xFF);
                    bool needShift = (shiftState & 1) != 0;
                    byte scan = (byte)MapVirtualKey(vk, 0); // MAPVK_VK_TO_VSC = 0

                    if (needShift)
                    {
                        keybd_event(VK_SHIFT, 0x2A, 0, UIntPtr.Zero);
                        await Task.Delay(15);
                    }

                    // Key down
                    keybd_event(vk, scan, 0, UIntPtr.Zero);
                    await Task.Delay(20);

                    // Key up
                    keybd_event(vk, scan, KEYEVENTF_KEYUP, UIntPtr.Zero);
                    await Task.Delay(15);

                    if (needShift)
                    {
                        keybd_event(VK_SHIFT, 0x2A, KEYEVENTF_KEYUP, UIntPtr.Zero);
                        await Task.Delay(15);
                    }
                }
                else
                {
                    // Fallback to Unicode SendInput for non-standard characters
                    var down = new INPUT { type = INPUT_KEYBOARD };
                    down.mkhi.ki.wVk = 0;
                    down.mkhi.ki.wScan = (ushort)c;
                    down.mkhi.ki.dwFlags = KEYEVENTF_UNICODE;

                    var up = new INPUT { type = INPUT_KEYBOARD };
                    up.mkhi.ki.wVk = 0;
                    up.mkhi.ki.wScan = (ushort)c;
                    up.mkhi.ki.dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP;

                    SendInput(1, new[] { down }, Marshal.SizeOf(typeof(INPUT)));
                    await Task.Delay(20);
                    SendInput(1, new[] { up }, Marshal.SizeOf(typeof(INPUT)));
                    await Task.Delay(15);
                }
            }

            // 3. Press Enter if requested and focus is still ours
            if (pressEnter)
            {
                IntPtr finalFg = GetForegroundWindow();
                if (finalFg != IntPtr.Zero)
                {
                    GetWindowThreadProcessId(finalFg, out uint fgPid);
                    if (fgPid != expectedPid) return;
                }

                await Task.Delay(50);
                byte enterScan = (byte)MapVirtualKey(VK_RETURN, 0); // 0x1C
                keybd_event(VK_RETURN, enterScan, 0, UIntPtr.Zero);
                await Task.Delay(25);
                keybd_event(VK_RETURN, enterScan, KEYEVENTF_KEYUP, UIntPtr.Zero);
            }
        }
    }
}
