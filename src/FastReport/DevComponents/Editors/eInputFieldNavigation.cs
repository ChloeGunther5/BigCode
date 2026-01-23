namespace FastReport.DevComponents.Editors
{
    using System;

    [Flags]
    public enum eInputFieldNavigation
    {
        None = 0,
        Tab = 1,
        Arrows = 2,
        Enter = 4,
        All = 7
    }
}

