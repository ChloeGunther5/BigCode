namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class Strike : MarkupElement
    {
        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            base.Bounds = Rectangle.Empty;
        }

        public override void Render(MarkupDrawContext d)
        {
            d.StrikeOut = true;
        }

        public override void RenderEnd(MarkupDrawContext d)
        {
            d.StrikeOut = false;
            base.RenderEnd(d);
        }
    }
}

