namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class Office2010ColorTable : Office2007ColorTable
    {
        private eOffice2010ColorScheme _ColorScheme;
        private static Office2007ButtonItemColorTable FallBackAppButtonColorTable;

        public Office2010ColorTable();
        public Office2010ColorTable(eOffice2010ColorScheme color);
        public Office2010ColorTable(eOffice2010ColorScheme color, Color blendColor);
        internal static Office2007ButtonItemColorTable GetFallBackAppButtonColorTable();
        internal static void InitAppButtonColors(Office2007ColorTable colorTable, ColorFactory factory);

        public eOffice2010ColorScheme ColorScheme { get; }
    }
}

