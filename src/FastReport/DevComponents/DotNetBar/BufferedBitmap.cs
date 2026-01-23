namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class BufferedBitmap : IDisposable
    {
        private Rectangle m_TargetRect;
        private IntPtr m_MemDC;
        private System.Drawing.Graphics m_BitmapGraphics;
        private IntPtr m_MemDib;

        public BufferedBitmap(System.Drawing.Graphics source, Rectangle rect);
        public BufferedBitmap(IntPtr hdcSource, Rectangle rect);
        public void Dispose();
        private void Initialize(IntPtr hdcSource, Rectangle r);
        public void Render(System.Drawing.Graphics targetGraphics);
        public void Render(System.Drawing.Graphics targetGraphics, Rectangle exclude);
        public void Render(System.Drawing.Graphics targetGraphics, Rectangle[] excludeArr);

        public System.Drawing.Graphics Graphics { get; }

        public Rectangle TargetRect { get; set; }
    }
}

