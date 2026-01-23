namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class TabMenuCloseEventArgs : EventArgs
    {
        private ButtonItem _TabMenu;

        public TabMenuCloseEventArgs(ButtonItem tabMenu);

        public ButtonItem TabMenu { get; }
    }
}

