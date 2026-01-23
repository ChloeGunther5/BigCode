namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTooltipParts : ThemePart
    {
        public static ThemeTooltipParts Standard;
        public static ThemeTooltipParts StandardTitle;
        public static ThemeTooltipParts Balloon;
        public static ThemeTooltipParts BalloonTitle;
        public static ThemeTooltipParts Close;

        static ThemeTooltipParts();
        protected ThemeTooltipParts(int themepartvalue);
    }
}

