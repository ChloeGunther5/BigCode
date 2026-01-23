namespace FastReport.DevComponents.UI.ContentManager
{
    using System;
    using System.Collections;
    using System.Drawing;

    public abstract class BlockLayoutManager
    {
        private System.Drawing.Graphics m_Graphics;

        protected BlockLayoutManager()
        {
        }

        public abstract Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        public abstract void Layout(IBlock block, Size availableSize);

        public System.Drawing.Graphics Graphics
        {
            get => 
                this.m_Graphics;
            set => 
                this.m_Graphics = value;
        }
    }
}

