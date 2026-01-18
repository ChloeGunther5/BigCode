namespace FastReport
{
    using System;

    [Flags]
    public enum BorderLines
    {
        None = 0,
        Left = 1,
        Right = 2,
        Top = 4,
        Bottom = 8,
        All = 15
    }
}

