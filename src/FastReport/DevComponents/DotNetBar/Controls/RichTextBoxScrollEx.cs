namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Windows.Forms;

    internal class RichTextBoxScrollEx : RichTextBox, IScrollBarOverrideSupport
    {
        private EventHandler NonClientSizeChanged;
        private ScrollValueChangedHandler ScrollBarValueChanged;

        public event EventHandler NonClientSizeChanged;

        public event ScrollValueChangedHandler ScrollBarValueChanged;

        protected virtual void OnNonClientSizeChanged(EventArgs e);
        protected virtual void OnScrollBarValueChanged(ScrollValueChangedEventArgs e);
        protected override void WndProc(ref Message m);
    }
}

