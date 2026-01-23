namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class OfficeStepItemStateColorTable
    {
        public Color[] BackColors;
        public int BackColorsGradientAngle;
        public float[] BackColorsPositions;
        public Color TextColor;
        public Color[] BorderColors;

        public OfficeStepItemStateColorTable();
        public OfficeStepItemStateColorTable(Color[] backColors, Color textColor, Color[] borderColors);
        public OfficeStepItemStateColorTable(Color[] backColors, int backColorsGradientAngle, float[] backColorsPositions, Color textColor, Color[] borderColors);
    }
}

