namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    internal class VS2008DocumentSuperTabStrip : SuperTabStripBaseDisplay
    {
        private const int HvTabSpacing = 0;
        private const int HvTabOverLap = 20;

        public VS2008DocumentSuperTabStrip(SuperTabStripItem tabStripItem);
        protected override void NextBlockPosition(LayoutManagerPositionEventArgs e);
        internal override Rectangle NextBlockPosition(BaseItem item, BaseItem vItem);

        internal override int TabOverlap { get; }

        internal override int TabSpacing { get; }

        internal override bool TabOverlapLeft { get; }

        internal override Size TabLayoutOffset { get; }

        internal override Size MinTabSize { get; }
    }
}

