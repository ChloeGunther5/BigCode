namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class OverflowButtonEventArgs : EventArgs
    {
        private readonly ButtonItem m_OverflowButton;

        public OverflowButtonEventArgs(ButtonItem ob);

        public ButtonItem OverflowButton { get; }
    }
}

