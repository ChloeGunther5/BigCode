namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class OfficeListBoxItemStateColorTable
    {
        public Color TextColor;
        public Color[] BackColors;
        public int BackColorsGradientAngle;
        public float[] BackColorsPositions;

        public OfficeListBoxItemStateColorTable();
        public OfficeListBoxItemStateColorTable(Color textColor);
        public OfficeListBoxItemStateColorTable(Color textColor, Color[] backColors, int backColorsGradientAngle, float[] backColorsPositions);
    }
}

