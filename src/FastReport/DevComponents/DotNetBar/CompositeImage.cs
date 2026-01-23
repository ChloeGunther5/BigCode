namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Windows.Forms;

    public class CompositeImage : IDisposable
    {
        private bool m_DisposeImage;
        private System.Drawing.Image m_Image;
        private System.Drawing.Icon m_Icon;
        private System.Drawing.Size m_ImageSizeOverride;
        private ImageList m_ImageList;
        private int m_ImageIndex;

        public CompositeImage(System.Drawing.Icon icon, bool dispose);
        public CompositeImage(System.Drawing.Image image, bool dispose);
        public CompositeImage(int imageIndex, ImageList imageList);
        public CompositeImage(System.Drawing.Icon icon, bool dispose, System.Drawing.Size overrideSize);
        public CompositeImage(System.Drawing.Image image, bool dispose, System.Drawing.Size overrideSize);
        public void Dispose();
        private void DrawIcon(Graphics g, Rectangle rect);
        public void DrawImage(Graphics g, Rectangle rect);
        public void DrawImage(Graphics g, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs);
        protected override void Finalize();

        public bool IsIcon { get; }

        public int Width { get; }

        public int Height { get; }

        public System.Drawing.Size Size { get; }

        public System.Drawing.Image Image { get; }

        public System.Drawing.Icon Icon { get; }

        internal int RealHeight { get; }

        internal int RealWidth { get; }
    }
}

