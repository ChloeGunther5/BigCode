namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class PropertyErrorTooltipEventArgs : EventArgs
    {
        public SuperTooltipInfo TooltipInfo;
        public readonly string PropertyName;
        public readonly System.Exception Exception;
        public readonly object Value;

        public PropertyErrorTooltipEventArgs(SuperTooltipInfo tooltipInfo, string propertyName, System.Exception exception, object value);
    }
}

