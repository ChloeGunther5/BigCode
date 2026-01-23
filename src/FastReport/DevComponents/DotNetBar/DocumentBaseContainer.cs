namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public abstract class DocumentBaseContainer
    {
        private Rectangle m_LayoutBounds = Rectangle.Empty;
        private Rectangle m_DisplayBounds = Rectangle.Empty;
        private DocumentBaseContainer m_Parent;
        private static long IdCounter = (IdCounter + 1L);
        private long _Id = IdCounter;

        public abstract void Layout(Rectangle bounds);
        protected internal virtual bool OnSetHeight(DocumentBaseContainer doc, int height) => 
            false;

        protected internal virtual bool OnSetWidth(DocumentBaseContainer doc, int width) => 
            false;

        public void ResetDisplayBounds()
        {
            this.m_DisplayBounds = Rectangle.Empty;
        }

        public void ResetLayoutBounds()
        {
            this.m_LayoutBounds = Rectangle.Empty;
        }

        internal void SetDisplayBounds(Rectangle r)
        {
            this.m_DisplayBounds = r;
        }

        public virtual void SetHeight(int height)
        {
            if (this.m_Parent != null)
            {
                this.m_Parent.OnSetHeight(this, height);
            }
            if ((height >= this.MinimumSize.Height) || (this.MinimumSize.Height == 0))
            {
                this.ResetDisplayBounds();
                this.m_LayoutBounds.Height = height;
            }
        }

        internal void SetLayoutBounds(Rectangle r)
        {
            this.m_LayoutBounds = r;
        }

        internal void SetParent(DocumentBaseContainer parent)
        {
            this.m_Parent = parent;
        }

        public virtual void SetWidth(int width)
        {
            if (this.m_Parent != null)
            {
                this.m_Parent.OnSetWidth(this, width);
            }
            if ((width >= this.MinimumSize.Width) || (this.MinimumSize.Width == 0))
            {
                this.ResetDisplayBounds();
                this.m_LayoutBounds.Width = width;
            }
        }

        public long Id =>
            this._Id;

        [Browsable(false)]
        public virtual Rectangle DisplayBounds =>
            this.m_DisplayBounds;

        [Browsable(false)]
        public virtual Rectangle LayoutBounds =>
            this.m_LayoutBounds;

        public virtual DocumentBaseContainer Parent =>
            this.m_Parent;

        public abstract bool Visible { get; }

        protected internal abstract Size MinimumSize { get; }
    }
}

