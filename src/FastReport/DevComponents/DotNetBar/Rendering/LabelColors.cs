namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    public struct LabelColors
    {
        public Color Text;
        public Color DisabledText;
        public LabelColors(Color text, Color disabledText)
        {
            this.Text = text;
            this.DisabledText = disabledText;
        }
    }
}

