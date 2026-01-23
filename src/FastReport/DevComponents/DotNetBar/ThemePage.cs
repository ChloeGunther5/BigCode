namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemePage : Themes
    {
        public ThemePage(Control parent);
        public void DrawBackground(Graphics g, ThemePageParts part, ThemePageStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

