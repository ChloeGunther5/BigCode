namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class ColorBlendFactory : ColorFactory
    {
        private Color m_BlendColor;

        public ColorBlendFactory(Color blendColor);
        public override Color GetColor(Color c);
        public override Color GetColor(int rgb);
        public override Color GetColor(string argb);
        public override Color GetColor(int alpha, Color c);
        public override Color GetColor(int alpha, int rgb);
        public static Color SoftLight(Color c, Color light);
        public static int SoftLight(int a, int b);
    }
}

