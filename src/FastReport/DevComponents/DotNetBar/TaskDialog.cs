namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public static class TaskDialog
    {
        private static TaskDialogForm _TaskDialogForm;
        private static bool _EnableGlass;
        private static bool _AntiAlias;
        private static MarkupLinkClickEventHandler MarkupLinkClick;

        public static event MarkupLinkClickEventHandler MarkupLinkClick;

        static TaskDialog();
        public static void Close();
        public static void Close(eTaskDialogResult result);
        internal static Image GetImage(eTaskDialogIcon icon);
        internal static void InvokeMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        public static eTaskDialogResult Show(TaskDialogInfo info);
        public static eTaskDialogResult Show(IWin32Window owner, TaskDialogInfo info);
        public static eTaskDialogResult Show(string dialogTitle, string dialogHeader, string dialogText, eTaskDialogButton dialogButtons);
        public static eTaskDialogResult Show(string dialogTitle, eTaskDialogIcon dialogIcon, string dialogHeader, string dialogText, eTaskDialogButton dialogButtons);
        public static eTaskDialogResult Show(string dialogTitle, string dialogHeader, string dialogText, eTaskDialogButton dialogButtons, eTaskDialogBackgroundColor dialogColor);
        public static eTaskDialogResult Show(string dialogTitle, eTaskDialogIcon dialogIcon, string dialogHeader, string dialogText, eTaskDialogButton dialogButtons, eTaskDialogBackgroundColor dialogColor);

        public static bool EnableGlass { get; set; }

        public static bool AntiAlias { get; set; }
    }
}

