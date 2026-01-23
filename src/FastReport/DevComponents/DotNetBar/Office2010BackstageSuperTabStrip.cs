namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    internal class Office2010BackstageSuperTabStrip : SuperTabStripBaseDisplay
    {
        private const int SelectedPadding = 5;
        private const int HvTabOverLap = -1;

        public Office2010BackstageSuperTabStrip(SuperTabStripItem tabStripItem);
        protected override void DrawBackground(ItemPaintArgs p, SuperTabColorTable ct);
        protected override void NextBlockPosition(LayoutManagerPositionEventArgs e);
        internal override Rectangle NextBlockPosition(BaseItem item, BaseItem vItem);

        internal override bool PreDrawStripBorder { get; }

        internal override int SelectedPaddingWidth { get; }
    }
}

