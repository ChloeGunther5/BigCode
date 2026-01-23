namespace FastReport.DevComponents.AdvTree.Interop
{
    using System;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class WinApi
    {
        private const uint TME_HOVER = 1;
        private const uint TME_LEAVE = 2;
        private const uint TME_NONCLIENT = 0x10;
        private const uint TME_QUERY = 0x40000000;
        private const uint TME_CANCEL = 0x80000000;
        private const uint HOVER_DEFAULT = uint.MaxValue;

        public static void ResetHover(Control c);
        [DllImport("user32")]
        private static extern bool TrackMouseEvent(ref WinApi.TRACKMOUSEEVENT tme);

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACKMOUSEEVENT
        {
            public int cbSize;
            public uint dwFlags;
            public int dwHoverTime;
            public IntPtr hwndTrack;
        }
    }
}

