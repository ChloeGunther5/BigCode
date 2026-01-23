namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeStatus : Themes
    {
        public ThemeStatus(Control parent);
        public void DrawBackground(Graphics g, ThemeStatusParts part, ThemeStatusStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

