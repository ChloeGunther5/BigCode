namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Windows.Forms;

    internal class FreeTextEntryBox : TextBox
    {
        private bool _HideOnLostFocus;
        private EventHandler RevertValue;
        private EventHandler ApplyValue;
        private EventHandler IncreaseValue;
        private EventHandler DecreaseValue;

        public event EventHandler ApplyValue;

        public event EventHandler DecreaseValue;

        public event EventHandler IncreaseValue;

        public event EventHandler RevertValue;

        public void HideOnLostFocus();
        private void OnApplyValue(EventArgs e);
        protected virtual void OnDecreaseValue(EventArgs e);
        protected virtual void OnIncreaseValue(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLeave(EventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnMouseWheel(MouseEventArgs e);
        private void OnRevertValue(EventArgs e);
    }
}

