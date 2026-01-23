namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Resources;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public class LocalizationManager : IDisposable
    {
        private ResourceManager m_ResourceManager;
        private IOwnerLocalize m_Manager;

        public LocalizationManager();
        public LocalizationManager(IOwnerLocalize manager);
        public void Dispose();
        public string GetDefaultLocalizedString(string key);
        public string GetLocalizedString(string key);
        public static string GetLocalizedString(string key, string defaultValue);
    }
}

