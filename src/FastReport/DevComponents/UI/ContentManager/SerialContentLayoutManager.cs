namespace FastReport.DevComponents.UI.ContentManager
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Runtime.InteropServices;

    public class SerialContentLayoutManager : IContentLayout
    {
        private LayoutManagerPositionEventHandler NextPosition;
        private LayoutManagerLayoutEventHandler BeforeNewBlockLayout;
        private int m_BlockSpacing;
        private bool m_FitContainerOversize;
        private bool m_FitContainer;
        private bool m_VerticalFitContainerWidth;
        private bool m_HorizontalFitContainerHeight;
        private eContentOrientation m_ContentOrientation;
        private eContentAlignment m_ContentAlignment;
        private eContentVerticalAlignment m_ContentVerticalAlignment;
        private eContentVerticalAlignment m_BlockLineAlignment;
        private bool m_EvenHeight;
        private bool m_MultiLine;
        private bool m_RightToLeft;
        private bool m_OversizeDistribute;

        public event LayoutManagerLayoutEventHandler BeforeNewBlockLayout;

        public event LayoutManagerPositionEventHandler NextPosition;

        public SerialContentLayoutManager();
        private Rectangle AlignResizeBlocks(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        private Point GetNextPosition(IBlock block, Point position);
        public virtual Rectangle Layout(Rectangle containerBounds, IBlock[] contentBlocks, BlockLayoutManager blockLayout);
        private Rectangle MirrorContent(Rectangle containerBounds, Rectangle blockBounds, IBlock[] contentBlocks);

        public virtual int BlockSpacing { get; set; }

        public virtual bool FitContainerOversize { get; set; }

        public virtual bool FitContainer { get; set; }

        public virtual bool VerticalFitContainerWidth { get; set; }

        public virtual bool HorizontalFitContainerHeight { get; set; }

        public virtual eContentOrientation ContentOrientation { get; set; }

        public virtual eContentVerticalAlignment ContentVerticalAlignment { get; set; }

        public virtual eContentVerticalAlignment BlockLineAlignment { get; set; }

        public virtual eContentAlignment ContentAlignment { get; set; }

        public virtual bool EvenHeight { get; set; }

        public virtual bool OversizeDistribute { get; set; }

        public bool MultiLine { get; set; }

        public bool RightToLeft { get; set; }

        internal class BlockLineInfo
        {
            public ArrayList Blocks;
            public Size LineSize;
            public int Line;
            public int VisibleItemsCount;

            public BlockLineInfo();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SizeExtended
        {
            public int Width;
            public int Height;
            public float WidthReduction;
            public float HeightReduction;
            public bool UseAbsoluteWidth;
        }
    }
}

