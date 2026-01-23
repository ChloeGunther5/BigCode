namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class KeyTipsRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public string KeyTip;
        public System.Drawing.Font Font;
        public object ReferenceObject;

        public KeyTipsRendererEventArgs(System.Drawing.Graphics g, Rectangle bounds, string keyTip, System.Drawing.Font font, object referenceObject);
    }
}

