namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;
    using System.Xml;

    internal abstract class MarkupElement : IBlockExtended, IBlock
    {
        private MarkupElementCollection m_Elements;
        private MarkupElement m_Parent;
        private Rectangle m_Bounds = Rectangle.Empty;
        private bool m_Visible = true;
        private bool m_SizeValid;
        private Rectangle m_RenderBounds = Rectangle.Empty;
        private Padding _Margin = new Padding(0);

        public MarkupElement()
        {
            this.m_Elements = new MarkupElementCollection(this);
        }

        public void Arrange(Rectangle finalSize, MarkupDrawContext d)
        {
            this.ArrangeCore(finalSize, d);
        }

        protected abstract void ArrangeCore(Rectangle finalRect, MarkupDrawContext d);
        internal void InvalidateElementsSize()
        {
            this.IsSizeValid = false;
            if ((this.m_Elements != null) && (this.m_Elements.Count != 0))
            {
                foreach (MarkupElement element in this.m_Elements)
                {
                    element.InvalidateElementsSize();
                    element.IsSizeValid = false;
                }
            }
        }

        public abstract void Measure(Size availableSize, MarkupDrawContext d);
        public virtual void MeasureEnd(Size availableSize, MarkupDrawContext d)
        {
        }

        public virtual void ReadAttributes(XmlTextReader reader)
        {
        }

        public abstract void Render(MarkupDrawContext d);
        public virtual void RenderEnd(MarkupDrawContext d)
        {
        }

        internal void SetParent(MarkupElement parent)
        {
            this.m_Parent = parent;
        }

        public virtual bool IsBlockContainer =>
            false;

        public virtual bool IsBlockElement =>
            false;

        public virtual bool IsNewLineAfterElement =>
            false;

        public virtual bool CanStartNewLine =>
            true;

        public virtual MarkupElementCollection Elements
        {
            get
            {
                this.m_Elements ??= new MarkupElementCollection(this);
                return this.m_Elements;
            }
        }

        public virtual bool IsSizeValid
        {
            get => 
                this.m_SizeValid;
            set => 
                this.m_SizeValid = value;
        }

        public virtual MarkupElement Parent =>
            this.m_Parent;

        public Rectangle Bounds
        {
            get => 
                this.m_Bounds;
            set => 
                this.m_Bounds = value;
        }

        public bool Visible
        {
            get => 
                this.m_Visible;
            set => 
                this.m_Visible = value;
        }

        public Padding Margin
        {
            get => 
                this._Margin;
            set => 
                this._Margin = value;
        }

        public Rectangle RenderBounds
        {
            get => 
                this.m_RenderBounds;
            set => 
                this.m_RenderBounds = value;
        }
    }
}

