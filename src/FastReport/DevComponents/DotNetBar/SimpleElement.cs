namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class SimpleElement : ISimpleElement
    {
        private Rectangle m_Bounds = Rectangle.Empty;
        private Rectangle m_ImageBounds = Rectangle.Empty;
        private Rectangle m_TextBounds = Rectangle.Empty;
        private System.Drawing.Image m_Image;
        private eSimplePartAlignment m_ImageAlignment;
        private string m_Text = "";
        private int m_FixedWidth;

        public int FixedWidth
        {
            get => 
                this.m_FixedWidth;
            set => 
                this.m_FixedWidth = value;
        }

        public bool ImageVisible =>
            !ReferenceEquals(this.m_Image, null);

        public Size ImageLayoutSize =>
            (this.m_Image != null) ? this.m_Image.Size : Size.Empty;

        public eSimplePartAlignment ImageAlignment
        {
            get => 
                this.m_ImageAlignment;
            set => 
                this.m_ImageAlignment = value;
        }

        public int ImageTextSpacing =>
            1;

        public bool TextVisible =>
            true;

        public string Text
        {
            get => 
                this.m_Text;
            set => 
                this.m_Text = value;
        }

        public Rectangle Bounds
        {
            get => 
                this.m_Bounds;
            set => 
                this.m_Bounds = value;
        }

        public Rectangle TextBounds
        {
            get => 
                this.m_TextBounds;
            set => 
                this.m_TextBounds = value;
        }

        public Rectangle ImageBounds
        {
            get => 
                this.m_ImageBounds;
            set => 
                this.m_ImageBounds = value;
        }

        public System.Drawing.Image Image
        {
            get => 
                this.m_Image;
            set => 
                this.m_Image = value;
        }
    }
}

