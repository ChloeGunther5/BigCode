namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class CustomPaintEventArgs : EventArgs
    {
        private System.Drawing.Graphics m_Graphics;
        private Rectangle m_PaintRectangle = Rectangle.Empty;

        public CustomPaintEventArgs(System.Drawing.Graphics g, Rectangle r)
        {
            this.m_Graphics = g;
            this.m_PaintRectangle = r;
        }

        public System.Drawing.Graphics Graphics =>
            this.m_Graphics;

        public Rectangle PaintRectangle =>
            this.m_PaintRectangle;
    }
}

