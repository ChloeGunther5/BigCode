namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTaskBand : Themes
    {
        public ThemeTaskBand(Control parent);
        public void DrawBackground(Graphics g, ThemeTaskBandParts part, ThemeTaskBandStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

