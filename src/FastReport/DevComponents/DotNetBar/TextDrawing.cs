namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Windows.Forms;

    public class TextDrawing
    {
        public static bool TextDrawingEnabled;
        public static bool UseTextRenderer;
        internal static bool UseGenericDefault;
        private static Dictionary<eTextFormat, StringFormat> _CachedFormats;

        static TextDrawing();
        public static void DrawString(Graphics g, string text, Font font, Color color, Rectangle bounds, eTextFormat format);
        public static void DrawString(Graphics g, string text, Font font, Color color, int x, int y, eTextFormat format);
        public static void DrawStringLegacy(Graphics g, string text, Font font, Color color, Rectangle bounds, eTextFormat format);
        public static void DrawStringLegacy(Graphics g, string text, Font font, Color color, RectangleF bounds, eTextFormat format);
        public static StringFormat GetStringFormat(eTextFormat format);
        public static ThemeTextFormat GetTextFormat(eTextFormat format);
        private static TextFormatFlags GetTextFormatFlags(eTextFormat format);
        public static Size MeasureString(Graphics g, string text, Font font);
        public static Size MeasureString(Graphics g, string text, Font font, int proposedWidth);
        public static Size MeasureString(Graphics g, string text, Font font, Size proposedSize, eTextFormat format);
        public static Size MeasureString(Graphics g, string text, Font font, int proposedWidth, eTextFormat format);
        public static Size MeasureStringLegacy(Graphics g, string text, Font font, Size proposedSize, eTextFormat format);
        public static eTextFormat TranslateHorizontal(StringAlignment align);
        public static eTextFormat TranslateVertical(StringAlignment align);
    }
}

