namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ThemeComboBox : Themes
    {
        public ThemeComboBox(Control parent);
        public void DrawBackground(Graphics g, ThemeComboBoxParts part, ThemeComboBoxStates state, Rectangle r);

        protected override string ThemeClass { get; }
    }
}

