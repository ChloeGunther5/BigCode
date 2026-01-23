namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    internal class ContainerElement : MarkupElement
    {
        private SerialContentLayoutManager m_Layout;
        private MarkupLayoutManager m_MarkupLayout;

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
            base.Bounds = finalRect;
            this.ArrangeInternal(finalRect, d);
        }

        protected virtual void ArrangeInternal(Rectangle bounds, MarkupDrawContext d)
        {
            SerialContentLayoutManager layoutManager = this.GetLayoutManager(d.AllowMultiLine);
            layoutManager.RightToLeft = d.RightToLeft;
            MarkupLayoutManager markupLayout = this.GetMarkupLayout();
            markupLayout.MarkupDrawContext = d;
            try
            {
                MarkupElement[] array = new MarkupElement[this.Elements.Count];
                this.Elements.CopyTo(array);
                Rectangle rectangle = layoutManager.Layout(new Rectangle(Point.Empty, bounds.Size), array, markupLayout);
                base.Bounds = new Rectangle(bounds.Location, rectangle.Size);
            }
            finally
            {
                markupLayout.MarkupDrawContext = null;
            }
        }

        protected virtual Point GetContainerOffset() => 
            base.Bounds.Location;

        protected virtual SerialContentLayoutManager GetLayoutManager(bool mutliLine)
        {
            if (this.m_Layout == null)
            {
                this.m_Layout = new SerialContentLayoutManager();
                this.m_Layout.MultiLine = mutliLine;
                this.m_Layout.ContentVerticalAlignment = eContentVerticalAlignment.Top;
                this.m_Layout.BlockLineAlignment = eContentVerticalAlignment.Top;
                this.m_Layout.BlockSpacing = 0;
            }
            this.m_Layout.EvenHeight = true;
            return this.m_Layout;
        }

        private MarkupLayoutManager GetMarkupLayout()
        {
            this.m_MarkupLayout ??= new MarkupLayoutManager();
            return this.m_MarkupLayout;
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            this.ArrangeInternal(new Rectangle(Point.Empty, availableSize), d);
        }

        public override void Render(MarkupDrawContext d)
        {
            Point containerOffset = this.GetContainerOffset();
            d.Offset.Offset(containerOffset.X, containerOffset.Y);
            try
            {
                foreach (MarkupElement element in this.Elements)
                {
                    element.Render(d);
                }
            }
            finally
            {
                d.Offset.Offset(-containerOffset.X, -containerOffset.Y);
            }
        }

        public override bool IsBlockElement =>
            true;
    }
}

