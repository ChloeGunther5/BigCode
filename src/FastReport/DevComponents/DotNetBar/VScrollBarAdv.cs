namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxBitmap(typeof(VScrollBarAdv), "ScrollBar.VScrollBarAdv.ico"), ToolboxItem(true)]
    public class VScrollBarAdv : ScrollBarAdv
    {
        protected override bool IsVertical() => 
            true;
    }
}

