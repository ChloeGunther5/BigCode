namespace FastReport.DevComponents.DotNetBar
{
    using System;

    [Flags]
    internal enum eDockingHintSide
    {
        Left = 1,
        Right = 2,
        Top = 4,
        Bottom = 8,
        DockTab = 0x10,
        All = 0x1f,
        Sides = 15
    }
}

