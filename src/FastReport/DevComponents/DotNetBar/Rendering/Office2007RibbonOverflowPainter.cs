namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class Office2007RibbonOverflowPainter : Office2007ButtonItemPainter
    {
        public override Rectangle GetImageRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        protected override Rectangle GetTextRectangle(ButtonItem button, ItemPaintArgs pa, eTextFormat stringFormat, CompositeImage image);
        public override void PaintButtonImage(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle imagebounds);
        protected override void PaintState(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r, bool isMouseDown);
    }
}

