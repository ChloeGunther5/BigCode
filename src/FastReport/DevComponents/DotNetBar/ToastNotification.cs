namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public static class ToastNotification
    {
        private static Padding _ToastMargin;
        private static eToastPosition _DefaultToastPosition;
        private static eToastGlowColor _DefaultToastGlowColor;
        private static int _DefaultTimeoutInterval;
        private static Color _ToastBackColor;
        private static Color _ToastForeColor;
        private static Font _ToastFont;
        private static Color _CustomGlowColor;

        static ToastNotification();
        private static Rectangle CalculateToastBounds(eToastPosition toastPosition, Rectangle parentClientRectangle, Size toastSize);
        public static void Close(Control parent);
        public static void Close(Control parent, IntPtr toastId);
        private static void CloseToast(ToastDisplay toast);
        public static IntPtr Show(Control parent, string message);
        public static IntPtr Show(Control parent, string message, eToastPosition toastPosition);
        public static IntPtr Show(Control parent, string message, Image image);
        public static IntPtr Show(Control parent, string message, int timeoutInterval);
        public static IntPtr Show(Control parent, string message, Image image, int timeoutInterval);
        public static IntPtr Show(Control parent, string message, int timeoutInterval, eToastPosition toastPosition);
        public static IntPtr Show(Control parent, string message, Image image, int timeoutInterval, eToastGlowColor toastGlowColor);
        public static IntPtr Show(Control parent, string message, Image image, int timeoutInterval, eToastGlowColor toastGlowColor, eToastPosition toastPosition);
        public static IntPtr Show(Control parent, string message, Image image, int timeoutInterval, eToastGlowColor toastGlowColor, int x, int y);
        private static IntPtr ShowInternal(Control parent, string message, Image image, int timeoutInterval, eToastGlowColor toastGlowColor, eToastPosition? toastPosition, int x, int y);
        public static void UpdateToast(Control parent, IntPtr toastId, string text);

        public static Padding ToastMargin { get; set; }

        public static eToastPosition DefaultToastPosition { get; set; }

        public static eToastGlowColor DefaultToastGlowColor { get; set; }

        public static int DefaultTimeoutInterval { get; set; }

        public static Color ToastBackColor { get; set; }

        public static Color ToastForeColor { get; set; }

        public static Font ToastFont { get; set; }

        public static Color CustomGlowColor { get; set; }
    }
}

