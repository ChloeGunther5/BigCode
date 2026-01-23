namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface IPersonalizedMenuItem
    {
        eMenuVisibility MenuVisibility { get; set; }

        bool RecentlyUsed { get; set; }
    }
}

