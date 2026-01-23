namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal interface IMessageHandlerClient
    {
        bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam);

        bool IsModal { get; }
    }
}

