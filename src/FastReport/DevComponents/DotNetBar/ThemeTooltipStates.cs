namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTooltipStates : ThemeState
    {
        public static ThemeTooltipStates StandardNormal;
        public static ThemeTooltipStates StandardLink;
        public static ThemeTooltipStates BalloonNormal;
        public static ThemeTooltipStates BalloonLink;
        public static ThemeTooltipStates CloseNormal;
        public static ThemeTooltipStates CloseHot;
        public static ThemeTooltipStates ClosePressed;

        static ThemeTooltipStates();
        protected ThemeTooltipStates(int themestatevalue);
    }
}

