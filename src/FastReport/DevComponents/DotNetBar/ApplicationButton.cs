namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ApplicationButtonDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false), DefaultEvent("Click"), DesignTimeVisible(false)]
    public class ApplicationButton : ButtonItem
    {
        private const string SysBackstageBackButtonName = "sys_backstage_back_button";
        private const string SysBackstagePanelName = "sys_backstage_panel";
        private bool m_ThumbTucked;
        private bool _MenuOverlayPaint;
        private bool _WasMaximized;
        private RibbonTabItem _LastSelectedRibbonTabItem;
        private bool _BackstageTabEnabled = true;
        private SuperTabControl _BackstageTab;

        private void BackButtonClick(object sender, EventArgs e)
        {
            this.Expanded = false;
        }

        internal void BackstageMnemonicProcessed(char charCode)
        {
        }

        private void BackstageTabHandleCreated(object sender, EventArgs e)
        {
            this._BackstageTab.HandleCreated -= new EventHandler(this.BackstageTabHandleCreated);
            BarUtilities.InvokeDelayed(() => this.UpdateBackstageTabSizeAndRegion(), 50);
        }

        private void BackstageTabLeave(object sender, EventArgs e)
        {
            if (this.Expanded)
            {
                this.Expanded = false;
            }
        }

        private void BackstageTabResized(object sender, EventArgs e)
        {
            if (StyleManager.IsMetro(this.EffectiveStyle))
            {
                Form parent = this._BackstageTab.Parent as Form;
                if ((parent != null) && (parent.WindowState == FormWindowState.Maximized))
                {
                    this._WasMaximized = true;
                }
                else if (this._WasMaximized)
                {
                    this._WasMaximized = false;
                    this.UpdateBackstageTabSize();
                    return;
                }
            }
            this.UpdateBackstageTabMetroRegion();
        }

        public override void ContainerLostFocus(bool appLostFocus)
        {
            if (!this._BackstageTabEnabled || ((this._BackstageTab == null) || (!this.DesignMode || (!this.Expanded || !appLostFocus))))
            {
                base.ContainerLostFocus(appLostFocus);
            }
        }

        private void CreateBackstageBackButton()
        {
            if (!this._BackstageTab.Tabs.Contains("sys_backstage_back_button"))
            {
                ButtonItem item = new ButtonItem("sys_backstage_back_button") {
                    ColorTable = eButtonColor.BlueOrb,
                    Symbol = "",
                    Shape = new EllipticalShapeDescriptor()
                };
                item.Click += new EventHandler(this.BackButtonClick);
                item.FixedSize = new Size(0x23, 0x23);
                item.Margin = new FastReport.DevComponents.DotNetBar.Padding(10, 0, 15, 15);
                item.SetSystemItem(true);
                this._BackstageTab.Tabs.Insert(0, item);
                item.SetDesignMode(false);
                Panel panel = new Panel {
                    Dock = DockStyle.Top,
                    Name = "sys_backstage_panel"
                };
                this._BackstageTab.Controls.Add(panel);
                panel.BringToFront();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (this._BackstageTab != null)
            {
                this._BackstageTab.Leave -= new EventHandler(this.BackstageTabLeave);
            }
            base.Dispose(disposing);
        }

        private void OnBackstageTabChanged(SuperTabControl oldValue, SuperTabControl newValue)
        {
            if (oldValue != null)
            {
                oldValue.Leave -= new EventHandler(this.BackstageTabLeave);
                if (oldValue.TabStrip != null)
                {
                    oldValue.TabStrip.ApplicationButton = null;
                }
            }
            if (this.Expanded)
            {
                this.Expanded = false;
            }
            if (newValue != null)
            {
                newValue.Visible = false;
                newValue.Leave += new EventHandler(this.BackstageTabLeave);
                if (newValue.TabStrip != null)
                {
                    newValue.TabStrip.ApplicationButton = this;
                }
            }
        }

        protected override void OnCommandChanged()
        {
        }

        protected internal override void OnExpandChange()
        {
            this.m_ThumbTucked = false;
            if ((!this.DesignMode && this.Expanded) && ((base.PopupLocation.IsEmpty && ((this.PopupSide == ePopupSide.Default) && ((this.Parent is CaptionItemContainer) || (this.Parent is RibbonTabItemContainer)))) && ((this.SubItems.Count > 0) && ((this.SubItems[0] is ItemContainer) && (((ItemContainer) this.SubItems[0]).BackgroundStyle.Class == ElementStyleClassKeys.RibbonFileMenuContainerKey)))))
            {
                FastReport.DevComponents.DotNetBar.RibbonStrip containerControl = this.ContainerControl as FastReport.DevComponents.DotNetBar.RibbonStrip;
                if (containerControl != null)
                {
                    this.PopupLocation = !(this.Parent is RibbonTabItemContainer) ? new Point(this.IsRightToLeft ? this.Bounds.Right : this.LeftInternal, containerControl.GetItemContainerBounds().Y - 1) : ((this.EffectiveStyle != eDotNetBarStyle.Windows7) ? (!StyleManager.IsMetro(this.EffectiveStyle) ? new Point(this.IsRightToLeft ? this.Bounds.Right : this.LeftInternal, this.TopInternal) : new Point(this.IsRightToLeft ? this.Bounds.Right : (this.LeftInternal - 4), this.TopInternal)) : new Point(this.IsRightToLeft ? this.Bounds.Right : this.LeftInternal, this.TopInternal - 1));
                    base.VerifyPopupScreenPosition = false;
                    this.m_ThumbTucked = true;
                }
            }
            this._WasMaximized = false;
            if ((this._BackstageTab == null) || !this._BackstageTabEnabled)
            {
                base.OnExpandChange();
            }
            else
            {
                PopupManager.CloseAllPopups();
                if (!this.Expanded)
                {
                    this.OnPopupClose(EventArgs.Empty);
                    if (this._LastSelectedRibbonTabItem != null)
                    {
                        if (this.DesignMode)
                        {
                            this._LastSelectedRibbonTabItem.RenderTabState = true;
                        }
                        else
                        {
                            this._LastSelectedRibbonTabItem.Checked = true;
                        }
                        this._LastSelectedRibbonTabItem = null;
                    }
                    if (this.ContainerControl is IKeyTipsControl)
                    {
                        (this.ContainerControl as IKeyTipsControl).ShowKeyTips = this._BackstageTab.TabStrip.ShowKeyTips;
                        this._BackstageTab.TabStrip.ShowKeyTips = false;
                    }
                    this._BackstageTab.Visible = false;
                    FastReport.DevComponents.DotNetBar.RibbonStrip containerControl = this.ContainerControl as FastReport.DevComponents.DotNetBar.RibbonStrip;
                    if (StyleManager.IsMetro(this.EffectiveStyle))
                    {
                        this._BackstageTab.Resize -= new EventHandler(this.BackstageTabResized);
                        if (containerControl != null)
                        {
                            ((RibbonStripContainerItem) containerControl.GetBaseItemContainer()).MetroBackstageOpen = false;
                            containerControl.TabGroupPaintSuspended = false;
                        }
                    }
                    if (containerControl != null)
                    {
                        containerControl.BackstageTabClosed(this._BackstageTab);
                        containerControl.Invalidate();
                    }
                    this.OnPopupFinalized(EventArgs.Empty);
                }
                else
                {
                    PopupOpenEventArgs e = new PopupOpenEventArgs();
                    this.OnPopupOpen(e);
                    if (e.Cancel)
                    {
                        this.Expanded = false;
                        return;
                    }
                    if (!StyleManager.IsMetro(this.EffectiveStyle))
                    {
                        this.RemoveBackstageBackButton();
                    }
                    else
                    {
                        this.CreateBackstageBackButton();
                        if ((this._BackstageTab.Parent is Form) && (((Form) this._BackstageTab.Parent).WindowState == FormWindowState.Maximized))
                        {
                            this._WasMaximized = true;
                        }
                    }
                    this.UpdateBackstageTabSize();
                    if (this.ContainerControl is IKeyTipsControl)
                    {
                        IKeyTipsControl containerControl = this.ContainerControl as IKeyTipsControl;
                        this._BackstageTab.TabStrip.ShowKeyTips = containerControl.ShowKeyTips;
                        containerControl.ShowKeyTips = false;
                    }
                    this.OnPopupShowing(EventArgs.Empty);
                    this._BackstageTab.Visible = true;
                    this._BackstageTab.BringToFront();
                    this._BackstageTab.Focus();
                    if (this._BackstageTab.SelectedPanel != null)
                    {
                        this._BackstageTab.SelectedPanel.BringToFront();
                    }
                    FastReport.DevComponents.DotNetBar.RibbonStrip ribbonStrip = this.RibbonStrip;
                    if (StyleManager.IsMetro(this.EffectiveStyle) && (ribbonStrip != null))
                    {
                        ((RibbonStripContainerItem) ribbonStrip.GetBaseItemContainer()).MetroBackstageOpen = true;
                        ribbonStrip.TabGroupPaintSuspended = true;
                    }
                    if ((ribbonStrip != null) && (ribbonStrip.SelectedRibbonTabItem != null))
                    {
                        this._LastSelectedRibbonTabItem = ribbonStrip.SelectedRibbonTabItem;
                        if (this.DesignMode)
                        {
                            this._LastSelectedRibbonTabItem.RenderTabState = false;
                        }
                        else
                        {
                            this._LastSelectedRibbonTabItem.Checked = false;
                        }
                    }
                }
                this.RaiseExpandChange(EventArgs.Empty);
            }
        }

        internal void OnMenuPaint(ItemPaintArgs pa)
        {
            if (this.m_ThumbTucked)
            {
                Graphics graphics = pa.Graphics;
                FastReport.DevComponents.DotNetBar.RibbonStrip containerControl = this.ContainerControl as FastReport.DevComponents.DotNetBar.RibbonStrip;
                if (containerControl != null)
                {
                    if (this.Parent is RibbonTabItemContainer)
                    {
                        if (pa.RightToLeft)
                        {
                            graphics.TranslateTransform((float) -((this.LeftInternal - pa.ContainerControl.Width) + this.WidthInternal), (float) -this.TopInternal);
                        }
                        else if (this.EffectiveStyle == eDotNetBarStyle.Windows7)
                        {
                            graphics.TranslateTransform((float) -this.LeftInternal, (float) -(this.TopInternal - 1));
                        }
                        else
                        {
                            graphics.TranslateTransform((float) -this.LeftInternal, (float) -this.TopInternal);
                        }
                    }
                    else if (pa.RightToLeft)
                    {
                        graphics.TranslateTransform((float) -((this.LeftInternal - pa.ContainerControl.Width) + this.WidthInternal), (float) -(containerControl.GetItemContainerBounds().Y - 1));
                    }
                    else
                    {
                        graphics.TranslateTransform((float) -this.LeftInternal, (float) -(containerControl.GetItemContainerBounds().Y - 1));
                    }
                    graphics.ResetClip();
                    Control control = pa.ContainerControl;
                    pa.ContainerControl = containerControl;
                    pa.IsOnMenu = false;
                    base.IgnoreAlpha = true;
                    bool glassEnabled = pa.GlassEnabled;
                    pa.GlassEnabled = containerControl.IsGlassEnabled;
                    this._MenuOverlayPaint = true;
                    this.Paint(pa);
                    this._MenuOverlayPaint = false;
                    pa.GlassEnabled = glassEnabled;
                    base.IgnoreAlpha = false;
                    pa.ContainerControl = control;
                    pa.IsOnMenu = true;
                    graphics.ResetTransform();
                }
            }
        }

        protected override void OnStyleChanged()
        {
            if (this.EffectiveStyle == eDotNetBarStyle.Office2010)
            {
                this.ImagePaddingHorizontal = 0;
                this.ImagePaddingVertical = 0;
            }
            else if (this.EffectiveStyle == eDotNetBarStyle.Windows7)
            {
                this.ImagePaddingHorizontal = 0;
                this.ImagePaddingVertical = 0;
            }
            else if (StyleManager.IsMetro(this.EffectiveStyle))
            {
                this.ImagePaddingHorizontal = 0;
                this.ImagePaddingVertical = 1;
            }
            else
            {
                this.ImagePaddingVertical ??= 2;
                this.ImagePaddingHorizontal ??= 2;
            }
            base.OnStyleChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ProcessEscapeKey(Keys keyData)
        {
            if ((keyData != Keys.Escape) || !this.Expanded)
            {
                return false;
            }
            this.Expanded = false;
            return true;
        }

        public override void RecalcSize()
        {
            ButtonItemLayout.LayoutButton(this, true);
            base.m_NeedRecalcSize = false;
        }

        public override unsafe void Refresh()
        {
            if (StyleManager.IsMetro(this.EffectiveStyle))
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    RibbonForm form = containerControl.FindForm() as RibbonForm;
                    if (form != null)
                    {
                        Rectangle bounds = this.Bounds;
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.Height++;
                        Rectangle* rectanglePtr2 = &bounds;
                        rectanglePtr2.Width++;
                        bounds.Inflate(1, 1);
                        form.Invalidate(bounds, true);
                    }
                }
            }
            base.Refresh();
        }

        private void RemoveBackstageBackButton()
        {
            if (this._BackstageTab.Tabs.Contains("sys_backstage_back_button"))
            {
                this._BackstageTab.Tabs.Remove("sys_backstage_back_button");
                Panel panel = (Panel) this._BackstageTab.Controls["sys_backstage_panel"];
                this._BackstageTab.Controls.Remove(panel);
                panel.Dispose();
            }
        }

        private void UpdateBackstageTabMetroRegion()
        {
            int totalCaptionHeight = 0x1c;
            FastReport.DevComponents.DotNetBar.RibbonStrip ribbonStrip = this.RibbonStrip;
            if (ribbonStrip != null)
            {
                totalCaptionHeight = ribbonStrip.GetTotalCaptionHeight();
            }
            this._BackstageTab.Controls["sys_backstage_panel"].Height = totalCaptionHeight;
            Rectangle clientRectangle = this._BackstageTab.ClientRectangle;
            GraphicsPath path = new GraphicsPath();
            path.AddLine(0, 0, this._BackstageTab.TabStrip.Width, 0);
            path.AddLine(this._BackstageTab.TabStrip.Width, 0, this._BackstageTab.TabStrip.Width, totalCaptionHeight);
            path.AddLine(this._BackstageTab.TabStrip.Width, totalCaptionHeight, clientRectangle.Width, totalCaptionHeight);
            path.AddLine(clientRectangle.Width, clientRectangle.Height, 0, clientRectangle.Height);
            path.CloseAllFigures();
            Region region = new Region(path);
            this._BackstageTab.Region = region;
            path.Dispose();
        }

        private unsafe void UpdateBackstageTabSize()
        {
            if (this._BackstageTab != null)
            {
                Control parent = this._BackstageTab.Parent;
                if (parent == null)
                {
                    throw new InvalidOperationException("BackstageTab control does not have a parent");
                }
                Rectangle clientRectangle = parent.ClientRectangle;
                FastReport.DevComponents.DotNetBar.RibbonStrip ribbonStrip = this.RibbonStrip;
                if (ribbonStrip != null)
                {
                    if (!StyleManager.IsMetro(this.EffectiveStyle))
                    {
                        Point point = parent.PointToClient(ribbonStrip.PointToScreen(this.Bounds.Location));
                        Point* pointPtr1 = &point;
                        pointPtr1.Y += this.Bounds.Height;
                        clientRectangle = new Rectangle(point.X, point.Y, parent.ClientRectangle.Width, parent.ClientRectangle.Height - point.Y);
                        RibbonForm form2 = parent as RibbonForm;
                        if ((form2 != null) && !form2.IsGlassEnabled)
                        {
                            Rectangle* rectanglePtr5 = &clientRectangle;
                            rectanglePtr5.Width -= form2.BorderSize * 2;
                            Rectangle* rectanglePtr6 = &clientRectangle;
                            rectanglePtr6.Height -= form2.BorderSize;
                        }
                    }
                    else
                    {
                        clientRectangle = new Rectangle(1, 1, parent.Width - 2, parent.Height - 2);
                        Form form = parent as Form;
                        if ((form != null) && (form.WindowState == FormWindowState.Maximized))
                        {
                            if (!(form is RibbonForm))
                            {
                                Rectangle* rectanglePtr3 = &clientRectangle;
                                rectanglePtr3.Width -= SystemInformation.FrameBorderSize.Width;
                                Rectangle* rectanglePtr4 = &clientRectangle;
                                rectanglePtr4.Height -= SystemInformation.FrameBorderSize.Height;
                            }
                            else
                            {
                                NonClientInfo nonClientInfo = ((RibbonForm) form).GetNonClientInfo();
                                Rectangle* rectanglePtr1 = &clientRectangle;
                                rectanglePtr1.Width -= nonClientInfo.LeftBorder;
                                Rectangle* rectanglePtr2 = &clientRectangle;
                                rectanglePtr2.Height -= nonClientInfo.BottomBorder;
                            }
                        }
                    }
                }
                this._BackstageTab.Bounds = clientRectangle;
                if (!StyleManager.IsMetro(this.EffectiveStyle))
                {
                    if (this._BackstageTab.Region != null)
                    {
                        this._BackstageTab.Region = null;
                    }
                }
                else
                {
                    this._BackstageTab.Resize += new EventHandler(this.BackstageTabResized);
                    if (this._BackstageTab.IsHandleCreated)
                    {
                        this.UpdateBackstageTabSizeAndRegion();
                    }
                    else
                    {
                        this._BackstageTab.HandleCreated += new EventHandler(this.BackstageTabHandleCreated);
                    }
                }
                this._BackstageTab.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            }
        }

        private void UpdateBackstageTabSizeAndRegion()
        {
            this._BackstageTab.RecalcLayout();
            this.UpdateBackstageTabMetroRegion();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.Expanded;
            set
            {
                if (base.Expanded != value)
                {
                    if (!value)
                    {
                        FastReport.DevComponents.DotNetBar.RibbonStrip containerControl = this.ContainerControl as FastReport.DevComponents.DotNetBar.RibbonStrip;
                        if ((containerControl != null) && containerControl.MouseDownOnCaption)
                        {
                            return;
                        }
                    }
                    base.Expanded = value;
                }
            }
        }

        internal override bool PopupPositionAdjusted
        {
            get => 
                base.PopupPositionAdjusted;
            set
            {
                base.PopupPositionAdjusted = value;
                if (base.PopupPositionAdjusted && this.m_ThumbTucked)
                {
                    this.m_ThumbTucked = false;
                }
            }
        }

        protected override bool IsRightHanded =>
            false;

        internal bool IsMenuOverlayPaint =>
            this._MenuOverlayPaint;

        protected override bool IsPulseEnabed =>
            (((this.EffectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this.EffectiveStyle)) || !WinApi.IsGlassEnabled) && base.IsPulseEnabed;

        private FastReport.DevComponents.DotNetBar.RibbonStrip RibbonStrip =>
            this.ContainerControl as FastReport.DevComponents.DotNetBar.RibbonStrip;

        [Description("Indicates whether control set on BackstageTab property is used on application menu popup."), Category("Behavior"), DefaultValue(true)]
        public bool BackstageTabEnabled
        {
            get => 
                this._BackstageTabEnabled;
            set
            {
                this.Expanded = false;
                this._BackstageTabEnabled = value;
            }
        }

        [DefaultValue((string) null), Description("Indicates backstage tab that is displayed instead of popup menu."), Category("Behavior")]
        public SuperTabControl BackstageTab
        {
            get => 
                this._BackstageTab;
            set
            {
                SuperTabControl oldValue = this._BackstageTab;
                this._BackstageTab = value;
                this.OnBackstageTabChanged(oldValue, value);
            }
        }

        protected override bool CanShowPopup =>
            (this.ShowSubItems || this.ShouldAutoExpandOnClick) ? ((this.SubItems.Count > 0) || ((this.PopupType == ePopupType.Container) || ((this.BackstageTab != null) && this.BackstageTabEnabled))) : false;
    }
}

