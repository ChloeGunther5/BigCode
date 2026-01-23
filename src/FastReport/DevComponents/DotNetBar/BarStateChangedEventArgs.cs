namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class BarStateChangedEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.Bar Bar;
        public readonly eBarStateChange AffectedState;
        public object ContextInformation;

        public BarStateChangedEventArgs(FastReport.DevComponents.DotNetBar.Bar bar, eBarStateChange affectedState);
        public BarStateChangedEventArgs(FastReport.DevComponents.DotNetBar.Bar bar, eBarStateChange affectedState, object contextInformation);
    }
}

