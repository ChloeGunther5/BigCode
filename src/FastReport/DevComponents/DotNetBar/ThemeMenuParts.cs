namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeMenuParts : ThemePart
    {
        public static ThemeMenuParts MenuItem;
        public static ThemeMenuParts MenuDropDown;
        public static ThemeMenuParts MenuBarItem;
        public static ThemeMenuParts MenuBarDropDown;
        public static ThemeMenuParts Chevron;
        public static ThemeMenuParts Separator;

        static ThemeMenuParts();
        protected ThemeMenuParts(int themepartvalue);
    }
}

