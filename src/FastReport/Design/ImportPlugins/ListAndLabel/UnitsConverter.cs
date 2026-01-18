namespace FastReport.Design.ImportPlugins.ListAndLabel
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public static class UnitsConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool ConvertBool(string str) => 
            str.ToLower() == "true";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LineStyle ConvertLineType(string str)
        {
            LineStyle solid = LineStyle.Solid;
            string str2 = str;
            if (str2 != null)
            {
                if (str2 == "0")
                {
                    solid = LineStyle.Solid;
                }
                else if (str2 == "1")
                {
                    solid = LineStyle.Dot;
                }
                else if (str2 == "2")
                {
                    solid = LineStyle.Dash;
                }
                else if (str2 == "3")
                {
                    solid = LineStyle.DashDot;
                }
                else if (str2 == "4")
                {
                    solid = LineStyle.DashDotDot;
                }
                else if (str2 == "5")
                {
                    solid = LineStyle.Double;
                }
            }
            return solid;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool ConvertPaperOrientation(string str) => 
            str == "2";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float ConvertRounding(string str) => 
            Convert.ToSingle(str) / 10f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static HorzAlign ConvertTextAlign(string str)
        {
            string str2 = str;
            if (str2 != null)
            {
                if (str2 == "1")
                {
                    return HorzAlign.Center;
                }
                else if (str2 == "2")
                {
                    return HorzAlign.Right;
                }
            }
            return HorzAlign.Left;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float LLUnitsToMillimeters(string str) => 
            (float) Math.Round((double) (Convert.ToDouble(str) / 1000.0));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float LLUnitsToPixels(string str) => 
            LLUnitsToMillimeters(str) * Units.Millimeters;
    }
}

