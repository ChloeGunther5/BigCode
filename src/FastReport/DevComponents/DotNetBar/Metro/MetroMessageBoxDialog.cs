namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class MetroMessageBoxDialog : MetroForm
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

        public MetroMessageBoxDialog();
        private void Button1_Click(object sender, EventArgs e);
        private void Button2_Click(object sender, EventArgs e);
        private void Button3_Click(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private static string GetLocalizedText(MetroMessageBoxDialog.SystemStrings sysString);
        private static string GetString(MetroMessageBoxDialog.SystemStrings sysString);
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

        public eDotNetBarStyle Style { get; set; }

        public bool ButtonsDividerVisible { get; set; }

        public Color MessageTextColor { get; set; }

        [Description("Gets or sets whether Text supports and renders text markup."), Category("Behavior"), DefaultValue(true)]
        public bool TextMarkupEnabled { get; set; }

        public bool AntiAlias { get; set; }

        private enum SystemStrings
        {
            public const MetroMessageBoxDialog.SystemStrings OK = MetroMessageBoxDialog.SystemStrings.OK;,
            public const MetroMessageBoxDialog.SystemStrings Cancel = MetroMessageBoxDialog.SystemStrings.Cancel;,
            public const MetroMessageBoxDialog.SystemStrings Abort = MetroMessageBoxDialog.SystemStrings.Abort;,
            public const MetroMessageBoxDialog.SystemStrings Retry = MetroMessageBoxDialog.SystemStrings.Retry;,
            public const MetroMessageBoxDialog.SystemStrings Ignore = MetroMessageBoxDialog.SystemStrings.Ignore;,
            public const MetroMessageBoxDialog.SystemStrings Yes = MetroMessageBoxDialog.SystemStrings.Yes;,
            public const MetroMessageBoxDialog.SystemStrings No = MetroMessageBoxDialog.SystemStrings.No;,
            public const MetroMessageBoxDialog.SystemStrings Close = MetroMessageBoxDialog.SystemStrings.Close;,
            public const MetroMessageBoxDialog.SystemStrings Help = MetroMessageBoxDialog.SystemStrings.Help;,
            public const MetroMessageBoxDialog.SystemStrings TryAgain = MetroMessageBoxDialog.SystemStrings.TryAgain;,
            public const MetroMessageBoxDialog.SystemStrings Continue = MetroMessageBoxDialog.SystemStrings.Continue;
        }
    }
}

