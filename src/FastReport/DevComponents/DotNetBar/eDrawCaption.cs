namespace FastReport.DevComponents.DotNetBar
{
    using System;

    [Flags]
    internal enum eDrawCaption : uint
    {
        DC_ACTIVE = 1,
        DC_SMALLCAP = 2,
        DC_ICON = 4,
        DC_TEXT = 8,
        DC_INBUTTON = 0x10,
        DC_GRADIENT = 0x20
    }
}

