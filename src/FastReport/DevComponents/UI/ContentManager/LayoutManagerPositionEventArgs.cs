namespace FastReport.DevComponents.UI.ContentManager
{
    using System;
    using System.Drawing;

    public class LayoutManagerPositionEventArgs : EventArgs
    {
        public IBlock Block;
        public Point CurrentPosition;
        public Point NextPosition;
        public bool Cancel;

        public LayoutManagerPositionEventArgs();
    }
}

