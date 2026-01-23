namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeTrayNotify : Themes
    {
        public ThemeTrayNotify(Control parent);
        public void DrawBackground(Graphics g, ThemeTrayNotifyParts part, ThemeTrayNotifyStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

