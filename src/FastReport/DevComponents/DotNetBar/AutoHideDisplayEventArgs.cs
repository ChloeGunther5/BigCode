namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class AutoHideDisplayEventArgs : EventArgs
    {
        public Rectangle DisplayRectangle;

        public AutoHideDisplayEventArgs(Rectangle displayRectangle);
    }
}

