namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class MessageBoxEx
    {
        private static MarkupLinkClickEventHandler MarkupLinkClick;
        private static bool _UseSystemLocalizedString;
        private static bool _EnableGlass;
        private static bool _AntiAlias;
        private static Color _MessageBoxTextColor;
        private static bool _ButtonsDividerVisible;
        private static FormStartPosition _DefaultStartPosition;
        private static FormStartPosition _OwnerStartPosition;
        private static bool _TextMarkupEnabled;

        public static event MarkupLinkClickEventHandler MarkupLinkClick;

        static MessageBoxEx();
        private static bool GetTopMost(IWin32Window owner);
        internal static void InvokeMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        public static DialogResult Show(string text);
        public static DialogResult Show(string text, string caption);
        public static DialogResult Show(IWin32Window owner, string text);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons);
        public static DialogResult Show(IWin32Window owner, string text, string caption);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, bool topMost);
        private static DialogResult ShowInternal(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, bool topMost);

        public static bool UseSystemLocalizedString { get; set; }

        public static bool EnableGlass { get; set; }

        public static bool AntiAlias { get; set; }

        public static Color MessageBoxTextColor { get; set; }

        public static bool ButtonsDividerVisible { get; set; }

        public static FormStartPosition DefaultStartPosition { get; set; }

        public static FormStartPosition OwnerStartPosition { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Gets or sets whether message box text renders text markup.")]
        public static bool TextMarkupEnabled { get; set; }
    }
}

