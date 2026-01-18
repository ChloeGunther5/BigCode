namespace FastReport
{
    using FastReport.TypeEditors;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;

    [Editor(typeof(FlagsEditor), typeof(UITypeEditor)), Flags]
    public enum PreviewButtons
    {
        None = 0,
        Print = 1,
        Open = 2,
        Save = 4,
        Email = 8,
        Find = 0x10,
        Zoom = 0x20,
        Outline = 0x40,
        PageSetup = 0x80,
        Edit = 0x100,
        Watermark = 0x200,
        Navigator = 0x400,
        Close = 0x800,
        Design = 0x1000,
        All = 0xfff
    }
}

