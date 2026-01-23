namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeMenu : Themes
    {
        public ThemeMenu(Control parent);
        public void DrawBackground(Graphics g, ThemeMenuParts part, ThemeMenuStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

