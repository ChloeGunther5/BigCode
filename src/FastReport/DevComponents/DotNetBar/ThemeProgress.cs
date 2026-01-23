namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeProgress : Themes
    {
        public ThemeProgress(Control parent);
        public void DrawBackground(Graphics g, ThemeProgressParts part, ThemeProgressStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

