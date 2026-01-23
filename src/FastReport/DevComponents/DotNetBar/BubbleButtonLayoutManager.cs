namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Drawing;

    public class BubbleButtonLayoutManager : BlockLayoutManager
    {
        public override Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        public override void Layout(IBlock block, Size availableSize);
    }
}

