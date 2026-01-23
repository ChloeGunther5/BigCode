namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeToolbarStates : ThemeState
    {
        public static ThemeToolbarStates Normal;
        public static ThemeToolbarStates Hot;
        public static ThemeToolbarStates Pressed;
        public static ThemeToolbarStates Disabled;
        public static ThemeToolbarStates Checked;
        public static ThemeToolbarStates HotChecked;

        static ThemeToolbarStates();
        protected ThemeToolbarStates(int themestatevalue);
    }
}

