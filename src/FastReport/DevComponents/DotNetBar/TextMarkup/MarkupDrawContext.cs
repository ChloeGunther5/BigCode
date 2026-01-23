namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    public class MarkupDrawContext
    {
        public System.Drawing.Graphics Graphics;
        public Font CurrentFont;
        public Color CurrentForeColor;
        public bool RightToLeft;
        public Point Offset;
        public bool HyperLink;
        public FastReport.DevComponents.DotNetBar.TextMarkup.HyperlinkStyle HyperlinkStyle;
        public bool Underline;
        public Rectangle ClipRectangle;
        public bool HotKeyPrefixVisible;
        public object ContextObject;
        public bool AllowMultiLine;
        public bool IgnoreFormattingColors;
        public bool StrikeOut;

        public MarkupDrawContext(System.Drawing.Graphics g, Font currentFont, Color currentForeColor, bool rightToLeft);
        public MarkupDrawContext(System.Drawing.Graphics g, Font currentFont, Color currentForeColor, bool rightToLeft, Rectangle clipRectangle, bool hotKeyPrefixVisible);
        public MarkupDrawContext(System.Drawing.Graphics g, Font currentFont, Color currentForeColor, bool rightToLeft, Rectangle clipRectangle, bool hotKeyPrefixVisible, object contextObject);
    }
}

