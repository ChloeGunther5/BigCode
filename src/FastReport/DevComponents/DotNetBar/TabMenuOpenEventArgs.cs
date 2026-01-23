namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class TabMenuOpenEventArgs : CancelEventArgs
    {
        private ButtonItem _TabMenu;

        public TabMenuOpenEventArgs(ButtonItem tabMenu);

        public ButtonItem TabMenu { get; }
    }
}

