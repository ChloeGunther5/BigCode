namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeEdit : Themes
    {
        public ThemeEdit(Control parent);
        public void DrawBackground(Graphics g, ThemeEditParts part, ThemeEditStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

