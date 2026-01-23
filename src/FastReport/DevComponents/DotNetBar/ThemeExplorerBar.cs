namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeExplorerBar : Themes
    {
        public ThemeExplorerBar(Control parent);
        public void DrawBackground(Graphics g, ThemeExplorerBarParts part, ThemeExplorerBarStates state, Rectangle r);
        public void DrawText(Graphics g, string text, Font font, Rectangle layoutRect, ThemeExplorerBarParts part, ThemeExplorerBarStates state);
        public void DrawText(Graphics g, string text, Font font, Rectangle layoutRect, ThemeExplorerBarParts part, ThemeExplorerBarStates state, ThemeTextFormat format);
        public void DrawText(Graphics g, string text, Font font, Rectangle layoutRect, ThemeExplorerBarParts part, ThemeExplorerBarStates state, ThemeTextFormat format, bool drawdisabled);

        protected override string ThemeClass { get; }
    }
}

