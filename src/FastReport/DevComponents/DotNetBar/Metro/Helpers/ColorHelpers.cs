namespace FastReport.DevComponents.DotNetBar.Metro.Helpers
{
    using System;
    using System.Drawing;

    internal static class ColorHelpers
    {
        public static HSVColor ColorToHSV(Color color);
        public static Color HSVToColor(HSVColor hsv);
        public static Color HSVToColor(double h, double s, double v);
        private static double Max(double rR, double rG, double rB);
        private static double Min(double rR, double rG, double rB);
    }
}

