namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTaskBar : Themes
    {
        public ThemeTaskBar(Control parent);
        public void DrawBackground(Graphics g, ThemeTaskBarParts part, ThemeTaskBarStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

