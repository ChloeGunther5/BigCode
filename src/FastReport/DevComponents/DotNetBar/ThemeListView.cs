namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeListView : Themes
    {
        public ThemeListView(Control parent);
        public void DrawBackground(Graphics g, ThemeListViewParts part, ThemeListViewStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

