namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public interface ISuperTooltipInfoProvider
    {
        event EventHandler DisplayTooltip;

        event EventHandler HideTooltip;

        Rectangle ComponentRectangle { get; }
    }
}

