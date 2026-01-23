namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTabParts : ThemePart
    {
        public static ThemeTabParts TabItem;
        public static ThemeTabParts TabItemLeftEdge;
        public static ThemeTabParts TabItemRightEdge;
        public static ThemeTabParts TabItemBothEdge;
        public static ThemeTabParts TopTabItem;
        public static ThemeTabParts TopTabItemLeftEdge;
        public static ThemeTabParts TopTabItemRightEdge;
        public static ThemeTabParts TopTabItemBothEdge;
        public static ThemeTabParts Pane;
        public static ThemeTabParts Body;

        static ThemeTabParts();
        protected ThemeTabParts(int themepartvalue);
    }
}

