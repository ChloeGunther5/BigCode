namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal static class Office2010SilverFactory
    {
        private static Office2007ButtonItemColorTable GetButtonItemBackstageDefault(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueOrange(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueOrangeWithBackground(ColorFactory factory);
        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuBottomContainer(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnOneContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnTwoContainerStyle(Office2007ColorTable table);
        public static Office2007ButtonItemColorTable GetNavigationPaneButtonItemTable(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBarExpanded(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueDefault(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueGreen(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueMagenta(ColorFactory factory);
        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueOrange(ColorFactory factory);
        public static ElementStyle GetTwoColumnMenuContainerStyle(Office2007ColorTable table);
        public static void InitializeAppBlueScrollBarColorTable(Office2007ColorTable t, ColorFactory factory);
        public static void InitializeColorTable(Office2007ColorTable table, ColorFactory factory);
        public static void InitializeScrollBarColorTable(Office2007ColorTable t, ColorFactory factory);
        public static void SetBlueExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory);
    }
}

