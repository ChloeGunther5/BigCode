namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.RibbonTabItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false), DesignTimeVisible(false)]
    public class RibbonTabItem : ButtonItem
    {
        private RibbonPanel m_Panel;
        private RibbonTabItemGroup m_Group;
        private eRibbonTabColor m_ColorTable;
        private string m_CashedColorTableName = "Default";
        private bool m_ReducedSize;
        private int m_PaddingHorizontal;
        private bool _RenderTabState = true;
        private DateTime m_LastAutoExpandTime = DateTime.MinValue;

        private void ChangePanelVisibility()
        {
            if (!this.Checked || (this.m_Panel == null))
            {
                if (!this.Checked && ((this.m_Panel != null) && !this.m_Panel.IsPopupMode))
                {
                    if (this.DesignMode)
                    {
                        TypeDescriptor.GetProperties(this.m_Panel)["Visible"].SetValue(this.m_Panel, false);
                    }
                    else
                    {
                        this.m_Panel.Visible = false;
                    }
                }
            }
            else if (this.DesignMode)
            {
                this.m_Panel.Visible ??= true;
                TypeDescriptor.GetProperties(this.m_Panel)["Visible"].SetValue(this.m_Panel, true);
                this.m_Panel.BringToFront();
            }
            else if (!this.m_Panel.IsDisposed)
            {
                this.m_Panel.SuspendLayout();
                this.m_Panel.Visible = true;
                this.m_Panel.ResumeLayout(true);
                this.m_Panel.BringToFront();
            }
        }

        internal override void DoAccesibleDefaultAction()
        {
            this.Checked = true;
        }

        internal override string GetColorTableName() => 
            (this.CustomColorName != "") ? this.CustomColorName : this.m_CashedColorTableName;

        protected override unsafe void Invalidate(Control containerControl)
        {
            Rectangle r = base.m_Rect;
            Rectangle* rectanglePtr1 = &r;
            rectanglePtr1.Width++;
            Rectangle* rectanglePtr2 = &r;
            rectanglePtr2.Height++;
            if (containerControl.InvokeRequired)
            {
                containerControl.BeginInvoke(() => containerControl.Invalidate(r, true));
            }
            else
            {
                containerControl.Invalidate(r, true);
            }
        }

        protected override void InvokeDoubleClick()
        {
            Control containerControl = this.ContainerControl as Control;
            if ((containerControl is RibbonStrip) && (((RibbonStrip) containerControl).AutoExpand && (containerControl.Parent is RibbonControl)))
            {
                ((RibbonControl) containerControl.Parent).RibbonTabItemDoubleClick(this);
                this.m_LastAutoExpandTime = DateTime.Now;
            }
            base.InvokeDoubleClick();
        }

        protected override void OnCheckedChanged()
        {
            if (this.Checked && (this.Parent != null))
            {
                this.ChangePanelVisibility();
                foreach (BaseItem item in this.Parent.SubItems)
                {
                    if (!ReferenceEquals(item, this))
                    {
                        RibbonTabItem component = item as RibbonTabItem;
                        if ((component != null) && component.Checked)
                        {
                            if (this.DesignMode)
                            {
                                TypeDescriptor.GetProperties(component)["Checked"].SetValue(component, false);
                                continue;
                            }
                            component.Checked = false;
                        }
                    }
                }
            }
            this.m_LastAutoExpandTime = DateTime.MinValue;
            if (BarFunctions.IsOffice2007Style(this.EffectiveStyle) && (this.ContainerControl is Control))
            {
                ((Control) this.ContainerControl).Invalidate();
            }
            if (!this.Checked)
            {
                this.ChangePanelVisibility();
            }
            this.InvokeCheckedChanged();
        }

        protected override void OnClick()
        {
            base.OnClick();
            if (!this.Checked)
            {
                if (this.DesignMode)
                {
                    TypeDescriptor.GetProperties(this)["Checked"].SetValue(this, true);
                }
                else
                {
                    this.Checked = true;
                }
            }
            Control containerControl = this.ContainerControl as Control;
            if ((containerControl is RibbonStrip) && (((RibbonStrip) containerControl).AutoExpand && (containerControl.Parent is RibbonControl)))
            {
                RibbonControl parent = (RibbonControl) containerControl.Parent;
                if (!parent.Expanded)
                {
                    TimeSpan span = DateTime.Now.Subtract(this.m_LastAutoExpandTime);
                    if ((this.m_LastAutoExpandTime == DateTime.MinValue) || (Math.Abs(span.TotalMilliseconds) > SystemInformation.DoubleClickTime))
                    {
                        parent.RibbonTabItemClick(this);
                        this.m_LastAutoExpandTime = DateTime.MinValue;
                    }
                }
            }
        }

        private void OnPanelChanged()
        {
            this.ChangePanelVisibility();
        }

        protected override void OnStyleChanged()
        {
            base.OnStyleChanged();
            this.UpdateTabAppearance();
        }

        protected internal override void OnVisibleChanged(bool bVisible)
        {
            base.OnVisibleChanged(bVisible);
            if (!bVisible && this.Checked)
            {
                TypeDescriptor.GetProperties(this)["Checked"].SetValue(this, false);
                if (this.Parent != null)
                {
                    foreach (BaseItem item in this.Parent.SubItems)
                    {
                        if (!ReferenceEquals(item, this) && (item.GetEnabled() && item.Visible))
                        {
                            RibbonTabItem component = item as RibbonTabItem;
                            if (component != null)
                            {
                                TypeDescriptor.GetProperties(component)["Checked"].SetValue(this, true);
                                break;
                            }
                        }
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGroup()
        {
            TypeDescriptor.GetProperties(this)["Group"].SetValue(this, null);
        }

        public void Select()
        {
            this.Checked = true;
        }

        private void UpdateTabAppearance()
        {
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            if (effectiveStyle == eDotNetBarStyle.Office2007)
            {
                base.VerticalPadding = 0;
                base.HorizontalPadding = 12 + this.m_PaddingHorizontal;
            }
            else if ((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle))
            {
                base.VerticalPadding = 1;
                base.HorizontalPadding = 0x10 + this.m_PaddingHorizontal;
            }
            else if (effectiveStyle == eDotNetBarStyle.Windows7)
            {
                base.VerticalPadding = 0;
                base.HorizontalPadding = 0x10 + this.m_PaddingHorizontal;
            }
            else if (effectiveStyle == eDotNetBarStyle.Office2003)
            {
                base.VerticalPadding = -1;
                base.HorizontalPadding = 2 + this.m_PaddingHorizontal;
            }
            else
            {
                base.VerticalPadding = 0;
                base.HorizontalPadding = this.m_PaddingHorizontal;
            }
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool RenderTabState
        {
            get => 
                this._RenderTabState;
            set
            {
                this._RenderTabState = value;
                if (this.ContainerControl is Control)
                {
                    ((Control) this.ContainerControl).Invalidate();
                }
                else
                {
                    this.Refresh();
                }
            }
        }

        protected override bool IsFadeEnabled =>
            (((this.EffectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this.EffectiveStyle)) || !WinApi.IsGlassEnabled) && base.IsFadeEnabled;

        [DefaultValue(0), Description("Indicates additional padding added around the tab item in pixels."), Browsable(true), Category("Layout")]
        public int PaddingHorizontal
        {
            get => 
                this.m_PaddingHorizontal;
            set
            {
                this.m_PaddingHorizontal = value;
                this.UpdateTabAppearance();
            }
        }

        internal bool ReducedSize
        {
            get => 
                this.m_ReducedSize;
            set => 
                this.m_ReducedSize = value;
        }

        [Description("Indicates predefined color of item when Office 2007 style is used."), Browsable(true), DefaultValue(0), Category("Appearance")]
        public eRibbonTabColor ColorTable
        {
            get => 
                this.m_ColorTable;
            set
            {
                if (this.m_ColorTable != value)
                {
                    this.m_ColorTable = value;
                    this.m_CashedColorTableName = Enum.GetName(typeof(eRibbonTabColor), this.m_ColorTable);
                    this.Refresh();
                }
            }
        }

        [Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.RibbonTabItemGroupTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DevCoBrowsable(true), DefaultValue((string) null), Category("Tab Group"), Description("Indicates the group tab belongs to.")]
        public RibbonTabItemGroup Group
        {
            get => 
                this.m_Group;
            set
            {
                this.m_Group = value;
                if (this.DesignMode)
                {
                    ItemControl containerControl = this.ContainerControl as ItemControl;
                    if (containerControl != null)
                    {
                        containerControl.RecalcLayout();
                    }
                }
            }
        }

        [DefaultValue((string) null), Browsable(false)]
        public RibbonPanel Panel
        {
            get => 
                this.m_Panel;
            set
            {
                this.m_Panel = value;
                this.OnPanelChanged();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), DefaultValue("")]
        public override string OptionGroup
        {
            get => 
                base.OptionGroup;
            set => 
                base.OptionGroup = value;
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public override SubItemsCollection SubItems =>
            base.SubItems;

        [DefaultValue(true), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Behavior"), Description("Indicates whether the item will auto-collapse (fold) when clicked.")]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DefaultValue(false), Browsable(false), Description("Indicates whether the item will auto-collapse (fold) when clicked."), DevCoBrowsable(false), Category("Behavior")]
        public override bool AutoExpandOnClick
        {
            get => 
                base.AutoExpandOnClick;
            set => 
                base.AutoExpandOnClick = value;
        }

        [Description("Indicates whether item can be customized by user."), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(true), Category("Behavior")]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [DefaultValue(false), Browsable(false), DevCoBrowsable(false), Category("Appearance"), Description("Indicates whether item is checked or not.")]
        public override bool Checked
        {
            get => 
                base.Checked;
            set => 
                base.Checked = value;
        }

        [Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(false), Category("Behavior"), Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item.")]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(600), Category("Behavior"), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item.")]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(true), Category("Behavior"), Description("Indicates whether is item enabled.")]
        public override bool Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        [Category("Appearance"), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Description("Indicates item's visiblity when on pop-up menu."), DefaultValue(0)]
        public override eMenuVisibility MenuVisibility
        {
            get => 
                base.MenuVisibility;
            set => 
                base.MenuVisibility = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Category("Appearance"), Description("Indicates when menu items are displayed when MenuVisiblity is set to VisibleIfRecentlyUsed and RecentlyUsed is true."), DefaultValue(0)]
        public override ePersonalizedMenus PersonalizedMenus
        {
            get => 
                base.PersonalizedMenus;
            set => 
                base.PersonalizedMenus = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), Category("Behavior"), Description("Indicates Animation type for Popups."), DefaultValue(1)]
        public override ePopupAnimation PopupAnimation
        {
            get => 
                base.PopupAnimation;
            set => 
                base.PopupAnimation = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), DefaultValue((string) null), Category("Appearance"), Description("Indicates the font that will be used on the popup window.")]
        public override Font PopupFont
        {
            get => 
                base.PopupFont;
            set => 
                base.PopupFont = value;
        }

        [DefaultValue(0), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Appearance"), Description("Indicates whether sub-items are shown on popup Bar or popup menu.")]
        public override ePopupType PopupType
        {
            get => 
                base.PopupType;
            set => 
                base.PopupType = value;
        }

        [Category("Layout"), DefaultValue(200), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Description("Specifies the inital width for the Bar that hosts pop-up items. Applies to PopupType.Toolbar only.")]
        public override int PopupWidth
        {
            get => 
                base.PopupWidth;
            set => 
                base.PopupWidth = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), Description("Determines whether sub-items are displayed."), DefaultValue(true), Category("Behavior")]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        [Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(false), Category("Appearance")]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [DevCoBrowsable(false), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Behavior"), Description("Indicates the width of the expand part of the button item."), DefaultValue(12)]
        public override int SubItemsExpandWidth
        {
            get => 
                base.SubItemsExpandWidth;
            set => 
                base.SubItemsExpandWidth = value;
        }

        [Description("Gets or set the alternative Shortcut Text.  This text appears next to the Text instead of any shortcuts"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Category("Design"), DefaultValue("")]
        public override string AlternateShortCutText
        {
            get => 
                base.AlternateShortCutText;
            set => 
                base.AlternateShortCutText = value;
        }

        [DevCoBrowsable(false), Browsable(false), Description("Indicates whether this item is beginning of the group."), DefaultValue(false), Category("Appearance")]
        public override bool BeginGroup
        {
            get => 
                base.BeginGroup;
            set => 
                base.BeginGroup = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false), DefaultValue(""), Category("Design"), Description("Indicates item category used to group similar items at design-time.")]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Description("The foreground color used to display text when mouse is over the item."), Browsable(false), DevCoBrowsable(false), Category("Appearance")]
        public override Color HotForeColor
        {
            get => 
                base.HotForeColor;
            set => 
                base.HotForeColor = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DefaultValue(0), Browsable(false), DevCoBrowsable(false), Category("Appearance"), Description("Indicates the way item is painting the picture when mouse is over it. Setting the value to Color will render the image in gray-scale when mouse is not over the item.")]
        public override eHotTrackingStyle HotTrackingStyle
        {
            get => 
                base.HotTrackingStyle;
            set => 
                base.HotTrackingStyle = value;
        }

        [DevCoBrowsable(false), Description("The foreground color used to display text."), Category("Appearance"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }
    }
}

