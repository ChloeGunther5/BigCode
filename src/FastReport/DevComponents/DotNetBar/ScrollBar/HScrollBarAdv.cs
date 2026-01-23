namespace FastReport.DevComponents.DotNetBar.ScrollBar
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxBitmap(typeof(HScrollBarAdv), "ScrollBar.HScrollBarAdv.ico"), ToolboxItem(true)]
    public class HScrollBarAdv : ScrollBarAdv
    {
        protected override bool IsVertical();
    }
}

