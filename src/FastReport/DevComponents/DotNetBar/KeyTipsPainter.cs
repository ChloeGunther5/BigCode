namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal abstract class KeyTipsPainter
    {
        public static Size KeyTipsPadding = new Size(6, 4);

        protected KeyTipsPainter()
        {
        }

        public abstract void PaintKeyTips(KeyTipsRendererEventArgs e);
    }
}

