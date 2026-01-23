namespace FastReport.DevComponents.DotNetBar
{
    using Microsoft.Win32;
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;

    public class ColorFunctions
    {
        private static Color m_HoverBackColor;
        private static Color m_HoverBackColor2;
        private static Color m_HoverBackColor3;
        private static Color m_CheckBoxBackColor;
        private static Color m_MenuBackColor;
        private static Color m_MenuFocusBorderColor;
        private static Color m_PressedBackColor;
        private static Color m_ToolMenuFocusBackColor;
        private static Color m_SideRecentlyBackColor;
        private static Color m_RecentlyUsedOfficeBackColor;
        private static Bitmap m_PushedBrushBmp;
        internal static bool ColorsLoaded;

        static ColorFunctions();
        public static Color CheckBoxBackColor();
        public static Color CheckBoxBackColor(Graphics g);
        public static TextureBrush GetPushedBrush();
        public static Brush GetPushedBrush(BaseItem item);
        public static Color GetShade(Color color, int shadePercent);
        public static Color HLSToRGB(ColorFunctions.HLSColor clr);
        public static Color HLSToRGB(double Hue, double Lightness, double Saturation);
        public static Color HoverBackColor();
        public static Color HoverBackColor(Graphics g);
        public static Color HoverBackColor2();
        public static Color HoverBackColor3();
        private static double hue_2_rgb(double v1, double v2, double vh);
        public static bool IsEqual(Color color1, Color color2);
        public static void LoadColors();
        private static double Maximum(double rR, double rG, double rB);
        public static Color MenuBackColor();
        public static Color MenuBackColor(Graphics g);
        public static Color MenuFocusBorderColor();
        public static Color MenuFocusBorderColor(Graphics g);
        private static double Minimum(double rR, double rG, double rB);
        private static void PreferenceChanged(object sender, UserPreferenceChangedEventArgs e);
        public static Color PressedBackColor();
        public static Color PressedBackColor(Graphics g);
        public static Color RecentlyUsedOfficeBackColor();
        public static Color RecentlyUsedOfficeBackColor(Graphics g);
        private static void RefreshColors();
        public static ColorFunctions.HLSColor RGBToHSL(Color color);
        public static ColorFunctions.HLSColor RGBToHSL(int Red, int Green, int Blue);
        public static Color SideRecentlyBackColor();
        public static Color SideRecentlyBackColor(Graphics g);
        public static Color ToolMenuFocusBackColor();
        public static Color ToolMenuFocusBackColor(Graphics g);

        [StructLayout(LayoutKind.Sequential)]
        public struct HLSColor
        {
            public double Hue;
            public double Lightness;
            public double Saturation;
        }
    }
}

