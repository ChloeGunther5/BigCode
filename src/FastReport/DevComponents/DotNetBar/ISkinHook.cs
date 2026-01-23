namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal interface ISkinHook
    {
        void PostMouseMove(IntPtr hWnd, Point mousePos);
        void PostMouseUp(IntPtr hWnd, Point mousePos);
    }
}

