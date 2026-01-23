namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class MetroAppButtonPainter : Office2007ButtonItemPainter
    {
        private static readonly int RibbonFormWidthOffset;

        static MetroAppButtonPainter();
        public override Office2007ButtonItemColorTable GetColorTable(ButtonItem button, eButtonContainer buttonCont);
        protected override Rectangle GetDisplayRectangle(ButtonItem button);
        protected override Color GetTextColor(ButtonItem button, ItemPaintArgs pa);
        public override void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public override void PaintButtonImage(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle imagebounds);
        public override void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image);
    }
}

