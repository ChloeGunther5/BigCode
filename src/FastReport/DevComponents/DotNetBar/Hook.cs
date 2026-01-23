namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class Hook : IDisposable
    {
        private const int WH_MOUSE = 7;
        private const int HC_ACTION = 0;
        private const int WM_MOUSEMOVE = 0x200;
        private const int WH_KEYBOARD = 2;
        private const int KF_EXTENDED = 0x100;
        private const int KF_DLGMODE = 0x800;
        private const int KF_MENUMODE = 0x1000;
        private const int KF_ALTDOWN = 0x2000;
        private const int KF_REPEAT = 0x4000;
        private const int KF_UP = 0x8000;
        private IntPtr m_hMouseHook = IntPtr.Zero;
        private IntPtr m_hKeyboardHook = IntPtr.Zero;
        private MouseProc m_mouseHook;
        private KeyboardProc m_keyboardHook;
        private IMessageHandlerClient m_Client;

        public Hook(IMessageHandlerClient client)
        {
            this.m_Client = client;
            this.m_mouseHook = new MouseProc(this.OnMouseHook);
            this.m_keyboardHook = new KeyboardProc(this.OnKeyboardHook);
            this.m_hMouseHook = SetWindowsHookEx(7, this.m_mouseHook, IntPtr.Zero, GetCurrentThreadId());
            this.m_hKeyboardHook = SetWindowsHookExKeyboard(2, this.m_keyboardHook, IntPtr.Zero, GetCurrentThreadId());
            if ((this.m_hMouseHook == IntPtr.Zero) || (this.m_hKeyboardHook == IntPtr.Zero))
            {
                throw new Win32Exception();
            }
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhook, int code, IntPtr wparam, IntPtr lparam);
        public void Dispose()
        {
            if (this.m_hMouseHook != IntPtr.Zero)
            {
                IntPtr hMouseHook = this.m_hMouseHook;
                this.m_hMouseHook = IntPtr.Zero;
                UnhookWindowsHookEx(hMouseHook);
            }
            if (this.m_hKeyboardHook != IntPtr.Zero)
            {
                IntPtr hKeyboardHook = this.m_hKeyboardHook;
                this.m_hKeyboardHook = IntPtr.Zero;
                UnhookWindowsHookEx(hKeyboardHook);
            }
        }

        [DllImport("kernel32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern int GetCurrentThreadId();
        private IntPtr OnKeyboardHook(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode == 0)
            {
                int num2 = WinApi.ToInt(wParam);
                int num3 = WinApi.ToInt(lParam) >> 0x10;
                if ((num3 & 0x2000) != 0)
                {
                    if ((num3 & 0x8000) != 0)
                    {
                        if (this.m_Client.OnSysKeyUp(IntPtr.Zero, wParam, lParam))
                        {
                            return (IntPtr) 1;
                        }
                    }
                    else if (this.m_Client.OnSysKeyDown(IntPtr.Zero, wParam, lParam))
                    {
                        return (IntPtr) 1;
                    }
                }
                else if ((num3 & 0x8000) == 0)
                {
                    if (this.m_Client.OnKeyDown(IntPtr.Zero, wParam, lParam))
                    {
                        return (IntPtr) 1;
                    }
                }
                else if (((num2 == 0x12) || (num2 == 0x79)) && this.m_Client.OnSysKeyUp(IntPtr.Zero, wParam, lParam))
                {
                    return (IntPtr) 1;
                }
            }
            return CallNextHookEx(this.m_hKeyboardHook, nCode, wParam, lParam);
        }

        private IntPtr OnMouseHook(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode == 0)
            {
                int num = WinApi.ToInt(wParam);
                if ((num == 0x201) || ((num == 0xa1) || ((num == 0x204) || ((num == 0x207) || ((num == 0xa7) || (num == 0xa4))))))
                {
                    MOUSEHOOKSTRUCT mousehookstruct = (MOUSEHOOKSTRUCT) Marshal.PtrToStructure(lParam, typeof(MOUSEHOOKSTRUCT));
                    this.m_Client.OnMouseDown(mousehookstruct.hwnd, IntPtr.Zero, lParam);
                }
            }
            return CallNextHookEx(this.m_hMouseHook, nCode, wParam, lParam);
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto, SetLastError=true)]
        private static extern IntPtr SetWindowsHookEx(int hookid, MouseProc pfnhook, IntPtr hinst, int threadid);
        [DllImport("user32.dll", EntryPoint="SetWindowsHookEx", CharSet=CharSet.Auto, SetLastError=true)]
        private static extern IntPtr SetWindowsHookExKeyboard(int hookid, KeyboardProc pfnhook, IntPtr hinst, int threadid);
        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhook);

        private delegate IntPtr KeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEHOOKSTRUCT
        {
            public Hook.POINT pt;
            public IntPtr hwnd;
            public ushort wHitTestCode;
            public IntPtr dwExtraInfo;
            public MOUSEHOOKSTRUCT(Hook.POINT pt, IntPtr hwnd, ushort wHitTestCode, IntPtr dwExtraInfo)
            {
                this.pt = pt;
                this.hwnd = hwnd;
                this.wHitTestCode = wHitTestCode;
                this.dwExtraInfo = dwExtraInfo;
            }
        }

        private delegate IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
            public POINT(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
        }
    }
}

