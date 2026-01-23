namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTreeView : Themes
    {
        public ThemeTreeView(Control parent);
        public void DrawBackground(Graphics g, ThemeTreeViewParts part, ThemeTreeViewStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

