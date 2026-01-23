namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class Underline : FontChangeElement
    {
        public override void MeasureEnd(Size availableSize, MarkupDrawContext d)
        {
            d.Underline = false;
            base.MeasureEnd(availableSize, d);
        }

        public override void RenderEnd(MarkupDrawContext d)
        {
            d.Underline = false;
            base.RenderEnd(d);
        }

        protected override void SetFont(MarkupDrawContext d)
        {
            d.Underline = true;
            base.SetFont(d);
        }
    }
}

