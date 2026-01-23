namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using System;
    using System.Windows.Forms;

    public static class MetroRender
    {
        private static MetroRenderer[] _Renderers;
        private static MetroRendererInfo _RenderingInfo;
        private static MetroColorTable _ColorTable;

        static MetroRender();
        public static MetroColorTable GetColorTable();
        private static MetroRenderer GetRenderer(Renderers renderer);
        private static MetroRendererInfo GetRenderingInfo(MetroTabStrip control, ItemPaintArgs e, MetroColorTable colorTable);
        private static MetroRendererInfo GetRenderingInfo(object control, ItemPaintArgs e, MetroColorTable colorTable);
        private static MetroRendererInfo GetRenderingInfo(Control control, ItemPaintArgs e, MetroColorTable colorTable);
        private static MetroRendererInfo GetRenderingInfo(Control control, PaintEventArgs e, MetroColorTable colorTable);
        internal static void Paint(BorderOverlay formOverlay, PaintEventArgs e);
        public static void Paint(MetroAppForm form, PaintEventArgs e);
        public static void Paint(MetroStatusBar bar, ItemPaintArgs pa);
        public static void Paint(MetroTabItem tab, ItemPaintArgs pa);
        public static void Paint(MetroTabStrip tabStrip, ItemPaintArgs pa);
        public static void Paint(MetroTileItem item, ItemPaintArgs pa);
        public static void Paint(MetroToolbar bar, ItemPaintArgs pa);
        internal static void UpdateColorTable(MetroColorGeneratorParameters colorParams);
    }
}

