namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    internal class MDIClientMsgHandler : NativeWindow
    {
        private const int WM_MDISETMENU = 560;
        private const int WM_MDIREFRESHMENU = 0x234;
        private EventHandler MdiSetMenu;
        public bool EatMessage;

        public event EventHandler MdiSetMenu;

        protected override void WndProc(ref Message m);
    }
}

