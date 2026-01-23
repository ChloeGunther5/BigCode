namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class FloatingContainer : Form
    {
        private const int WM_MOUSEACTIVATE = 0x21;
        private const int MA_NOACTIVATE = 3;
        private Bar m_Bar;
        private Size m_OldSize;
        private bool m_CodeClose;

        public FloatingContainer(Bar objBar);
        public void Close();
        protected override void OnActivated(EventArgs e);
        protected override void OnClosing(CancelEventArgs e);
        protected override void OnDeactivate(EventArgs e);
        public void RefreshRegion(Size sz);
        protected override void WndProc(ref Message m);
    }
}

