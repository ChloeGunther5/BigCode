namespace FastReport.DevComponents.DotNetBar.Metro.ColorTables
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal static class MetroOfficeColorTableInitializer
    {
        private static Office2007ButtonItemColorTable FallBackAppButtonColorTable;

        public static void CreateAdvTreeColorTable(TreeColorTable ct, ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable CreateBlueOrbColorTable(ColorFactory factory, MetroPartColors metroColors);
        internal static Office2007ButtonItemColorTable GetAppFallBackColorTable();
        private static Office2007ButtonItemColorTable GetButtonItemBackstageDefault(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemBlue(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemBlueWithBackground(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemDefault(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemDefaultWithBackground(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemMagenta(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemMagentaWithBackground(ColorFactory factory, MetroPartColors metroColors);
        public static Office2007ButtonItemColorTable GetButtonItemStatusBar(ColorFactory factory, MetroPartColors metroColors);
        private static Office2007CheckBoxColorTable GetCheckBoxItem(ColorFactory factory, MetroPartColors metroColors);
        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuBottomContainer(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnOneContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnTwoContainerStyle(Office2007ColorTable table);
        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory, MetroPartColors metroColors, Color ribbonBack);
        public static Office2007RibbonBarStateColorTable GetRibbonBarExpanded(ColorFactory factory, MetroPartColors metroColors, Color ribbonBack);
        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory, MetroPartColors metroColors, Color ribbonBack);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupDefault(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupGreen(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupMagenta(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupOrange(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueDefault(ColorFactory factory, MetroPartColors metroColors, Color ribbonBack);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueGreen(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueMagenta(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueOrange(ColorFactory factory);
        public static ElementStyle GetSlideOutButtonStyle(Color complementColor);
        public static ElementStyle GetTwoColumnMenuContainerStyle(Office2007ColorTable table);
        internal static void InitAppButtonColors(Office2007ColorTable colorTable, ColorFactory factory, MetroPartColors metroColors);
        public static void InitializeAppBlueScrollBarColorTable(Office2007ColorTable t, ColorFactory factory, MetroPartColors metroParts);
        public static void InitializeColorTable(Office2007ColorTable table, ColorFactory factory, MetroPartColors metroColors);
        public static void InitializeScrollBarColorTable(Office2007ColorTable t, ColorFactory factory, MetroPartColors metroParts);
        public static void InitializeScrollBarColorTable(Office2007ScrollBarColorTable scrollBarColorTable, ColorFactory factory, MetroPartColors metroParts);
        internal static void InitRangeSlider(Office2007ColorTable table, ColorFactory factory, MetroPartColors metroColors);
        public static void SetBlueExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory);
    }
}

