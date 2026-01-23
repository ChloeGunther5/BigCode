namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    public struct TaskDialogInfo
    {
        private string _Title;
        private string _Header;
        private string _Text;
        private eTaskDialogButton _DialogButtons;
        private eTaskDialogBackgroundColor _DialogColor;
        private Command[] _RadioButtons;
        private Command[] _Buttons;
        private string _FooterText;
        private Command _CheckBoxCommand;
        private eTaskDialogIcon _TaskDialogIcon;
        private Image _FooterImage;
        private bool _TopMost;
        private eTaskDialogButton _DefaultButton;
        public TaskDialogInfo(string title, eTaskDialogIcon taskDialogIcon, string header, string text, eTaskDialogButton dialogButtons, eTaskDialogBackgroundColor dialogColor, Command[] radioButtons, Command[] buttons, Command checkBoxCommand, string footerText, Image footerImage);
        public TaskDialogInfo(string title, eTaskDialogIcon taskDialogIcon, string header, string text, eTaskDialogButton dialogButtons, eTaskDialogBackgroundColor dialogColor, Command[] radioButtons, Command[] buttons, Command checkBoxCommand, string footerText, Image footerImage, bool topMost);
        public TaskDialogInfo(string title, eTaskDialogIcon taskDialogIcon, string header, string text, eTaskDialogButton dialogButtons, eTaskDialogBackgroundColor dialogColor);
        public TaskDialogInfo(string title, eTaskDialogIcon taskDialogIcon, string header, string text, eTaskDialogButton dialogButtons);
        public TaskDialogInfo(string title, eTaskDialogIcon taskDialogIcon, string header, string text, eTaskDialogButton dialogButtons, eTaskDialogButton defaultButton);
        public string Title { get; set; }
        public string Header { get; set; }
        public string Text { get; set; }
        public eTaskDialogButton DialogButtons { get; set; }
        public eTaskDialogBackgroundColor DialogColor { get; set; }
        public Command[] RadioButtons { get; set; }
        public Command[] Buttons { get; set; }
        public string FooterText { get; set; }
        public Command CheckBoxCommand { get; set; }
        public eTaskDialogIcon TaskDialogIcon { get; set; }
        public Image FooterImage { get; set; }
        public bool TopMost { get; set; }
        public eTaskDialogButton DefaultButton { get; set; }
    }
}

