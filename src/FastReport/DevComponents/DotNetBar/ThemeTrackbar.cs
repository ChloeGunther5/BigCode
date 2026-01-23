namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTrackbar : Themes
    {
        public ThemeTrackbar(Control parent);
        public void DrawBackground(Graphics g, ThemeTrackbarParts part, ThemeTrackbarStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

