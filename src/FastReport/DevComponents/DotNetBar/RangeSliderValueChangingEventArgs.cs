namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Events;
    using System;

    public class RangeSliderValueChangingEventArgs : EventSourceArgs
    {
        public readonly RangeValue NewValue;
        public bool Cancel;

        public RangeSliderValueChangingEventArgs(eEventSource source, RangeValue newValue);
    }
}

