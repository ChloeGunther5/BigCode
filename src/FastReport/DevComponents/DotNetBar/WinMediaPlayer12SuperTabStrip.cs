namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;

    internal class WinMediaPlayer12SuperTabStrip : SuperTabStripBaseDisplay
    {
        private const int HvTabOverLap = -3;

        public WinMediaPlayer12SuperTabStrip(SuperTabStripItem tabStripItem);
        protected override void NextBlockPosition(LayoutManagerPositionEventArgs e);
        internal override Rectangle NextBlockPosition(BaseItem item, BaseItem vItem);
    }
}

