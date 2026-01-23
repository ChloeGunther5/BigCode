namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTab : Themes
    {
        public ThemeTab(Control parent);
        public void DrawBackground(Graphics g, ThemeTabParts part, ThemeTabStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

