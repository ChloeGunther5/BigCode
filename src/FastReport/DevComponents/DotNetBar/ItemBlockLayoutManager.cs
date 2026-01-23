namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Drawing;

    public class ItemBlockLayoutManager : BlockLayoutManager
    {
        public override Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines) => 
            blocksBounds;

        public override void Layout(IBlock block, Size availableSize)
        {
            if (block is BaseItem)
            {
                BaseItem item = block as BaseItem;
                if ((item is ItemContainer) || item.IsContainer)
                {
                    item.SuspendLayout = true;
                    item.WidthInternal = availableSize.Width;
                    item.HeightInternal = availableSize.Height;
                    item.SuspendLayout = false;
                }
                item.RecalcSize();
                item.Displayed = item.Visible;
            }
        }
    }
}

