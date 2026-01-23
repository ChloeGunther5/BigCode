namespace FastReport.DevComponents.UI.ContentManager
{
    using System;
    using System.Drawing;

    public class LayoutManagerLayoutEventArgs : EventArgs
    {
        public IBlock Block;
        public Point CurrentPosition;
        public bool CancelLayout;
        public int BlockVisibleIndex;

        public LayoutManagerLayoutEventArgs(IBlock block, Point currentPosition, int visibleIndex);
    }
}

