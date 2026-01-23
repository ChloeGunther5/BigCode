namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.ComponentModel;

    public class QatCustomizeItem : CustomizeItem
    {
        private const string DefaultTooltipText = "Customize Quick Access Toolbar";
        private const int FIXED_SIZE = 14;

        public QatCustomizeItem()
        {
            this.Tooltip = "Customize Quick Access Toolbar";
        }

        private void AddFrequentCommandToQat(object sender, EventArgs e)
        {
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                CollapseAll(this);
                ribbonControl.RibbonStrip.ClosePopups();
                ButtonItem item = sender as ButtonItem;
                if ((item != null) && ((item.Tag is string) && (item.Tag.ToString().Length > 0)))
                {
                    if (item.Checked)
                    {
                        ribbonControl.RemoveItemFromQuickAccessToolbar(ribbonControl.QuickToolbarItems[item.Tag.ToString()]);
                    }
                    else
                    {
                        ribbonControl.AddItemToQuickAccessToolbar(ribbonControl.QatFrequentCommands[item.Tag.ToString()]);
                    }
                }
            }
        }

        protected override void ClearCustomizeItem()
        {
        }

        public override BaseItem Copy()
        {
            QatCustomizeItem objCopy = new QatCustomizeItem();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        private MetroShell GetMetroTab()
        {
            MetroTabStrip containerControl = this.ContainerControl as MetroTabStrip;
            if (containerControl == null)
            {
                BaseItem parent = this;
                while ((parent != null) && (containerControl == null))
                {
                    parent = parent.Parent;
                    if (parent != null)
                    {
                        containerControl = parent.ContainerControl as MetroTabStrip;
                    }
                }
            }
            MetroShell parent = null;
            if (containerControl != null)
            {
                parent = containerControl.Parent as MetroShell;
            }
            return parent;
        }

        private RibbonControl GetRibbonControl()
        {
            RibbonStrip containerControl = this.ContainerControl as RibbonStrip;
            if (containerControl == null)
            {
                BaseItem parent = this;
                while ((parent != null) && (containerControl == null))
                {
                    parent = parent.Parent;
                    if (parent != null)
                    {
                        if (!(parent.ContainerControl is QatToolbar))
                        {
                            containerControl = parent.ContainerControl as RibbonStrip;
                            continue;
                        }
                        QatToolbar toolbar = parent.ContainerControl as QatToolbar;
                        if (toolbar.Parent is RibbonControl)
                        {
                            containerControl = ((RibbonControl) toolbar.Parent).RibbonStrip;
                            break;
                        }
                    }
                }
            }
            RibbonControl parent = null;
            if (containerControl != null)
            {
                parent = containerControl.Parent as RibbonControl;
            }
            QatToolbar toolbar2 = this.ContainerControl as QatToolbar;
            return (((toolbar2 == null) || !(toolbar2.Parent is RibbonControl)) ? parent : (toolbar2.Parent as RibbonControl));
        }

        protected override string GetTooltipText()
        {
            string localizedString = "";
            using (LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize))
            {
                localizedString = manager.GetLocalizedString(LocalizationKeys.QatCustomizeTooltip);
            }
            if (localizedString == "")
            {
                localizedString = this.Tooltip;
            }
            return localizedString;
        }

        protected override void LoadResources()
        {
        }

        protected override void MouseHoverCustomize()
        {
        }

        protected internal override void OnExpandChange()
        {
            this.PopupSide = ePopupSide.Bottom;
            base.OnExpandChange();
        }

        public override void Paint(ItemPaintArgs p)
        {
            BaseRenderer renderer = p.Renderer;
            if (renderer != null)
            {
                renderer.DrawQatCustomizeItem(new QatCustomizeItemRendererEventArgs(this, p.Graphics));
            }
            else
            {
                QatCustomizeItemPainter painter = PainterFactory.CreateQatCustomizeItemPainter(this);
                if (painter != null)
                {
                    painter.Paint(new QatCustomizeItemRendererEventArgs(this, p.Graphics));
                }
                else
                {
                    base.Paint(p);
                }
            }
        }

        private bool QatContainsItem(MetroShell tab, string itemName) => 
            !tab.QuickToolbarItems.Contains(itemName) ? ((this.Parent is QatOverflowItem) && this.Parent.SubItems.Contains(itemName)) : true;

        private bool QatContainsItem(RibbonControl rc, string itemName) => 
            !rc.QuickToolbarItems.Contains(itemName) ? ((this.Parent is QatOverflowItem) && this.Parent.SubItems.Contains(itemName)) : true;

        private void QatCustomizeItemClick(object sender, EventArgs e)
        {
            if (this.GetRibbonControl() != null)
            {
                this.QatCustomizeItemClickRibbon();
            }
            else if (this.GetMetroTab() != null)
            {
                this.QatCustomizeItemClickMetroTab();
            }
        }

        private void QatCustomizeItemClickMetroTab()
        {
            MetroShell metroTab = this.GetMetroTab();
            CollapseAll(this);
            if (metroTab != null)
            {
                metroTab.MetroTabStrip.ClosePopups();
                metroTab.ShowQatCustomizeDialog();
            }
        }

        private void QatCustomizeItemClickRibbon()
        {
            RibbonControl ribbonControl = this.GetRibbonControl();
            CollapseAll(this);
            if (ribbonControl != null)
            {
                ribbonControl.RibbonStrip.ClosePopups();
                ribbonControl.ShowQatCustomizeDialog();
            }
        }

        private void QuickAccessToolbarChangePlacement(object sender, EventArgs e)
        {
            CollapseAll(this);
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                ribbonControl.RibbonStrip.ClosePopups();
                ribbonControl.QuickAccessToolbarChangePlacement();
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                if (base.m_Orientation == eOrientation.Vertical)
                {
                    base.m_Rect.Height = 14;
                    base.m_Rect.Width = 0x16;
                }
                else
                {
                    base.m_Rect.Width = 14;
                    base.m_Rect.Height = 0x16;
                }
                this.SetCustomTooltip(this.GetTooltipText());
            }
        }

        protected override void SetupCustomizeItem()
        {
            if (this.GetRibbonControl() != null)
            {
                this.SetupRibbonCustomizeItem();
            }
            else if (this.GetMetroTab() != null)
            {
                this.SetupMetroTabCustomizeItem();
            }
        }

        private void SetupMetroTabCustomizeItem()
        {
            this.SubItems.Clear();
            string itemText = "&Customize Quick Access Toolbar...";
            MetroShell metroTab = this.GetMetroTab();
            if (metroTab != null)
            {
                itemText = metroTab.SystemText.QatCustomizeText;
                this.PopupFont = metroTab.Font;
            }
            SubItemsCollection qatFrequentCommands = metroTab.QatFrequentCommands;
            string qatCustomizeMenuLabel = "<b>Customize Quick Access Toolbar</b>";
            if (metroTab != null)
            {
                qatCustomizeMenuLabel = metroTab.SystemText.QatCustomizeMenuLabel;
            }
            LabelItem item = new LabelItem(RibbonControl.SysQatCustomizeLabelName, qatCustomizeMenuLabel) {
                PaddingBottom = 2,
                PaddingTop = 2,
                PaddingLeft = 12,
                BorderSide = FastReport.DevComponents.DotNetBar.eBorderSide.Bottom,
                BorderType = eBorderType.SingleLine,
                CanCustomize = false
            };
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                item.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.QuickAccessToolbar.QatCustomizeMenuLabelBackground;
                item.ForeColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.QuickAccessToolbar.QatCustomizeMenuLabelText;
            }
            this.SubItems.Add(item);
            bool flag = false;
            if (qatFrequentCommands.Count > 0)
            {
                flag = true;
                foreach (BaseItem item2 in qatFrequentCommands)
                {
                    if (item2.Text.Length > 0)
                    {
                        ButtonItem item3 = new ButtonItem(RibbonControl.SysFrequentlyQatNamePart + item2.Name, item2.Text);
                        if (this.QatContainsItem(metroTab, item2.Name))
                        {
                            item3.Checked = true;
                        }
                        item3.CanCustomize = false;
                        this.SubItems.Add(item3);
                        item3.Click += new EventHandler(this.AddFrequentCommandToQat);
                        item3.Tag = item2.Name;
                    }
                }
            }
            ButtonItem item4 = new ButtonItem(RibbonControl.SysQatCustomizeItemName, itemText) {
                BeginGroup = flag,
                CanCustomize = false
            };
            this.SubItems.Add(item4);
            item4.Click += new EventHandler(this.QatCustomizeItemClick);
        }

        private void SetupRibbonCustomizeItem()
        {
            this.SubItems.Clear();
            string itemText = "&Customize Quick Access Toolbar...";
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                itemText = ribbonControl.SystemText.QatCustomizeText;
            }
            SubItemsCollection qatFrequentCommands = ribbonControl.QatFrequentCommands;
            string qatCustomizeMenuLabel = "<b>Customize Quick Access Toolbar</b>";
            if (ribbonControl != null)
            {
                qatCustomizeMenuLabel = ribbonControl.SystemText.QatCustomizeMenuLabel;
            }
            LabelItem item = new LabelItem(RibbonControl.SysQatCustomizeLabelName, qatCustomizeMenuLabel) {
                PaddingBottom = 2,
                PaddingTop = 2,
                PaddingLeft = 12,
                BorderSide = FastReport.DevComponents.DotNetBar.eBorderSide.Bottom,
                BorderType = eBorderType.SingleLine,
                CanCustomize = false
            };
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                item.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.QuickAccessToolbar.QatCustomizeMenuLabelBackground;
                item.ForeColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.QuickAccessToolbar.QatCustomizeMenuLabelText;
            }
            this.SubItems.Add(item);
            bool flag = false;
            if (qatFrequentCommands.Count > 0)
            {
                flag = true;
                foreach (BaseItem item2 in qatFrequentCommands)
                {
                    if (item2.Text.Length > 0)
                    {
                        ButtonItem item3 = new ButtonItem(RibbonControl.SysFrequentlyQatNamePart + item2.Name, item2.Text);
                        if (this.QatContainsItem(ribbonControl, item2.Name))
                        {
                            item3.Checked = true;
                        }
                        item3.CanCustomize = false;
                        this.SubItems.Add(item3);
                        item3.Click += new EventHandler(this.AddFrequentCommandToQat);
                        item3.Tag = item2.Name;
                    }
                }
            }
            ButtonItem item4 = new ButtonItem(RibbonControl.SysQatCustomizeItemName, itemText) {
                BeginGroup = flag,
                CanCustomize = false
            };
            this.SubItems.Add(item4);
            item4.Click += new EventHandler(this.QatCustomizeItemClick);
            if ((ribbonControl != null) && ribbonControl.EnableQatPlacement)
            {
                ButtonItem item5 = new ButtonItem(RibbonControl.SysQatPlaceItemName) {
                    CanCustomize = false,
                    Text = !ribbonControl.QatPositionedBelowRibbon ? ribbonControl.SystemText.QatPlaceBelowRibbonText : ribbonControl.SystemText.QatPlaceAboveRibbonText
                };
                item5.Click += new EventHandler(this.QuickAccessToolbarChangePlacement);
                this.SubItems.Add(item5);
            }
            if (ribbonControl != null)
            {
                ButtonItem item6 = null;
                item6 = !ribbonControl.Expanded ? new ButtonItem(RibbonControl.SysMaximizeRibbon, ribbonControl.SystemText.MaximizeRibbonText) : new ButtonItem(RibbonControl.SysMinimizeRibbon, ribbonControl.SystemText.MinimizeRibbonText);
                item6.CanCustomize = false;
                item6.BeginGroup = true;
                item6.Click += new EventHandler(this.ToggleRibbonExpand);
                this.SubItems.Add(item6);
            }
        }

        private void ToggleRibbonExpand(object sender, EventArgs e)
        {
            CollapseAll(this);
            ButtonItem item = sender as ButtonItem;
            if (item != null)
            {
                RibbonControl ribbonControl = this.GetRibbonControl();
                if (ribbonControl != null)
                {
                    ribbonControl.RibbonStrip.ClosePopups();
                    if (item.Name == RibbonControl.SysMinimizeRibbon)
                    {
                        ribbonControl.Expanded = false;
                    }
                    else if (item.Name == RibbonControl.SysMaximizeRibbon)
                    {
                        ribbonControl.Expanded = true;
                    }
                }
            }
        }

        [Category("Behavior"), EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), Description("Indicates whether Customize menu item is visible."), DefaultValue(true)]
        public override bool CustomizeItemVisible
        {
            get => 
                base.CustomizeItemVisible;
            set => 
                base.CustomizeItemVisible = value;
        }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue("Customize Quick Access Toolbar"), Description("Indicates the text that is displayed when mouse hovers over the item."), Localizable(true)]
        public override string Tooltip
        {
            get => 
                base.Tooltip;
            set => 
                base.Tooltip = value;
        }
    }
}

