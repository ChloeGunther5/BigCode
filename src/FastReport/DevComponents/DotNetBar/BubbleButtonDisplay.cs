namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;

    internal class BubbleButtonDisplay
    {
        private static int BUTTON_TOOLTIP_SPACING;

        static BubbleButtonDisplay();
        private static void DrawTooltip(BubbleButtonDisplayInfo info);
        public static CompositeImage GetButtonImage(BubbleButton button, Size size);
        private static ImageAttributes GetDarkAttributes();
        private static ImageAttributes GetDisabledAttributes();
        public static void Paint(BubbleButtonDisplayInfo info);
    }
}

