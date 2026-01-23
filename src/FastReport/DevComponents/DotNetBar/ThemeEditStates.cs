namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeEditStates : ThemeState
    {
        public static ThemeEditStates Normal;
        public static ThemeEditStates Hot;
        public static ThemeEditStates Selected;
        public static ThemeEditStates Disabled;
        public static ThemeEditStates Focused;
        public static ThemeEditStates ReadOnly;
        public static ThemeEditStates Assist;

        static ThemeEditStates();
        protected ThemeEditStates(int themestatevalue);
    }
}

