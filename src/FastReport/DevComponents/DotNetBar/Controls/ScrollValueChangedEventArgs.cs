namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    public class ScrollValueChangedEventArgs : EventArgs
    {
        public readonly eScrollBarScrollChange ScrollChange;

        public ScrollValueChangedEventArgs(eScrollBarScrollChange scrollChange);
    }
}

