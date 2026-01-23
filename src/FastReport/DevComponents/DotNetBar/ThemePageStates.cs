namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemePageStates : ThemeState
    {
        public static ThemePageStates Normal;
        public static ThemePageStates Hot;
        public static ThemePageStates Pressed;
        public static ThemePageStates Disabled;

        static ThemePageStates();
        protected ThemePageStates(int themestatevalue);
    }
}

