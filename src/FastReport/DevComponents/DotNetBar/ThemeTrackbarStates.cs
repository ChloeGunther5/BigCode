namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeTrackbarStates : ThemeState
    {
        public static ThemeTrackbarStates TrackNormal;
        public static ThemeTrackbarStates TicsNormal;
        public static ThemeTrackbarStates ThumbNormal;
        public static ThemeTrackbarStates ThumbHot;
        public static ThemeTrackbarStates ThumbPressed;
        public static ThemeTrackbarStates ThumbFocused;
        public static ThemeTrackbarStates ThumbDisabled;

        static ThemeTrackbarStates();
        protected ThemeTrackbarStates(int themestatevalue);
    }
}

