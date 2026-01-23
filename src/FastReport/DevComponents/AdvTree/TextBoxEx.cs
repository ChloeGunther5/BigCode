namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("System.Windows.Forms.Design.ControlDesigner, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
    internal class TextBoxEx : TextBox, ICellEditControl
    {
        private bool m_WordWrap;
        private EventHandler EditComplete;
        private EventHandler CancelEdit;
        private bool _PreventEnterBeep;

        public event EventHandler CancelEdit;

        public event EventHandler EditComplete;

        public TextBoxEx();
        public void BeginEdit();
        public void EndEdit();
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnKeyPress(KeyPressEventArgs e);
        protected override void OnTextChanged(EventArgs e);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        private void ResizeControl();

        public bool EditWordWrap { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Gets or sets whether control prevents Beep sound when Enter key is pressed.")]
        public bool PreventEnterBeep { get; set; }

        public object CurrentValue { get; set; }
    }
}

