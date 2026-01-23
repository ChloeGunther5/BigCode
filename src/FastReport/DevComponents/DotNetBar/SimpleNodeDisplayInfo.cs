namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class SimpleNodeDisplayInfo
    {
        public ElementStyle Style;
        public System.Drawing.Graphics Graphics;
        public ISimpleElement Element;
        public System.Drawing.Font Font;
        public Rectangle TextBounds;
        public bool RightToLeft;

        public SimpleNodeDisplayInfo(ElementStyle style, System.Drawing.Graphics g, ISimpleElement elem, System.Drawing.Font font, bool rightToLeft);
    }
}

