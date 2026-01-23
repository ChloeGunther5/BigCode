namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTabStates : ThemeState
    {
        public static ThemeTabStates BodyNormal;
        public static ThemeTabStates PaneNormal;
        public static ThemeTabStates Normal;
        public static ThemeTabStates Hot;
        public static ThemeTabStates Selected;
        public static ThemeTabStates Disabled;
        public static ThemeTabStates Focused;

        static ThemeTabStates();
        protected ThemeTabStates(int themestatevalue);
    }
}

