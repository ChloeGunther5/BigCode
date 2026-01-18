namespace FastReport.Design.ImportPlugins.RDL
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;

    public static class UnitsConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool BooleanToBool(string boolean) => 
            boolean.ToLower() == "true";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static AxisEnabled ConvertAxisVisibleToAxisEnabled(string axisVisible) => 
            (axisVisible.ToLower() != "true") ? ((axisVisible.ToLower() != "false") ? AxisEnabled.Auto : AxisEnabled.False) : AxisEnabled.True;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LineStyle ConvertBorderStyle(string borderStyle) => 
            (borderStyle != "Dotted") ? ((borderStyle != "Dashed") ? ((borderStyle != "Double") ? LineStyle.Solid : LineStyle.Double) : LineStyle.Dash) : LineStyle.Dot;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ChartDashStyle ConvertBorderStyleToChartDashStyle(string borderStyle) => 
            (borderStyle != "Dotted") ? ((borderStyle != "Dashed") ? ChartDashStyle.Solid : ChartDashStyle.Dash) : ChartDashStyle.Dot;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LegendStyle ConvertChartLegendLayout(string chartLegendLayout) => 
            (chartLegendLayout != "Table") ? ((chartLegendLayout != "Row") ? LegendStyle.Column : LegendStyle.Row) : LegendStyle.Table;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void ConvertChartLegendPosition(string chartLegendPosition, Legend legend)
        {
            if (chartLegendPosition == "TopLeft")
            {
                legend.Docking = Docking.Top;
                legend.Alignment = StringAlignment.Near;
            }
            else if (chartLegendPosition == "TopCenter")
            {
                legend.Docking = Docking.Top;
                legend.Alignment = StringAlignment.Center;
            }
            else if (chartLegendPosition == "TopRight")
            {
                legend.Docking = Docking.Top;
                legend.Alignment = StringAlignment.Far;
            }
            else if (chartLegendPosition == "LeftTop")
            {
                legend.Docking = Docking.Left;
                legend.Alignment = StringAlignment.Near;
            }
            else if (chartLegendPosition == "LeftCenter")
            {
                legend.Docking = Docking.Left;
                legend.Alignment = StringAlignment.Center;
            }
            else if (chartLegendPosition == "LeftBottom")
            {
                legend.Docking = Docking.Left;
                legend.Alignment = StringAlignment.Far;
            }
            else if (chartLegendPosition == "RightTop")
            {
                legend.Docking = Docking.Right;
                legend.Alignment = StringAlignment.Near;
            }
            else if (chartLegendPosition == "RightCenter")
            {
                legend.Docking = Docking.Right;
                legend.Alignment = StringAlignment.Center;
            }
            else if (chartLegendPosition == "RightBottom")
            {
                legend.Docking = Docking.Right;
                legend.Alignment = StringAlignment.Far;
            }
            else if (chartLegendPosition == "BottomLeft")
            {
                legend.Docking = Docking.Bottom;
                legend.Alignment = StringAlignment.Near;
            }
            else if (chartLegendPosition == "BottomCenter")
            {
                legend.Docking = Docking.Bottom;
                legend.Alignment = StringAlignment.Center;
            }
            else if (chartLegendPosition == "BottomRight")
            {
                legend.Docking = Docking.Bottom;
                legend.Alignment = StringAlignment.Far;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ChartColorPalette ConvertChartPalette(string chartPalette) => 
            (chartPalette != "EarthTones") ? ((chartPalette != "Excel") ? ((chartPalette != "GrayScale") ? ((chartPalette != "Light") ? ((chartPalette != "Pastel") ? ((chartPalette != "SemiTransparent") ? ChartColorPalette.None : ChartColorPalette.SemiTransparent) : ChartColorPalette.Pastel) : ChartColorPalette.Light) : ChartColorPalette.Grayscale) : ChartColorPalette.Excel) : ChartColorPalette.EarthTones;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SeriesChartType ConvertChartType(string chartType) => 
            (chartType != "Area") ? ((chartType != "Bar") ? ((chartType != "Doughnut") ? ((chartType != "Line") ? ((chartType != "Pie") ? ((chartType != "Bubble") ? SeriesChartType.Column : SeriesChartType.Bubble) : SeriesChartType.Pie) : SeriesChartType.Line) : SeriesChartType.Doughnut) : SeriesChartType.Bar) : SeriesChartType.Area;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color ConvertColor(string colorName) => 
            Color.FromName(colorName);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float ConvertFontSize(string fontSize) => 
            float.Parse(fontSize.Replace("pt", ""), new CultureInfo("en-US", false).NumberFormat);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static FontStyle ConvertFontStyle(string fontStyle) => 
            (fontStyle != "Italic") ? FontStyle.Regular : FontStyle.Italic;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static GradientStyle ConvertGradientType(string gradientType) => 
            (gradientType != "LeftRight") ? ((gradientType != "TopBottom") ? ((gradientType != "Center") ? ((gradientType != "DiagonalLeft") ? ((gradientType != "DiagonalRight") ? ((gradientType != "HorizontalCenter") ? ((gradientType != "VerticalCenter") ? GradientStyle.None : GradientStyle.VerticalCenter) : GradientStyle.HorizontalCenter) : GradientStyle.DiagonalRight) : GradientStyle.DiagonalLeft) : GradientStyle.Center) : GradientStyle.TopBottom) : GradientStyle.LeftRight;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LightStyle ConvertShading(string shading) => 
            (shading != "Simple") ? ((shading != "Real") ? LightStyle.None : LightStyle.Realistic) : LightStyle.Simplistic;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static PictureBoxSizeMode ConvertSizing(string sizing) => 
            (sizing != "AutoSize") ? ((sizing != "Fit") ? ((sizing != "Clip") ? PictureBoxSizeMode.Zoom : PictureBoxSizeMode.Normal) : PictureBoxSizeMode.StretchImage) : PictureBoxSizeMode.AutoSize;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static HorzAlign ConvertTextAlign(string textAlign) => 
            (textAlign != "Center") ? ((textAlign != "Right") ? HorzAlign.Left : HorzAlign.Right) : HorzAlign.Center;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static StringAlignment ConvertTextAlignToStringAlignment(string textAlign) => 
            (textAlign != "Left") ? ((textAlign != "Right") ? StringAlignment.Center : StringAlignment.Far) : StringAlignment.Near;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ContentAlignment ConvertTextAndVerticalAlign(string textAlign, string vertAlign) => 
            ((textAlign == "General") || (textAlign == "Center")) ? ((vertAlign != "Top") ? ((vertAlign != "Middle") ? ((vertAlign != "Bottom") ? ContentAlignment.TopCenter : ContentAlignment.BottomCenter) : ContentAlignment.MiddleCenter) : ContentAlignment.TopCenter) : ((textAlign != "Left") ? ((textAlign != "Right") ? ContentAlignment.TopLeft : ((vertAlign != "Top") ? ((vertAlign != "Middle") ? ((vertAlign != "Bottom") ? ContentAlignment.TopRight : ContentAlignment.BottomRight) : ContentAlignment.MiddleRight) : ContentAlignment.TopRight)) : ((vertAlign != "Top") ? ((vertAlign != "Middle") ? ((vertAlign != "Bottom") ? ContentAlignment.TopLeft : ContentAlignment.BottomLeft) : ContentAlignment.MiddleLeft) : ContentAlignment.TopLeft));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static TickMarkStyle ConvertTickMarkStyle(string tickMarkStyle) => 
            (tickMarkStyle != "Inside") ? ((tickMarkStyle != "Outside") ? ((tickMarkStyle != "Cross") ? TickMarkStyle.None : TickMarkStyle.AcrossAxis) : TickMarkStyle.OutsideArea) : TickMarkStyle.InsideArea;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static VertAlign ConvertVerticalAlign(string verticalAlign) => 
            (verticalAlign != "Middle") ? ((verticalAlign != "Bottom") ? VertAlign.Top : VertAlign.Bottom) : VertAlign.Center;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int ConvertWritingMode(string writingMode) => 
            (writingMode != "tb-rl") ? 0 : 90;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float SizeToFloat(string size, string unit) => 
            float.Parse(size.Replace(unit, ""), new CultureInfo("en-US", false).NumberFormat);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int SizeToInt(string size, string unit) => 
            int.Parse(size.Replace(unit, ""), new CultureInfo("en-US", false).NumberFormat);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float SizeToMillimeters(string size) => 
            !size.Contains("mm") ? (!size.Contains("cm") ? (!size.Contains("in") ? (!size.Contains("pt") ? (!size.Contains("pc") ? 0f : (SizeToFloat(size, "pc") * 4.2336f)) : (SizeToFloat(size, "pt") * 0.3528f)) : (SizeToFloat(size, "in") * 25.4f)) : (SizeToFloat(size, "cm") * 10f)) : SizeToFloat(size, "mm");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float SizeToPixels(string size) => 
            !size.Contains("mm") ? (!size.Contains("cm") ? (!size.Contains("in") ? (!size.Contains("pt") ? (!size.Contains("pc") ? 0f : (SizeToFloat(size, "pc") * SizeUnitsP.Pica)) : (SizeToFloat(size, "pt") * SizeUnitsP.Point)) : (SizeToFloat(size, "in") * SizeUnitsP.Inch)) : (SizeToFloat(size, "cm") * SizeUnitsP.Centimeter)) : (SizeToFloat(size, "mm") * SizeUnitsP.Millimeter);
    }
}

