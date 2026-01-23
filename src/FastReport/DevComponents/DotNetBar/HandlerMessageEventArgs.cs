namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class HandlerMessageEventArgs : EventArgs
    {
        public IntPtr hWnd = IntPtr.Zero;
        public IntPtr wParam = IntPtr.Zero;
        public IntPtr lParam = IntPtr.Zero;

        public HandlerMessageEventArgs(IntPtr hwnd, IntPtr wparam, IntPtr lparam)
        {
            this.hWnd = hwnd;
            this.wParam = wparam;
            this.lParam = lparam;
        }
    }
}

