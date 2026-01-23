namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.Drawing;

    internal class MetroTabItemPainter : MetroRenderer
    {
        private Rectangle GetImageRectangle(MetroTabItem tab, CompositeImage image);
        private Rectangle GetTextRectangle(MetroTabItem tab, CompositeImage image, Rectangle imageBounds);
        public override void Render(MetroRendererInfo renderingInfo);
    }
}

