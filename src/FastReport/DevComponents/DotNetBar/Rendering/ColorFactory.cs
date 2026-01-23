namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class ColorFactory
    {
        public static readonly ColorFactory Empty;

        static ColorFactory();
        public virtual Color GetColor(Color color);
        public virtual Color GetColor(int color);
        public virtual Color GetColor(string argb);
        public virtual Color GetColor(int alpha, Color color);
        public virtual Color GetColor(int alpha, int color);
    }
}

