namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Threading;

    internal class ThreadUIOperation
    {
        private bool m_IsActive;
        private ReaderWriterLock m_FadeImageLock;
        private EventHandler m_UpdateUIHandler;
        private EventHandler m_RecordStartStateHandler;
        private EventHandler m_CleanupHandler;

        public ThreadUIOperation(EventHandler recordStartState, EventHandler updateUIHandler, EventHandler cleanup);
        public void EndReadOperation();
        private void OnFadeChanged(object sender, EventArgs e);
        public void Start();
        public void StartReadOperation();
        public void Stop();

        public bool IsActive { get; }
    }
}

