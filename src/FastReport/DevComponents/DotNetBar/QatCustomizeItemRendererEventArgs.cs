namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class QatCustomizeItemRendererEventArgs : EventArgs
    {
        public QatCustomizeItem CustomizeItem;
        public System.Drawing.Graphics Graphics;

        public QatCustomizeItemRendererEventArgs(QatCustomizeItem customizeItem, System.Drawing.Graphics g);
    }
}

