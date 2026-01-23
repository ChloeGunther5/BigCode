namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeMenuStates : ThemeState
    {
        public static ThemeMenuStates Normal;
        public static ThemeMenuStates Selected;
        public static ThemeMenuStates Demoted;

        static ThemeMenuStates();
        protected ThemeMenuStates(int themestatevalue);
    }
}

