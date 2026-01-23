namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class LocalizeEventArgs : EventArgs
    {
        public bool Handled;
        public string Key;
        public string LocalizedValue;

        public LocalizeEventArgs();
    }
}

