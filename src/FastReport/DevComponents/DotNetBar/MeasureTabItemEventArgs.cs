namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class MeasureTabItemEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.TabItem TabItem;
        public System.Drawing.Size Size;

        public MeasureTabItemEventArgs(FastReport.DevComponents.DotNetBar.TabItem tab, System.Drawing.Size size);
    }
}

