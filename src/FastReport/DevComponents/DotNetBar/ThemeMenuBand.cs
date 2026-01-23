namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeMenuBand : Themes
    {
        public ThemeMenuBand(Control parent);
        public void DrawBackground(Graphics g, ThemeMenuBandParts part, ThemeMenuBandStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

