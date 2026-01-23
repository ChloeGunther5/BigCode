namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    public class Office2007Renderer : BaseRenderer
    {
        private EventHandler ColorTableChanged;
        private Office2007ColorTable m_ColorTable;

        public event EventHandler ColorTableChanged;

        public Office2007Renderer();
        public override void DrawButtonItem(ButtonItemRendererEventArgs e);
        public override void DrawCheckBoxItem(CheckBoxItemRenderEventArgs e);
        public override void DrawColorItem(ColorItemRendererEventArgs e);
        public override void DrawCrumbBarItemView(ButtonItemRendererEventArgs e);
        public override void DrawCrumbBarOverflowItem(ButtonItemRendererEventArgs e);
        protected virtual void DrawFloatingToolbarBackground(ToolbarRendererEventArgs e);
        public override void DrawFormCaptionBackground(FormCaptionRendererEventArgs e);
        public override void DrawItemContainer(ItemContainerRendererEventArgs e);
        public override void DrawItemContainerSeparator(ItemContainerSeparatorRendererEventArgs e);
        public override void DrawKeyTips(KeyTipsRendererEventArgs e);
        public override void DrawListBoxItem(ListBoxItemRendererEventArgs e);
        public override void DrawMdiSystemItem(MdiSystemItemRendererEventArgs e);
        public override void DrawNavPaneButtonBackground(NavPaneRenderEventArgs e);
        public override void DrawPopupToolbarBackground(ToolbarRendererEventArgs e);
        public override void DrawProgressBarItem(ProgressBarItemRenderEventArgs e);
        public override void DrawQatCustomizeItem(QatCustomizeItemRendererEventArgs e);
        public override void DrawQatOverflowItem(QatOverflowItemRendererEventArgs e);
        public override void DrawQuickAccessToolbarBackground(RibbonControlRendererEventArgs e);
        public override void DrawRangeSliderItem(RangeSliderItemRendererEventArgs e);
        public override void DrawRibbonControlBackground(RibbonControlRendererEventArgs e);
        public override void DrawRibbonDialogLauncher(RibbonBarRendererEventArgs e);
        public override void DrawRibbonFormCaptionText(RibbonControlRendererEventArgs e);
        public override void DrawRibbonTabGroup(RibbonTabGroupRendererEventArgs e);
        public override void DrawRibbonTabItem(RibbonTabItemRendererEventArgs e);
        public override void DrawSideBar(SideBarRendererEventArgs e);
        public override void DrawSideBarPanelItem(SideBarPanelItemRendererEventArgs e);
        public override void DrawSliderItem(SliderItemRendererEventArgs e);
        public override void DrawStepItem(StepItemRendererEventArgs e);
        public override void DrawSwitchButton(SwitchButtonRenderEventArgs e);
        public override void DrawSystemCaptionItem(SystemCaptionItemRendererEventArgs e);
        public override void DrawToolbarBackground(ToolbarRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

