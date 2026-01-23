namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class EndUserCustomizeEventArgs : EventArgs
    {
        public readonly eEndUserCustomizeAction Action;
        public object ActionData;

        public EndUserCustomizeEventArgs(eEndUserCustomizeAction action);
        public EndUserCustomizeEventArgs(eEndUserCustomizeAction action, object actionData);
    }
}

