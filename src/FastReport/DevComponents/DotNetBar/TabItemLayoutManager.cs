namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Drawing;

    public class TabItemLayoutManager : BlockLayoutManager
    {
        private int m_TextPadding;
        private int m_ImagePadding;
        private int m_PaddingHeight;
        private int m_PaddingWidth;
        private bool m_HorizontalText;
        private int m_SelectedPaddingWidth;
        private Size m_FixedTabSize;
        private bool m_CloseButtonOnTabs;
        private Size m_CloseButtonSize;
        private int m_CloseButtonSpacing;
        private TabStrip m_TabStrip;

        public TabItemLayoutManager();
        public TabItemLayoutManager(TabStrip tabStrip);
        public override Rectangle FinalizeLayout(Rectangle containerBounds, Rectangle blocksBounds, ArrayList lines);
        public override void Layout(IBlock block, Size availableSize);

        public int TextPadding { get; set; }

        public int ImagePadding { get; set; }

        public int PaddingHeight { get; set; }

        public int PaddingWidth { get; set; }

        public bool HorizontalText { get; set; }

        public int SelectedPaddingWidth { get; set; }

        public Size FixedTabSize { get; set; }

        public bool CloseButtonOnTabs { get; set; }

        public Size CloseButtonSize { get; set; }
    }
}

