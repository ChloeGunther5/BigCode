namespace FastReport
{
    using System;

    public enum ProcessAt
    {
        Default,
        ReportFinished,
        ReportPageFinished,
        PageFinished,
        ColumnFinished,
        DataFinished,
        GroupFinished,
        Custom
    }
}

