namespace FastReport.DevComponents.DotNetBar.Metro.ColorTables
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class MetroColorTableInitializer
    {
        private const double DEGREE = 0.0027777777777777779;

        public static void CreateColors(MetroColorTable metroTable, Office2007ColorTable officeMetroColorTable, Color canvasColor, Color baseColor);
        public static MetroColorTable CreateColorTable(MetroColorGeneratorParameters colorParams);
        public static MetroColorTable CreateColorTable(Color canvasColor, Color baseColor);
        public static MetroPartColors CreateMetroPartColors(Color canvasColor, Color baseColor);
        private static double GetColorMin(double minValue, double value);
        private static double GetComplementHue(double hue);
        private static double GetComplementSaturation(double saturation);
        private static double GetHue(double hue, int addDegrees);
        private static MetroTabItemStateColorTable GetMetroTabItemStateTable(Color textColor);
        private static MetroTabItemStateColorTable GetMetroTabItemStateTable(Color textColor, Color bottomBorderColor);
        private static Color GetTextColor(Color color);
    }
}

