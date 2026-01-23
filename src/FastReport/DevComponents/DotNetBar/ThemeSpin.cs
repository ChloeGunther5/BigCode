namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeSpin : Themes
    {
        public ThemeSpin(Control parent);
        public void DrawBackground(Graphics g, ThemeSpinParts part, ThemeSpinStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

