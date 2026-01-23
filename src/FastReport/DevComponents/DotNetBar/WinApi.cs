namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;

    internal class WinApi
    {
        private static int FAPPCOMMAND_MASK;

        static WinApi();
        [DllImport("user32.dll")]
        public static extern bool AdjustWindowRectEx(ref WinApi.RECT lpRect, int dwStyle, bool bMenu, int dwExStyle);
        [DllImport("User32.dll", CharSet=CharSet.Auto)]
        public static extern IntPtr BeginPaint(IntPtr hWnd, ref WinApi.PAINTSTRUCT ps);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern bool BitBlt(IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);
        [DllImport("user32.dll", CharSet=CharSet.Auto)]
        public static extern uint CallWindowProc(IntPtr prevWndFunc, IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, WinApi.BITMAPINFO pbmi, uint iUsage, int ppvBits, IntPtr hSection, uint dwOffset);
        public static IntPtr CreateLParam(int loWord, int hiWord);
        [DllImport("Gdi32.dll")]
        public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
        [DllImport("user32.dll", EntryPoint="DefWindowProcW", CharSet=CharSet.Unicode)]
        public static extern IntPtr DefWindowProc(IntPtr hWnd, WinApi.WindowsMessages Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", EntryPoint="DefWindowProcW", CharSet=CharSet.Unicode)]
        public static extern IntPtr DefWindowProc(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern bool DeleteDC(IntPtr hDC);
        [DllImport("gdi32")]
        public static extern bool DeleteObject(int hObject);
        [DllImport("gdi32")]
        public static extern bool DeleteObject(IntPtr hObject);
        [DllImport("dwmapi.dll")]
        public static extern int DwmDefWindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, out IntPtr plResult);
        [DllImport("dwmapi.dll")]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref WinApi.MARGINS pMargins);
        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int sizeOfValueRetrived);
        [DllImport("dwmapi.dll", PreserveSig=false)]
        private static extern bool DwmIsCompositionEnabled();
        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hWnd, int dwAttribute, ref int attributeValue, int sizeOfValueRetrived);
        [DllImport("user32.dll")]
        public static extern bool EnableMenuItem(IntPtr hMenu, uint uIDEnableItem, uint uEnable);
        [DllImport("User32.dll", CharSet=CharSet.Auto)]
        public static extern bool EndPaint(IntPtr hWnd, ref WinApi.PAINTSTRUCT ps);
        [DllImport("gdi32.dll")]
        public static extern int ExcludeClipRect(IntPtr hdc, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);
        public static void ExtendGlass(IntPtr handle, int glassHeight);
        public static short GetAppCommandLParam(IntPtr lParam);
        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        public static extern short GetKeyState(int keyCode);
        [DllImport("user32.dll")]
        public static extern IntPtr GetMenu(IntPtr hWnd);
        [DllImport("user32.dll", SetLastError=true)]
        public static extern int GetScrollBarInfo(IntPtr hWnd, uint idObject, ref WinApi.SCROLLBARINFO psbi);
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll")]
        public static extern bool GetScrollInfo(IntPtr hwnd, WinApi.SBOrientation fnBar, ref WinApi.SCROLLINFO lpsi);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern bool GetTextMetrics(HandleRef hdc, WinApi.TEXTMETRIC tm);
        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint="GetWindowLong")]
        public static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint="GetWindowLongPtr")]
        public static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll", SetLastError=true)]
        internal static extern bool GetWindowPlacement(IntPtr hWnd, out WinApi.WINDOWPLACEMENT lpwndpl);
        [DllImport("user32")]
        public static extern bool GetWindowRect(IntPtr hWnd, ref WinApi.RECT r);
        public static int HIWORD(int n);
        public static int HIWORD(IntPtr n);
        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);
        [DllImport("user32.dll")]
        public static extern bool KillTimer(IntPtr hWnd, UIntPtr uIDEvent);
        public static int LOWORD(int n);
        public static int LOWORD(IntPtr n);
        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        public static extern int MapWindowPoints(IntPtr hwndFrom, IntPtr hwndTo, ref WinApi.POINT lpPoints, [MarshalAs(UnmanagedType.U4)] int cPoints);
        internal static bool ModifyHwndStyle(IntPtr hwnd, int removeStyle, int addStyle);
        [DllImport("user32")]
        public static extern bool PostMessage(int hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32")]
        public static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32")]
        public static extern bool RedrawWindow(IntPtr hWnd, [In] ref WinApi.RECT lprcUpdate, IntPtr hrgnUpdate, WinApi.RedrawWindowFlags flags);
        [DllImport("user32")]
        public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, WinApi.RedrawWindowFlags flags);
        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
        [DllImport("user32")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        public static extern bool SetMenu(IntPtr hWnd, IntPtr hMenu);
        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        public static extern int SetScrollInfo(IntPtr hWnd, WinApi.SBOrientation fnBar, ref WinApi.SCROLLINFO si, bool redraw);
        [DllImport("user32.dll")]
        public static extern UIntPtr SetTimer(IntPtr hWnd, UIntPtr nIDEvent, uint uElapse, WinApi.TimerDelegate lpTimerFunc);
        [DllImport("user32.dll")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        public static IntPtr SetWindowLongPtr(IntPtr hwnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint="SetWindowLong", SetLastError=true)]
        private static extern int SetWindowLongPtr32(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll", EntryPoint="SetWindowLongPtr", SetLastError=true)]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLong")]
        public static extern IntPtr SubclassWindow(IntPtr hWnd, WinApi.GWL nIndex, WinApi.WindowProcDelegate dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLong")]
        public static extern IntPtr SubclassWindow(IntPtr hWnd, WinApi.GWL nIndex, IntPtr dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLongPtr")]
        public static extern IntPtr SubclassWindow64(IntPtr hWnd, WinApi.GWL nIndex, WinApi.WindowProcDelegate dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLongPtr")]
        public static extern IntPtr SubclassWindow64(IntPtr hWnd, WinApi.GWL nIndex, IntPtr dwNewLong);
        public static char ToAscii(uint virtualKey);
        [DllImport("user32.dll")]
        private static extern int ToAscii(uint uVirtKey, uint uScanCode, byte[] lpKeyState, [Out] StringBuilder lpChar, uint uFlags);
        public static int ToInt(IntPtr ptr);

        public static bool IsGlassEnabled { get; }

        public enum AppCommands
        {
            public const WinApi.AppCommands APPCOMMAND_BROWSER_BACKWARD = WinApi.AppCommands.APPCOMMAND_BROWSER_BACKWARD;,
            public const WinApi.AppCommands APPCOMMAND_BROWSER_FORWARD = WinApi.AppCommands.APPCOMMAND_BROWSER_FORWARD;
        }

        [StructLayout(LayoutKind.Sequential)]
        public class BITMAPINFO
        {
            public int biSize;
            public int biWidth;
            public int biHeight;
            public short biPlanes;
            public short biBitCount;
            public int biCompression;
            public int biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public int biClrUsed;
            public int biClrImportant;
            public byte bmiColors_rgbBlue;
            public byte bmiColors_rgbGreen;
            public byte bmiColors_rgbRed;
            public byte bmiColors_rgbReserved;
        }

        public enum ComboNotificationCodes
        {
            public const WinApi.ComboNotificationCodes CBN_DROPDOWN = WinApi.ComboNotificationCodes.CBN_DROPDOWN;,
            public const WinApi.ComboNotificationCodes CBN_CLOSEUP = WinApi.ComboNotificationCodes.CBN_CLOSEUP;
        }

        public enum DWMNCRENDERINGPOLICY
        {
            public const WinApi.DWMNCRENDERINGPOLICY DWMNCRP_USEWINDOWSTYLE = WinApi.DWMNCRENDERINGPOLICY.DWMNCRP_USEWINDOWSTYLE;,
            public const WinApi.DWMNCRENDERINGPOLICY DWMNCRP_DISABLED = WinApi.DWMNCRENDERINGPOLICY.DWMNCRP_DISABLED;,
            public const WinApi.DWMNCRENDERINGPOLICY DWMNCRP_ENABLED = WinApi.DWMNCRENDERINGPOLICY.DWMNCRP_ENABLED;,
            public const WinApi.DWMNCRENDERINGPOLICY DWMNCRP_LAST = WinApi.DWMNCRENDERINGPOLICY.DWMNCRP_LAST;
        }

        public enum DWMWINDOWATTRIBUTE
        {
            public const WinApi.DWMWINDOWATTRIBUTE DWMWA_NCRENDERING_ENABLED = WinApi.DWMWINDOWATTRIBUTE.DWMWA_NCRENDERING_ENABLED;,
            public const WinApi.DWMWINDOWATTRIBUTE DWMWA_NCRENDERING_POLICY = WinApi.DWMWINDOWATTRIBUTE.DWMWA_NCRENDERING_POLICY;,
            public const WinApi.DWMWINDOWATTRIBUTE DWMWA_TRANSITIONS_FORCEDISABLED = WinApi.DWMWINDOWATTRIBUTE.DWMWA_TRANSITIONS_FORCEDISABLED;,
            public const WinApi.DWMWINDOWATTRIBUTE DWMWA_ALLOW_NCPAINT = WinApi.DWMWINDOWATTRIBUTE.DWMWA_ALLOW_NCPAINT;,
            public const WinApi.DWMWINDOWATTRIBUTE DWMWA_LAST = WinApi.DWMWINDOWATTRIBUTE.DWMWA_LAST;
        }

        public enum eObjectId : uint
        {
            public const WinApi.eObjectId OBJID_CLIENT = WinApi.eObjectId.OBJID_CLIENT;,
            public const WinApi.eObjectId OBJID_VSCROLL = WinApi.eObjectId.OBJID_VSCROLL;,
            public const WinApi.eObjectId OBJID_HSCROLL = WinApi.eObjectId.OBJID_HSCROLL;
        }

        public enum eScrollBarDirection
        {
            public const WinApi.eScrollBarDirection SB_HORZ = WinApi.eScrollBarDirection.SB_HORZ;,
            public const WinApi.eScrollBarDirection SB_VERT = WinApi.eScrollBarDirection.SB_VERT;
        }

        public enum eScrollInfoMask
        {
            public const WinApi.eScrollInfoMask SIF_RANGE = WinApi.eScrollInfoMask.SIF_RANGE;,
            public const WinApi.eScrollInfoMask SIF_PAGE = WinApi.eScrollInfoMask.SIF_PAGE;,
            public const WinApi.eScrollInfoMask SIF_POS = WinApi.eScrollInfoMask.SIF_POS;,
            public const WinApi.eScrollInfoMask SIF_DISABLENOSCROLL = WinApi.eScrollInfoMask.SIF_DISABLENOSCROLL;,
            public const WinApi.eScrollInfoMask SIF_TRACKPOS = WinApi.eScrollInfoMask.SIF_TRACKPOS;,
            public const WinApi.eScrollInfoMask SIF_ALL = WinApi.eScrollInfoMask.SIF_ALL;
        }

        public enum eStateFlags
        {
            public const WinApi.eStateFlags STATE_SYSTEM_INVISIBLE = WinApi.eStateFlags.STATE_SYSTEM_INVISIBLE;,
            public const WinApi.eStateFlags STATE_SYSTEM_OFFSCREEN = WinApi.eStateFlags.STATE_SYSTEM_OFFSCREEN;,
            public const WinApi.eStateFlags STATE_SYSTEM_PRESSED = WinApi.eStateFlags.STATE_SYSTEM_PRESSED;,
            public const WinApi.eStateFlags STATE_SYSTEM_UNAVAILABLE = WinApi.eStateFlags.STATE_SYSTEM_UNAVAILABLE;
        }

        public enum GWL
        {
            public const WinApi.GWL GWL_WNDPROC = WinApi.GWL.GWL_WNDPROC;,
            public const WinApi.GWL GWL_HINSTANCE = WinApi.GWL.GWL_HINSTANCE;,
            public const WinApi.GWL GWL_HWNDPARENT = WinApi.GWL.GWL_HWNDPARENT;,
            public const WinApi.GWL GWL_STYLE = WinApi.GWL.GWL_STYLE;,
            public const WinApi.GWL GWL_EXSTYLE = WinApi.GWL.GWL_EXSTYLE;,
            public const WinApi.GWL GWL_USERDATA = WinApi.GWL.GWL_USERDATA;,
            public const WinApi.GWL GWL_ID = WinApi.GWL.GWL_ID;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MINMAXINFO
        {
            public Point reserved;
            public Size maxSize;
            public Point maxPosition;
            public Size minTrackSize;
            public Size maxTrackSize;
        }

        public enum MouseKeyState
        {
            public const WinApi.MouseKeyState MK_LBUTTON = WinApi.MouseKeyState.MK_LBUTTON;,
            public const WinApi.MouseKeyState MK_RBUTTON = WinApi.MouseKeyState.MK_RBUTTON;,
            public const WinApi.MouseKeyState MK_SHIFT = WinApi.MouseKeyState.MK_SHIFT;,
            public const WinApi.MouseKeyState MK_CONTROL = WinApi.MouseKeyState.MK_CONTROL;,
            public const WinApi.MouseKeyState MK_MBUTTON = WinApi.MouseKeyState.MK_MBUTTON;,
            public const WinApi.MouseKeyState MK_XBUTTON1 = WinApi.MouseKeyState.MK_XBUTTON1;,
            public const WinApi.MouseKeyState MK_XBUTTON2 = WinApi.MouseKeyState.MK_XBUTTON2;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct NCCALCSIZE_PARAMS
        {
            public WinApi.RECT rgrc0;
            public WinApi.RECT rgrc1;
            public WinApi.RECT rgrc2;
            public IntPtr lppos;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PAINTSTRUCT
        {
            public IntPtr hdc;
            public int fErase;
            public WinApi.RECT rcPaint;
            public int fRestore;
            public int fIncUpdate;
            public int Reserved1;
            public int Reserved2;
            public int Reserved3;
            public int Reserved4;
            public int Reserved5;
            public int Reserved6;
            public int Reserved7;
            public int Reserved8;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
            public POINT(Point p);
            public POINT(int x, int y);
            public override string ToString();
        }

        [Serializable, StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public RECT(int left_, int top_, int right_, int bottom_);
            public RECT(Rectangle r);
            public int Height { get; }
            public int Width { get; }
            public System.Drawing.Size Size { get; }
            public Point Location { get; }
            public Rectangle ToRectangle();
            public static WinApi.RECT FromRectangle(Rectangle rectangle);
            public override int GetHashCode();
            public static implicit operator Rectangle(WinApi.RECT rect);
            public static implicit operator WinApi.RECT(Rectangle rect);
            public override string ToString();
        }

        public enum RedrawWindowFlags : uint
        {
            public const WinApi.RedrawWindowFlags RDW_INVALIDATE = WinApi.RedrawWindowFlags.RDW_INVALIDATE;,
            public const WinApi.RedrawWindowFlags RDW_INTERNALPAINT = WinApi.RedrawWindowFlags.RDW_INTERNALPAINT;,
            public const WinApi.RedrawWindowFlags RDW_ERASE = WinApi.RedrawWindowFlags.RDW_ERASE;,
            public const WinApi.RedrawWindowFlags RDW_VALIDATE = WinApi.RedrawWindowFlags.RDW_VALIDATE;,
            public const WinApi.RedrawWindowFlags RDW_NOINTERNALPAINT = WinApi.RedrawWindowFlags.RDW_NOINTERNALPAINT;,
            public const WinApi.RedrawWindowFlags RDW_NOERASE = WinApi.RedrawWindowFlags.RDW_NOERASE;,
            public const WinApi.RedrawWindowFlags RDW_NOCHILDREN = WinApi.RedrawWindowFlags.RDW_NOCHILDREN;,
            public const WinApi.RedrawWindowFlags RDW_ALLCHILDREN = WinApi.RedrawWindowFlags.RDW_ALLCHILDREN;,
            public const WinApi.RedrawWindowFlags RDW_UPDATENOW = WinApi.RedrawWindowFlags.RDW_UPDATENOW;,
            public const WinApi.RedrawWindowFlags RDW_ERASENOW = WinApi.RedrawWindowFlags.RDW_ERASENOW;,
            public const WinApi.RedrawWindowFlags RDW_FRAME = WinApi.RedrawWindowFlags.RDW_FRAME;,
            public const WinApi.RedrawWindowFlags RDW_NOFRAME = WinApi.RedrawWindowFlags.RDW_NOFRAME;
        }

        public enum SBOrientation
        {
            public const WinApi.SBOrientation SB_HORZ = WinApi.SBOrientation.SB_HORZ;,
            public const WinApi.SBOrientation SB_VERT = WinApi.SBOrientation.SB_VERT;,
            public const WinApi.SBOrientation SB_CTL = WinApi.SBOrientation.SB_CTL;,
            public const WinApi.SBOrientation SB_BOTH = WinApi.SBOrientation.SB_BOTH;
        }

        public enum ScrollBarCommands
        {
            public const WinApi.ScrollBarCommands SB_LINEUP = WinApi.ScrollBarCommands.SB_LINEUP;,
            public const WinApi.ScrollBarCommands SB_LINELEFT = WinApi.ScrollBarCommands.SB_LINEUP;,
            public const WinApi.ScrollBarCommands SB_LINEDOWN = WinApi.ScrollBarCommands.SB_LINEDOWN;,
            public const WinApi.ScrollBarCommands SB_LINERIGHT = WinApi.ScrollBarCommands.SB_LINEDOWN;,
            public const WinApi.ScrollBarCommands SB_PAGEUP = WinApi.ScrollBarCommands.SB_PAGEUP;,
            public const WinApi.ScrollBarCommands SB_PAGELEFT = WinApi.ScrollBarCommands.SB_PAGEUP;,
            public const WinApi.ScrollBarCommands SB_PAGEDOWN = WinApi.ScrollBarCommands.SB_PAGEDOWN;,
            public const WinApi.ScrollBarCommands SB_PAGERIGHT = WinApi.ScrollBarCommands.SB_PAGEDOWN;,
            public const WinApi.ScrollBarCommands SB_THUMBPOSITION = WinApi.ScrollBarCommands.SB_THUMBPOSITION;,
            public const WinApi.ScrollBarCommands SB_THUMBTRACK = WinApi.ScrollBarCommands.SB_THUMBTRACK;,
            public const WinApi.ScrollBarCommands SB_TOP = WinApi.ScrollBarCommands.SB_TOP;,
            public const WinApi.ScrollBarCommands SB_LEFT = WinApi.ScrollBarCommands.SB_TOP;,
            public const WinApi.ScrollBarCommands SB_BOTTOM = WinApi.ScrollBarCommands.SB_BOTTOM;,
            public const WinApi.ScrollBarCommands SB_RIGHT = WinApi.ScrollBarCommands.SB_BOTTOM;,
            public const WinApi.ScrollBarCommands SB_ENDSCROLL = WinApi.ScrollBarCommands.SB_ENDSCROLL;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SCROLLBARINFO
        {
            public int cbSize;
            public WinApi.RECT rcScrollBar;
            public int dxyLineButton;
            public int xyThumbTop;
            public int xyThumbBottom;
            public int reserved;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=6)]
            public int[] rgstate;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SCROLLINFO
        {
            public int cbSize;
            public WinApi.ScrollInfoMask fMask;
            public int nMin;
            public int nMax;
            public int nPage;
            public int nPos;
            public int nTrackPos;
            public override string ToString();
        }

        [Flags]
        internal enum ScrollInfoMask
        {
            public const WinApi.ScrollInfoMask SIF_RANGE = WinApi.ScrollInfoMask.SIF_RANGE;,
            public const WinApi.ScrollInfoMask SIF_PAGE = WinApi.ScrollInfoMask.SIF_PAGE;,
            public const WinApi.ScrollInfoMask SIF_POS = WinApi.ScrollInfoMask.SIF_POS;,
            public const WinApi.ScrollInfoMask SIF_DISABLENOSCROLL = WinApi.ScrollInfoMask.SIF_DISABLENOSCROLL;,
            public const WinApi.ScrollInfoMask SIF_TRACKPOS = WinApi.ScrollInfoMask.SIF_TRACKPOS;,
            public const WinApi.ScrollInfoMask SIF_ALL = WinApi.ScrollInfoMask.SIF_ALL;
        }

        public enum ShowWindowCommands
        {
            public const WinApi.ShowWindowCommands Hide = WinApi.ShowWindowCommands.Hide;,
            public const WinApi.ShowWindowCommands Normal = WinApi.ShowWindowCommands.Normal;,
            public const WinApi.ShowWindowCommands ShowMinimized = WinApi.ShowWindowCommands.ShowMinimized;,
            public const WinApi.ShowWindowCommands Maximize = WinApi.ShowWindowCommands.Maximize;,
            public const WinApi.ShowWindowCommands ShowMaximized = WinApi.ShowWindowCommands.Maximize;,
            public const WinApi.ShowWindowCommands ShowNoActivate = WinApi.ShowWindowCommands.ShowNoActivate;,
            public const WinApi.ShowWindowCommands Show = WinApi.ShowWindowCommands.Show;,
            public const WinApi.ShowWindowCommands Minimize = WinApi.ShowWindowCommands.Minimize;,
            public const WinApi.ShowWindowCommands ShowMinNoActive = WinApi.ShowWindowCommands.ShowMinNoActive;,
            public const WinApi.ShowWindowCommands ShowNA = WinApi.ShowWindowCommands.ShowNA;,
            public const WinApi.ShowWindowCommands Restore = WinApi.ShowWindowCommands.Restore;,
            public const WinApi.ShowWindowCommands ShowDefault = WinApi.ShowWindowCommands.ShowDefault;,
            public const WinApi.ShowWindowCommands ForceMinimize = WinApi.ShowWindowCommands.ForceMinimize;
        }

        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto)]
        public class STYLESTRUCT
        {
            public uint styleOld;
            public uint styleNew;
        }

        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto)]
        public class TEXTMETRIC
        {
            public int tmHeight;
            public int tmAscent;
            public int tmDescent;
            public int tmInternalLeading;
            public int tmExternalLeading;
            public int tmAveCharWidth;
            public int tmMaxCharWidth;
            public int tmWeight;
            public int tmOverhang;
            public int tmDigitizedAspectX;
            public int tmDigitizedAspectY;
            public char tmFirstChar;
            public char tmLastChar;
            public char tmDefaultChar;
            public char tmBreakChar;
            public byte tmItalic;
            public byte tmUnderlined;
            public byte tmStruckOut;
            public byte tmPitchAndFamily;
            public byte tmCharSet;
        }

        public delegate void TimerDelegate(IntPtr hWnd, IntPtr uMsg, IntPtr idEvent, int dwTime);

        public enum WindowHitTestRegions
        {
            public const WinApi.WindowHitTestRegions Error = WinApi.WindowHitTestRegions.Error;,
            public const WinApi.WindowHitTestRegions TransparentOrCovered = WinApi.WindowHitTestRegions.TransparentOrCovered;,
            public const WinApi.WindowHitTestRegions NoWhere = WinApi.WindowHitTestRegions.NoWhere;,
            public const WinApi.WindowHitTestRegions ClientArea = WinApi.WindowHitTestRegions.ClientArea;,
            public const WinApi.WindowHitTestRegions TitleBar = WinApi.WindowHitTestRegions.TitleBar;,
            public const WinApi.WindowHitTestRegions SystemMenu = WinApi.WindowHitTestRegions.SystemMenu;,
            public const WinApi.WindowHitTestRegions GrowBox = WinApi.WindowHitTestRegions.GrowBox;,
            public const WinApi.WindowHitTestRegions Menu = WinApi.WindowHitTestRegions.Menu;,
            public const WinApi.WindowHitTestRegions HorizontalScrollBar = WinApi.WindowHitTestRegions.HorizontalScrollBar;,
            public const WinApi.WindowHitTestRegions VerticalScrollBar = WinApi.WindowHitTestRegions.VerticalScrollBar;,
            public const WinApi.WindowHitTestRegions MinimizeButton = WinApi.WindowHitTestRegions.MinimizeButton;,
            public const WinApi.WindowHitTestRegions MaximizeButton = WinApi.WindowHitTestRegions.MaximizeButton;,
            public const WinApi.WindowHitTestRegions LeftSizeableBorder = WinApi.WindowHitTestRegions.LeftSizeableBorder;,
            public const WinApi.WindowHitTestRegions RightSizeableBorder = WinApi.WindowHitTestRegions.RightSizeableBorder;,
            public const WinApi.WindowHitTestRegions TopSizeableBorder = WinApi.WindowHitTestRegions.TopSizeableBorder;,
            public const WinApi.WindowHitTestRegions TopLeftSizeableCorner = WinApi.WindowHitTestRegions.TopLeftSizeableCorner;,
            public const WinApi.WindowHitTestRegions TopRightSizeableCorner = WinApi.WindowHitTestRegions.TopRightSizeableCorner;,
            public const WinApi.WindowHitTestRegions BottomSizeableBorder = WinApi.WindowHitTestRegions.BottomSizeableBorder;,
            public const WinApi.WindowHitTestRegions BottomLeftSizeableCorner = WinApi.WindowHitTestRegions.BottomLeftSizeableCorner;,
            public const WinApi.WindowHitTestRegions BottomRightSizeableCorner = WinApi.WindowHitTestRegions.BottomRightSizeableCorner;,
            public const WinApi.WindowHitTestRegions NonSizableBorder = WinApi.WindowHitTestRegions.NonSizableBorder;,
            public const WinApi.WindowHitTestRegions Object = WinApi.WindowHitTestRegions.Object;,
            public const WinApi.WindowHitTestRegions CloseButton = WinApi.WindowHitTestRegions.CloseButton;,
            public const WinApi.WindowHitTestRegions HelpButton = WinApi.WindowHitTestRegions.HelpButton;,
            public const WinApi.WindowHitTestRegions SizeBox = WinApi.WindowHitTestRegions.GrowBox;,
            public const WinApi.WindowHitTestRegions ReduceButton = WinApi.WindowHitTestRegions.MaximizeButton;,
            public const WinApi.WindowHitTestRegions ZoomButton = WinApi.WindowHitTestRegions.MaximizeButton;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public WinApi.POINT ptMinPosition;
            public WinApi.POINT ptMaxPosition;
            public WinApi.RECT rcNormalPosition;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPOS
        {
            public IntPtr hwnd;
            public IntPtr hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public int flags;
            public override string ToString();
        }

        public delegate uint WindowProcDelegate(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam);

        public enum WindowsMessages
        {
            public const WinApi.WindowsMessages WM_DESTROY = WinApi.WindowsMessages.WM_DESTROY;,
            public const WinApi.WindowsMessages WM_NCPAINT = WinApi.WindowsMessages.WM_NCPAINT;,
            public const WinApi.WindowsMessages WM_NCCALCSIZE = WinApi.WindowsMessages.WM_NCCALCSIZE;,
            public const WinApi.WindowsMessages WM_NCACTIVATE = WinApi.WindowsMessages.WM_NCACTIVATE;,
            public const WinApi.WindowsMessages WM_SETTEXT = WinApi.WindowsMessages.WM_SETTEXT;,
            public const WinApi.WindowsMessages WM_INITMENUPOPUP = WinApi.WindowsMessages.WM_INITMENUPOPUP;,
            public const WinApi.WindowsMessages WM_WINDOWPOSCHANGED = WinApi.WindowsMessages.WM_WINDOWPOSCHANGED;,
            public const WinApi.WindowsMessages WM_NCHITTEST = WinApi.WindowsMessages.WM_NCHITTEST;,
            public const WinApi.WindowsMessages WM_ERASEBKGND = WinApi.WindowsMessages.WM_ERASEBKGND;,
            public const WinApi.WindowsMessages WM_NCMOUSEMOVE = WinApi.WindowsMessages.WM_NCMOUSEMOVE;,
            public const WinApi.WindowsMessages WM_NCLBUTTONDOWN = WinApi.WindowsMessages.WM_NCLBUTTONDOWN;,
            public const WinApi.WindowsMessages WM_NCMOUSELEAVE = WinApi.WindowsMessages.WM_NCMOUSELEAVE;,
            public const WinApi.WindowsMessages WM_NCLBUTTONUP = WinApi.WindowsMessages.WM_NCLBUTTONUP;,
            public const WinApi.WindowsMessages WM_NCMOUSEHOVER = WinApi.WindowsMessages.WM_NCMOUSEHOVER;,
            public const WinApi.WindowsMessages WM_SETCURSOR = WinApi.WindowsMessages.WM_SETCURSOR;,
            public const WinApi.WindowsMessages WM_SETICON = WinApi.WindowsMessages.WM_SETICON;,
            public const WinApi.WindowsMessages WM_HSCROLL = WinApi.WindowsMessages.WM_HSCROLL;,
            public const WinApi.WindowsMessages WM_VSCROLL = WinApi.WindowsMessages.WM_VSCROLL;,
            public const WinApi.WindowsMessages WM_MOUSEWHEEL = WinApi.WindowsMessages.WM_MOUSEWHEEL;,
            public const WinApi.WindowsMessages WM_STYLECHANGING = WinApi.WindowsMessages.WM_STYLECHANGING;,
            public const WinApi.WindowsMessages WM_STYLECHANGED = WinApi.WindowsMessages.WM_STYLECHANGED;,
            public const WinApi.WindowsMessages WM_NCLBUTTONDBLCLK = WinApi.WindowsMessages.WM_NCLBUTTONDBLCLK;,
            public const WinApi.WindowsMessages WM_MOUSEACTIVATE = WinApi.WindowsMessages.WM_MOUSEACTIVATE;,
            public const WinApi.WindowsMessages WM_MOUSEMOVE = WinApi.WindowsMessages.WM_MOUSEMOVE;,
            public const WinApi.WindowsMessages WM_MDISETMENU = WinApi.WindowsMessages.WM_MDISETMENU;,
            public const WinApi.WindowsMessages WM_MDIREFRESHMENU = WinApi.WindowsMessages.WM_MDIREFRESHMENU;,
            public const WinApi.WindowsMessages WM_KEYDOWN = WinApi.WindowsMessages.WM_KEYDOWN;,
            public const WinApi.WindowsMessages WM_SIZE = WinApi.WindowsMessages.WM_SIZE;,
            public const WinApi.WindowsMessages WM_DWMCOMPOSITIONCHANGED = WinApi.WindowsMessages.WM_DWMCOMPOSITIONCHANGED;,
            public const WinApi.WindowsMessages WM_DRAWITEM = WinApi.WindowsMessages.WM_DRAWITEM;,
            public const WinApi.WindowsMessages SBM_SETPOS = WinApi.WindowsMessages.SBM_SETPOS;,
            public const WinApi.WindowsMessages SBM_SETSCROLLINFO = WinApi.WindowsMessages.SBM_SETSCROLLINFO;,
            public const WinApi.WindowsMessages EM_GETMODIFY = WinApi.WindowsMessages.EM_GETMODIFY;,
            public const WinApi.WindowsMessages EM_SETMODIFY = WinApi.WindowsMessages.EM_SETMODIFY;,
            public const WinApi.WindowsMessages WM_LBUTTONUP = WinApi.WindowsMessages.WM_LBUTTONUP;,
            public const WinApi.WindowsMessages WM_LBUTTONDOWN = WinApi.WindowsMessages.WM_LBUTTONDOWN;,
            public const WinApi.WindowsMessages WM_LBUTTONDBLCLK = WinApi.WindowsMessages.WM_LBUTTONDBLCLK;,
            public const WinApi.WindowsMessages WM_SYSTIMER = WinApi.WindowsMessages.WM_SYSTIMER;,
            public const WinApi.WindowsMessages WM_SETFOCUS = WinApi.WindowsMessages.WM_SETFOCUS;,
            public const WinApi.WindowsMessages WM_KILLFOCUS = WinApi.WindowsMessages.WM_KILLFOCUS;,
            public const WinApi.WindowsMessages WM_PAINT = WinApi.WindowsMessages.WM_PAINT;,
            public const WinApi.WindowsMessages WM_COMMAND = WinApi.WindowsMessages.WM_COMMAND;,
            public const WinApi.WindowsMessages WM_CTLCOLORBTN = WinApi.WindowsMessages.WM_CTLCOLORBTN;,
            public const WinApi.WindowsMessages WM_CTLCOLORSCROLLBAR = WinApi.WindowsMessages.WM_CTLCOLORSCROLLBAR;,
            public const WinApi.WindowsMessages WM_MDIACTIVATE = WinApi.WindowsMessages.WM_MDIACTIVATE;,
            public const WinApi.WindowsMessages WM_CAPTURECHANGED = WinApi.WindowsMessages.WM_CAPTURECHANGED;,
            public const WinApi.WindowsMessages CB_GETDROPPEDSTATE = WinApi.WindowsMessages.CB_GETDROPPEDSTATE;,
            public const WinApi.WindowsMessages WVR_VALIDRECTS = WinApi.WindowsMessages.WVR_VALIDRECTS;,
            public const WinApi.WindowsMessages WM_GETMINMAXINFO = WinApi.WindowsMessages.WM_GETMINMAXINFO;,
            public const WinApi.WindowsMessages WM_APPCOMMAND = WinApi.WindowsMessages.WM_APPCOMMAND;,
            public const WinApi.WindowsMessages WM_USER = WinApi.WindowsMessages.WVR_VALIDRECTS;,
            public const WinApi.WindowsMessages WM_REFLECT = WinApi.WindowsMessages.WM_REFLECT;,
            public const WinApi.WindowsMessages WM_REFLECTCOMMAND = WinApi.WindowsMessages.WM_REFLECTCOMMAND;,
            public const WinApi.WindowsMessages WM_DPICHANGED = WinApi.WindowsMessages.WM_DPICHANGED;
        }

        [Flags]
        public enum WindowStyles
        {
            public const WinApi.WindowStyles WS_VISIBLE = WinApi.WindowStyles.WS_VISIBLE;,
            public const WinApi.WindowStyles WS_CAPTION = WinApi.WindowStyles.WS_CAPTION;,
            public const WinApi.WindowStyles WS_BORDER = WinApi.WindowStyles.WS_BORDER;,
            public const WinApi.WindowStyles WS_DLGFRAME = WinApi.WindowStyles.WS_DLGFRAME;,
            public const WinApi.WindowStyles WS_THICKFRAME = WinApi.WindowStyles.WS_THICKFRAME;,
            public const WinApi.WindowStyles WS_HSCROLL = WinApi.WindowStyles.WS_HSCROLL;,
            public const WinApi.WindowStyles WS_VSCROLL = WinApi.WindowStyles.WS_VSCROLL;
        }

        public enum WVR
        {
            public const WinApi.WVR ALIGNTOP = WinApi.WVR.ALIGNTOP;,
            public const WinApi.WVR ALIGNLEFT = WinApi.WVR.ALIGNLEFT;,
            public const WinApi.WVR ALIGNBOTTOM = WinApi.WVR.ALIGNBOTTOM;,
            public const WinApi.WVR ALIGNRIGHT = WinApi.WVR.ALIGNRIGHT;,
            public const WinApi.WVR HREDRAW = WinApi.WVR.HREDRAW;,
            public const WinApi.WVR VREDRAW = WinApi.WVR.VREDRAW;,
            public const WinApi.WVR VALIDRECTS = WinApi.WVR.VALIDRECTS;,
            public const WinApi.WVR REDRAW = WinApi.WVR.REDRAW;
        }
    }
}

