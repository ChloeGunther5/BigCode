namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [DefaultEvent("ValueChanged"), ComVisible(false), ToolboxBitmap(typeof(PageNavigator), "PageNavigator.PageNavigator.ico"), ToolboxItem(true)]
    public class PageNavigator : BaseItemControl
    {
        private PageNavigatorItem _PageNavItem;
        private EventHandler NavigateNextPage;
        private EventHandler NavigateToday;
        private EventHandler NavigatePreviousPage;

        [Description("Occurs when NavigateNextPage button is clicked.")]
        public event EventHandler NavigateNextPage;

        [Description("Occurs when NavigatePreviousPage button is clicked.")]
        public event EventHandler NavigatePreviousPage;

        [Description("Occurs when NavigateToday button is clicked.")]
        public event EventHandler NavigateToday;

        public PageNavigator();
        protected override void Dispose(bool disposing);
        private void HookEvents(bool hook);
        private void OnNavigateNextPage();
        private void OnNavigatePreviousPage();
        private void OnNavigateToday();
        private void PageNavNavigateNextPage(object sender, EventArgs e);
        private void PageNavNavigatePreviousPage(object sender, EventArgs e);
        private void PageNavNavigateToday(object sender, EventArgs e);
        public override void RecalcLayout();

        protected override Size DefaultSize { get; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates control layout orientation.")]
        public eOrientation Orientation { get; set; }

        [DefaultValue(""), Browsable(true), Localizable(true), Category("Appearance"), Description("Indicates tooltip for the PreviousPage button of the control.")]
        public string PreviousPageTooltip { get; set; }

        [Browsable(true), DefaultValue(""), Localizable(true), Category("Appearance"), Description("Indicates tooltip for the TodayPage button of the control.")]
        public string TodayTooltip { get; set; }

        [Localizable(true), Browsable(true), DefaultValue(""), Category("Appearance"), Description("Indicates tooltip for the NextPage button of the control.")]
        public string NextPageTooltip { get; set; }

        [Browsable(false), DefaultValue(9)]
        public override eDotNetBarStyle Style { get; set; }
    }
}

