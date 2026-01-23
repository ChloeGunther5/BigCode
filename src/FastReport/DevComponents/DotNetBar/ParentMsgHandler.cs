namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Windows.Forms;

    internal class ParentMsgHandler : NativeWindow
    {
        private const int WM_WINDOWPOSCHANGING = 70;
        private ArrayList m_Managers;
        private ArrayList m_Owners;
        private bool m_DesignMode;

        public ParentMsgHandler(bool designmode);
        public void ApplicationActivate();
        public void ApplicationDeactivate();
        public bool IsOwnerRegistered(IOwner owner);
        public bool IsRegistered(IOwner manager);
        public void Register(IOwner manager);
        public void RegisterOwner(IOwner owner);
        public void Unregister(IOwner manager);
        public void UnregisterOwner(IOwner owner);
        protected override void WndProc(ref Message m);

        public int RegisteredCount { get; }

        public int RegisteredOwnersCount { get; }
    }
}

