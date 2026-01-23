namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class MessageBoxDialog : OfficeForm
    {
        private ButtonX Button1;
        private ButtonX Button2;
        private ButtonX Button3;
        private PictureBox PictureBox1;
        private PanelEx TextPanel;
        private PanelEx ButtonBackgroundPanel;
        private eDotNetBarStyle m_Style;
        private bool m_Button1Visible;
        private bool m_Button2Visible;
        private bool m_Button3Visible;
        private MessageBoxButtons m_Buttons;
        private IContainer components;
        private bool _ButtonsDividerVisible;
        private Color _MessageTextColor;

        public MessageBoxDialog();
        private void Button1_Click(object sender, EventArgs e);
        private void Button2_Click(object sender, EventArgs e);
        private void Button3_Click(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private static string GetLocalizedText(MessageBoxDialog.SystemStrings sysString);
        private static string GetString(MessageBoxDialog.SystemStrings sysString);
        internal static Image GetSystemImage(MessageBoxIcon icon);
        private void InitializeComponent();
        [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        private static extern string MB_GetString(int i);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        private void ResizeDialog();
        private void SetButtonText(MessageBoxButtons buttons);
        private void SetupColors();
        public DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, bool topMost);
        private void TextPanelMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        protected override void WndProc(ref Message m);

        [Category("Behavior"), DefaultValue(true), Description("Gets or sets whether Text supports and renders text markup.")]
        public bool TextMarkupEnabled { get; set; }

        public eDotNetBarStyle Style { get; set; }

        public bool ButtonsDividerVisible { get; set; }

        public Color MessageTextColor { get; set; }

        public bool AntiAlias { get; set; }

        private enum SystemStrings
        {
            public const MessageBoxDialog.SystemStrings OK = MessageBoxDialog.SystemStrings.OK;,
            public const MessageBoxDialog.SystemStrings Cancel = MessageBoxDialog.SystemStrings.Cancel;,
            public const MessageBoxDialog.SystemStrings Abort = MessageBoxDialog.SystemStrings.Abort;,
            public const MessageBoxDialog.SystemStrings Retry = MessageBoxDialog.SystemStrings.Retry;,
            public const MessageBoxDialog.SystemStrings Ignore = MessageBoxDialog.SystemStrings.Ignore;,
            public const MessageBoxDialog.SystemStrings Yes = MessageBoxDialog.SystemStrings.Yes;,
            public const MessageBoxDialog.SystemStrings No = MessageBoxDialog.SystemStrings.No;,
            public const MessageBoxDialog.SystemStrings Close = MessageBoxDialog.SystemStrings.Close;,
            public const MessageBoxDialog.SystemStrings Help = MessageBoxDialog.SystemStrings.Help;,
            public const MessageBoxDialog.SystemStrings TryAgain = MessageBoxDialog.SystemStrings.TryAgain;,
            public const MessageBoxDialog.SystemStrings Continue = MessageBoxDialog.SystemStrings.Continue;
        }
    }
}

