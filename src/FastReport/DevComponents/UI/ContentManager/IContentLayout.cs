namespace FastReport.DevComponents.UI.ContentManager
{
    using System.Drawing;

    public interface IContentLayout
    {
        Rectangle Layout(Rectangle containerBounds, IBlock[] contentBlocks, BlockLayoutManager blockLayout);
    }
}

