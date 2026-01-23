namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeSpinStates : ThemeState
    {
        public static ThemeSpinStates Normal;
        public static ThemeSpinStates Hot;
        public static ThemeSpinStates Pressed;
        public static ThemeSpinStates Disabled;

        static ThemeSpinStates();
        protected ThemeSpinStates(int themestatevalue);
    }
}

