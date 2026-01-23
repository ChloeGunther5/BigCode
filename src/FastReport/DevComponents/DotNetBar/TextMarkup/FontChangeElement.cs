namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class FontChangeElement : MarkupElement
    {
        protected Font m_OldFont;

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            base.Bounds = Rectangle.Empty;
            this.SetFont(d);
        }

        public override void MeasureEnd(Size availableSize, MarkupDrawContext d)
        {
            if (this.m_OldFont != null)
            {
                d.CurrentFont = this.m_OldFont;
            }
            this.m_OldFont = null;
            base.MeasureEnd(availableSize, d);
        }

        public override void Render(MarkupDrawContext d)
        {
            this.SetFont(d);
        }

        public override void RenderEnd(MarkupDrawContext d)
        {
            if (this.m_OldFont != null)
            {
                d.CurrentFont = this.m_OldFont;
            }
            this.m_OldFont = null;
            base.RenderEnd(d);
        }

        protected virtual void SetFont(MarkupDrawContext d)
        {
        }
    }
}

