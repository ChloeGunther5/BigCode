namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.DockContainerItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class DockContainerItem : ImageItem
    {
        private EventHandler ContainerLoadControl;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;
        private System.Windows.Forms.Control m_Control;
        private bool m_MouseOver;
        private bool m_InternalResize;
        private Size m_MinimumSize;
        private Size m_DefaultFloatingSize;
        private System.Drawing.Image m_Image;
        private int m_ImageIndex;
        private System.Drawing.Image m_TabImage;
        private System.Drawing.Icon m_Icon;
        private int m_MinFormClientSize;
        private int m_DelayedWidth;
        private int m_DelayedHeight;
        private eTabItemColor m_PredefinedTabColor;
        private DockItemAccessibleObject _AccessibleObject;
        private eDockContainerClose _CanClose;

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize
        {
            add
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize
        {
            add
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
                    if (ReferenceEquals(containerControlSerialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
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

        public DockContainerItem() : this("", "")
        {
        }

        public DockContainerItem(string sName) : this(sName, "")
        {
        }

        public DockContainerItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_MinimumSize = new Size(0x20, 0x20);
            this.m_DefaultFloatingSize = new Size(0x80, 0x80);
            this.m_ImageIndex = -1;
            this.m_MinFormClientSize = 0x40;
            this.m_DelayedWidth = -1;
            this.m_DelayedHeight = -1;
            base.m_SupportedOrientation = eSupportedOrientation.Both;
            this.Stretch = true;
            this.CanCustomize = false;
            base.m_Displayed = true;
            this.GlobalItem = false;
        }

        public override BaseItem Copy()
        {
            DockContainerItem objCopy = new DockContainerItem(this.Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            DockContainerItem objCopy = copy as DockContainerItem;
            base.CopyToItem(objCopy);
            objCopy.SetImageIndex(this.m_ImageIndex);
            if (this.m_Icon != null)
            {
                objCopy.Icon = this.m_Icon.Clone() as System.Drawing.Icon;
            }
            if (objCopy.Image != null)
            {
                objCopy.Image = this.m_Image.Clone() as System.Drawing.Image;
            }
            objCopy.ContainerLoadControl = this.ContainerLoadControl;
            objCopy.InitControl();
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            this._AccessibleObject ??= new DockItemAccessibleObject(this);
            return this._AccessibleObject;
        }

        private void CustomizeChanged()
        {
            if ((this.m_Control != null) && (!this.DesignMode || (this.Site == null)))
            {
                if (base.IsOnCustomizeMenu || (base.IsOnCustomizeDialog || this.DesignMode))
                {
                    this.m_Control.Enabled = false;
                }
                else
                {
                    if (!this.DesignMode || (this.Site == null))
                    {
                        this.m_Control.Visible = this.Displayed;
                    }
                    this.m_Control.Enabled = true;
                }
            }
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            foreach (XmlElement element2 in itemXmlElement.ChildNodes)
            {
                if (element2.Name == "images")
                {
                    if (element2.HasAttribute("imageindex"))
                    {
                        this.m_ImageIndex = XmlConvert.ToInt32(element2.GetAttribute("imageindex"));
                    }
                    foreach (XmlElement element3 in element2.ChildNodes)
                    {
                        if (element3.GetAttribute("type") == "default")
                        {
                            this.m_Image = BarFunctions.DeserializeImage(element3);
                            this.m_ImageIndex = -1;
                            continue;
                        }
                        if (element3.GetAttribute("type") == "icon")
                        {
                            this.m_Icon = BarFunctions.DeserializeIcon(element3);
                            this.m_ImageIndex = -1;
                        }
                    }
                    break;
                }
            }
            if (itemXmlElement.HasAttribute("minw"))
            {
                this.m_MinimumSize = new Size(XmlConvert.ToInt32(itemXmlElement.GetAttribute("minw")), XmlConvert.ToInt32(itemXmlElement.GetAttribute("minh")));
            }
            if (itemXmlElement.HasAttribute("defw"))
            {
                this.m_DefaultFloatingSize = new Size(XmlConvert.ToInt32(itemXmlElement.GetAttribute("defw")), XmlConvert.ToInt32(itemXmlElement.GetAttribute("defh")));
            }
            this.m_MinFormClientSize = !itemXmlElement.HasAttribute("csize") ? 0x40 : XmlConvert.ToInt32(itemXmlElement.GetAttribute("csize"));
            this.m_PredefinedTabColor = !itemXmlElement.HasAttribute("PredefinedTabColor") ? eTabItemColor.Default : ((eTabItemColor) XmlConvert.ToInt32(itemXmlElement.GetAttribute("PredefinedTabColor")));
            this.InitControl();
            if ((this.m_Control == null) && ((context.DockControls != null) && context.DockControls.ContainsKey(this.Name)))
            {
                this.Control = context.DockControls[this.Name] as System.Windows.Forms.Control;
                context.DockControls.Remove(this.Name);
            }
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
            if (BarUtilities.DisposeItemImages && !this.DesignMode)
            {
                BarUtilities.DisposeImage(ref this.m_Image);
                BarUtilities.DisposeImage(ref this.m_Icon);
            }
            this.m_Control = null;
            base.Dispose(disposing);
        }

        protected virtual Font GetFont()
        {
            System.Windows.Forms.Control containerControl = this.ContainerControl as System.Windows.Forms.Control;
            return ((containerControl == null) ? SystemFonts.DefaultFont : containerControl.Font);
        }

        private System.Drawing.Image GetImage() => 
            (this.m_Image == null) ? this.GetImageFromImageList(this.m_ImageIndex) : this.m_Image;

        private System.Drawing.Image GetImageFromImageList(int ImageIndex)
        {
            if (ImageIndex >= 0)
            {
                IOwner owner = base.GetOwner() as IOwner;
                if ((owner != null) && ((owner.Images != null) && ((owner.Images.Images.Count > 0) && (ImageIndex < owner.Images.Images.Count))))
                {
                    return owner.Images.Images[ImageIndex];
                }
            }
            return null;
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

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            this.ParentControlChanged();
        }

        private void OnCanCloseChanged(eDockContainerClose oldValue, eDockContainerClose newValue)
        {
            Bar containerControl = this.ContainerControl as Bar;
            if (containerControl != null)
            {
                containerControl.DockContainerItemCanCloseChanged(this, oldValue, newValue);
            }
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            base.OnContainerChanged(objOldContainer);
            this.ParentControlChanged();
        }

        protected override void OnDesignModeChanged()
        {
            base.OnDesignModeChanged();
            this.CustomizeChanged();
        }

        protected override void OnDisplayedChanged()
        {
            if (this.Displayed)
            {
                this.Refresh();
                Bar containerControl = this.ContainerControl as Bar;
                if (containerControl != null)
                {
                    containerControl.SyncBarCaption();
                }
            }
            if ((this.m_Control != null) && (!base.IsOnCustomizeMenu && !base.IsOnCustomizeDialog))
            {
                this.ResizeControl();
                if (!this.DesignMode || (this.Site == null))
                {
                    this.m_Control.Visible = this.Displayed;
                }
                else
                {
                    if (this.Displayed)
                    {
                        this.m_Control.BringToFront();
                    }
                    else
                    {
                        this.m_Control.SendToBack();
                    }
                    this.ResizeControl();
                }
            }
            base.OnDisplayedChanged();
        }

        protected override void OnEnabledChanged()
        {
            base.OnEnabledChanged();
            if ((!this.DesignMode || (this.Site == null)) && (this.m_Control != null))
            {
                this.m_Control.Enabled = this.Enabled;
            }
        }

        protected override void OnExternalSizeChange()
        {
            this.ResizeControl();
            base.OnExternalSizeChange();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void OnGotFocus()
        {
            base.OnGotFocus();
            if ((this.m_Control != null) && (!this.m_Control.Focused && (!base.IsOnCustomizeMenu && (!base.IsOnCustomizeDialog && !this.DesignMode))))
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

        protected internal override void OnProcessDelayedCommands()
        {
            if (this.m_DelayedWidth >= 0)
            {
                int delayedWidth = this.m_DelayedWidth;
                this.m_DelayedWidth = -1;
                this.Width = delayedWidth;
            }
            if (this.m_DelayedHeight > 0)
            {
                int delayedHeight = this.m_DelayedHeight;
                this.m_DelayedHeight = -1;
                this.Height = delayedHeight;
            }
        }

        protected override void OnStyleChanged()
        {
            base.OnStyleChanged();
            if ((this.m_Control is PanelDockContainer) && !((PanelDockContainer) this.m_Control).UseCustomStyle)
            {
                ((PanelDockContainer) this.m_Control).ColorSchemeStyle = this.Style;
            }
        }

        protected override void OnTextChanged()
        {
            base.OnTextChanged();
            if (this.ContainerControl is Bar)
            {
                ((Bar) this.ContainerControl).RefreshDockContainerItem(this);
            }
        }

        protected override void OnTooltipChanged()
        {
            base.OnTooltipChanged();
            if (this.ContainerControl is Bar)
            {
                ((Bar) this.ContainerControl).RefreshDockContainerItem(this);
            }
        }

        protected internal override void OnVisibleChanged(bool newValue)
        {
            if ((this.m_Control != null) && !newValue)
            {
                if (!this.DesignMode || (this.Site == null))
                {
                    this.m_Control.Visible = newValue;
                }
                else if (newValue)
                {
                    this.m_Control.SendToBack();
                }
                else
                {
                    this.m_Control.BringToFront();
                }
            }
            Bar containerControl = this.ContainerControl as Bar;
            if ((containerControl != null) && (containerControl.LayoutType == eLayoutType.DockContainer))
            {
                containerControl.OnDockContainerVisibleChanged(this);
                if (!containerControl.AutoHide)
                {
                    containerControl.RefreshDockTab(true);
                }
                else
                {
                    containerControl.RefreshAutoHidePanel();
                    containerControl.RefreshDockTab(true);
                }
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
                if (base.IsOnMenu && (this.EffectiveStyle != eDotNetBarStyle.Office2000))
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
                    if (pa.Colors.MenuSide2.IsEmpty)
                    {
                        g.FillRectangle(new SolidBrush(pa.Colors.MenuSide), base.m_Rect.Left, base.m_Rect.Top, maxImageSize.Width, base.m_Rect.Height);
                    }
                    else
                    {
                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(new Rectangle(base.m_Rect.Left, base.m_Rect.Top, maxImageSize.Width, base.m_Rect.Height), pa.Colors.MenuSide, pa.Colors.MenuSide2, (float) pa.Colors.MenuSideGradientAngle);
                        g.FillRectangle(brush, base.m_Rect.Left, base.m_Rect.Top, maxImageSize.Width, base.m_Rect.Height);
                        brush.Dispose();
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
                if (this.m_Control != null)
                {
                    if (this.m_Control != null)
                    {
                        this.ResizeControl();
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
                if (this.Focused && this.DesignMode)
                {
                    displayRectangle = this.DisplayRectangle;
                    displayRectangle.Inflate(-1, -1);
                    DesignTime.DrawDesignTimeSelection(g, displayRectangle, pa.Colors.ItemDesignTimeBorder);
                }
            }
        }

        private void ParentControlChanged()
        {
            if (this.m_Control != null)
            {
                System.Windows.Forms.Control containerControl = this.ContainerControl as System.Windows.Forms.Control;
                if (!ReferenceEquals(containerControl, this.m_Control.Parent))
                {
                    bool flag = false;
                    if (this.m_Control.Parent != null)
                    {
                        if ((this.m_Control is TextBox) && ((TextBox) this.m_Control).Multiline)
                        {
                            flag = true;
                            ((TextBox) this.m_Control).Multiline = false;
                        }
                        this.m_Control.Parent.Controls.Remove(this.m_Control);
                    }
                    if (containerControl != null)
                    {
                        containerControl.Controls.Add(this.m_Control);
                        if ((this.m_Control is TextBox) && flag)
                        {
                            ((TextBox) this.m_Control).Multiline = true;
                        }
                        if (this.m_Control.Visible)
                        {
                            this.m_Control.Refresh();
                        }
                    }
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
                if (this.m_Control != null)
                {
                    base.m_Rect.Height = this.m_MinimumSize.Height + 4;
                }
                else
                {
                    base.m_Rect.Height = ((this.Parent == null) || !(this.Parent is ImageItem)) ? (this.SubItemsImageSize.Height + 4) : (((ImageItem) this.Parent).SubItemsImageSize.Height + 4);
                    if (this.EffectiveStyle != eDotNetBarStyle.Office2000)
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
                }
                base.m_Rect.Width = this.m_MinimumSize.Width + 4;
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
                        }
                    }
                }
                Size maxImageSize = this.GetMaxImageSize();
                if (base.IsOnMenu && (this.EffectiveStyle != eDotNetBarStyle.Office2000))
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

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMinimumSize()
        {
            this.MinimumSize = new Size(0x20, 0x20);
        }

        private unsafe void ResizeControl()
        {
            if (!this.m_InternalResize)
            {
                this.m_InternalResize = true;
                try
                {
                    Rectangle displayRectangle = this.DisplayRectangle;
                    Size maxImageSize = this.GetMaxImageSize();
                    if (base.IsOnMenu && (this.EffectiveStyle != eDotNetBarStyle.Office2000))
                    {
                        Size* sizePtr1 = &maxImageSize;
                        sizePtr1.Width += 7;
                        Rectangle* rectanglePtr1 = &displayRectangle;
                        rectanglePtr1.Width -= maxImageSize.Width;
                        Rectangle* rectanglePtr2 = &displayRectangle;
                        rectanglePtr2.X += maxImageSize.Width;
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
                    if (this.m_Control != null)
                    {
                        displayRectangle.Inflate(-2, -2);
                        if ((displayRectangle.Width > 0) && (displayRectangle.Height > 0))
                        {
                            if (!this.m_Control.Size.Equals(displayRectangle.Size))
                            {
                                this.m_Control.SuspendLayout();
                                this.m_Control.Size = displayRectangle.Size;
                                this.m_Control.ResumeLayout();
                            }
                            Point location = displayRectangle.Location;
                            location.Offset((displayRectangle.Width - this.m_Control.Width) / 2, (displayRectangle.Height - this.m_Control.Height) / 2);
                            if ((location.X != this.m_Control.Location.X) || (location.Y != this.m_Control.Location.Y))
                            {
                                this.m_Control.Location = location;
                            }
                        }
                    }
                }
                finally
                {
                    this.m_InternalResize = false;
                }
            }
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            XmlElement newChild = null;
            XmlElement element3 = null;
            if ((this.m_Image == null) && (this.m_ImageIndex < 0))
            {
                if (this.m_Icon != null)
                {
                    newChild = itemXmlElement.OwnerDocument.CreateElement("images");
                    itemXmlElement.AppendChild(newChild);
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "icon");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeIcon(this.m_Icon, element3);
                }
            }
            else
            {
                newChild = itemXmlElement.OwnerDocument.CreateElement("images");
                itemXmlElement.AppendChild(newChild);
                if (this.m_ImageIndex >= 0)
                {
                    newChild.SetAttribute("imageindex", XmlConvert.ToString(this.m_ImageIndex));
                }
                if (this.m_Image != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "default");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_Image, element3);
                }
            }
            if ((this.m_MinimumSize.Width != 0x20) || (this.m_MinimumSize.Height != 0x20))
            {
                itemXmlElement.SetAttribute("minw", this.m_MinimumSize.Width.ToString());
                itemXmlElement.SetAttribute("minh", this.m_MinimumSize.Height.ToString());
            }
            if ((this.m_DefaultFloatingSize.Width != 0x80) || (this.m_DefaultFloatingSize.Height != 0x80))
            {
                itemXmlElement.SetAttribute("defw", this.m_DefaultFloatingSize.Width.ToString());
                itemXmlElement.SetAttribute("defh", this.m_DefaultFloatingSize.Height.ToString());
            }
            if (this.m_MinFormClientSize != 0x40)
            {
                itemXmlElement.SetAttribute("csize", this.m_MinFormClientSize.ToString());
            }
            if (this.m_PredefinedTabColor != eTabItemColor.Default)
            {
                itemXmlElement.SetAttribute("PredefinedTabColor", XmlConvert.ToString((int) this.m_PredefinedTabColor));
            }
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

        internal void SetImageIndex(int iImageIndex)
        {
            this.m_ImageIndex = iImageIndex;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDefaultFloatingSize() => 
            (this.m_DefaultFloatingSize.Width != 0x80) || (this.m_DefaultFloatingSize.Height != 0x80);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMinimumSize() => 
            (this.m_MinimumSize.Width != 0x20) || (this.m_MinimumSize.Height != 0x20);

        [DefaultValue((string) null), Browsable(true), Description("Indicates the control hosted on dockable window"), Category("Docking"), DevCoBrowsable(false)]
        public System.Windows.Forms.Control Control
        {
            get => 
                this.m_Control;
            set
            {
                if ((this.m_Control != null) && (this.m_Control.Parent != null))
                {
                    if (!this.DesignMode || (this.Site == null))
                    {
                        this.m_Control.Visible = false;
                    }
                    this.m_Control.Parent.Controls.Remove(this.m_Control);
                }
                this.m_Control = value;
                if (this.m_Control != null)
                {
                    if (this.m_Control is PanelDockContainer)
                    {
                        ((PanelDockContainer) this.m_Control).DockContainerItem = this;
                    }
                    if (this.m_Control is ListBox)
                    {
                        ((ListBox) this.m_Control).IntegralHeight = false;
                    }
                    if (this.m_Control.Parent != null)
                    {
                        this.m_Control.Parent.Controls.Remove(this.m_Control);
                    }
                    this.m_Control.Dock = DockStyle.None;
                    PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.m_Control);
                    if (properties.Find("AutoSize", true) != null)
                    {
                        properties.Find("AutoSize", true).SetValue(this.m_Control, false);
                    }
                    if (!this.DesignMode || (this.Site == null))
                    {
                        this.m_Control.Visible = false;
                    }
                    System.Windows.Forms.Control containerControl = null;
                    if (this.ContainerControl != null)
                    {
                        containerControl = this.ContainerControl as System.Windows.Forms.Control;
                        if (containerControl != null)
                        {
                            containerControl.Controls.Add(this.m_Control);
                            if (this.DesignMode && ((this.Site != null) && (this.m_Control.Visible && !this.Selected)))
                            {
                                this.m_Control.SendToBack();
                            }
                        }
                    }
                    this.OnDisplayedChanged();
                }
            }
        }

        [Browsable(false), DefaultValue(""), Category("Design"), Description("Indicates item category used to group similar items at design-time."), DevCoBrowsable(false)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [Browsable(false), Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), DevCoBrowsable(false), DefaultValue(false), Category("Behavior")]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), Browsable(false), DevCoBrowsable(false), DefaultValue(600), Category("Behavior")]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Category("Design"), Description("Indicates description of the item that is displayed during design."), DevCoBrowsable(false), DefaultValue(""), Browsable(false)]
        public override string Description
        {
            get => 
                base.Description;
            set => 
                base.Description = value;
        }

        [DefaultValue(0), DevCoBrowsable(false), Description("Determines alignment of the item inside the container."), Browsable(false), Category("Appearance")]
        public override eItemAlignment ItemAlignment
        {
            get => 
                base.ItemAlignment;
            set => 
                base.ItemAlignment = value;
        }

        [TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates list of shortcut keys for this item."), Browsable(false), DevCoBrowsable(false), Category("Design"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ShortcutsCollection Shortcuts
        {
            get => 
                base.Shortcuts;
            set => 
                base.Shortcuts = value;
        }

        [Category("Behavior"), DevCoBrowsable(false), DefaultValue(true), Description("Determines whether sub-items are displayed."), Browsable(false)]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        public override bool Visible
        {
            get
            {
                if (base.IsOnMenu)
                {
                    return false;
                }
                Bar containerControl = this.ContainerControl as Bar;
                return ((containerControl == null) ? base.Visible : (((containerControl.BarState == eBarState.Docked) || ((containerControl.BarState == eBarState.Floating) || (containerControl.BarState == eBarState.AutoHide))) ? base.Visible : false));
            }
            set => 
                base.Visible = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImageList ImageList
        {
            get
            {
                IOwner owner = base.GetOwner() as IOwner;
                return owner?.Images;
            }
        }

        [Description("Specifies the Tab image. Image specified here is used only on Tab when there are multiple dock containers on Bar."), DevCoBrowsable(true), Category("Appearance"), Browsable(true), DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Image;
            set
            {
                this.m_Image = value;
                this.m_TabImage = null;
                Bar containerControl = this.ContainerControl as Bar;
                if (containerControl != null)
                {
                    containerControl.RefreshDockContainerItem(this);
                }
            }
        }

        [DevCoBrowsable(true), Description("Specifies the index of the Tab image if ImageList is used. Image specified here is used only on Tab when there are multiple dock containers on Bar."), Browsable(true), Category("Appearance"), DefaultValue(-1), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter))]
        public int ImageIndex
        {
            get => 
                this.m_ImageIndex;
            set
            {
                if (this.m_ImageIndex != value)
                {
                    this.m_ImageIndex = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "ImageIndex");
                    }
                    this.m_TabImage = null;
                    Bar containerControl = this.ContainerControl as Bar;
                    if (containerControl != null)
                    {
                        containerControl.RefreshDockContainerItem(this);
                    }
                }
            }
        }

        [Category("Appearance"), DefaultValue((string) null), Browsable(true), DevCoBrowsable(true), Description("Specifies the Button icon. Icons support multiple image sizes and alpha blending.")]
        public System.Drawing.Icon Icon
        {
            get => 
                this.m_Icon;
            set
            {
                this.NeedRecalcSize = true;
                this.m_Icon = value;
                this.m_TabImage = null;
                Bar containerControl = this.ContainerControl as Bar;
                if (containerControl != null)
                {
                    containerControl.RefreshDockContainerItem(this);
                }
            }
        }

        [Description("Applies predefined color to tab."), DevCoBrowsable(true), Browsable(true), DefaultValue(0), Category("Style")]
        public eTabItemColor PredefinedTabColor
        {
            get => 
                this.m_PredefinedTabColor;
            set
            {
                if (this.m_PredefinedTabColor != value)
                {
                    this.m_PredefinedTabColor = value;
                    Bar containerControl = this.ContainerControl as Bar;
                    if ((containerControl != null) && ((containerControl.DockTabControl != null) && ((this.Parent != null) && ((this.Parent.SubItems.IndexOf(this) < containerControl.DockTabControl.Tabs.Count) && ReferenceEquals(containerControl.DockTabControl.Tabs[this.Parent.SubItems.IndexOf(this)].AttachedItem, this)))))
                    {
                        containerControl.DockTabControl.Tabs[this.Parent.SubItems.IndexOf(this)].PredefinedColor = this.m_PredefinedTabColor;
                    }
                    if (this.DesignMode)
                    {
                        System.Windows.Forms.Control control = this.ContainerControl as System.Windows.Forms.Control;
                        if (control != null)
                        {
                            control.Refresh();
                        }
                    }
                }
            }
        }

        internal System.Drawing.Image TabImage
        {
            get
            {
                if (this.m_TabImage == null)
                {
                    System.Drawing.Image original = this.GetImage();
                    if (original != null)
                    {
                        if ((original.Width == 0x10) && (original.Height == 0x10))
                        {
                            this.m_TabImage = (System.Drawing.Image) original.Clone();
                        }
                        else
                        {
                            this.m_TabImage = new Bitmap(original, 0x10, 0x10);
                            Graphics graphics = Graphics.FromImage(this.m_TabImage);
                            graphics.DrawImage(original, new Rectangle(0, 0, 0x10, 0x10), 0, 0, 0x10, 0x10, GraphicsUnit.Pixel);
                            graphics.Dispose();
                        }
                    }
                }
                return this.m_TabImage;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool Selected
        {
            get
            {
                if (!this.Visible)
                {
                    return false;
                }
                Bar containerControl = this.ContainerControl as Bar;
                return ((containerControl != null) && ReferenceEquals(containerControl.SelectedDockContainerItem, this));
            }
            set
            {
                if (this.Visible)
                {
                    Bar containerControl = this.ContainerControl as Bar;
                    if (containerControl != null)
                    {
                        containerControl.SelectedDockContainerItem = this;
                    }
                }
            }
        }

        [Browsable(false), Category("Layout"), Description("Indicates the width of the item in pixels."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), DefaultValue(0)]
        public int Width
        {
            get => 
                this.DisplayRectangle.Width;
            set
            {
                if (value < this.m_MinimumSize.Width)
                {
                    value = this.m_MinimumSize.Width;
                }
                if (value >= this.m_MinimumSize.Width)
                {
                    Bar containerControl = this.ContainerControl as Bar;
                    GenericItemContainer parent = this.Parent as GenericItemContainer;
                    if ((parent != null) && (parent.SystemContainer && ((containerControl != null) && ((containerControl.LayoutType == eLayoutType.DockContainer) && containerControl.Stretch))))
                    {
                        containerControl.OnDockContainerWidthChanged(this, value);
                        this.m_DelayedWidth = -1;
                    }
                    else
                    {
                        this.m_DelayedWidth = value;
                    }
                }
            }
        }

        [Browsable(false), DefaultValue(0), Category("Layout"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Description("Indicates height of the item in pixels."), DevCoBrowsable(true)]
        public int Height
        {
            get => 
                this.DisplayRectangle.Height;
            set
            {
                if (value < this.m_MinimumSize.Height)
                {
                    value = this.m_MinimumSize.Height;
                }
                if (value >= this.m_MinimumSize.Height)
                {
                    Bar containerControl = this.ContainerControl as Bar;
                    GenericItemContainer parent = this.Parent as GenericItemContainer;
                    if ((parent != null) && (parent.SystemContainer && ((containerControl != null) && ((containerControl.LayoutType == eLayoutType.DockContainer) && containerControl.Stretch))))
                    {
                        containerControl.OnDockContainerHeightChanged(this, value);
                        this.m_DelayedHeight = -1;
                    }
                    else
                    {
                        this.m_DelayedHeight = value;
                    }
                }
            }
        }

        [Description("Gets or sets the minimum size of the item."), Category("Layout"), Browsable(false), DevCoBrowsable(false)]
        public Size MinimumSize
        {
            get => 
                this.m_MinimumSize;
            set
            {
                this.m_MinimumSize = value;
                if (this.m_MinimumSize.Width > this.m_DefaultFloatingSize.Width)
                {
                    this.m_DefaultFloatingSize.Width = this.m_MinimumSize.Width;
                }
                if (this.m_MinimumSize.Height > this.m_DefaultFloatingSize.Height)
                {
                    this.m_DefaultFloatingSize.Height = this.m_MinimumSize.Height;
                }
                Bar containerControl = this.ContainerControl as Bar;
                if (containerControl != null)
                {
                    containerControl.OnDockContainerMinimumSizeChanged(this);
                }
                if (this.m_MinimumSize.Width > this.Width)
                {
                    this.Width = this.m_MinimumSize.Width;
                }
                if (this.m_MinimumSize.Height > this.Height)
                {
                    this.Height = this.m_MinimumSize.Height;
                }
            }
        }

        [Category("Layout"), Browsable(true), DevCoBrowsable(true), Description("Gets or sets the default floating size of the Bar that is containing this item.")]
        public Size DefaultFloatingSize
        {
            get => 
                this.m_DefaultFloatingSize;
            set
            {
                if (value.Width < this.m_MinimumSize.Width)
                {
                    value.Width = this.m_MinimumSize.Width;
                }
                if (value.Height < this.m_MinimumSize.Height)
                {
                    value.Height = this.m_MinimumSize.Height;
                }
                this.m_DefaultFloatingSize = value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), DefaultValue(0x40), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Obsolete("This property is obsolete and it will be removed in next version"), Browsable(false), Category("Layout"), Description("Gets or sets the minimum size of the form client area that is tried to maintain when dockable window is resized.")]
        public int MinFormClientSize
        {
            get => 
                this.m_MinFormClientSize;
            set => 
                this.m_MinFormClientSize = value;
        }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Description("Indicates whether item can be customized by user."), Category("Behavior")]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool IsWindowed =>
            true;

        [DevCoBrowsable(false), Browsable(false)]
        public override bool DesignMode =>
            base.DesignMode || ((this.Site != null) && this.Site.DesignMode);

        [Description("Indicates whether certain global properties are propagated to all items with the same name when changed."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Behavior")]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }

        [Description("Specifies close button behavior on the host Bar. Default value is eDockContainerClose.Inherit which means that Bar.CanHide will control whether DockContainerItem can be closed."), Category("Behavior"), DefaultValue(0)]
        public eDockContainerClose CanClose
        {
            get => 
                this._CanClose;
            set
            {
                if (value != this._CanClose)
                {
                    eDockContainerClose oldValue = this._CanClose;
                    this._CanClose = value;
                    this.OnCanCloseChanged(oldValue, value);
                }
            }
        }
    }
}

