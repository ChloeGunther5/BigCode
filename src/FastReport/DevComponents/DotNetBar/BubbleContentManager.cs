namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    public class BubbleContentManager : SerialContentLayoutManager
    {
        private Size m_BubbleSize;
        private float m_Factor1;
        private float m_Factor2;
        private float m_Factor3;
        private float m_Factor4;
        private int m_MouseOverIndex;
        private int m_MouseOverPosition;

        public BubbleContentManager();
        private int GetNextButtonIndex(BubbleButton[] buttons, int index);
        private int GetPreviousButtonIndex(BubbleButton[] buttons, int index);
        private int GetX(Rectangle containerBounds, int width);
        private int GetY(Rectangle containerBounds, int height);
        public override Rectangle Layout(Rectangle containerBounds, IBlock[] contentBlocks, BlockLayoutManager blockLayout);
        private void SetFactorNext(Rectangle containerBounds, BubbleButton button, int growthWidth, int growthHeight, float factor, ref int x, ref int y);
        private void SetFactorPrevious(Rectangle containerBounds, BubbleButton button, int growthWidth, int growthHeight, float factor, ref int x, ref int y);

        public Size BubbleSize { get; set; }

        public float Factor1 { get; set; }

        public float Factor2 { get; set; }

        public float Factor3 { get; set; }

        public float Factor4 { get; set; }

        public int MouseOverIndex { get; set; }

        public int MouseOverPosition { get; set; }
    }
}

