namespace FastReport.Design.ExportPlugins.FR3
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public static class UnitsConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ColorToTColor(Color color) => 
            (((color.B << 0x10) | (color.G << 8)) | color.R).ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ConvertFontSize(float size) => 
            ((int) -Math.Round((double) ((size * 96f) / 72f), 0)).ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ConvertFontStyle(FontStyle fontStyle)
        {
            int num = 0;
            if (FontStyle.Bold == (fontStyle & FontStyle.Bold))
            {
                num = 1;
            }
            if (FontStyle.Italic == (fontStyle & FontStyle.Italic))
            {
                num |= 2;
            }
            if (FontStyle.Underline == (fontStyle & FontStyle.Underline))
            {
                num |= 4;
            }
            if (FontStyle.Strikeout == (fontStyle & FontStyle.Strikeout))
            {
                num |= 8;
            }
            return num.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ConvertHorzAlign(HorzAlign ha)
        {
            string str = "";
            switch (ha)
            {
                case HorzAlign.Left:
                    str = "haLeft";
                    break;

                case HorzAlign.Center:
                    str = "haCenter";
                    break;

                case HorzAlign.Right:
                    str = "haRight";
                    break;

                case HorzAlign.Justify:
                    str = "haBlock";
                    break;

                default:
                    str = "haLeft";
                    break;
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ConvertLineStyle(LineStyle style)
        {
            string str = "";
            switch (style)
            {
                case LineStyle.Solid:
                    str = "fsSolid";
                    break;

                case LineStyle.Dash:
                    str = "fsDash";
                    break;

                case LineStyle.Dot:
                    str = "fsDot";
                    break;

                case LineStyle.DashDot:
                    str = "fsDashDot";
                    break;

                case LineStyle.DashDotDot:
                    str = "fsDashDotDot";
                    break;

                case LineStyle.Double:
                    str = "fsDouble";
                    break;

                default:
                    str = "fsSolid";
                    break;
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ConvertVertAlign(VertAlign va)
        {
            string str = "";
            switch (va)
            {
                case VertAlign.Top:
                    str = "vaTop";
                    break;

                case VertAlign.Center:
                    str = "vaCenter";
                    break;

                case VertAlign.Bottom:
                    str = "vaBottom";
                    break;

                default:
                    str = "vaTop";
                    break;
            }
            return str;
        }
    }
}

