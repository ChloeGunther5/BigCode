namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;

    internal class MetroButtonItemPainter : Office2007ButtonItemPainter
    {
        private static RoundRectangleShapeDescriptor _DefaultMetroShape;
        private static RoundRectangleShapeDescriptor _DefaultMobileShape;

        static MetroButtonItemPainter();
        private static IShapeDescriptor GetButtonShape(ButtonItem button);
        protected override IShapeDescriptor GetButtonShape(ButtonItem button, ItemPaintArgs pa);
        public override Office2007ButtonItemColorTable GetColorTable(ButtonItem button, eButtonContainer buttonCont);
    }
}

