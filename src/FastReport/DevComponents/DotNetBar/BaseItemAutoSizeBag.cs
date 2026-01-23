namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class BaseItemAutoSizeBag
    {
        public BaseItem Item;
        private bool m_SettingsRecorded;

        public virtual void RecordSetting(BaseItem item);
        public virtual void RestoreSettings();

        protected bool SettingsRecorded { get; set; }
    }
}

