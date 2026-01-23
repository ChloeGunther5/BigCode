namespace FastReport.DevComponents.AdvTree.Layout
{
    using System;
    using System.Drawing;

    internal class LayoutSettings
    {
        private int _NodeVerticalSpacing;
        private int _NodeHorizontalSpacing;
        private int _CellHorizontalSpacing;
        private int _ExpandAreaWidth;
        protected Size _ExpandPartSize;
        private int _CommandAreaWidth;

        public LayoutSettings();

        public virtual int NodeVerticalSpacing { get; set; }

        public virtual int NodeHorizontalSpacing { get; set; }

        public int CellHorizontalSpacing { get; set; }

        public virtual int ExpandAreaWidth { get; set; }

        public Size ExpandPartSize { get; set; }

        public virtual int CommandAreaWidth { get; set; }
    }
}

