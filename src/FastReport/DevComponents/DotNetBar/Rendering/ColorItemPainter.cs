namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal abstract class ColorItemPainter
    {
        protected ColorItemPainter();
        public abstract void PaintColorItem(ColorItemRendererEventArgs e);
    }
}

