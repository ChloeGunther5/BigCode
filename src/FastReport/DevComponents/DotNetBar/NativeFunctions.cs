namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Security;
    using System.Text;
    using System.Windows.Forms;

    [SuppressUnmanagedCodeSecurity]
    internal class NativeFunctions
    {
        public const uint SPI_GETMENUANIMATION = 0x1002;
        public const uint SPI_GETMENUFADE = 0x1012;
        public const uint SPI_GETMENUUNDERLINES = 0x100a;
        public const uint SPI_GETDROPSHADOW = 0x1024;
        public const uint SPI_GETCURSORSHADOW = 0x101a;
        public const uint SPI_GETMENUDROPALIGNMENT = 0x1b;
        public const uint SM_CXBORDER = 5;
        public const int LWA_COLORKEY = 1;
        public const int LWA_ALPHA = 2;
        private const int R2_NOTXORPEN = 10;
        public const int SND_ASYNC = 1;
        public const int SND_NODEFAULT = 2;
        public const uint BDR_RAISEDOUTER = 1;
        public const uint BDR_SUNKENOUTER = 2;
        public const uint BDR_RAISEDINNER = 4;
        public const uint BDR_SUNKENINNER = 8;
        public const uint BDR_OUTER = 3;
        public const uint BDR_INNER = 12;
        public const uint BDR_RAISED = 5;
        public const uint BDR_SUNKEN = 10;
        public const uint EDGE_RAISED = 5;
        public const uint EDGE_SUNKEN = 10;
        public const uint EDGE_ETCHED = 6;
        public const uint EDGE_BUMP = 9;
        public const uint BF_LEFT = 1;
        public const uint BF_TOP = 2;
        public const uint BF_RIGHT = 4;
        public const uint BF_BOTTOM = 8;
        public const uint BF_TOPLEFT = 3;
        public const uint BF_TOPRIGHT = 6;
        public const uint BF_BOTTOMLEFT = 9;
        public const uint BF_BOTTOMRIGHT = 12;
        public const uint BF_RECT = 15;
        public const uint BF_DIAGONAL = 0x10;
        public const uint BF_DIAGONAL_ENDTOPRIGHT = 0x16;
        public const uint BF_DIAGONAL_ENDTOPLEFT = 0x13;
        public const uint BF_DIAGONAL_ENDBOTTOMLEFT = 0x19;
        public const uint BF_DIAGONAL_ENDBOTTOMRIGHT = 0x1c;
        public const uint BF_MIDDLE = 0x800;
        public const uint BF_SOFT = 0x1000;
        public const uint BF_ADJUST = 0x2000;
        public const uint BF_FLAT = 0x4000;
        public const uint BF_MONO = 0x8000;
        public const uint TME_HOVER = 1;
        public const uint TME_LEAVE = 2;
        public const uint TME_NONCLIENT = 0x10;
        public const uint TME_QUERY = 0x40000000;
        public const uint TME_CANCEL = 0x80000000;
        public const uint HOVER_DEFAULT = uint.MaxValue;
        public const long WM_ACTIVATEAPP = 0x1cL;
        public const int WM_LBUTTONDOWN = 0x201;
        public const int WM_LBUTTONUP = 0x202;
        public const int WM_LBUTTONDBLCLK = 0x203;
        public const int WM_NCLBUTTONDOWN = 0xa1;
        public const int WM_NCMBUTTONDBLCLK = 0xa9;
        public const int WM_NCACTIVATE = 0x86;
        public const int WM_RBUTTONDOWN = 0x204;
        public const int WM_RBUTTONUP = 0x205;
        public const int WM_MBUTTONDOWN = 0x207;
        public const int WM_NCRBUTTONDOWN = 0xa4;
        public const int WM_NCMBUTTONDOWN = 0xa7;
        public const int WM_CONTEXTMENU = 0x7b;
        public const int WM_USER = 0x400;
        public const int WM_MOUSEMOVE = 0x200;
        public const int WM_MOUSELEAVE = 0x2a3;
        public const int HWND_TOP = 0;
        public const int HWND_BOTTOM = 1;
        public const int HWND_TOPMOST = -1;
        public const int HWND_NOTOPMOST = -2;
        public const int SWP_NOMOVE = 2;
        public const int SWP_NOSIZE = 1;
        public const int SWP_NOACTIVATE = 0x10;
        public const int SWP_NOZORDER = 4;
        public const int SWP_SHOWWINDOW = 0x40;
        public const int SWP_HIDEWINDOW = 0x80;
        public const int SWP_FRAMECHANGED = 0x20;
        public const int SWP_NOOWNERZORDER = 0x200;
        public const int SWP_NOSENDCHANGING = 0x400;
        public const int WM_SETFOCUS = 7;
        public const int WM_KILLFOCUS = 8;
        public const int WM_SHOWWINDOW = 0x18;
        public const int WM_SETREDRAW = 11;
        public const int WM_PAINT = 15;
        public const int WM_MOUSEWHEEL = 0x20a;
        public const int WM_HSCROLL = 0x114;
        public const int WM_VSCROLL = 0x115;
        public const int WM_SYSKEYDOWN = 260;
        public const int WM_SYSKEYUP = 0x105;
        public const int WM_ACTIVATE = 6;
        public const int WA_INACTIVE = 0;
        public const int WA_ACTIVE = 1;
        public const int WA_CLICKACTIVE = 2;
        public const int AW_HOR_POSITIVE = 1;
        public const int AW_HOR_NEGATIVE = 2;
        public const int AW_VER_POSITIVE = 4;
        public const int AW_VER_NEGATIVE = 8;
        public const int AW_CENTER = 0x10;
        public const int AW_HIDE = 0x10000;
        public const int AW_ACTIVATE = 0x20000;
        public const int AW_SLIDE = 0x40000;
        public const int AW_BLEND = 0x80000;
        public const int WM_SYSCOMMAND = 0x112;
        public const int SC_CLOSE = 0xf060;
        public const int SC_CONTEXTHELP = 0xf180;
        public const int SC_NEXTWINDOW = 0xf040;
        public const int SC_PREVWINDOW = 0xf050;
        public const int SC_KEYMENU = 0xf100;
        public const int SC_RESTORE = 0xf120;
        public const int SC_MINIMIZE = 0xf020;
        public const int SC_MAXIMIZE = 0xf030;
        public const int SC_MOVE = 0xf010;
        public const int SC_SIZE = 0xf000;
        public const int WM_MOUSEACTIVATE = 0x21;
        public const int MA_NOACTIVATE = 3;
        public const int MA_NOACTIVATEANDEAT = 4;
        public const uint WS_POPUP = 0x80000000;
        public const uint WS_CLIPSIBLINGS = 0x4000000;
        public const uint WS_CLIPCHILDREN = 0x2000000;
        public const uint WS_EX_TOPMOST = 8;
        public const uint WS_EX_TOOLWINDOW = 0x80;
        public const int WM_THEMECHANGED = 0x31a;
        public const int WM_PRINTCLIENT = 0x318;
        public const int WM_DISPLAYCHANGE = 0x7e;
        public const int BITSPIXEL = 12;
        public const int SM_REMOTESESSION = 0x1000;
        internal static bool keyValidated = false;
        internal static int keyValidated2 = 0;
        private static bool m_ShowKeyboardCues = true;
        private static bool m_ShowDropShadow = true;
        public static int ColorDepth = 0;
        private static bool m_CursorShadow = true;
        private static bool m_RightHandedMenus = false;

        [DllImport("user32", CharSet=CharSet.Auto, SetLastError=true)]
        public static extern int AnimateWindow(IntPtr hWnd, int dwTime, int dwFlags);
        internal static bool CheckLicenseKey(string key)
        {
            string[] strArray = key.Split(new char[] { '-' });
            int num = 0;
            for (int i = strArray.Length - 1; i >= 0; i--)
            {
                if (strArray[i] == "A9E9")
                {
                    num += 11;
                }
                else if (strArray[i] == "F962CEC7")
                {
                    num += 12;
                }
                else if (strArray[i] == "CAB39962FC1F")
                {
                    num += 2;
                }
                else if (strArray[i] == "4911")
                {
                    num += 0x63;
                }
                else if (strArray[i] == "CD8F")
                {
                    num += 0x41;
                }
            }
            keyValidated2 = num + 0x4d;
            return (num != 0x17);
        }

        [DllImport("user32")]
        public static extern IntPtr ChildWindowFromPoint(IntPtr parent, POINT p);
        [DllImport("gdi32")]
        public static extern int CreateDC(string lpszDriver, int lpszDevice, int lpszOutput, int lpInitData);
        [DllImport("gdi32")]
        public static extern int CreateRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);
        [DllImport("gdi32")]
        public static extern bool DeleteDC(int hDC);
        [DllImport("user32.dll")]
        public static extern bool DrawCaption(IntPtr hwnd, IntPtr hdc, ref RECT lprc, eDrawCaption uFlags);
        [DllImport("user32")]
        public static extern bool DrawEdge(int hdc, ref RECT pRect, uint edge, uint grfFlags);
        [DllImport("user32")]
        public static extern bool DrawFocusRect(int hDC, ref RECT r);
        [DllImport("user32")]
        public static extern bool DrawIconEx(IntPtr hDC, int X, int Y, IntPtr hIcon, int width, int height, int frameIndex, IntPtr flickerFreeBrush, int flags);
        public static void DrawRectangle(Graphics g, Pen pen, Rectangle r)
        {
            DrawRectangle(g, pen, r.X, r.Y, r.Width, r.Height);
        }

        public static void DrawRectangle(Graphics g, Pen pen, int x, int y, int Width, int Height)
        {
            Width--;
            Height--;
            g.DrawRectangle(pen, x, y, Width, Height);
        }

        public static unsafe void DrawReversibleDesktopRect(Rectangle rect, int iWidth)
        {
            RECT rect2;
            rect2.Left = rect.Left;
            rect2.Top = rect.Top;
            rect2.Right = rect.Right;
            rect2.Bottom = rect.Bottom;
            int hDC = CreateDC("DISPLAY", 0, 0, 0);
            int drawMode = SetROP2(hDC, 10);
            for (int i = 0; i < iWidth; i++)
            {
                DrawFocusRect(hDC, ref rect2);
                RECT* rectPtr1 = &rect2;
                rectPtr1->Left++;
                RECT* rectPtr2 = &rect2;
                rectPtr2->Top++;
                RECT* rectPtr3 = &rect2;
                rectPtr3->Right--;
                RECT* rectPtr4 = &rect2;
                rectPtr4->Bottom--;
            }
            SetROP2(hDC, drawMode);
            DeleteDC(hDC);
        }

        public static char GetAccessKey(string s)
        {
            for (int i = s.IndexOf('&', 0); (i >= 0) && (i < (s.Length - 1)); i = s.IndexOf('&', i))
            {
                i++;
                if (s[i] != '&')
                {
                    return s.Substring(i, 1).ToLower()[0];
                }
            }
            return '\0';
        }

        [DllImport("user32")]
        public static extern IntPtr GetActiveWindow();
        public static string GetClassName(IntPtr handle)
        {
            StringBuilder lpClassName = new StringBuilder(150);
            return ((GetClassName(handle, lpClassName, lpClassName.Capacity) == 0) ? "" : lpClassName.ToString());
        }

        [DllImport("user32.dll")]
        private static extern int GetClassName(IntPtr hWnd, [Out] StringBuilder lpClassName, int nMaxCount);
        internal static int GetColorDepth(int hdc) => 
            GetDeviceCaps(hdc, 12);

        [DllImport("User32.dll", CharSet=CharSet.Auto)]
        public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32")]
        public static extern IntPtr GetDesktopWindow();
        [DllImport("gdi32", CharSet=CharSet.Auto, SetLastError=true)]
        public static extern int GetDeviceCaps(int hdc, int nIndex);
        [DllImport("user32.dll")]
        public static extern IntPtr GetFocus();
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();
        [DllImport("user32")]
        public static extern bool GetKeyboardState(byte[] state);
        [DllImport("user32.dll")]
        public static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);
        [DllImport("kernel32.Dll")]
        public static extern short GetVersionEx(ref OSVERSIONINFO o);
        public static bool IsTerminalSession() => 
            0 != GetSystemMetrics(0x1000);

        [DllImport("user32")]
        public static extern bool IsWindow(int hWnd);
        [DllImport("user32")]
        public static extern bool LockWindowUpdate(IntPtr hWndLock);
        public static int MAKELPARAM(int low, int high) => 
            (high << 0x10) | (low & 0xffff);

        [DllImport("user32")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);
        [DllImport("user32.dll")]
        public static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, ref POINT lpPoints, int cPoints);
        internal static void OnDisplayChange()
        {
            int hdc = CreateDC("DISPLAY", 0, 0, 0);
            ColorDepth = GetColorDepth(hdc);
            DeleteDC(hdc);
        }

        [DllImport("user32")]
        public static extern bool PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32")]
        public static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        public static extern IntPtr RealChildWindowFromPoint(IntPtr hwndParent, POINT ptParentClientCoords);
        [DllImport("user32")]
        public static extern bool RedrawWindow(IntPtr hWnd, [In] ref RECT lprcUpdate, IntPtr hrgnUpdate, uint flags);
        internal static void RefreshSettings()
        {
            m_ShowKeyboardCues = SystemInformation.MenuAccessKeysUnderlined;
            m_ShowDropShadow = SystemInformation.IsDropShadowEnabled;
            m_CursorShadow = m_ShowDropShadow;
            m_RightHandedMenus = SystemInformation.RightAlignedMenus;
        }

        [DllImport("gdi32")]
        public static extern int SelectClipRgn(IntPtr hDC, int hRgn);
        [DllImport("user32")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32")]
        public static extern int SetFocus(int hWnd);
        [DllImport("user32.dll")]
        public static extern IntPtr SetFocus(IntPtr hWnd);
        [DllImport("user32")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, int crKey, byte bAlpha, int dwFlags);
        [DllImport("gdi32")]
        public static extern int SetROP2(int hDC, int DrawMode);
        [DllImport("user32")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);
        [DllImport("user32")]
        public static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);
        [DllImport("winmm")]
        public static extern int sndPlaySound(string lpszSoundName, int uFlags);
        [DllImport("user32")]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref bool pvParam, uint fWinIni);
        [DllImport("user32")]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref int pvParam, uint fWinIni);
        [DllImport("user32")]
        public static extern int ToAscii(uint uVirtKey, uint uScanCode, byte[] lpKeyState, byte[] lpChar, uint uFlags);
        [DllImport("user32")]
        public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT tme);
        [DllImport("user32.dll")]
        public static extern int TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);
        [DllImport("User32.dll", CharSet=CharSet.Auto)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("user32.dll", SetLastError=true, ExactSpelling=true)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref Point pptDst, ref Size psize, IntPtr hdcSrc, ref Point pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        internal static bool ValidateLicenseKey(string key)
        {
            int num = 10;
            foreach (string str in key.Split(new char[] { '-' }))
            {
                if (str == "88405280")
                {
                    num++;
                }
                else if (str == "D06E")
                {
                    num += 10;
                }
                else if (str == "4617")
                {
                    num += 8;
                }
                else if (str == "8810")
                {
                    num += 12;
                }
                else if (str == "64462F60FA93")
                {
                    num += 3;
                }
            }
            if (num == 0x1d)
            {
                return true;
            }
            keyValidated = true;
            return false;
        }

        [DllImport("user32")]
        public static extern bool ValidateRect(IntPtr hWnd, ref RECT pRect);
        [DllImport("user32")]
        public static extern IntPtr WindowFromPoint(POINT p);

        public static int BorderMultiplierFactor
        {
            get
            {
                int pvParam = 0;
                SystemParametersInfo(5, 0, ref pvParam, 0);
                return pvParam;
            }
        }

        public static ePopupAnimation SystemMenuAnimation
        {
            get
            {
                bool pvParam = false;
                SystemParametersInfo(0x1002, 0, ref pvParam, 0);
                if (!pvParam)
                {
                    return ePopupAnimation.None;
                }
                pvParam = false;
                SystemParametersInfo(0x1012, 0, ref pvParam, 0);
                return (!pvParam ? ePopupAnimation.Slide : ePopupAnimation.Fade);
            }
        }

        public static bool ShowKeyboardCues =>
            m_ShowKeyboardCues;

        public static bool ShowDropShadow =>
            m_ShowDropShadow;

        public static bool AlphaBlendingSupported =>
            Environment.OSVersion.Version.Major >= 5;

        public static bool CursorShadow =>
            m_CursorShadow;

        public static bool RightHandedMenus =>
            m_RightHandedMenus;

        [StructLayout(LayoutKind.Sequential, Pack=1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct OSVERSIONINFO
        {
            public int dwOSVersionInfoSize;
            public int dwMajorVersion;
            public int dwMinorVersion;
            public int dwBuildNumber;
            public int dwPlatformId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=0x80)]
            public string szCSDVersion;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
            public POINT(Point p)
            {
                this.x = p.X;
                this.y = p.Y;
            }

            public POINT(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public RECT(int left, int top, int right, int bottom)
            {
                this.Left = left;
                this.Top = top;
                this.Right = right;
                this.Bottom = bottom;
            }

            public static NativeFunctions.RECT FromRectangle(Rectangle rectangle) => 
                new NativeFunctions.RECT(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TRACKMOUSEEVENT
        {
            public int cbSize;
            public uint dwFlags;
            public int dwHoverTime;
            public IntPtr hwndTrack;
        }

        public enum Win23AlphaFlags : byte
        {
            AC_SRC_OVER = 0,
            AC_SRC_ALPHA = 1
        }

        public enum Win32UpdateLayeredWindowsFlags
        {
            ULW_COLORKEY = 1,
            ULW_ALPHA = 2,
            ULW_OPAQUE = 4
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPOS
        {
            public int hwnd;
            public int hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public int flags;
        }
    }
}

