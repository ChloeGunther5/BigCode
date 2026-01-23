namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeListViewParts : ThemePart
    {
        public static ThemeListViewParts ListItem;
        public static ThemeListViewParts ListGroup;
        public static ThemeListViewParts ListDetail;
        public static ThemeListViewParts ListSortedDetail;
        public static ThemeListViewParts EmptyText;

        static ThemeListViewParts();
        protected ThemeListViewParts(int themepartvalue);
    }
}

