namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class MetroRendererInfo
    {
        public object Control;
        public System.Windows.Forms.PaintEventArgs PaintEventArgs;
        public MetroColorTable ColorTable;
        public Font DefaultFont;
        public Font DefaultPlainFont;
        public bool RightToLeft;
        public FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public MetroRendererInfo();
    }
}

