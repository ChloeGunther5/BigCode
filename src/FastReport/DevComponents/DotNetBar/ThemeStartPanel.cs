namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeStartPanel : Themes
    {
        public ThemeStartPanel(Control parent);
        public void DrawBackground(Graphics g, ThemeStartPanelParts part, ThemeStartPanelStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

