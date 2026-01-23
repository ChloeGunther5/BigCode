namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeScrollBar : Themes
    {
        public ThemeScrollBar(Control parent);
        public void DrawBackground(Graphics g, ThemeScrollBarParts part, ThemeScrollBarStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

