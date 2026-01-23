namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.InteropServices;

    public class SuperTabItemLayoutManager : BlockLayoutManager
    {
        private int _SelLine;
        private Size _CloseButtonSize;
        private Size _FixedTabSize;
        private Size _TabLayoutOffset;
        private SuperTabStripItem _TabStripItem;
        private Dictionary<BaseItem, Size> _List;

        public SuperTabItemLayoutManager();
        public SuperTabItemLayoutManager(SuperTabStripItem tabStripItem);
        private void AdjustBlocks(SerialContentLayoutManager.BlockLineInfo info, Point pt);
        private void AdjustLines(ArrayList lines, int n);
        private void AlignBaseItem(BaseItem item);
        public override Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        private int FindSelectedBlock(ArrayList blocks);
        private int FindSelectedLine(ArrayList lines);
        private int GetBreakCount(SerialContentLayoutManager.BlockLineInfo info, out Size size);
        private Size[] GetLineSizes(ArrayList lines);
        private Size GetSizeWithImage(SuperTabItem tab, Size size);
        public override void Layout(IBlock block, Size availableSize);
        private void LayoutBaseItem(BaseItem item);
        private void LayoutTab(SuperTabItem tab);
        private Size MeasureMarkup(SuperTabItem tab, Graphics g, Font font);
        private Size MeasureTab(SuperTabItem tab);
        private Size MeasureText(SuperTabItem tab, Graphics g, Font font);
        private void ProcessBreaks(SerialContentLayoutManager.BlockLineInfo info, int count, int span, bool vertical);
        private void PromoteSelectedTab(Rectangle containerBounds, ArrayList lines);
        private void ReorderLines(ArrayList lines, int line);
        private void ResizeMultiLine(ArrayList lines);
        private void ResizeMultiLineBottom(ArrayList lines);
        private void ResizeMultiLineLeft();
        private void ResizeMultiLineRight(ArrayList lines);
        private void ResizeMultiLineTop();
        private void ResizeSingleLine(ArrayList lines);
        private void ResizeSingleLine1(SerialContentLayoutManager.BlockLineInfo info, int dx, int dy, int dw, int dh);
        private void ResizeSingleLine2(SerialContentLayoutManager.BlockLineInfo info, int dx, int dy, int dw, int dh);
        private void SetBlockDisplay(Rectangle containerBounds, ArrayList lines);

        public Size FixedTabSize { get; set; }

        public Size TabLayoutOffset { get; set; }

        internal SuperTabStripBaseDisplay TabDisplay { get; }
    }
}

