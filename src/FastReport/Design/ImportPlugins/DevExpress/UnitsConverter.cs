namespace FastReport.Design.ImportPlugins.DevExpress
{
    using aEdUXFHJ4RTu8lfSuSU;
    using FastReport;
    using FastReport.Barcode;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public static class UnitsConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color ConvertBackColor(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return Color.Transparent;
            }
            if (str.IndexOf("FromArgb") <= -1)
            {
                return Color.FromName(str.Replace("System.Drawing.Color.", ""));
            }
            int startIndex = str.IndexOf("byte") + 6;
            startIndex = str.IndexOf("byte", startIndex) + 6;
            startIndex = str.IndexOf("byte", startIndex) + 6;
            return Color.FromArgb(Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)), Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)), Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void ConvertBarcodeSymbology(string symbology, BarcodeObject barcode)
        {
            if (symbology.Contains("codabar"))
            {
                barcode.Barcode = new BarcodeCodabar();
            }
            else if (symbology.Contains("code128"))
            {
                barcode.Barcode = new Barcode128();
            }
            else if (symbology.Contains("code39"))
            {
                barcode.Barcode = new Barcode39();
            }
            else if (symbology.Contains("code39Extended"))
            {
                barcode.Barcode = new Barcode39Extended();
            }
            else if (symbology.Contains("code93"))
            {
                barcode.Barcode = new Barcode93();
            }
            else if (symbology.Contains("code9eExtended"))
            {
                barcode.Barcode = new Barcode93Extended();
            }
            else if (symbology.Contains("codeMSI"))
            {
                barcode.Barcode = new BarcodeMSI();
            }
            else if (symbology.Contains("dataMatrix"))
            {
                barcode.Barcode = new BarcodeDatamatrix();
            }
            else if (symbology.Contains("eAN128"))
            {
                barcode.Barcode = new BarcodeEAN128();
            }
            else if (symbology.Contains("eAN13"))
            {
                barcode.Barcode = new BarcodeEAN13();
            }
            else if (symbology.Contains("eAN8"))
            {
                barcode.Barcode = new BarcodeEAN8();
            }
            else if (symbology.Contains("industrial2of5"))
            {
                barcode.Barcode = new Barcode2of5Industrial();
            }
            else if (symbology.Contains("interleaved2of5"))
            {
                barcode.Barcode = new Barcode2of5Interleaved();
            }
            else if (symbology.Contains("matrix2of5"))
            {
                barcode.Barcode = new Barcode2of5Matrix();
            }
            else if (symbology.Contains("pDF417"))
            {
                barcode.Barcode = new BarcodePDF417();
            }
            else if (symbology.Contains("postNet"))
            {
                barcode.Barcode = new BarcodePostNet();
            }
            else if (symbology.Contains("qRCode"))
            {
                barcode.Barcode = new BarcodeQR();
            }
            else if (symbology.Contains("uPCA"))
            {
                barcode.Barcode = new BarcodeUPC_A();
            }
            else if (symbology.Contains("uPCE0"))
            {
                barcode.Barcode = new BarcodeUPC_E0();
            }
            else if (symbology.Contains("uPCE1"))
            {
                barcode.Barcode = new BarcodeUPC_E1();
            }
            else if (symbology.Contains("uPCSupplemental2"))
            {
                barcode.Barcode = new BarcodeSupplement2();
            }
            else if (symbology.Contains("uPCSupplemental5"))
            {
                barcode.Barcode = new BKGxsqHFA8mRK2BVqVA();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LineStyle ConvertBorderDashStyle(string borderDashStyle) => 
            (borderDashStyle != "DevExpress.XtraPrinting.BorderDashStyle.Dot") ? ((borderDashStyle != "DevExpress.XtraPrinting.BorderDashStyle.Dash") ? ((borderDashStyle != "DevExpress.XtraPrinting.BorderDashStyle.DashDot") ? ((borderDashStyle != "DevExpress.XtraPrinting.BorderDashStyle.DashDotDot") ? ((borderDashStyle != "DevExpress.XtraPrinting.BorderDashStyle.Double") ? LineStyle.Solid : LineStyle.Double) : LineStyle.DashDotDot) : LineStyle.DashDot) : LineStyle.Dash) : LineStyle.Dot;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color ConvertColor(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return Color.Black;
            }
            if (str.IndexOf("FromArgb") <= -1)
            {
                return Color.FromName(str.Replace("System.Drawing.Color.", ""));
            }
            int startIndex = str.IndexOf("byte") + 6;
            startIndex = str.IndexOf("byte", startIndex) + 6;
            startIndex = str.IndexOf("byte", startIndex) + 6;
            return Color.FromArgb(Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)), Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)), Convert.ToInt32(str.Substring(startIndex, str.IndexOf(")", startIndex) - startIndex)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static PictureBoxSizeMode ConvertImageSizeMode(string sizeMode) => 
            (sizeMode != "DevExpress.XtraPrinting.ImageSizeMode.StretchImage") ? ((sizeMode != "DevExpress.XtraPrinting.ImageSizeMode.AutoSize") ? ((sizeMode != "DevExpress.XtraPrinting.ImageSizeMode.CenterImage") ? ((sizeMode != "DevExpress.XtraPrinting.ImageSizeMode.ZoomImage") ? ((sizeMode != "DevExpress.XtraPrinting.ImageSizeMode.Squeeze") ? PictureBoxSizeMode.Normal : PictureBoxSizeMode.Zoom) : PictureBoxSizeMode.Zoom) : PictureBoxSizeMode.CenterImage) : PictureBoxSizeMode.AutoSize) : PictureBoxSizeMode.StretchImage;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LineStyle ConvertLineStyle(string lineStyle) => 
            (lineStyle != "System.Drawing.Drawing2D.DashStyle.Dot") ? ((lineStyle != "System.Drawing.Drawing2D.DashStyle.Dash") ? ((lineStyle != "System.Drawing.Drawing2D.DashStyle.DashDot") ? ((lineStyle != "System.Drawing.Drawing2D.DashStyle.DashDotDot") ? ((lineStyle != "System.Drawing.Drawing2D.DashStyle.Double") ? LineStyle.Solid : LineStyle.Double) : LineStyle.DashDotDot) : LineStyle.DashDot) : LineStyle.Dash) : LineStyle.Dot;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ShapeKind ConvertShape(string shape) => 
            !shape.Contains("Rectangle") ? (!shape.Contains("Polygon") ? ShapeKind.Ellipse : ShapeKind.Triangle) : ShapeKind.Rectangle;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static HorzAlign ConvertTextAlignmentToHorzAlign(string textAlignment) => 
            !textAlignment.Contains("Center") ? (!textAlignment.Contains("Justify") ? (!textAlignment.Contains("Right") ? HorzAlign.Left : HorzAlign.Right) : HorzAlign.Justify) : HorzAlign.Center;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static VertAlign ConvertTextAlignmentToVertAlign(string textAlignment) => 
            !textAlignment.Contains("Middle") ? (!textAlignment.Contains("Bottom") ? VertAlign.Top : VertAlign.Bottom) : VertAlign.Center;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float SizeFToPixels(string str)
        {
            float num = 0f;
            if (!string.IsNullOrEmpty(str))
            {
                int index = str.IndexOf("F");
                num = (index <= -1) ? Convert.ToSingle(str) : Convert.ToSingle(str.Substring(0, index));
            }
            return num;
        }
    }
}

