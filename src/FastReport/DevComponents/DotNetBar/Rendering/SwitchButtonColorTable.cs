namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class SwitchButtonColorTable
    {
        public Color TextColor;
        public Color OffTextColor;
        public Color OnTextColor;
        public Color BorderColor;
        public Color OffBackColor;
        public Color OnBackColor;
        public Color SwitchBorderColor;
        public Color SwitchBackColor;
        public Color SwitchOnBackColor;

        public SwitchButtonColorTable();

        public static SwitchButtonColorTable Disabled { get; }
    }
}

