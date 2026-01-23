namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    public class TimeValueChangingEventArgs : EventArgs
    {
        public readonly DateTime Time;

        public TimeValueChangingEventArgs(DateTime time)
        {
            this.Time = time;
        }
    }
}

