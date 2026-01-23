namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ThemedButtonItemPainter
    {
        private static eTextFormat GetStringFormat(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        private static bool IsOnMenu(ButtonItem button, ItemPaintArgs pa);
        public static void PaintButton(ButtonItem button, ItemPaintArgs pa);
    }
}

