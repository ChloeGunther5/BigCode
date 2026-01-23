namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class HTMLHelp
    {
        private const int HH_DISPLAY_TOPIC = 0;
        private const int HH_DISPLAY_TOC = 1;
        private const int HH_DISPLAY_INDEX = 2;
        private const int HH_DISPLAY_SEARCH = 3;
        private const int HH_HELP_CONTEXT = 15;
        public const int WM_CLOSE = 0x10;
        private Control m_ParentWindow;
        private string m_HelpFile;
        private IntPtr m_HtmlHelpWindowHandle;

        public HTMLHelp();
        public HTMLHelp(Control parent, string helpfile);
        public void CloseHelpWindow();
        [DllImport("hhctrl.ocx", EntryPoint="HtmlHelpA", CharSet=CharSet.Ansi, SetLastError=true)]
        private static extern IntPtr HtmlHelp(IntPtr hwnd, string lpHelpFile, int wCommand, int dwData);
        [DllImport("hhctrl.ocx", EntryPoint="HtmlHelp", CharSet=CharSet.Auto, SetLastError=true)]
        private static extern IntPtr HTMLHelpFtsQuery(IntPtr hwnd, string lpHelpFile, int wCommand, ref HTMLHelp.tagHH_FTS_QUERY dwData);
        [DllImport("user32")]
        private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32")]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public void ShowContents();
        public void ShowIndex();
        public void ShowSearch();

        public Control Parent { get; set; }

        public string HelpFile { get; set; }

        [StructLayout(LayoutKind.Sequential)]
        public struct tagHH_FTS_QUERY
        {
            private long cbStruct;
            private long fUniCodeStrings;
            private string pszSearchQuery;
            private long iProximity;
            private long fStemmedSearch;
            private long fTitleOnly;
            private long fExecute;
            private string pszWindow;
        }
    }
}

