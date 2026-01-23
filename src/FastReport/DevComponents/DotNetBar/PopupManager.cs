namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    public static class PopupManager
    {
        private static List<WeakReference> _RegisteredPopups;
        private static ReaderWriterLock ReadWritePopupsListLock;

        static PopupManager();
        public static void CloseAllPopups();
        public static void CloseAllPopups(IOwnerMenuSupport excludeHost);
        private static WeakReference GetHostReference(IOwnerMenuSupport host);
        public static void RegisterPopup(IOwnerMenuSupport popupHost);
        public static void UnregisterPopup(IOwnerMenuSupport popupHost);
    }
}

