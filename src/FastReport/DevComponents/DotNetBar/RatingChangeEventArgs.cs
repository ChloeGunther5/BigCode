namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class RatingChangeEventArgs : CancelEventArgs
    {
        public int NewRating;
        public readonly int OldRating;
        public readonly eEventSource EventSource;

        public RatingChangeEventArgs(int newRating, int oldRating, eEventSource eventSource);
    }
}

