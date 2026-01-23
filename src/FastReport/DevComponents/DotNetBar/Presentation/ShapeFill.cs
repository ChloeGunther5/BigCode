namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class ShapeFill : Shape
    {
        public Color Color1;
        public Color Color2;
        public int GradientAngle;
        public BackgroundColorBlendCollection BackgroundColorBlend;
        public eGradientType GradientType;

        public ShapeFill();
        public ShapeFill(LinearGradientColorTable table);
        public ShapeFill(Color color1);
        public ShapeFill(Color color1, Color color2);
        public void Apply(LinearGradientColorTable table);
        public Brush CreateBrush(Rectangle r);
    }
}

