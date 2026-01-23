namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTreeViewStates : ThemeState
    {
        public static ThemeTreeViewStates BranchNormal;
        public static ThemeTreeViewStates GlyphClosed;
        public static ThemeTreeViewStates GlyphOpen;
        public static ThemeTreeViewStates TreeItemNormal;
        public static ThemeTreeViewStates TreeItemHot;
        public static ThemeTreeViewStates TreeItemSelected;
        public static ThemeTreeViewStates TreeItemDisabled;
        public static ThemeTreeViewStates TreeItemSelectedNotFocus;

        static ThemeTreeViewStates();
        protected ThemeTreeViewStates(int themestatevalue);
    }
}

