namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeListViewStates : ThemeState
    {
        public static ThemeListViewStates ListGroupNormal;
        public static ThemeListViewStates ListDetailNormal;
        public static ThemeListViewStates ListSortedDetailNormal;
        public static ThemeListViewStates EmptyTextNormal;
        public static ThemeListViewStates ListItemNormal;
        public static ThemeListViewStates ListItemHot;
        public static ThemeListViewStates ListItemSelected;
        public static ThemeListViewStates ListItemDisabled;
        public static ThemeListViewStates ListItemSelectedNotFocus;

        static ThemeListViewStates();
        protected ThemeListViewStates(int themestatevalue);
    }
}

