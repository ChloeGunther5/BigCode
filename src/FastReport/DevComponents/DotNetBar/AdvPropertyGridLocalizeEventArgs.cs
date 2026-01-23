namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class AdvPropertyGridLocalizeEventArgs : EventArgs
    {
        public readonly string Key;
        public readonly ePropertyGridLocalizationType LocalizationType;
        public string LocalizedValue;

        public AdvPropertyGridLocalizeEventArgs(string key, ePropertyGridLocalizationType localizationType);
    }
}

