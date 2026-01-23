namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class EndMarkupElement : MarkupElement
    {
        private MarkupElement m_StartElement;

        public EndMarkupElement(MarkupElement startElement)
        {
            this.m_StartElement = startElement;
        }

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
            base.Bounds = Rectangle.Empty;
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            this.m_StartElement.MeasureEnd(availableSize, d);
            base.Bounds = Rectangle.Empty;
        }

        public override void Render(MarkupDrawContext d)
        {
            this.m_StartElement.RenderEnd(d);
        }

        public MarkupElement StartElement =>
            this.m_StartElement;
    }
}

