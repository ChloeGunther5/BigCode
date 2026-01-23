namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2003RibbonTabItemPainter : Office2003ButtonItemPainter
    {
        private GraphicsPath GetTabPath(Rectangle r, int cornerDiameter);
        private GraphicsPath GetTabPathDark(Rectangle r, int cornerDiameter);
        private GraphicsPath GetTabPathLight(Rectangle r, int cornerDiameter);
        public override void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public override void PaintButtonCheck(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r);
        public override void PaintButtonMouseOver(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r);
        public override void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image);
    }
}

