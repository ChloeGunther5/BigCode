namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class BubbleBarTabChangingEventArgs : EventArgs
    {
        public bool Cancel;
        public eEventSource Source;
        public BubbleBarTab NewTab;
        public BubbleBarTab CurrentTab;

        public BubbleBarTabChangingEventArgs();
    }
}

