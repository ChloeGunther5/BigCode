namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal static class VisualStudio2010Factory
    {
        public static Office2007ButtonItemColorTable GetButtonItemBackstageDefault(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueBlueWithBackground(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueMagentaWithBackground(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueOrange(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemBlueOrangeWithBackground(ColorFactory factory);
        public static Office2007ButtonItemColorTable GetButtonItemOffice2007WithBackground(ColorFactory factory);
        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuBottomContainer(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnOneContainerStyle(Office2007ColorTable table);
        public static ElementStyle GetMenuColumnTwoContainerStyle(Office2007ColorTable table);
        public static Office2007ButtonItemColorTable GetNavigationPaneButtonItemTable(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBarExpanded(ColorFactory factory);
        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory);
        public static ElementStyle GetRibbonClientPanelStyle(ColorFactory f, eOffice2010ColorScheme cs);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupDefault(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupGreen(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupMagenta(ColorFactory factory);
        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupOrange(ColorFactory factory);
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

