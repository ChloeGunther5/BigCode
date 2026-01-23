namespace FastReport.DevComponents.AdvTree.Display
{
    using System;
    using System.Drawing;

    public class DragDropMarkerRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;

        public DragDropMarkerRendererEventArgs()
        {
            this.Bounds = Rectangle.Empty;
        }

        public DragDropMarkerRendererEventArgs(System.Drawing.Graphics graphics, Rectangle bounds)
        {
            this.Bounds = Rectangle.Empty;
            this.Graphics = graphics;
            this.Bounds = bounds;
        }
    }
}

