namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro.Rendering;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Windows.Forms;

    internal class PainterFactory
    {
        private static Office2003ButtonItemPainter m_Office2003Painter;
        private static Office2007ButtonItemPainter m_Office2007Painter;
        private static MetroButtonItemPainter m_MetroButtonPainter;
        private static Office2003RibbonTabItemPainter m_RibbonTabItemOffice2003Painter;
        private static Office2007ItemContainerPainter m_Office2007ItemContainerPainter;
        private static Office2007BarBackgroundPainter m_Office2007BarBackgroundPainter;
        private static Office2007KeyTipsPainter m_Office2007KeyTipsPainter;
        private static Office2007DialogLauncherPainter m_Office2007RibbonBarPainter;
        private static Office2007RibbonControlPainter m_Office2007RibbonControlPainter;
        private static Office2007RibbonTabItemPainter m_Office2007RibbonTabItemPainter;
        private static Office2007ColorItemPainter m_Office2007ColorItemPainter;
        private static FastReport.DevComponents.DotNetBar.Office2007SystemCaptionItemPainter m_Office2007SystemCaptionItemPainter;
        private static Office2007MdiSystemItemPainter m_Office2007MdiSystemItemPainter;
        private static Office2007FormCaptionPainter m_Office2007FormCaptionPainter;
        private static Office2007RibbonOverflowPainter m_Office2007RibbonOverflowPainter;
        private static Office2007QatOverflowPainter m_Office2007QatOverflowPainter;
        private static Office2007QatCustomizeItemPainter m_Office2007QatCustomizePainter;
        private static Office2007CheckBoxItemPainter m_Office2007CheckBoxItemPainter;
        private static Office2007ProgressBarItemPainter m_Office2007ProgressBarPainter;
        private static Office2007NavigationPanePainter m_Office2007NavPanePainter;
        private static SliderPainter m_SliderPainter;
        private static SideBarPainter m_SideBarPainter;
        private static CrumbBarItemViewPainter m_CrumbBarItemViewPainter;
        private static SwitchButtonPainter m_SwitchButtonPainter;
        private static Office2010NavPaneButtonPainter _Office2010NavPaneButtonPainter;
        private static RangeSliderPainter _RangeSliderPainter;
        private static ButtonItemPainter _Office2010ApplicationButtonPainter;
        private static ButtonItemPainter _MetroAppButtonPainter;
        private static FastReport.DevComponents.DotNetBar.Metro.Rendering.MetroKeyTipsPainter _MetroKeyTipsPainter;
        private static RibbonTabGroupPainter _Office2010RibbonTabGroupPainter;
        private static RibbonTabGroupPainter _Office2007RibbonTabGroupPainter;
        private static RibbonTabGroupPainter _MetroRibbonTabGroupPainter;
        private static SystemCaptionItemPainter _MetroCaptionItemPainter;
        private static FastReport.DevComponents.DotNetBar.Rendering.Office2010SystemCaptionItemPainter _Office2010SystemCaptionItemPainter;
        private static FastReport.DevComponents.DotNetBar.Office2007SystemCaptionItemPainter _Office2007SystemCaptionItemPainter;
        private static MetroSwitchButtonPainter _MetroSwitchPainter;
        private static OfficeStepItemPainter _OfficeStepItemPainter;
        private static OfficeListBoxItemPainter _OfficeListBoxPainter;

        static PainterFactory();
        public static BarBackgroundPainter CreateBarBackgroundPainter(Bar bar);
        public static ButtonItemPainter CreateButtonPainter(ButtonItem button);
        public static Office2007CheckBoxItemPainter CreateCheckBoxItemPainter(CheckBoxItem item);
        public static ColorItemPainter CreateColorItemPainter(ColorItem item);
        public static FormCaptionPainter CreateFormCaptionPainter(Form form);
        public static ItemContainerPainter CreateItemContainerPainter(ItemContainer container);
        public static KeyTipsPainter CreateKeyTipsPainter();
        internal static OfficeListBoxItemPainter CreateListBoxItemPainter(ListBoxItem item);
        public static MdiSystemItemPainter CreateMdiSystemItemPainter(MDISystemItem mdiSystemItem);
        internal static NavigationPanePainter CreateNavigationPanePainter();
        public static ProgressBarItemPainter CreateProgressBarItemPainter(ProgressBarItem progressBarItem);
        public static QatCustomizeItemPainter CreateQatCustomizeItemPainter(QatCustomizeItem qatCustomizeItem);
        public static QatOverflowPainter CreateQatOverflowItemPainter(QatOverflowItem ribbonQatOverflowItem);
        internal static RangeSliderPainter CreateRangeSliderPainter(RangeSliderItem slider);
        public static DialogLauncherPainter CreateRibbonBarPainter(RibbonBar ribbon);
        public static RibbonControlPainter CreateRibbonControlPainter(RibbonControl r);
        public static ButtonItemPainter CreateRibbonOverflowButtonPainter(RibbonOverflowButtonItem button);
        public static RibbonTabGroupPainter CreateRibbonTabGroupPainter(eDotNetBarStyle style);
        public static ButtonItemPainter CreateRibbonTabItemPainter(RibbonTabItem tab);
        internal static SideBarPainter CreateSideBarPainter();
        internal static SliderPainter CreateSliderPainter(SliderItem slider);
        internal static StepItemPainter CreateStepItemPainter(StepItem item);
        internal static SwitchButtonPainter CreateSwitchButtonPainter(SwitchButtonItem item);
        public static SystemCaptionItemPainter CreateSystemCaptionItemPainter(SystemCaptionItem item);
        public static CrumbBarItemViewPainter GetCrumbBarItemViewPainter(ButtonItem button);
        public static void InitFactory();

        public static ButtonItemPainter Office2010ApplicationButtonPainter { get; }

        public static ButtonItemPainter MetroAppButtonPainter { get; }

        private static FastReport.DevComponents.DotNetBar.Metro.Rendering.MetroKeyTipsPainter MetroKeyTipsPainter { get; }

        private static RibbonTabGroupPainter Office2010RibbonTabGroupPainter { get; }

        private static RibbonTabGroupPainter Office2007RibbonTabGroupPainter { get; }

        private static RibbonTabGroupPainter MetroRibbonTabGroupPainter { get; }

        private static SystemCaptionItemPainter MetroCaptionItemPainter { get; }

        private static SystemCaptionItemPainter Office2010SystemCaptionItemPainter { get; }

        private static SystemCaptionItemPainter Office2007SystemCaptionItemPainter { get; }
    }
}

