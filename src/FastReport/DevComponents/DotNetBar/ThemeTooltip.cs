namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTooltip : Themes
    {
        public ThemeTooltip(Control parent);
        public void DrawBackground(Graphics g, ThemeTooltipParts part, ThemeTooltipStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

