namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    internal class OneNote2007SuperTabStrip : SuperTabStripBaseDisplay
    {
        private const int HTabSpacing = 5;
        private const int HTabOverLap = 10;
        private const int VTabSpacing = 7;
        private const int VTabOverLap = 10;

        public OneNote2007SuperTabStrip(SuperTabStripItem tabStripItem);
        protected override void NextBlockPosition(LayoutManagerPositionEventArgs e);
        internal override Rectangle NextBlockPosition(BaseItem item, BaseItem vItem);

        internal override Size MinTabSize { get; }

        internal override int TabOverlap { get; }

        internal override int TabSpacing { get; }
    }
}

