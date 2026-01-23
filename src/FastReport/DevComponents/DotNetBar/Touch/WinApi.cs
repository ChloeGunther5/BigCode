namespace FastReport.DevComponents.DotNetBar.Touch
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class WinApi
    {
        public const int GWLP_WNDPROC = -4;
        public const uint GF_BEGIN = 1;
        public const uint GF_INERTIA = 2;
        public const uint GF_END = 4;
        public const uint GID_BEGIN = 1;
        public const uint GID_END = 2;
        public const uint GID_ZOOM = 3;
        public const uint GID_PAN = 4;
        public const uint GID_ROTATE = 5;
        public const uint GID_TWOFINGERTAP = 6;
        public const uint GID_PRESSANDTAP = 7;
        public const uint GC_ALLGESTURES = 1;
        public const uint WM_GESTURE = 0x119;
        public const uint WM_GESTURENOTIFY = 0x11a;
        public const int WM_TOUCH = 0x240;
        public const int TOUCHINPUTMASKF_TIMEFROMSYSTEM = 1;
        public const int TOUCHINPUTMASKF_EXTRAINFO = 2;
        public const int TOUCHINPUTMASKF_CONTACTAREA = 4;
        public const int TOUCHEVENTF_MOVE = 1;
        public const int TOUCHEVENTF_DOWN = 2;
        public const int TOUCHEVENTF_UP = 4;
        public const int TOUCHEVENTF_INRANGE = 8;
        public const int TOUCHEVENTF_PRIMARY = 0x10;
        public const int TOUCHEVENTF_NOCOALESCE = 0x20;
        public const int TOUCHEVENTF_PEN = 0x40;
        public const int TOUCHEVENTF_PALM = 0x80;

        [DllImport("user32")]
        public static extern uint CallWindowProc(IntPtr prevWndFunc, IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam);
        [DllImport("user32")]
        public static extern bool CloseGestureInfoHandle(IntPtr hGestureInfo);
        [DllImport("user32")]
        public static extern void CloseTouchInputHandle(IntPtr lParam);
        [DllImport("user32", EntryPoint="GetSystemMetrics")]
        public static extern int GetDigitizerCapabilities(WinApi.DigitizerIndex index);
        public static WinApi.DigitizerStatus GetDigitizerStatus();
        [DllImport("user32")]
        public static extern bool GetGestureInfo(IntPtr hGestureInfo, ref WinApi.GESTUREINFO pGestureInfo);
        [DllImport("user32")]
        public static extern bool GetTouchInputInfo(IntPtr hTouchInput, int cInputs, [In, Out] WinApi.TOUCHINPUT[] pInputs, int cbSize);
        public static double GID_ROTATE_ANGLE_FROM_ARGUMENT(ushort arg);
        public static ushort GID_ROTATE_ANGLE_TO_ARGUMENT(ushort arg);
        public static int HiDWord(long number);
        public static uint HiDWord(ulong number);
        public static short HiWord(int number);
        public static ushort HiWord(uint number);
        [DllImport("user32")]
        public static extern bool IsTouchWindow(IntPtr hWnd, out uint ulFlags);
        public static int LoDWord(long number);
        public static uint LoDWord(ulong number);
        public static short LoWord(int number);
        public static ushort LoWord(uint number);
        [DllImport("user32")]
        public static extern bool RegisterTouchWindow(IntPtr hWnd, WinApi.TouchWindowFlag flags);
        [DllImport("user32")]
        public static extern bool SetGestureConfig(IntPtr hwnd, uint dwReserved, uint cIDs, WinApi.GESTURECONFIG[] pGestureConfig, uint cbSize);
        [DllImport("user32")]
        public static extern bool SetProp(IntPtr hWnd, string lpString, IntPtr hData);
        [DllImport("user32", EntryPoint="SetWindowLong")]
        public static extern IntPtr SubclassWindow(IntPtr hWnd, int nIndex, WinApi.WindowProcDelegate dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLong")]
        public static extern IntPtr SubclassWindow(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLongPtr")]
        public static extern IntPtr SubclassWindow64(IntPtr hWnd, int nIndex, WinApi.WindowProcDelegate dwNewLong);
        [DllImport("user32", EntryPoint="SetWindowLongPtr")]
        public static extern IntPtr SubclassWindow64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32")]
        public static extern bool UnregisterTouchWindow(IntPtr hWnd);

        public enum DigitizerIndex
        {
            public const WinApi.DigitizerIndex SM_DIGITIZER = WinApi.DigitizerIndex.SM_DIGITIZER;,
            public const WinApi.DigitizerIndex SM_MAXIMUMTOUCHES = WinApi.DigitizerIndex.SM_MAXIMUMTOUCHES;
        }

        [Flags]
        public enum DigitizerStatus : byte
        {
            public const WinApi.DigitizerStatus IntegratedTouch = WinApi.DigitizerStatus.IntegratedTouch;,
            public const WinApi.DigitizerStatus ExternalTouch = WinApi.DigitizerStatus.ExternalTouch;,
            public const WinApi.DigitizerStatus IntegratedPan = WinApi.DigitizerStatus.IntegratedPan;,
            public const WinApi.DigitizerStatus ExternalPan = WinApi.DigitizerStatus.ExternalPan;,
            public const WinApi.DigitizerStatus MultiInput = WinApi.DigitizerStatus.MultiInput;,
            public const WinApi.DigitizerStatus StackReady = WinApi.DigitizerStatus.StackReady;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct GESTURECONFIG
        {
            public uint dwID;
            public uint dwWant;
            public uint dwBlock;
            public GESTURECONFIG(uint dwID, uint dwWant, uint dwBlock);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct GESTUREINFO
        {
            public uint cbSize;
            public uint dwFlags;
            public uint dwID;
            public IntPtr hwndTarget;
            public WinApi.POINTS ptsLocation;
            public uint dwInstanceID;
            public uint dwSequenceID;
            public ulong ullArguments;
            public uint cbExtraArgs;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct GESTURENOTIFYSTRUCT
        {
            public uint cbSize;
            public uint dwFlags;
            public IntPtr hwndTarget;
            public WinApi.POINTS ptsLocation;
            public uint dwInstanceID;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINTS
        {
            public short x;
            public short y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TOUCHINPUT
        {
            public int x;
            public int y;
            public IntPtr hSource;
            public int dwID;
            public int dwFlags;
            public int dwMask;
            public int dwTime;
            public IntPtr dwExtraInfo;
            public int cxContact;
            public int cyContact;
        }

        public enum TouchWindowFlag : uint
        {
            public const WinApi.TouchWindowFlag FineTouch = WinApi.TouchWindowFlag.FineTouch;,
            public const WinApi.TouchWindowFlag WantPalm = WinApi.TouchWindowFlag.WantPalm;
        }

        public delegate uint WindowProcDelegate(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam);
    }
}

