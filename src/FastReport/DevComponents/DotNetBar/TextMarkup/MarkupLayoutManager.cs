namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Drawing;

    internal class MarkupLayoutManager : BlockLayoutManager
    {
        private FastReport.DevComponents.DotNetBar.TextMarkup.MarkupDrawContext m_MarkupDrawContext;

        public override Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        public override void Layout(IBlock block, Size availableSize);

        public FastReport.DevComponents.DotNetBar.TextMarkup.MarkupDrawContext MarkupDrawContext { get; set; }
    }
}

