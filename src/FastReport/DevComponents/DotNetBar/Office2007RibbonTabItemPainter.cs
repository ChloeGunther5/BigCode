namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2007RibbonTabItemPainter : Office2007ButtonItemPainter
    {
        internal static Office2007RibbonTabItemColorTable GetColorTable(Office2007ColorTable table);
        private Office2007RibbonTabItemColorTable GetColorTable(RibbonTabItem tab);
        internal static Office2007RibbonTabItemColorTable GetColorTable(Office2007ColorTable table, RibbonTabItem tab);
        internal static Office2007RibbonTabItemStateColorTable GetStateColorTable(Office2007RibbonTabItemColorTable tabColorTable, RibbonTabItem tab, bool ribbonExpanded);
        public override eTextFormat GetStringFormat(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        private GraphicsPath GetTabPath(Rectangle r, int cornerSize, bool getBottomPart, eDotNetBarStyle style);
        protected override Color GetTextColor(ButtonItem button, ItemPaintArgs pa);
        protected override Rectangle GetTextRectangle(ButtonItem button, ItemPaintArgs pa, eTextFormat stringFormat, CompositeImage image);
        public override void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image);
        protected override void PaintState(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r, bool isMouseDown);
    }
}

