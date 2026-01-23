namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(false), DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleBaseItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class ControlContainerItem : ImageItem, IPersonalizedMenuItem
    {
        private EventHandler ContainerLoadControl;
        private ControlContainerSerializationEventHandler ContainerControlSerialize;
        private ControlContainerSerializationEventHandler ContainerControlDeserialize;
        private eMenuVisibility m_MenuVisibility;
        private bool m_RecentlyUsed;
        private System.Windows.Forms.Control m_Control;
        private bool m_MouseOver;
        private bool m_AllowItemResize;
        private bool m_CustomizeChangedExecuting;

        public event ControlContainerSerializationEventHandler ContainerControlDeserialize
        {
            add
            {
                ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ControlContainerSerializationEventHandler ContainerControlSerialize
        {
            add
            {
                ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
                    if (ReferenceEquals(containerControlSerialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
                    if (ReferenceEquals(containerControlSerialize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ContainerLoadControl
        {
            add
            {
                EventHandler containerLoadControl = this.ContainerLoadControl;
                while (true)
                {
                    EventHandler comparand = containerLoadControl;
                    EventHandler handler3 = comparand + value;
                    containerLoadControl = Interlocked.CompareExchange<EventHandler>(ref this.ContainerLoadControl, handler3, comparand);
                    if (ReferenceEquals(containerLoadControl, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler containerLoadControl = this.ContainerLoadControl;
                while (true)
                {
                    EventHandler comparand = containerLoadControl;
                    EventHandler handler3 = comparand - value;
                    containerLoadControl = Interlocked.CompareExchange<EventHandler>(ref this.ContainerLoadControl, handler3, comparand);
                    if (ReferenceEquals(containerLoadControl, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ControlContainerItem() : this("", "")
        {
        }

        public ControlContainerItem(string sName) : this(sName, "")
        {
        }

        public ControlContainerItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_AllowItemResize = true;
            base.m_SupportedOrientation = eSupportedOrientation.Horizontal;
        }

        public override BaseItem Copy()
        {
            ControlContainerItem objCopy = new ControlContainerItem(this.Name) {
                AllowItemResize = this.AllowItemResize
            };
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            ControlContainerItem objCopy = copy as ControlContainerItem;
            base.CopyToItem(objCopy);
            objCopy.ContainerLoadControl = this.ContainerLoadControl;
            objCopy.InitControl();
        }

        private void CustomizeChanged()
        {
            if ((this.m_Control != null) && !this.m_CustomizeChangedExecuting)
            {
                this.m_CustomizeChangedExecuting = true;
                try
                {
                    this.m_Control.Visible = (!base.IsOnCustomizeMenu && (!base.IsOnCustomizeDialog && !this.GetDesignMode())) && this.Displayed;
                }
                finally
                {
                    this.m_CustomizeChangedExecuting = false;
                }
            }
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            this.m_AllowItemResize = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("AllowResize"));
            this.InitControl();
            if (this.ContainerControlDeserialize != null)
            {
                this.ContainerControlDeserialize(this, new ControlContainerSerializationEventArgs(itemXmlElement));
            }
            IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeContainerControlDeserialize(this, new ControlContainerSerializationEventArgs(itemXmlElement));
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_Control != null)
            {
                this.m_Control.Enter -= new EventHandler(this.HostedControlEnter);
                this.m_Control.GotFocus -= new EventHandler(this.HostedControlGotFocus);
                this.m_Control.Resize -= new EventHandler(this.HostedControlResized);
                this.m_Control = null;
            }
            base.Dispose(disposing);
        }

        private bool GetDesignMode() => 
            (!(this.ContainerControl is IBarDesignerServices) || (((IBarDesignerServices) this.ContainerControl).Designer == null)) ? base.DesignMode : false;

        protected virtual Font GetFont()
        {
            System.Windows.Forms.Control containerControl = this.ContainerControl as System.Windows.Forms.Control;
            return ((containerControl == null) ? SystemFonts.DefaultFont : containerControl.Font);
        }

        private Size GetMaxImageSize()
        {
            if (base.m_Parent == null)
            {
                return this.ImageSize;
            }
            ImageItem parent = base.m_Parent as ImageItem;
            return ((parent == null) ? this.ImageSize : parent.SubItemsImageSize);
        }

        private eTextFormat GetStringFormat() => 
            ((eTextFormat.Default | eTextFormat.SingleLine) | eTextFormat.EndEllipsis) | eTextFormat.VerticalCenter;

        private void HostedControlEnter(object sender, EventArgs e)
        {
            this.SetMenuHotSubItem();
        }

        private void HostedControlGotFocus(object sender, EventArgs e)
        {
            this.SetMenuHotSubItem();
        }

        private void HostedControlResized(object sender, EventArgs e)
        {
            this.NeedRecalcSize = true;
            if (this.ContainerControl is MenuPanel)
            {
                ((MenuPanel) this.ContainerControl).RecalcLayout();
            }
        }

        internal void InitControl()
        {
            EventArgs e = new EventArgs();
            if (this.ContainerLoadControl != null)
            {
                this.ContainerLoadControl(this, e);
            }
            IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeContainerLoadControl(this, e);
            }
            this.CustomizeChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            if (!this.m_MouseOver)
            {
                this.m_MouseOver = true;
                if (base.IsOnCustomizeMenu && this.Visible)
                {
                    this.Refresh();
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            if (this.m_MouseOver)
            {
                this.m_MouseOver = false;
                if (base.IsOnCustomizeMenu && this.Visible)
                {
                    this.Refresh();
                }
            }
        }

        protected internal override bool IsAnyOnHandle(IntPtr iHandle)
        {
            bool flag = base.IsAnyOnHandle(iHandle);
            if (!flag && ((this.m_Control != null) && (this.m_Control.Handle == iHandle)))
            {
                flag = true;
            }
            return flag;
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            base.OnContainerChanged(objOldContainer);
            if (this.m_Control != null)
            {
                System.Windows.Forms.Control containerControl = this.ContainerControl as System.Windows.Forms.Control;
                if ((this.m_Control.Parent != null) && !ReferenceEquals(containerControl, this.m_Control.Parent))
                {
                    this.m_Control.Parent.Controls.Remove(this.m_Control);
                }
                if ((containerControl != null) && (this.m_Control.Parent == null))
                {
                    containerControl.Controls.Add(this.m_Control);
                    this.m_Control.Refresh();
                }
            }
        }

        protected override void OnDesignModeChanged()
        {
            base.OnDesignModeChanged();
            this.CustomizeChanged();
        }

        protected override void OnDisplayedChanged()
        {
            if (!this.Displayed && ((this.m_Control != null) && (!base.IsOnCustomizeMenu && (!base.IsOnCustomizeDialog && !this.GetDesignMode()))))
            {
                this.m_Control.Visible = this.Displayed;
            }
        }

        protected override void OnEnabledChanged()
        {
            base.OnEnabledChanged();
            if (this.m_Control != null)
            {
                this.m_Control.Enabled = this.Enabled;
            }
        }

        protected override void OnExternalSizeChange()
        {
            base.OnExternalSizeChange();
            if (this.m_AllowItemResize)
            {
                this.NeedRecalcSize = true;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void OnGotFocus()
        {
            base.OnGotFocus();
            if ((this.m_Control != null) && (!this.m_Control.Focused && (!base.IsOnCustomizeMenu && (!base.IsOnCustomizeDialog && !this.GetDesignMode()))))
            {
                this.m_Control.Focus();
            }
        }

        protected override void OnIsOnCustomizeDialogChanged()
        {
            base.OnIsOnCustomizeDialogChanged();
            this.CustomizeChanged();
        }

        protected override void OnIsOnCustomizeMenuChanged()
        {
            base.OnIsOnCustomizeMenuChanged();
            this.CustomizeChanged();
        }

        protected internal override void OnVisibleChanged(bool newValue)
        {
            if ((this.m_Control != null) && !newValue)
            {
                this.m_Control.Visible = newValue;
            }
            base.OnVisibleChanged(newValue);
        }

        public override unsafe void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                Graphics g = pa.Graphics;
                if ((this.m_Control != null) && ((this.m_Control.Visible != this.Displayed) && !this.m_Control.Visible))
                {
                    this.CustomizeChanged();
                }
                Rectangle displayRectangle = this.DisplayRectangle;
                Size maxImageSize = this.GetMaxImageSize();
                bool isOnMenu = base.IsOnMenu;
                if (isOnMenu && (this.Parent is ItemContainer))
                {
                    isOnMenu = false;
                }
                if (this.Orientation == eOrientation.Horizontal)
                {
                    if (isOnMenu && !this.Stretch)
                    {
                        Size* sizePtr1 = &maxImageSize;
                        sizePtr1.Width += 7;
                        Rectangle* rectanglePtr1 = &displayRectangle;
                        rectanglePtr1.Width -= maxImageSize.Width;
                        Rectangle* rectanglePtr2 = &displayRectangle;
                        rectanglePtr2.X += maxImageSize.Width;
                        if (base.IsOnCustomizeMenu)
                        {
                            Size* sizePtr2 = &maxImageSize;
                            sizePtr2.Width += maxImageSize.Height + 8;
                        }
                        Rectangle rect = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, maxImageSize.Width, base.m_Rect.Height);
                        if ((this.MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && !this.RecentlyUsed)
                        {
                            if (pa.Colors.MenuUnusedSide2.IsEmpty)
                            {
                                g.FillRectangle(new SolidBrush(pa.Colors.MenuUnusedSide), rect);
                            }
                            else
                            {
                                LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.MenuUnusedSide, pa.Colors.MenuUnusedSide2, (float) pa.Colors.MenuUnusedSideGradientAngle);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                            }
                        }
                        else if (pa.Colors.MenuSide2.IsEmpty)
                        {
                            g.FillRectangle(new SolidBrush(pa.Colors.MenuSide), rect);
                        }
                        else
                        {
                            LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.MenuSide, pa.Colors.MenuSide2, (float) pa.Colors.MenuSideGradientAngle);
                            g.FillRectangle(brush, rect);
                            brush.Dispose();
                        }
                        if (BarFunctions.IsOffice2007Style(this.EffectiveStyle) && (GlobalManager.Renderer is Office2007Renderer))
                        {
                            Office2007MenuColorTable menu = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Menu;
                            if ((menu != null) && !menu.SideBorder.IsEmpty)
                            {
                                if (pa.RightToLeft)
                                {
                                    DisplayHelp.DrawGradientLine(g, rect.X + 1, rect.Y, rect.X + 1, rect.Bottom - 1, menu.SideBorder, 1);
                                }
                                else
                                {
                                    DisplayHelp.DrawGradientLine(g, rect.Right - 2, rect.Y, rect.Right - 2, rect.Bottom - 1, menu.SideBorder, 1);
                                }
                            }
                            if ((menu != null) && !menu.SideBorderLight.IsEmpty)
                            {
                                if (pa.RightToLeft)
                                {
                                    DisplayHelp.DrawGradientLine(g, rect.X, rect.Y, rect.X, rect.Bottom - 1, menu.SideBorder, 1);
                                }
                                else
                                {
                                    DisplayHelp.DrawGradientLine(g, rect.Right - 1, rect.Y, rect.Right - 1, rect.Bottom - 1, menu.SideBorderLight, 1);
                                }
                            }
                        }
                    }
                    if (base.IsOnCustomizeMenu)
                    {
                        if (this.EffectiveStyle != eDotNetBarStyle.Office2000)
                        {
                            Rectangle* rectanglePtr3 = &displayRectangle;
                            rectanglePtr3.X += maxImageSize.Height + 8;
                            Rectangle* rectanglePtr4 = &displayRectangle;
                            rectanglePtr4.Width -= maxImageSize.Height + 8;
                        }
                        else
                        {
                            Rectangle* rectanglePtr5 = &displayRectangle;
                            rectanglePtr5.X += maxImageSize.Height + 4;
                            Rectangle* rectanglePtr6 = &displayRectangle;
                            rectanglePtr6.Width -= maxImageSize.Height + 4;
                        }
                    }
                    if (isOnMenu)
                    {
                        eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                    }
                    if ((this.m_Control != null) && (!this.GetDesignMode() && !base.IsOnCustomizeMenu))
                    {
                        if (this.m_Control != null)
                        {
                            displayRectangle.Inflate(-2, -2);
                            if (this.m_AllowItemResize)
                            {
                                this.m_Control.Width = displayRectangle.Width;
                            }
                            Point location = displayRectangle.Location;
                            location.Offset((displayRectangle.Width - this.m_Control.Width) / 2, (displayRectangle.Height - this.m_Control.Height) / 2);
                            ScrollableControl containerControl = pa.ContainerControl as ScrollableControl;
                            if ((containerControl != null) && containerControl.AutoScroll)
                            {
                                location.Offset(containerControl.AutoScrollPosition.X, containerControl.AutoScrollPosition.Y);
                            }
                            if (this.m_Control.Location != location)
                            {
                                this.m_Control.Location = location;
                            }
                        }
                    }
                    else
                    {
                        string text = base.m_Text;
                        if (text == "")
                        {
                            text = "Container";
                        }
                        eTextFormat stringFormat = this.GetStringFormat();
                        Font font = this.GetFont();
                        Rectangle bounds = new Rectangle(displayRectangle.X + 8, displayRectangle.Y, displayRectangle.Width, displayRectangle.Height);
                        if (this.EffectiveStyle == eDotNetBarStyle.Office2000)
                        {
                            TextDrawing.DrawString(g, text, font, SystemColors.ControlText, bounds, stringFormat);
                        }
                        else
                        {
                            TextDrawing.DrawString(g, text, font, SystemColors.ControlText, bounds, stringFormat);
                        }
                        Size size2 = TextDrawing.MeasureString(g, text, font, 0, stringFormat);
                        Rectangle* rectanglePtr7 = &displayRectangle;
                        rectanglePtr7.X += size2.Width + 8;
                        Rectangle* rectanglePtr8 = &displayRectangle;
                        rectanglePtr8.Width -= size2.Width + 8;
                    }
                    if (base.IsOnCustomizeMenu && this.Visible)
                    {
                        Rectangle r = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Height, base.m_Rect.Height);
                        if (this.EffectiveStyle != eDotNetBarStyle.Office2000)
                        {
                            r.Inflate(-1, -1);
                        }
                        BarFunctions.DrawMenuCheckBox(pa, r, this.EffectiveStyle, this.m_MouseOver);
                    }
                }
                if (this.Focused && (this.GetDesignMode() || ((this.m_Control == null) && this.DesignMode)))
                {
                    displayRectangle = this.DisplayRectangle;
                    displayRectangle.Inflate(-1, -1);
                    DesignTime.DrawDesignTimeSelection(g, displayRectangle, pa.Colors.ItemDesignTimeBorder);
                }
            }
        }

        public override unsafe void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                bool isOnMenu = base.IsOnMenu;
                if ((this.m_Control == null) && !this.DesignMode)
                {
                    this.InitControl();
                }
                base.m_Rect.Height = ((this.Parent == null) || !(this.Parent is ImageItem)) ? (this.SubItemsImageSize.Height + 4) : (((ImageItem) this.Parent).SubItemsImageSize.Height + 4);
                if ((this.EffectiveStyle != eDotNetBarStyle.OfficeXP) && ((this.EffectiveStyle != eDotNetBarStyle.Office2003) && (this.EffectiveStyle != eDotNetBarStyle.VS2005)))
                {
                    if ((this.m_Control != null) && (base.m_Rect.Height < (this.m_Control.Height + 2)))
                    {
                        base.m_Rect.Height = this.m_Control.Height + 2;
                    }
                }
                else if ((this.m_Control != null) && (base.m_Rect.Height < (this.m_Control.Height + 2)))
                {
                    base.m_Rect.Height = this.m_Control.Height + 2;
                }
                base.m_Rect.Width = (this.m_Control == null) ? 0x44 : (!this.Stretch ? (this.m_Control.Width + 4) : 0x20);
                if (this.m_Control == null)
                {
                    string str;
                    if (base.m_Text == "")
                    {
                        str = "Container";
                    }
                    System.Windows.Forms.Control containerControl = this.ContainerControl as System.Windows.Forms.Control;
                    if ((containerControl != null) && IsHandleValid(containerControl))
                    {
                        using (Graphics graphics = BarFunctions.CreateGraphics(containerControl))
                        {
                            Size size = TextDrawing.MeasureString(graphics, str, this.GetFont(), 0, this.GetStringFormat());
                            if ((size.Height > this.SubItemsImageSize.Height) && (size.Height > base.m_Rect.Height))
                            {
                                base.m_Rect.Height = size.Height + 4;
                            }
                            base.m_Rect.Width = size.Width + 8;
                        }
                    }
                }
                Size maxImageSize = this.GetMaxImageSize();
                if (base.IsOnMenu && ((this.EffectiveStyle != eDotNetBarStyle.Office2000) && (!this.Stretch && !(this.Parent is ItemContainer))))
                {
                    Rectangle* rectanglePtr1 = &base.m_Rect;
                    rectanglePtr1.Width += maxImageSize.Width + 7;
                }
                if (base.IsOnCustomizeMenu)
                {
                    Rectangle* rectanglePtr2 = &base.m_Rect;
                    rectanglePtr2.Width += maxImageSize.Height + 2;
                }
                base.RecalcSize();
            }
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            itemXmlElement.SetAttribute("AllowResize", XmlConvert.ToString(this.m_AllowItemResize));
            if (this.ContainerControlSerialize != null)
            {
                this.ContainerControlSerialize(this, new ControlContainerSerializationEventArgs(itemXmlElement));
            }
            IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeContainerControlSerialize(this, new ControlContainerSerializationEventArgs(itemXmlElement));
            }
        }

        private void SetMenuHotSubItem()
        {
            if (base.IsOnMenu)
            {
                MenuPanel containerControl = this.ContainerControl as MenuPanel;
                if ((containerControl != null) && !ReferenceEquals(containerControl.HotSubItem, this))
                {
                    containerControl.HotSubItem = this;
                }
            }
        }

        private void UpdateControlLocation()
        {
            if (this.m_Control != null)
            {
                Rectangle displayRectangle = this.DisplayRectangle;
                displayRectangle.Inflate(-2, -2);
                this.m_Control.Location = displayRectangle.Location;
            }
        }

        [Description("Indicates item's visiblity when on pop-up menu."), DevCoBrowsable(true), Category("Appearance"), Browsable(true)]
        public eMenuVisibility MenuVisibility
        {
            get => 
                this.m_MenuVisibility;
            set
            {
                if (this.m_MenuVisibility != value)
                {
                    this.m_MenuVisibility = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "MenuVisibility");
                    }
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RecentlyUsed
        {
            get => 
                this.m_RecentlyUsed;
            set
            {
                if (this.m_RecentlyUsed != value)
                {
                    this.m_RecentlyUsed = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "RecentlyUsed");
                    }
                }
            }
        }

        [Category("Appearance"), Localizable(true), DefaultValue(""), Browsable(false), DevCoBrowsable(false), Description("Indicates the text that is displayed when mouse hovers over the item.")]
        public override string Tooltip
        {
            get => 
                base.Tooltip;
            set => 
                base.Tooltip = value;
        }

        [Category("Data"), Description("Indicates the control that is managed by the item."), DefaultValue((string) null)]
        public System.Windows.Forms.Control Control
        {
            get => 
                this.m_Control;
            set
            {
                if (this.m_Control != null)
                {
                    if (this.m_Control.Parent != null)
                    {
                        this.m_Control.Parent.Controls.Remove(this.m_Control);
                    }
                    this.m_Control.Enter -= new EventHandler(this.HostedControlEnter);
                    this.m_Control.GotFocus -= new EventHandler(this.HostedControlGotFocus);
                    this.m_Control.Resize -= new EventHandler(this.HostedControlResized);
                }
                this.m_Control = value;
                if (this.m_Control != null)
                {
                    this.m_Control.Enter += new EventHandler(this.HostedControlEnter);
                    this.m_Control.GotFocus += new EventHandler(this.HostedControlGotFocus);
                    this.m_Control.Resize += new EventHandler(this.HostedControlResized);
                    if (this.m_Control.Parent != null)
                    {
                        this.m_Control.Parent.Controls.Remove(this.m_Control);
                    }
                    this.m_Control.Dock = DockStyle.None;
                    System.Windows.Forms.Control containerControl = null;
                    if (this.ContainerControl != null)
                    {
                        containerControl = this.ContainerControl as System.Windows.Forms.Control;
                        if (containerControl != null)
                        {
                            containerControl.Controls.Add(this.m_Control);
                            this.m_Control.Refresh();
                        }
                    }
                    if (!this.Displayed)
                    {
                        this.m_Control.Visible = false;
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Browsable(false)]
        public override Rectangle Bounds
        {
            get => 
                base.Bounds;
            set
            {
                if (base.Bounds != value)
                {
                    bool flag = base.Bounds.Top != value.Top;
                    bool flag2 = base.Bounds.Left != value.Left;
                    base.Bounds = value;
                    if (flag || flag2)
                    {
                        this.UpdateControlLocation();
                    }
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Specifies whether contained control can be automatically resized to fill the item container.")]
        public bool AllowItemResize
        {
            get => 
                this.m_AllowItemResize;
            set => 
                this.m_AllowItemResize = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool IsWindowed =>
            true;

        public delegate void ControlContainerSerializationEventHandler(object sender, ControlContainerSerializationEventArgs e);
    }
}

