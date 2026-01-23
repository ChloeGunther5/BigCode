namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.MetroTabItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class MetroTabItem : ButtonItem
    {
        private MetroTabPanel _Panel;
        private eMetroTabColor _ColorTable;
        private string _CashedColorTableName = "Default";
        private bool _ReducedSize;
        private int _PaddingHorizontal;
        private Rectangle _ImageRenderBounds = Rectangle.Empty;
        private Rectangle _TextRenderBounds = Rectangle.Empty;
        private bool _RenderTabState = true;

        public MetroTabItem()
        {
            this.ButtonStyle = eButtonStyle.ImageAndText;
        }

        private void ChangePanelVisibility()
        {
            if (!this.Checked || (this._Panel == null))
            {
                if (!this.Checked && ((this._Panel != null) && !this._Panel.IsPopupMode))
                {
                    if (this.DesignMode)
                    {
                        TypeDescriptor.GetProperties(this._Panel)["Visible"].SetValue(this._Panel, false);
                    }
                    else
                    {
                        this._Panel.Visible = false;
                        this._Panel.Enabled = false;
                    }
                }
            }
            else if (this.DesignMode)
            {
                this._Panel.Visible ??= true;
                TypeDescriptor.GetProperties(this._Panel)["Visible"].SetValue(this._Panel, true);
                this._Panel.BringToFront();
            }
            else if (!this._Panel.IsDisposed)
            {
                DockStyle dock = this._Panel.Dock;
                this._Panel.Dock = DockStyle.None;
                this._Panel.Location = new Point(-32000, 0x7d00);
                this._Panel.Enabled = true;
                this._Panel.Visible = true;
                this._Panel.BringToFront();
                if (this._Panel.Dock != dock)
                {
                    this._Panel.Dock = dock;
                }
            }
        }

        internal override void DoAccesibleDefaultAction()
        {
            this.Checked = true;
        }

        internal override string GetColorTableName() => 
            (this.CustomColorName != "") ? this.CustomColorName : this._CashedColorTableName;

        private MetroShell GetMetroShell()
        {
            MetroTabStrip containerControl = this.ContainerControl as MetroTabStrip;
            return ((containerControl != null) ? (containerControl.Parent as MetroShell) : null);
        }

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

        protected override void OnCheckedChanged()
        {
            if (this.Checked && (this.Parent != null))
            {
                this.ChangePanelVisibility();
                foreach (BaseItem item in this.Parent.SubItems)
                {
                    if (!ReferenceEquals(item, this))
                    {
                        MetroTabItem component = item as MetroTabItem;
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
                    MetroShell metroShell = this.GetMetroShell();
                    if ((metroShell == null) || metroShell.ValidateChildren())
                    {
                        this.Checked = true;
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
                            MetroTabItem component = item as MetroTabItem;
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

        public override void Paint(ItemPaintArgs p)
        {
            MetroRender.Paint(this, p);
        }

        public override void RecalcSize()
        {
            this._ImageRenderBounds = Rectangle.Empty;
            this._TextRenderBounds = Rectangle.Empty;
            base.RecalcSize();
        }

        public void Select()
        {
            this.Checked = true;
        }

        private void UpdateTabAppearance()
        {
            if (StyleManager.Style == eStyle.OfficeMobile2014)
            {
                base.VerticalPadding = 5;
                base.HorizontalPadding = 0x10 + this._PaddingHorizontal;
            }
            else
            {
                base.VerticalPadding = 1;
                base.HorizontalPadding = 0x10 + this._PaddingHorizontal;
            }
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        internal Rectangle ImageRenderBounds
        {
            get => 
                this._ImageRenderBounds;
            set => 
                this._ImageRenderBounds = value;
        }

        internal Rectangle TextRenderBounds
        {
            get => 
                this._TextRenderBounds;
            set => 
                this._TextRenderBounds = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
            false;

        [Description("Indicates additional padding added around the tab item in pixels."), Browsable(true), DefaultValue(0), Category("Layout")]
        public int PaddingHorizontal
        {
            get => 
                this._PaddingHorizontal;
            set
            {
                this._PaddingHorizontal = value;
                this.UpdateTabAppearance();
            }
        }

        internal bool ReducedSize
        {
            get => 
                this._ReducedSize;
            set => 
                this._ReducedSize = value;
        }

        [Description("Indicates predefined color of item when Office 2007 style is used."), Browsable(true), DefaultValue(0), Category("Appearance")]
        public eMetroTabColor ColorTable
        {
            get => 
                this._ColorTable;
            set
            {
                if (this._ColorTable != value)
                {
                    this._ColorTable = value;
                    this._CashedColorTableName = Enum.GetName(typeof(eMetroTabColor), this._ColorTable);
                    this.Refresh();
                }
            }
        }

        [DefaultValue((string) null), Browsable(false)]
        public MetroTabPanel Panel
        {
            get => 
                this._Panel;
            set
            {
                this._Panel = value;
                this.OnPanelChanged();
            }
        }

        [DefaultValue(""), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false)]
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

        public override bool UseParentSubItemsImageSize =>
            false;

        [Description("Indicates whether the item will auto-collapse (fold) when clicked."), DevCoBrowsable(false), Category("Behavior"), DefaultValue(true), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [Category("Behavior"), DefaultValue(false), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Description("Indicates whether the item will auto-collapse (fold) when clicked.")]
        public override bool AutoExpandOnClick
        {
            get => 
                base.AutoExpandOnClick;
            set => 
                base.AutoExpandOnClick = value;
        }

        [DevCoBrowsable(false), DefaultValue(true), Category("Behavior"), Description("Indicates whether item can be customized by user."), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Appearance"), Description("Indicates whether item is checked or not.")]
        public override bool Checked
        {
            get => 
                base.Checked;
            set => 
                base.Checked = value;
        }

        [Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), DefaultValue(false), Category("Behavior"), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), DevCoBrowsable(false), Category("Behavior"), DefaultValue(600)]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Browsable(false), Description("Indicates whether is item enabled."), DevCoBrowsable(false), DefaultValue(true), Category("Behavior")]
        public override bool Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        [DevCoBrowsable(false), DefaultValue(0), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Appearance"), Description("Indicates item's visiblity when on pop-up menu.")]
        public override eMenuVisibility MenuVisibility
        {
            get => 
                base.MenuVisibility;
            set => 
                base.MenuVisibility = value;
        }

        [DefaultValue(0), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Category("Appearance"), Description("Indicates when menu items are displayed when MenuVisiblity is set to VisibleIfRecentlyUsed and RecentlyUsed is true.")]
        public override ePersonalizedMenus PersonalizedMenus
        {
            get => 
                base.PersonalizedMenus;
            set => 
                base.PersonalizedMenus = value;
        }

        [DefaultValue(1), Description("Indicates Animation type for Popups."), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Behavior")]
        public override ePopupAnimation PopupAnimation
        {
            get => 
                base.PopupAnimation;
            set => 
                base.PopupAnimation = value;
        }

        [DefaultValue((string) null), Description("Indicates the font that will be used on the popup window."), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Appearance")]
        public override Font PopupFont
        {
            get => 
                base.PopupFont;
            set => 
                base.PopupFont = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DefaultValue(0), Description("Indicates whether sub-items are shown on popup Bar or popup menu."), Browsable(false), DevCoBrowsable(false), Category("Appearance")]
        public override ePopupType PopupType
        {
            get => 
                base.PopupType;
            set => 
                base.PopupType = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), Category("Layout"), DefaultValue(200), DevCoBrowsable(false), Description("Specifies the inital width for the Bar that hosts pop-up items. Applies to PopupType.Toolbar only.")]
        public override int PopupWidth
        {
            get => 
                base.PopupWidth;
            set => 
                base.PopupWidth = value;
        }

        [Description("Determines whether sub-items are displayed."), Category("Behavior"), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(true)]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        [Category("Appearance"), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DefaultValue(12), Category("Behavior"), Description("Indicates the width of the expand part of the button item."), Browsable(false), DevCoBrowsable(false)]
        public override int SubItemsExpandWidth
        {
            get => 
                base.SubItemsExpandWidth;
            set => 
                base.SubItemsExpandWidth = value;
        }

        [Browsable(false), Description("Gets or set the alternative Shortcut Text.  This text appears next to the Text instead of any shortcuts"), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Category("Design"), DefaultValue("")]
        public override string AlternateShortCutText
        {
            get => 
                base.AlternateShortCutText;
            set => 
                base.AlternateShortCutText = value;
        }

        [Browsable(false), Description("Indicates whether this item is beginning of the group."), DevCoBrowsable(false), DefaultValue(false), Category("Appearance")]
        public override bool BeginGroup
        {
            get => 
                base.BeginGroup;
            set => 
                base.BeginGroup = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Description("Indicates item category used to group similar items at design-time."), DevCoBrowsable(false), DefaultValue(""), Category("Design"), Browsable(false)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Category("Appearance"), Browsable(false), DevCoBrowsable(false), Description("The foreground color used to display text when mouse is over the item.")]
        public override Color HotForeColor
        {
            get => 
                base.HotForeColor;
            set => 
                base.HotForeColor = value;
        }

        [DevCoBrowsable(false), Browsable(false), Category("Appearance"), Description("Indicates the way item is painting the picture when mouse is over it. Setting the value to Color will render the image in gray-scale when mouse is not over the item."), DefaultValue(0), EditorBrowsable(EditorBrowsableState.Never)]
        public override eHotTrackingStyle HotTrackingStyle
        {
            get => 
                base.HotTrackingStyle;
            set => 
                base.HotTrackingStyle = value;
        }

        [Description("The foreground color used to display text."), EditorBrowsable(EditorBrowsableState.Never), Browsable(false), Category("Appearance"), DevCoBrowsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Description("Determines the style of the button."), DefaultValue(2), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Appearance"), Browsable(false)]
        public override eButtonStyle ButtonStyle
        {
            get => 
                base.ButtonStyle;
            set => 
                base.ButtonStyle = value;
        }
    }
}

