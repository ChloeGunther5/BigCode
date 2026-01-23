namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Threading;

    public abstract class BaseRenderer
    {
        private KeyTipsRendererEventHandler RenderKeyTips;
        private RibbonTabGroupRendererEventHandler RenderRibbonTabGroup;
        private ItemContainerRendererEventHandler RenderItemContainer;
        private ItemContainerSeparatorRendererEventHandler RenderItemContainerSeparator;
        private ButtonItemRendererEventHandler RenderButtonItem;
        private RibbonTabItemRendererEventHandler RenderRibbonTabItem;
        private ToolbarRendererEventHandler RenderToolbarBackground;
        private ToolbarRendererEventHandler RenderPopupToolbarBackground;
        private RibbonBarRendererEventHandler RenderRibbonDialogLauncher;
        private RibbonControlRendererEventHandler RenderRibbonControlBackground;
        private RibbonControlRendererEventHandler RenderRibbonFormCaptionText;
        private RibbonControlRendererEventHandler RenderQuickAccessToolbarBackground;
        private ColorItemRendererEventHandler RenderColorItem;
        private SystemCaptionItemRendererEventHandler RenderSystemCaptionItem;
        private MdiSystemItemRendererEventHandler RenderMdiSystemItem;
        private FormCaptionRendererEventHandler RenderFormCaptionBackground;
        private QatOverflowItemRendererEventHandler RenderQatOverflowItem;
        private QatCustomizeItemRendererEventHandler RenderQatCustomizeItem;
        private CheckBoxItemRendererEventHandler RenderCheckBoxItem;
        private ProgressBarItemRendererEventHandler RenderProgressBarItem;
        private NavPaneRendererEventHandler RenderNavPaneButtonBackground;
        private SliderItemRendererEventHandler RenderSliderItem;
        private RangeSliderItemRendererEventHandler RenderRangeSliderItem;
        private SideBarRendererEventHandler RenderSideBar;
        private SideBarPanelItemRendererEventHandler RenderSideBarPanelItem;
        private ButtonItemRendererEventHandler RenderCrumbBarItemView;
        private ButtonItemRendererEventHandler RenderCrumbBarOverflowItem;
        private SwitchButtonRendererEventHandler RenderSwitchButton;
        private StepItemRendererEventHandler RenderStepItem;
        private ListBoxItemRendererEventHandler RenderListBoxItem;

        public event ButtonItemRendererEventHandler RenderButtonItem
        {
            add
            {
                ButtonItemRendererEventHandler renderButtonItem = this.RenderButtonItem;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderButtonItem;
                    ButtonItemRendererEventHandler handler3 = comparand + value;
                    renderButtonItem = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderButtonItem, handler3, comparand);
                    if (ReferenceEquals(renderButtonItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ButtonItemRendererEventHandler renderButtonItem = this.RenderButtonItem;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderButtonItem;
                    ButtonItemRendererEventHandler handler3 = comparand - value;
                    renderButtonItem = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderButtonItem, handler3, comparand);
                    if (ReferenceEquals(renderButtonItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CheckBoxItemRendererEventHandler RenderCheckBoxItem
        {
            add
            {
                CheckBoxItemRendererEventHandler renderCheckBoxItem = this.RenderCheckBoxItem;
                while (true)
                {
                    CheckBoxItemRendererEventHandler comparand = renderCheckBoxItem;
                    CheckBoxItemRendererEventHandler handler3 = comparand + value;
                    renderCheckBoxItem = Interlocked.CompareExchange<CheckBoxItemRendererEventHandler>(ref this.RenderCheckBoxItem, handler3, comparand);
                    if (ReferenceEquals(renderCheckBoxItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CheckBoxItemRendererEventHandler renderCheckBoxItem = this.RenderCheckBoxItem;
                while (true)
                {
                    CheckBoxItemRendererEventHandler comparand = renderCheckBoxItem;
                    CheckBoxItemRendererEventHandler handler3 = comparand - value;
                    renderCheckBoxItem = Interlocked.CompareExchange<CheckBoxItemRendererEventHandler>(ref this.RenderCheckBoxItem, handler3, comparand);
                    if (ReferenceEquals(renderCheckBoxItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ColorItemRendererEventHandler RenderColorItem
        {
            add
            {
                ColorItemRendererEventHandler renderColorItem = this.RenderColorItem;
                while (true)
                {
                    ColorItemRendererEventHandler comparand = renderColorItem;
                    ColorItemRendererEventHandler handler3 = comparand + value;
                    renderColorItem = Interlocked.CompareExchange<ColorItemRendererEventHandler>(ref this.RenderColorItem, handler3, comparand);
                    if (ReferenceEquals(renderColorItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ColorItemRendererEventHandler renderColorItem = this.RenderColorItem;
                while (true)
                {
                    ColorItemRendererEventHandler comparand = renderColorItem;
                    ColorItemRendererEventHandler handler3 = comparand - value;
                    renderColorItem = Interlocked.CompareExchange<ColorItemRendererEventHandler>(ref this.RenderColorItem, handler3, comparand);
                    if (ReferenceEquals(renderColorItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ButtonItemRendererEventHandler RenderCrumbBarItemView
        {
            add
            {
                ButtonItemRendererEventHandler renderCrumbBarItemView = this.RenderCrumbBarItemView;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderCrumbBarItemView;
                    ButtonItemRendererEventHandler handler3 = comparand + value;
                    renderCrumbBarItemView = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderCrumbBarItemView, handler3, comparand);
                    if (ReferenceEquals(renderCrumbBarItemView, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ButtonItemRendererEventHandler renderCrumbBarItemView = this.RenderCrumbBarItemView;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderCrumbBarItemView;
                    ButtonItemRendererEventHandler handler3 = comparand - value;
                    renderCrumbBarItemView = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderCrumbBarItemView, handler3, comparand);
                    if (ReferenceEquals(renderCrumbBarItemView, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ButtonItemRendererEventHandler RenderCrumbBarOverflowItem
        {
            add
            {
                ButtonItemRendererEventHandler renderCrumbBarOverflowItem = this.RenderCrumbBarOverflowItem;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderCrumbBarOverflowItem;
                    ButtonItemRendererEventHandler handler3 = comparand + value;
                    renderCrumbBarOverflowItem = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderCrumbBarOverflowItem, handler3, comparand);
                    if (ReferenceEquals(renderCrumbBarOverflowItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ButtonItemRendererEventHandler renderCrumbBarOverflowItem = this.RenderCrumbBarOverflowItem;
                while (true)
                {
                    ButtonItemRendererEventHandler comparand = renderCrumbBarOverflowItem;
                    ButtonItemRendererEventHandler handler3 = comparand - value;
                    renderCrumbBarOverflowItem = Interlocked.CompareExchange<ButtonItemRendererEventHandler>(ref this.RenderCrumbBarOverflowItem, handler3, comparand);
                    if (ReferenceEquals(renderCrumbBarOverflowItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event FormCaptionRendererEventHandler RenderFormCaptionBackground
        {
            add
            {
                FormCaptionRendererEventHandler renderFormCaptionBackground = this.RenderFormCaptionBackground;
                while (true)
                {
                    FormCaptionRendererEventHandler comparand = renderFormCaptionBackground;
                    FormCaptionRendererEventHandler handler3 = comparand + value;
                    renderFormCaptionBackground = Interlocked.CompareExchange<FormCaptionRendererEventHandler>(ref this.RenderFormCaptionBackground, handler3, comparand);
                    if (ReferenceEquals(renderFormCaptionBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                FormCaptionRendererEventHandler renderFormCaptionBackground = this.RenderFormCaptionBackground;
                while (true)
                {
                    FormCaptionRendererEventHandler comparand = renderFormCaptionBackground;
                    FormCaptionRendererEventHandler handler3 = comparand - value;
                    renderFormCaptionBackground = Interlocked.CompareExchange<FormCaptionRendererEventHandler>(ref this.RenderFormCaptionBackground, handler3, comparand);
                    if (ReferenceEquals(renderFormCaptionBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ItemContainerRendererEventHandler RenderItemContainer
        {
            add
            {
                ItemContainerRendererEventHandler renderItemContainer = this.RenderItemContainer;
                while (true)
                {
                    ItemContainerRendererEventHandler comparand = renderItemContainer;
                    ItemContainerRendererEventHandler handler3 = comparand + value;
                    renderItemContainer = Interlocked.CompareExchange<ItemContainerRendererEventHandler>(ref this.RenderItemContainer, handler3, comparand);
                    if (ReferenceEquals(renderItemContainer, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ItemContainerRendererEventHandler renderItemContainer = this.RenderItemContainer;
                while (true)
                {
                    ItemContainerRendererEventHandler comparand = renderItemContainer;
                    ItemContainerRendererEventHandler handler3 = comparand - value;
                    renderItemContainer = Interlocked.CompareExchange<ItemContainerRendererEventHandler>(ref this.RenderItemContainer, handler3, comparand);
                    if (ReferenceEquals(renderItemContainer, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ItemContainerSeparatorRendererEventHandler RenderItemContainerSeparator
        {
            add
            {
                ItemContainerSeparatorRendererEventHandler renderItemContainerSeparator = this.RenderItemContainerSeparator;
                while (true)
                {
                    ItemContainerSeparatorRendererEventHandler comparand = renderItemContainerSeparator;
                    ItemContainerSeparatorRendererEventHandler handler3 = comparand + value;
                    renderItemContainerSeparator = Interlocked.CompareExchange<ItemContainerSeparatorRendererEventHandler>(ref this.RenderItemContainerSeparator, handler3, comparand);
                    if (ReferenceEquals(renderItemContainerSeparator, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ItemContainerSeparatorRendererEventHandler renderItemContainerSeparator = this.RenderItemContainerSeparator;
                while (true)
                {
                    ItemContainerSeparatorRendererEventHandler comparand = renderItemContainerSeparator;
                    ItemContainerSeparatorRendererEventHandler handler3 = comparand - value;
                    renderItemContainerSeparator = Interlocked.CompareExchange<ItemContainerSeparatorRendererEventHandler>(ref this.RenderItemContainerSeparator, handler3, comparand);
                    if (ReferenceEquals(renderItemContainerSeparator, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event KeyTipsRendererEventHandler RenderKeyTips
        {
            add
            {
                KeyTipsRendererEventHandler renderKeyTips = this.RenderKeyTips;
                while (true)
                {
                    KeyTipsRendererEventHandler comparand = renderKeyTips;
                    KeyTipsRendererEventHandler handler3 = comparand + value;
                    renderKeyTips = Interlocked.CompareExchange<KeyTipsRendererEventHandler>(ref this.RenderKeyTips, handler3, comparand);
                    if (ReferenceEquals(renderKeyTips, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                KeyTipsRendererEventHandler renderKeyTips = this.RenderKeyTips;
                while (true)
                {
                    KeyTipsRendererEventHandler comparand = renderKeyTips;
                    KeyTipsRendererEventHandler handler3 = comparand - value;
                    renderKeyTips = Interlocked.CompareExchange<KeyTipsRendererEventHandler>(ref this.RenderKeyTips, handler3, comparand);
                    if (ReferenceEquals(renderKeyTips, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ListBoxItemRendererEventHandler RenderListBoxItem
        {
            add
            {
                ListBoxItemRendererEventHandler renderListBoxItem = this.RenderListBoxItem;
                while (true)
                {
                    ListBoxItemRendererEventHandler comparand = renderListBoxItem;
                    ListBoxItemRendererEventHandler handler3 = comparand + value;
                    renderListBoxItem = Interlocked.CompareExchange<ListBoxItemRendererEventHandler>(ref this.RenderListBoxItem, handler3, comparand);
                    if (ReferenceEquals(renderListBoxItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ListBoxItemRendererEventHandler renderListBoxItem = this.RenderListBoxItem;
                while (true)
                {
                    ListBoxItemRendererEventHandler comparand = renderListBoxItem;
                    ListBoxItemRendererEventHandler handler3 = comparand - value;
                    renderListBoxItem = Interlocked.CompareExchange<ListBoxItemRendererEventHandler>(ref this.RenderListBoxItem, handler3, comparand);
                    if (ReferenceEquals(renderListBoxItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MdiSystemItemRendererEventHandler RenderMdiSystemItem
        {
            add
            {
                MdiSystemItemRendererEventHandler renderMdiSystemItem = this.RenderMdiSystemItem;
                while (true)
                {
                    MdiSystemItemRendererEventHandler comparand = renderMdiSystemItem;
                    MdiSystemItemRendererEventHandler handler3 = comparand + value;
                    renderMdiSystemItem = Interlocked.CompareExchange<MdiSystemItemRendererEventHandler>(ref this.RenderMdiSystemItem, handler3, comparand);
                    if (ReferenceEquals(renderMdiSystemItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MdiSystemItemRendererEventHandler renderMdiSystemItem = this.RenderMdiSystemItem;
                while (true)
                {
                    MdiSystemItemRendererEventHandler comparand = renderMdiSystemItem;
                    MdiSystemItemRendererEventHandler handler3 = comparand - value;
                    renderMdiSystemItem = Interlocked.CompareExchange<MdiSystemItemRendererEventHandler>(ref this.RenderMdiSystemItem, handler3, comparand);
                    if (ReferenceEquals(renderMdiSystemItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NavPaneRendererEventHandler RenderNavPaneButtonBackground
        {
            add
            {
                NavPaneRendererEventHandler renderNavPaneButtonBackground = this.RenderNavPaneButtonBackground;
                while (true)
                {
                    NavPaneRendererEventHandler comparand = renderNavPaneButtonBackground;
                    NavPaneRendererEventHandler handler3 = comparand + value;
                    renderNavPaneButtonBackground = Interlocked.CompareExchange<NavPaneRendererEventHandler>(ref this.RenderNavPaneButtonBackground, handler3, comparand);
                    if (ReferenceEquals(renderNavPaneButtonBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NavPaneRendererEventHandler renderNavPaneButtonBackground = this.RenderNavPaneButtonBackground;
                while (true)
                {
                    NavPaneRendererEventHandler comparand = renderNavPaneButtonBackground;
                    NavPaneRendererEventHandler handler3 = comparand - value;
                    renderNavPaneButtonBackground = Interlocked.CompareExchange<NavPaneRendererEventHandler>(ref this.RenderNavPaneButtonBackground, handler3, comparand);
                    if (ReferenceEquals(renderNavPaneButtonBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ToolbarRendererEventHandler RenderPopupToolbarBackground
        {
            add
            {
                ToolbarRendererEventHandler renderPopupToolbarBackground = this.RenderPopupToolbarBackground;
                while (true)
                {
                    ToolbarRendererEventHandler comparand = renderPopupToolbarBackground;
                    ToolbarRendererEventHandler handler3 = comparand + value;
                    renderPopupToolbarBackground = Interlocked.CompareExchange<ToolbarRendererEventHandler>(ref this.RenderPopupToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderPopupToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ToolbarRendererEventHandler renderPopupToolbarBackground = this.RenderPopupToolbarBackground;
                while (true)
                {
                    ToolbarRendererEventHandler comparand = renderPopupToolbarBackground;
                    ToolbarRendererEventHandler handler3 = comparand - value;
                    renderPopupToolbarBackground = Interlocked.CompareExchange<ToolbarRendererEventHandler>(ref this.RenderPopupToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderPopupToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ProgressBarItemRendererEventHandler RenderProgressBarItem
        {
            add
            {
                ProgressBarItemRendererEventHandler renderProgressBarItem = this.RenderProgressBarItem;
                while (true)
                {
                    ProgressBarItemRendererEventHandler comparand = renderProgressBarItem;
                    ProgressBarItemRendererEventHandler handler3 = comparand + value;
                    renderProgressBarItem = Interlocked.CompareExchange<ProgressBarItemRendererEventHandler>(ref this.RenderProgressBarItem, handler3, comparand);
                    if (ReferenceEquals(renderProgressBarItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ProgressBarItemRendererEventHandler renderProgressBarItem = this.RenderProgressBarItem;
                while (true)
                {
                    ProgressBarItemRendererEventHandler comparand = renderProgressBarItem;
                    ProgressBarItemRendererEventHandler handler3 = comparand - value;
                    renderProgressBarItem = Interlocked.CompareExchange<ProgressBarItemRendererEventHandler>(ref this.RenderProgressBarItem, handler3, comparand);
                    if (ReferenceEquals(renderProgressBarItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event QatCustomizeItemRendererEventHandler RenderQatCustomizeItem
        {
            add
            {
                QatCustomizeItemRendererEventHandler renderQatCustomizeItem = this.RenderQatCustomizeItem;
                while (true)
                {
                    QatCustomizeItemRendererEventHandler comparand = renderQatCustomizeItem;
                    QatCustomizeItemRendererEventHandler handler3 = comparand + value;
                    renderQatCustomizeItem = Interlocked.CompareExchange<QatCustomizeItemRendererEventHandler>(ref this.RenderQatCustomizeItem, handler3, comparand);
                    if (ReferenceEquals(renderQatCustomizeItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                QatCustomizeItemRendererEventHandler renderQatCustomizeItem = this.RenderQatCustomizeItem;
                while (true)
                {
                    QatCustomizeItemRendererEventHandler comparand = renderQatCustomizeItem;
                    QatCustomizeItemRendererEventHandler handler3 = comparand - value;
                    renderQatCustomizeItem = Interlocked.CompareExchange<QatCustomizeItemRendererEventHandler>(ref this.RenderQatCustomizeItem, handler3, comparand);
                    if (ReferenceEquals(renderQatCustomizeItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event QatOverflowItemRendererEventHandler RenderQatOverflowItem
        {
            add
            {
                QatOverflowItemRendererEventHandler renderQatOverflowItem = this.RenderQatOverflowItem;
                while (true)
                {
                    QatOverflowItemRendererEventHandler comparand = renderQatOverflowItem;
                    QatOverflowItemRendererEventHandler handler3 = comparand + value;
                    renderQatOverflowItem = Interlocked.CompareExchange<QatOverflowItemRendererEventHandler>(ref this.RenderQatOverflowItem, handler3, comparand);
                    if (ReferenceEquals(renderQatOverflowItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                QatOverflowItemRendererEventHandler renderQatOverflowItem = this.RenderQatOverflowItem;
                while (true)
                {
                    QatOverflowItemRendererEventHandler comparand = renderQatOverflowItem;
                    QatOverflowItemRendererEventHandler handler3 = comparand - value;
                    renderQatOverflowItem = Interlocked.CompareExchange<QatOverflowItemRendererEventHandler>(ref this.RenderQatOverflowItem, handler3, comparand);
                    if (ReferenceEquals(renderQatOverflowItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonControlRendererEventHandler RenderQuickAccessToolbarBackground
        {
            add
            {
                RibbonControlRendererEventHandler renderQuickAccessToolbarBackground = this.RenderQuickAccessToolbarBackground;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderQuickAccessToolbarBackground;
                    RibbonControlRendererEventHandler handler3 = comparand + value;
                    renderQuickAccessToolbarBackground = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderQuickAccessToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderQuickAccessToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonControlRendererEventHandler renderQuickAccessToolbarBackground = this.RenderQuickAccessToolbarBackground;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderQuickAccessToolbarBackground;
                    RibbonControlRendererEventHandler handler3 = comparand - value;
                    renderQuickAccessToolbarBackground = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderQuickAccessToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderQuickAccessToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RangeSliderItemRendererEventHandler RenderRangeSliderItem
        {
            add
            {
                RangeSliderItemRendererEventHandler renderRangeSliderItem = this.RenderRangeSliderItem;
                while (true)
                {
                    RangeSliderItemRendererEventHandler comparand = renderRangeSliderItem;
                    RangeSliderItemRendererEventHandler handler3 = comparand + value;
                    renderRangeSliderItem = Interlocked.CompareExchange<RangeSliderItemRendererEventHandler>(ref this.RenderRangeSliderItem, handler3, comparand);
                    if (ReferenceEquals(renderRangeSliderItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RangeSliderItemRendererEventHandler renderRangeSliderItem = this.RenderRangeSliderItem;
                while (true)
                {
                    RangeSliderItemRendererEventHandler comparand = renderRangeSliderItem;
                    RangeSliderItemRendererEventHandler handler3 = comparand - value;
                    renderRangeSliderItem = Interlocked.CompareExchange<RangeSliderItemRendererEventHandler>(ref this.RenderRangeSliderItem, handler3, comparand);
                    if (ReferenceEquals(renderRangeSliderItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonControlRendererEventHandler RenderRibbonControlBackground
        {
            add
            {
                RibbonControlRendererEventHandler renderRibbonControlBackground = this.RenderRibbonControlBackground;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderRibbonControlBackground;
                    RibbonControlRendererEventHandler handler3 = comparand + value;
                    renderRibbonControlBackground = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderRibbonControlBackground, handler3, comparand);
                    if (ReferenceEquals(renderRibbonControlBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonControlRendererEventHandler renderRibbonControlBackground = this.RenderRibbonControlBackground;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderRibbonControlBackground;
                    RibbonControlRendererEventHandler handler3 = comparand - value;
                    renderRibbonControlBackground = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderRibbonControlBackground, handler3, comparand);
                    if (ReferenceEquals(renderRibbonControlBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonBarRendererEventHandler RenderRibbonDialogLauncher
        {
            add
            {
                RibbonBarRendererEventHandler renderRibbonDialogLauncher = this.RenderRibbonDialogLauncher;
                while (true)
                {
                    RibbonBarRendererEventHandler comparand = renderRibbonDialogLauncher;
                    RibbonBarRendererEventHandler handler3 = comparand + value;
                    renderRibbonDialogLauncher = Interlocked.CompareExchange<RibbonBarRendererEventHandler>(ref this.RenderRibbonDialogLauncher, handler3, comparand);
                    if (ReferenceEquals(renderRibbonDialogLauncher, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonBarRendererEventHandler renderRibbonDialogLauncher = this.RenderRibbonDialogLauncher;
                while (true)
                {
                    RibbonBarRendererEventHandler comparand = renderRibbonDialogLauncher;
                    RibbonBarRendererEventHandler handler3 = comparand - value;
                    renderRibbonDialogLauncher = Interlocked.CompareExchange<RibbonBarRendererEventHandler>(ref this.RenderRibbonDialogLauncher, handler3, comparand);
                    if (ReferenceEquals(renderRibbonDialogLauncher, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonControlRendererEventHandler RenderRibbonFormCaptionText
        {
            add
            {
                RibbonControlRendererEventHandler renderRibbonFormCaptionText = this.RenderRibbonFormCaptionText;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderRibbonFormCaptionText;
                    RibbonControlRendererEventHandler handler3 = comparand + value;
                    renderRibbonFormCaptionText = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderRibbonFormCaptionText, handler3, comparand);
                    if (ReferenceEquals(renderRibbonFormCaptionText, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonControlRendererEventHandler renderRibbonFormCaptionText = this.RenderRibbonFormCaptionText;
                while (true)
                {
                    RibbonControlRendererEventHandler comparand = renderRibbonFormCaptionText;
                    RibbonControlRendererEventHandler handler3 = comparand - value;
                    renderRibbonFormCaptionText = Interlocked.CompareExchange<RibbonControlRendererEventHandler>(ref this.RenderRibbonFormCaptionText, handler3, comparand);
                    if (ReferenceEquals(renderRibbonFormCaptionText, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonTabGroupRendererEventHandler RenderRibbonTabGroup
        {
            add
            {
                RibbonTabGroupRendererEventHandler renderRibbonTabGroup = this.RenderRibbonTabGroup;
                while (true)
                {
                    RibbonTabGroupRendererEventHandler comparand = renderRibbonTabGroup;
                    RibbonTabGroupRendererEventHandler handler3 = comparand + value;
                    renderRibbonTabGroup = Interlocked.CompareExchange<RibbonTabGroupRendererEventHandler>(ref this.RenderRibbonTabGroup, handler3, comparand);
                    if (ReferenceEquals(renderRibbonTabGroup, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonTabGroupRendererEventHandler renderRibbonTabGroup = this.RenderRibbonTabGroup;
                while (true)
                {
                    RibbonTabGroupRendererEventHandler comparand = renderRibbonTabGroup;
                    RibbonTabGroupRendererEventHandler handler3 = comparand - value;
                    renderRibbonTabGroup = Interlocked.CompareExchange<RibbonTabGroupRendererEventHandler>(ref this.RenderRibbonTabGroup, handler3, comparand);
                    if (ReferenceEquals(renderRibbonTabGroup, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event RibbonTabItemRendererEventHandler RenderRibbonTabItem
        {
            add
            {
                RibbonTabItemRendererEventHandler renderRibbonTabItem = this.RenderRibbonTabItem;
                while (true)
                {
                    RibbonTabItemRendererEventHandler comparand = renderRibbonTabItem;
                    RibbonTabItemRendererEventHandler handler3 = comparand + value;
                    renderRibbonTabItem = Interlocked.CompareExchange<RibbonTabItemRendererEventHandler>(ref this.RenderRibbonTabItem, handler3, comparand);
                    if (ReferenceEquals(renderRibbonTabItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RibbonTabItemRendererEventHandler renderRibbonTabItem = this.RenderRibbonTabItem;
                while (true)
                {
                    RibbonTabItemRendererEventHandler comparand = renderRibbonTabItem;
                    RibbonTabItemRendererEventHandler handler3 = comparand - value;
                    renderRibbonTabItem = Interlocked.CompareExchange<RibbonTabItemRendererEventHandler>(ref this.RenderRibbonTabItem, handler3, comparand);
                    if (ReferenceEquals(renderRibbonTabItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SideBarRendererEventHandler RenderSideBar
        {
            add
            {
                SideBarRendererEventHandler renderSideBar = this.RenderSideBar;
                while (true)
                {
                    SideBarRendererEventHandler comparand = renderSideBar;
                    SideBarRendererEventHandler handler3 = comparand + value;
                    renderSideBar = Interlocked.CompareExchange<SideBarRendererEventHandler>(ref this.RenderSideBar, handler3, comparand);
                    if (ReferenceEquals(renderSideBar, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SideBarRendererEventHandler renderSideBar = this.RenderSideBar;
                while (true)
                {
                    SideBarRendererEventHandler comparand = renderSideBar;
                    SideBarRendererEventHandler handler3 = comparand - value;
                    renderSideBar = Interlocked.CompareExchange<SideBarRendererEventHandler>(ref this.RenderSideBar, handler3, comparand);
                    if (ReferenceEquals(renderSideBar, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SideBarPanelItemRendererEventHandler RenderSideBarPanelItem
        {
            add
            {
                SideBarPanelItemRendererEventHandler renderSideBarPanelItem = this.RenderSideBarPanelItem;
                while (true)
                {
                    SideBarPanelItemRendererEventHandler comparand = renderSideBarPanelItem;
                    SideBarPanelItemRendererEventHandler handler3 = comparand + value;
                    renderSideBarPanelItem = Interlocked.CompareExchange<SideBarPanelItemRendererEventHandler>(ref this.RenderSideBarPanelItem, handler3, comparand);
                    if (ReferenceEquals(renderSideBarPanelItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SideBarPanelItemRendererEventHandler renderSideBarPanelItem = this.RenderSideBarPanelItem;
                while (true)
                {
                    SideBarPanelItemRendererEventHandler comparand = renderSideBarPanelItem;
                    SideBarPanelItemRendererEventHandler handler3 = comparand - value;
                    renderSideBarPanelItem = Interlocked.CompareExchange<SideBarPanelItemRendererEventHandler>(ref this.RenderSideBarPanelItem, handler3, comparand);
                    if (ReferenceEquals(renderSideBarPanelItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SliderItemRendererEventHandler RenderSliderItem
        {
            add
            {
                SliderItemRendererEventHandler renderSliderItem = this.RenderSliderItem;
                while (true)
                {
                    SliderItemRendererEventHandler comparand = renderSliderItem;
                    SliderItemRendererEventHandler handler3 = comparand + value;
                    renderSliderItem = Interlocked.CompareExchange<SliderItemRendererEventHandler>(ref this.RenderSliderItem, handler3, comparand);
                    if (ReferenceEquals(renderSliderItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SliderItemRendererEventHandler renderSliderItem = this.RenderSliderItem;
                while (true)
                {
                    SliderItemRendererEventHandler comparand = renderSliderItem;
                    SliderItemRendererEventHandler handler3 = comparand - value;
                    renderSliderItem = Interlocked.CompareExchange<SliderItemRendererEventHandler>(ref this.RenderSliderItem, handler3, comparand);
                    if (ReferenceEquals(renderSliderItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event StepItemRendererEventHandler RenderStepItem
        {
            add
            {
                StepItemRendererEventHandler renderStepItem = this.RenderStepItem;
                while (true)
                {
                    StepItemRendererEventHandler comparand = renderStepItem;
                    StepItemRendererEventHandler handler3 = comparand + value;
                    renderStepItem = Interlocked.CompareExchange<StepItemRendererEventHandler>(ref this.RenderStepItem, handler3, comparand);
                    if (ReferenceEquals(renderStepItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                StepItemRendererEventHandler renderStepItem = this.RenderStepItem;
                while (true)
                {
                    StepItemRendererEventHandler comparand = renderStepItem;
                    StepItemRendererEventHandler handler3 = comparand - value;
                    renderStepItem = Interlocked.CompareExchange<StepItemRendererEventHandler>(ref this.RenderStepItem, handler3, comparand);
                    if (ReferenceEquals(renderStepItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SwitchButtonRendererEventHandler RenderSwitchButton
        {
            add
            {
                SwitchButtonRendererEventHandler renderSwitchButton = this.RenderSwitchButton;
                while (true)
                {
                    SwitchButtonRendererEventHandler comparand = renderSwitchButton;
                    SwitchButtonRendererEventHandler handler3 = comparand + value;
                    renderSwitchButton = Interlocked.CompareExchange<SwitchButtonRendererEventHandler>(ref this.RenderSwitchButton, handler3, comparand);
                    if (ReferenceEquals(renderSwitchButton, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SwitchButtonRendererEventHandler renderSwitchButton = this.RenderSwitchButton;
                while (true)
                {
                    SwitchButtonRendererEventHandler comparand = renderSwitchButton;
                    SwitchButtonRendererEventHandler handler3 = comparand - value;
                    renderSwitchButton = Interlocked.CompareExchange<SwitchButtonRendererEventHandler>(ref this.RenderSwitchButton, handler3, comparand);
                    if (ReferenceEquals(renderSwitchButton, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SystemCaptionItemRendererEventHandler RenderSystemCaptionItem
        {
            add
            {
                SystemCaptionItemRendererEventHandler renderSystemCaptionItem = this.RenderSystemCaptionItem;
                while (true)
                {
                    SystemCaptionItemRendererEventHandler comparand = renderSystemCaptionItem;
                    SystemCaptionItemRendererEventHandler handler3 = comparand + value;
                    renderSystemCaptionItem = Interlocked.CompareExchange<SystemCaptionItemRendererEventHandler>(ref this.RenderSystemCaptionItem, handler3, comparand);
                    if (ReferenceEquals(renderSystemCaptionItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SystemCaptionItemRendererEventHandler renderSystemCaptionItem = this.RenderSystemCaptionItem;
                while (true)
                {
                    SystemCaptionItemRendererEventHandler comparand = renderSystemCaptionItem;
                    SystemCaptionItemRendererEventHandler handler3 = comparand - value;
                    renderSystemCaptionItem = Interlocked.CompareExchange<SystemCaptionItemRendererEventHandler>(ref this.RenderSystemCaptionItem, handler3, comparand);
                    if (ReferenceEquals(renderSystemCaptionItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ToolbarRendererEventHandler RenderToolbarBackground
        {
            add
            {
                ToolbarRendererEventHandler renderToolbarBackground = this.RenderToolbarBackground;
                while (true)
                {
                    ToolbarRendererEventHandler comparand = renderToolbarBackground;
                    ToolbarRendererEventHandler handler3 = comparand + value;
                    renderToolbarBackground = Interlocked.CompareExchange<ToolbarRendererEventHandler>(ref this.RenderToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ToolbarRendererEventHandler renderToolbarBackground = this.RenderToolbarBackground;
                while (true)
                {
                    ToolbarRendererEventHandler comparand = renderToolbarBackground;
                    ToolbarRendererEventHandler handler3 = comparand - value;
                    renderToolbarBackground = Interlocked.CompareExchange<ToolbarRendererEventHandler>(ref this.RenderToolbarBackground, handler3, comparand);
                    if (ReferenceEquals(renderToolbarBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        protected BaseRenderer()
        {
        }

        public virtual void DrawButtonItem(ButtonItemRendererEventArgs e)
        {
            this.OnRenderButtonItem(e);
        }

        public virtual void DrawCheckBoxItem(CheckBoxItemRenderEventArgs e)
        {
            this.OnRenderCheckBoxItem(e);
        }

        public virtual void DrawColorItem(ColorItemRendererEventArgs e)
        {
            this.OnRenderColorItem(e);
        }

        public virtual void DrawCrumbBarItemView(ButtonItemRendererEventArgs e)
        {
            this.OnRenderCrumbBarItemView(e);
        }

        public virtual void DrawCrumbBarOverflowItem(ButtonItemRendererEventArgs e)
        {
            this.OnRenderCrumbBarOverflowItem(e);
        }

        public virtual void DrawFormCaptionBackground(FormCaptionRendererEventArgs e)
        {
            this.OnRenderFormCaptionBackground(e);
        }

        public virtual void DrawItemContainer(ItemContainerRendererEventArgs e)
        {
            this.OnRenderItemContainer(e);
        }

        public virtual void DrawItemContainerSeparator(ItemContainerSeparatorRendererEventArgs e)
        {
            this.OnRenderItemContainerSeparator(e);
        }

        public virtual void DrawKeyTips(KeyTipsRendererEventArgs e)
        {
            this.OnRenderKeyTips(e);
        }

        public virtual void DrawListBoxItem(ListBoxItemRendererEventArgs e)
        {
            this.OnRenderListBoxItem(e);
        }

        public virtual void DrawMdiSystemItem(MdiSystemItemRendererEventArgs e)
        {
            this.OnRenderMdiSystemItem(e);
        }

        public virtual void DrawNavPaneButtonBackground(NavPaneRenderEventArgs e)
        {
            this.OnRenderNavPaneButtonBackground(e);
        }

        public virtual void DrawPopupToolbarBackground(ToolbarRendererEventArgs e)
        {
            this.OnRenderPopupToolbarBackground(e);
        }

        public virtual void DrawProgressBarItem(ProgressBarItemRenderEventArgs e)
        {
            this.OnRenderProgressBarItem(e);
        }

        public virtual void DrawQatCustomizeItem(QatCustomizeItemRendererEventArgs e)
        {
            this.OnRenderQatCustomizeItem(e);
        }

        public virtual void DrawQatOverflowItem(QatOverflowItemRendererEventArgs e)
        {
            this.OnRenderQatOverflowItem(e);
        }

        public virtual void DrawQuickAccessToolbarBackground(RibbonControlRendererEventArgs e)
        {
            this.OnRenderQuickAccessToolbarBackground(e);
        }

        public virtual void DrawRangeSliderItem(RangeSliderItemRendererEventArgs e)
        {
            this.OnRenderRangeSliderItem(e);
        }

        public virtual void DrawRibbonControlBackground(RibbonControlRendererEventArgs e)
        {
            this.OnRenderRibbonControlBackground(e);
        }

        public virtual void DrawRibbonDialogLauncher(RibbonBarRendererEventArgs e)
        {
            this.OnRenderRibbonDialogLauncher(e);
        }

        public virtual void DrawRibbonFormCaptionText(RibbonControlRendererEventArgs e)
        {
            this.OnRenderRibbonFormCaptionText(e);
        }

        public virtual void DrawRibbonTabGroup(RibbonTabGroupRendererEventArgs e)
        {
            this.OnRenderRibbonTabGroup(e);
        }

        public virtual void DrawRibbonTabItem(RibbonTabItemRendererEventArgs e)
        {
            this.OnRenderRibbonTabItem(e);
        }

        public virtual void DrawSideBar(SideBarRendererEventArgs e)
        {
            this.OnRenderSideBar(e);
        }

        public virtual void DrawSideBarPanelItem(SideBarPanelItemRendererEventArgs e)
        {
            this.OnRenderSideBarPanelItem(e);
        }

        public virtual void DrawSliderItem(SliderItemRendererEventArgs e)
        {
            this.OnRenderSliderItem(e);
        }

        public virtual void DrawStepItem(StepItemRendererEventArgs e)
        {
            this.OnRenderStepItem(e);
        }

        public virtual void DrawSwitchButton(SwitchButtonRenderEventArgs e)
        {
            this.OnRenderSwitchButton(e);
        }

        public virtual void DrawSystemCaptionItem(SystemCaptionItemRendererEventArgs e)
        {
            this.OnRenderSystemCaptionItem(e);
        }

        public virtual void DrawToolbarBackground(ToolbarRendererEventArgs e)
        {
            this.OnRenderToolbarBackground(e);
        }

        protected virtual void OnRenderButtonItem(ButtonItemRendererEventArgs e)
        {
            if (this.RenderButtonItem != null)
            {
                this.RenderButtonItem(this, e);
            }
        }

        protected virtual void OnRenderCheckBoxItem(CheckBoxItemRenderEventArgs e)
        {
            if (this.RenderCheckBoxItem != null)
            {
                this.RenderCheckBoxItem(this, e);
            }
        }

        protected virtual void OnRenderColorItem(ColorItemRendererEventArgs e)
        {
            if (this.RenderColorItem != null)
            {
                this.RenderColorItem(this, e);
            }
        }

        protected virtual void OnRenderCrumbBarItemView(ButtonItemRendererEventArgs e)
        {
            if (this.RenderCrumbBarItemView != null)
            {
                this.RenderCrumbBarItemView(this, e);
            }
        }

        protected virtual void OnRenderCrumbBarOverflowItem(ButtonItemRendererEventArgs e)
        {
            if (this.RenderCrumbBarOverflowItem != null)
            {
                this.RenderCrumbBarOverflowItem(this, e);
            }
        }

        protected virtual void OnRenderFormCaptionBackground(FormCaptionRendererEventArgs e)
        {
            if (this.RenderFormCaptionBackground != null)
            {
                this.RenderFormCaptionBackground(this, e);
            }
        }

        protected virtual void OnRenderItemContainer(ItemContainerRendererEventArgs e)
        {
            if (this.RenderItemContainer != null)
            {
                this.RenderItemContainer(this, e);
            }
        }

        protected virtual void OnRenderItemContainerSeparator(ItemContainerSeparatorRendererEventArgs e)
        {
            if (this.RenderItemContainerSeparator != null)
            {
                this.RenderItemContainerSeparator(this, e);
            }
        }

        protected virtual void OnRenderKeyTips(KeyTipsRendererEventArgs e)
        {
            if (this.RenderKeyTips != null)
            {
                this.RenderKeyTips(this, e);
            }
        }

        protected virtual void OnRenderListBoxItem(ListBoxItemRendererEventArgs e)
        {
            if (this.RenderListBoxItem != null)
            {
                this.RenderListBoxItem(this, e);
            }
        }

        protected virtual void OnRenderMdiSystemItem(MdiSystemItemRendererEventArgs e)
        {
            if (this.RenderMdiSystemItem != null)
            {
                this.RenderMdiSystemItem(this, e);
            }
        }

        protected virtual void OnRenderNavPaneButtonBackground(NavPaneRenderEventArgs e)
        {
            if (this.RenderNavPaneButtonBackground != null)
            {
                this.RenderNavPaneButtonBackground(this, e);
            }
        }

        protected virtual void OnRenderPopupToolbarBackground(ToolbarRendererEventArgs e)
        {
            if (this.RenderPopupToolbarBackground != null)
            {
                this.RenderPopupToolbarBackground(this, e);
            }
        }

        protected virtual void OnRenderProgressBarItem(ProgressBarItemRenderEventArgs e)
        {
            if (this.RenderProgressBarItem != null)
            {
                this.RenderProgressBarItem(this, e);
            }
        }

        protected virtual void OnRenderQatCustomizeItem(QatCustomizeItemRendererEventArgs e)
        {
            if (this.RenderQatCustomizeItem != null)
            {
                this.RenderQatCustomizeItem(this, e);
            }
        }

        protected virtual void OnRenderQatOverflowItem(QatOverflowItemRendererEventArgs e)
        {
            if (this.RenderQatOverflowItem != null)
            {
                this.RenderQatOverflowItem(this, e);
            }
        }

        protected virtual void OnRenderQuickAccessToolbarBackground(RibbonControlRendererEventArgs e)
        {
            if (this.RenderQuickAccessToolbarBackground != null)
            {
                this.RenderQuickAccessToolbarBackground(this, e);
            }
        }

        protected virtual void OnRenderRangeSliderItem(RangeSliderItemRendererEventArgs e)
        {
            if (this.RenderRangeSliderItem != null)
            {
                this.RenderRangeSliderItem(this, e);
            }
        }

        protected virtual void OnRenderRibbonControlBackground(RibbonControlRendererEventArgs e)
        {
            if (this.RenderRibbonControlBackground != null)
            {
                this.RenderRibbonControlBackground(this, e);
            }
        }

        protected virtual void OnRenderRibbonDialogLauncher(RibbonBarRendererEventArgs e)
        {
            if (this.RenderRibbonDialogLauncher != null)
            {
                this.RenderRibbonDialogLauncher(this, e);
            }
        }

        protected virtual void OnRenderRibbonFormCaptionText(RibbonControlRendererEventArgs e)
        {
            if (this.RenderRibbonFormCaptionText != null)
            {
                this.RenderRibbonFormCaptionText(this, e);
            }
        }

        protected virtual void OnRenderRibbonTabGroup(RibbonTabGroupRendererEventArgs e)
        {
            if (this.RenderRibbonTabGroup != null)
            {
                this.RenderRibbonTabGroup(this, e);
            }
        }

        protected virtual void OnRenderRibbonTabItem(RibbonTabItemRendererEventArgs e)
        {
            if (this.RenderRibbonTabItem != null)
            {
                this.RenderRibbonTabItem(this, e);
            }
        }

        protected virtual void OnRenderSideBar(SideBarRendererEventArgs e)
        {
            if (this.RenderSideBar != null)
            {
                this.RenderSideBar(this, e);
            }
        }

        protected virtual void OnRenderSideBarPanelItem(SideBarPanelItemRendererEventArgs e)
        {
            if (this.RenderSideBarPanelItem != null)
            {
                this.RenderSideBarPanelItem(this, e);
            }
        }

        protected virtual void OnRenderSliderItem(SliderItemRendererEventArgs e)
        {
            if (this.RenderSliderItem != null)
            {
                this.RenderSliderItem(this, e);
            }
        }

        protected virtual void OnRenderStepItem(StepItemRendererEventArgs e)
        {
            if (this.RenderStepItem != null)
            {
                this.RenderStepItem(this, e);
            }
        }

        protected virtual void OnRenderSwitchButton(SwitchButtonRenderEventArgs e)
        {
            if (this.RenderSwitchButton != null)
            {
                this.RenderSwitchButton(this, e);
            }
        }

        protected virtual void OnRenderSystemCaptionItem(SystemCaptionItemRendererEventArgs e)
        {
            if (this.RenderSystemCaptionItem != null)
            {
                this.RenderSystemCaptionItem(this, e);
            }
        }

        protected virtual void OnRenderToolbarBackground(ToolbarRendererEventArgs e)
        {
            if (this.RenderToolbarBackground != null)
            {
                this.RenderToolbarBackground(this, e);
            }
        }
    }
}

