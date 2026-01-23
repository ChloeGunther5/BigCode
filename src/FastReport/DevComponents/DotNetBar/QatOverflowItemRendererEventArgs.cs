namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class QatOverflowItemRendererEventArgs : EventArgs
    {
        public QatOverflowItem OverflowItem;
        public System.Drawing.Graphics Graphics;

        public QatOverflowItemRendererEventArgs(QatOverflowItem overflowItem, System.Drawing.Graphics g)
        {
            this.OverflowItem = overflowItem;
            this.Graphics = g;
        }
    }
}

