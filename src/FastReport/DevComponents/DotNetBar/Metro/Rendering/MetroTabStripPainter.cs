namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;

    internal class MetroTabStripPainter : MetroRenderer
    {
        public override void Render(MetroRendererInfo renderingInfo);
        private void SetQatAndCaptionItemBounds(MetroTabStrip strip, MetroRendererInfo renderingInfo);
    }
}

