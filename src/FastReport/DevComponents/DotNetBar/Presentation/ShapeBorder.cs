namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class ShapeBorder
    {
        public int Width;
        public Color Color1;
        public Color Color2;
        public int GradientAngle;

        public ShapeBorder();
        public ShapeBorder(LinearGradientColorTable table);
        public ShapeBorder(int borderWidth);
        public ShapeBorder(LinearGradientColorTable table, int width);
        public ShapeBorder(Color color1, int width);
        public ShapeBorder(Color color1, Color color2, int width);
        public void Apply(LinearGradientColorTable table);
    }
}

