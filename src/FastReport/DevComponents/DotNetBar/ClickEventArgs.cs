namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class ClickEventArgs : EventArgs
    {
        public readonly eEventSource EventSource = eEventSource.Code;
        public readonly MouseButtons Button;

        public ClickEventArgs(eEventSource action, MouseButtons button)
        {
            this.EventSource = action;
            this.Button = button;
        }
    }
}

