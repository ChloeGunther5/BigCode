namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeMenuBandStates : ThemeState
    {
        public static ThemeMenuBandStates Normal;
        public static ThemeMenuBandStates Hot;
        public static ThemeMenuBandStates Pressed;
        public static ThemeMenuBandStates Disabled;
        public static ThemeMenuBandStates Checked;
        public static ThemeMenuBandStates HotChecked;

        static ThemeMenuBandStates();
        protected ThemeMenuBandStates(int themestatevalue);
    }
}

