namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    internal class MetroStripContainerItem : ImageItem, IDesignTimeProvider
    {
        private const string DefaultSettingsButtonText = "<font size=\"7\">SETTINGS</font>";
        private const string DefaultHelpButtonText = "<font size=\"7\">HELP</font>";
        private MetroTabItemContainer _ItemContainer;
        private CaptionItemContainer _CaptionContainer;
        private FastReport.DevComponents.DotNetBar.SystemCaptionItem _SystemCaptionItem;
        private MetroTabStrip _TabStrip;
        private FastReport.DevComponents.DotNetBar.SystemCaptionItem _WindowIcon;
        private Separator _IconSeparator;
        private ButtonItem _Settings;
        private ButtonItem _Help;
        private string _SettingsButtonText = "";
        private string _HelpButtonText;

        public MetroStripContainerItem(MetroTabStrip parent)
        {
            this._TabStrip = parent;
            base.m_IsContainer = true;
            this.AccessibleRole = AccessibleRole.Grouping;
            this._ItemContainer = new MetroTabItemContainer();
            this._ItemContainer.ContainerControl = parent;
            this._ItemContainer.GlobalItem = false;
            this._ItemContainer.Stretch = true;
            this._ItemContainer.Displayed = true;
            this._CaptionContainer = new CaptionItemContainer();
            this._CaptionContainer.ContainerControl = parent;
            this._CaptionContainer.GlobalItem = false;
            this._CaptionContainer.WrapItems = false;
            this._CaptionContainer.EventHeight = false;
            this._CaptionContainer.EqualButtonSize = false;
            this._CaptionContainer.ToolbarItemsAlign = eContainerVerticalAlignment.Top;
            this._CaptionContainer.UseMoreItemsButton = false;
            this._CaptionContainer.Stretch = true;
            this._CaptionContainer.Displayed = true;
            this._CaptionContainer.SystemContainer = true;
            this._CaptionContainer.PaddingBottom = 0;
            this._CaptionContainer.PaddingTop = 0;
            this._CaptionContainer.PaddingLeft = 6;
            this._CaptionContainer.ItemSpacing = 1;
            this._CaptionContainer.TrackSubItemsImageSize = false;
            this._CaptionContainer.ItemAdded += new EventHandler(this.CaptionContainerNewItemAdded);
            this.SubItems.Add(this._CaptionContainer);
            this.SubItems.Add(this._ItemContainer);
            this._Settings = new ButtonItem("sysSettingsButton");
            this._Settings.Text = "<font size=\"7\">SETTINGS</font>";
            this._Settings.ItemAlignment = eItemAlignment.Far;
            this._Settings.Click += new EventHandler(this.SettingsButtonClick);
            this._Settings.SetSystemItem(true);
            this._Settings.CanCustomize = false;
            this._CaptionContainer.SubItems.Add(this._Settings);
            this._Help = new ButtonItem("sysHelpButton");
            this._Help.Text = "<font size=\"7\">HELP</font>";
            this._Help.SetSystemItem(true);
            this._Help.CanCustomize = false;
            this._Help.ItemAlignment = eItemAlignment.Far;
            this._Help.Click += new EventHandler(this.HelpButtonClick);
            this._CaptionContainer.SubItems.Add(this._Help);
            FastReport.DevComponents.DotNetBar.SystemCaptionItem item = new FastReport.DevComponents.DotNetBar.SystemCaptionItem {
                RestoreEnabled = false,
                IsSystemIcon = false,
                ItemAlignment = eItemAlignment.Far
            };
            this._CaptionContainer.SubItems.Add(item);
            this._SystemCaptionItem = item;
        }

        private void CaptionContainerNewItemAdded(object sender, EventArgs e)
        {
            if ((sender is BaseItem) && !((sender as BaseItem) is FastReport.DevComponents.DotNetBar.SystemCaptionItem))
            {
                if (this._CaptionContainer.SubItems.Contains(this._Settings))
                {
                    this._CaptionContainer.SubItems._Remove(this._Settings);
                    this._CaptionContainer.SubItems._Add(this._Settings);
                }
                if (this._CaptionContainer.SubItems.Contains(this._Help))
                {
                    this._CaptionContainer.SubItems._Remove(this._Help);
                    this._CaptionContainer.SubItems._Add(this._Help);
                }
                if (this._CaptionContainer.SubItems.Contains(this._SystemCaptionItem))
                {
                    this._CaptionContainer.SubItems._Remove(this._SystemCaptionItem);
                    this._CaptionContainer.SubItems._Add(this._SystemCaptionItem);
                }
            }
        }

        public override void ContainerLostFocus(bool appLostFocus)
        {
            base.ContainerLostFocus(appLostFocus);
            this._ItemContainer.ContainerLostFocus(appLostFocus);
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.ContainerLostFocus(appLostFocus);
            }
        }

        public override BaseItem Copy()
        {
            MetroStripContainerItem objCopy = new MetroStripContainerItem(this._TabStrip);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            MetroStripContainerItem objCopy = copy as MetroStripContainerItem;
            base.CopyToItem(objCopy);
        }

        public void DrawReversibleMarker(int iPos, bool Before)
        {
        }

        private Rectangle GetCaptionContainerBounds() => 
            this._TabStrip.GetCaptionContainerBounds();

        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem)
        {
            InsertPosition insertPosition = this._ItemContainer.GetInsertPosition(pScreen, DragItem);
            if ((insertPosition == null) && this._TabStrip.CaptionVisible)
            {
                insertPosition = this._CaptionContainer.GetInsertPosition(pScreen, DragItem);
            }
            return insertPosition;
        }

        private Rectangle GetItemContainerBounds() => 
            this._TabStrip.GetItemContainerBounds();

        private void HelpButtonClick(object sender, EventArgs e)
        {
            MetroTabStrip containerControl = this.ContainerControl as MetroTabStrip;
            if (containerControl != null)
            {
                MetroShell parent = containerControl.Parent as MetroShell;
                if (parent != null)
                {
                    parent.InvokeHelpButtonClick(e);
                }
            }
        }

        public void InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
        }

        public override void InternalClick(MouseButtons mb, Point mpos)
        {
            this._ItemContainer.InternalClick(mb, mpos);
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalClick(mb, mpos);
            }
        }

        public override void InternalDoubleClick(MouseButtons mb, Point mpos)
        {
            this._ItemContainer.InternalDoubleClick(mb, mpos);
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalDoubleClick(mb, mpos);
            }
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            BaseItem item = this.ExpandedItem();
            item ??= this._CaptionContainer.ExpandedItem();
            item ??= this._ItemContainer.ExpandedItem();
            if ((item != null) && this._TabStrip.CaptionVisible)
            {
                if (ReferenceEquals(item.Parent, this._ItemContainer))
                {
                    this._ItemContainer.InternalKeyDown(objArg);
                }
                else
                {
                    this._CaptionContainer.InternalKeyDown(objArg);
                }
            }
            else
            {
                this._ItemContainer.InternalKeyDown(objArg);
                if (!objArg.Handled && this._TabStrip.CaptionVisible)
                {
                    this._CaptionContainer.InternalKeyDown(objArg);
                }
            }
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            this._ItemContainer.InternalMouseDown(objArg);
            if (this._TabStrip.CaptionVisible && ((this.DesignMode && (this._CaptionContainer.ItemAtLocation(objArg.X, objArg.Y) != null)) || !this.DesignMode))
            {
                this._CaptionContainer.InternalMouseDown(objArg);
            }
        }

        public override void InternalMouseHover()
        {
            this._ItemContainer.InternalMouseHover();
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalMouseHover();
            }
        }

        public override void InternalMouseLeave()
        {
            this._ItemContainer.InternalMouseLeave();
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalMouseLeave();
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            this._ItemContainer.InternalMouseMove(objArg);
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalMouseMove(objArg);
            }
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            this._ItemContainer.InternalMouseUp(objArg);
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.InternalMouseUp(objArg);
            }
        }

        public override BaseItem ItemAtLocation(int x, int y) => 
            !this._ItemContainer.DisplayRectangle.Contains(x, y) ? (!this._CaptionContainer.DisplayRectangle.Contains(x, y) ? null : this._CaptionContainer.ItemAtLocation(x, y)) : this._ItemContainer.ItemAtLocation(x, y);

        protected virtual void OnHelpButtonTextChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(newValue))
            {
                this._Help.Text = "<font size=\"7\">HELP</font>";
            }
            else
            {
                this._Help.Text = "<font size=\"7\">" + newValue + "</font>";
            }
        }

        protected virtual void OnSettingsButtonTextChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(newValue))
            {
                this._Settings.Text = "<font size=\"7\">SETTINGS</font>";
            }
            else
            {
                this._Settings.Text = "<font size=\"7\">" + newValue + "</font>";
            }
        }

        protected override void OnStyleChanged()
        {
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            if (effectiveStyle == eDotNetBarStyle.Office2010)
            {
                if (this._WindowIcon == null)
                {
                    this._IconSeparator = new Separator("sys_caption_separator");
                    this._IconSeparator.SetSystemItem(true);
                    this._IconSeparator.DesignTimeVisible = false;
                    this._IconSeparator.CanCustomize = false;
                    this._CaptionContainer.SubItems._Add(this._IconSeparator, 0);
                    this._WindowIcon = new FastReport.DevComponents.DotNetBar.SystemCaptionItem();
                    this._WindowIcon.Name = "sys_caption_icon";
                    this._WindowIcon.Enabled = false;
                    this._WindowIcon.Style = this.Style;
                    this._WindowIcon.IsSystemIcon = true;
                    this._WindowIcon.DesignTimeVisible = false;
                    this._WindowIcon.CanCustomize = false;
                    this._WindowIcon.QueryIconOnPaint = true;
                    this._WindowIcon.MouseDown += new MouseEventHandler(this.WindowIconMouseDown);
                    this._WindowIcon.DoubleClick += new EventHandler(this.WindowIconDoubleClick);
                    this._CaptionContainer.SubItems._Add(this._WindowIcon, 0);
                }
            }
            else if (effectiveStyle == eDotNetBarStyle.Windows7)
            {
                if (this._WindowIcon == null)
                {
                    this._IconSeparator = new Separator("sys_caption_separator");
                    this._IconSeparator.FixedSize = new Size(3, 12);
                    this._IconSeparator.SetSystemItem(true);
                    this._IconSeparator.DesignTimeVisible = false;
                    this._IconSeparator.CanCustomize = false;
                    this._CaptionContainer.SubItems._Add(this._IconSeparator, 0);
                    this._WindowIcon = new FastReport.DevComponents.DotNetBar.SystemCaptionItem();
                    this._WindowIcon.Name = "sys_caption_icon";
                    this._WindowIcon.Enabled = false;
                    this._WindowIcon.Style = this.Style;
                    this._WindowIcon.IsSystemIcon = true;
                    this._WindowIcon.QueryIconOnPaint = true;
                    this._WindowIcon.DesignTimeVisible = false;
                    this._WindowIcon.CanCustomize = false;
                    this._WindowIcon.MouseDown += new MouseEventHandler(this.WindowIconMouseDown);
                    this._CaptionContainer.SubItems._Add(this._WindowIcon, 0);
                }
            }
            else if (!StyleManager.IsMetro(effectiveStyle))
            {
                if (this._WindowIcon != null)
                {
                    if (this._CaptionContainer.SubItems.Contains(this._WindowIcon))
                    {
                        this._CaptionContainer.SubItems._Remove(this._WindowIcon);
                    }
                    this._WindowIcon.MouseDown -= new MouseEventHandler(this.WindowIconMouseDown);
                    this._WindowIcon.DoubleClick -= new EventHandler(this.WindowIconDoubleClick);
                    this._WindowIcon.Dispose();
                    this._WindowIcon = null;
                    if (this._CaptionContainer.SubItems.Contains(this._IconSeparator))
                    {
                        this._CaptionContainer.SubItems._Remove(this._IconSeparator);
                    }
                    this._IconSeparator.Dispose();
                    this._IconSeparator = null;
                }
            }
            else if (this._WindowIcon == null)
            {
                this._IconSeparator = new Separator("sys_caption_separator");
                this._IconSeparator.FixedSize = new Size(3, 14);
                this._IconSeparator.SetSystemItem(true);
                this._IconSeparator.DesignTimeVisible = false;
                this._IconSeparator.CanCustomize = false;
                this._CaptionContainer.SubItems._Add(this._IconSeparator, 0);
                this._WindowIcon = new FastReport.DevComponents.DotNetBar.SystemCaptionItem();
                this._WindowIcon.Name = "sys_caption_icon";
                this._WindowIcon.Enabled = false;
                this._WindowIcon.Style = this.Style;
                this._WindowIcon.IsSystemIcon = true;
                this._WindowIcon.DesignTimeVisible = false;
                this._WindowIcon.CanCustomize = false;
                this._WindowIcon.QueryIconOnPaint = true;
                this._WindowIcon.MouseDown += new MouseEventHandler(this.WindowIconMouseDown);
                this._WindowIcon.DoubleClick += new EventHandler(this.WindowIconDoubleClick);
                this._CaptionContainer.SubItems._Add(this._WindowIcon, 0);
            }
            base.OnStyleChanged();
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                this._ItemContainer.Paint(pa);
                if (this._TabStrip.CaptionVisible)
                {
                    this._CaptionContainer.Paint(pa);
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                this._ItemContainer.Bounds = this.GetItemContainerBounds();
                this._ItemContainer.RecalcSize();
                if (this._ItemContainer.HeightInternal < 0)
                {
                    this._ItemContainer.HeightInternal = 0;
                }
                bool flag = false;
                if (!this._TabStrip.CaptionVisible)
                {
                    int heightInternal = this._ItemContainer.HeightInternal;
                    this.HeightInternal = heightInternal;
                }
                else
                {
                    this._CaptionContainer.Bounds = this.GetCaptionContainerBounds();
                    this._CaptionContainer.RecalcSize();
                    Size frameBorderSize = SystemInformation.FrameBorderSize;
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        Form form = containerControl.FindForm();
                        if (form != null)
                        {
                            if (this._WindowIcon != null)
                            {
                                this._WindowIcon.SetVisibleDirect(form.ShowIcon && this._TabStrip.ShowIcon);
                            }
                            if (this._IconSeparator != null)
                            {
                                this._IconSeparator.SetVisibleDirect(form.ShowIcon && this._TabStrip.ShowIcon);
                            }
                        }
                        MetroAppForm form2 = form as MetroAppForm;
                        if (form2 != null)
                        {
                            NonClientInfo nonClientInfo = form2.GetNonClientInfo();
                            frameBorderSize.Width = nonClientInfo.LeftBorder;
                            frameBorderSize.Height = nonClientInfo.BottomBorder;
                        }
                    }
                    if ((this._TabStrip.CaptionHeight == 0) && (this._SystemCaptionItem.TopInternal < (frameBorderSize.Height - 1)))
                    {
                        Control control2 = this.ContainerControl as Control;
                        Form form3 = null;
                        if (control2 != null)
                        {
                            form3 = control2.FindForm();
                        }
                        if ((form3 != null) && (form3.WindowState == FormWindowState.Maximized))
                        {
                            flag = true;
                        }
                        if (flag)
                        {
                            this._SystemCaptionItem.TopInternal = 1;
                            if (this._WindowIcon != null)
                            {
                                this._WindowIcon.TopInternal = 1;
                            }
                        }
                        else
                        {
                            this._SystemCaptionItem.TopInternal = frameBorderSize.Height - 4;
                            if (this._WindowIcon != null)
                            {
                                this._WindowIcon.TopInternal = frameBorderSize.Height - 5;
                            }
                        }
                    }
                    if (Environment.OSVersion.Version.Major < 6)
                    {
                        int num3 = 0;
                        foreach (BaseItem item2 in this._CaptionContainer.SubItems)
                        {
                            if ((item2.HeightInternal < this._SystemCaptionItem.HeightInternal) && (!ReferenceEquals(item2, this._IconSeparator) && !ReferenceEquals(item2, this._WindowIcon)))
                            {
                                item2.TopInternal = this._SystemCaptionItem.Bounds.Bottom - (item2.HeightInternal + ((item2 is LabelItem) ? 2 : 0));
                                num3 = Math.Max(item2.Bounds.Bottom, num3);
                            }
                        }
                        if (this._CaptionContainer.MoreItems != null)
                        {
                            DisplayMoreItem moreItems = this._CaptionContainer.MoreItems;
                            moreItems.TopInternal += this._SystemCaptionItem.HeightInternal - this._CaptionContainer.MoreItems.HeightInternal;
                        }
                        if (num3 > this._CaptionContainer.HeightInternal)
                        {
                            this._CaptionContainer.SetDisplayRectangle(new Rectangle(this._CaptionContainer.Bounds.X, this._CaptionContainer.Bounds.Y, this._CaptionContainer.Bounds.Width, num3));
                        }
                    }
                    else
                    {
                        int num = 3;
                        if (flag)
                        {
                            num++;
                        }
                        int num2 = 0;
                        foreach (BaseItem item in this._CaptionContainer.SubItems)
                        {
                            if (!(item is ApplicationButton) && (!(item is MetroAppButton) && (!ReferenceEquals(item, this._SystemCaptionItem) && !ReferenceEquals(item, this._IconSeparator))))
                            {
                                item.TopInternal += num;
                            }
                            else if (ReferenceEquals(item, this._IconSeparator))
                            {
                                item.TopInternal += flag ? 2 : 1;
                            }
                            num2 = Math.Max(item.Bounds.Bottom, num2);
                        }
                        if (this._CaptionContainer.MoreItems != null)
                        {
                            DisplayMoreItem moreItems = this._CaptionContainer.MoreItems;
                            moreItems.TopInternal += num;
                        }
                        if (num2 > this._CaptionContainer.HeightInternal)
                        {
                            this._CaptionContainer.SetDisplayRectangle(new Rectangle(this._CaptionContainer.Bounds.X, this._CaptionContainer.Bounds.Y, this._CaptionContainer.Bounds.Width, num2));
                        }
                    }
                    this.HeightInternal = (this._ItemContainer.HeightInternal != 0) ? this._ItemContainer.Bounds.Bottom : this._CaptionContainer.HeightInternal;
                }
                base.RecalcSize();
            }
        }

        internal void ReleaseSystemFocus()
        {
            this._ItemContainer.ReleaseSystemFocus();
            if (this._TabStrip.CaptionVisible)
            {
                this._CaptionContainer.ReleaseSystemFocus();
            }
        }

        internal void SetSystemFocus()
        {
            if (this._TabStrip.CaptionVisible && (this._ItemContainer.ExpandedItem() == null))
            {
                this._CaptionContainer.SetSystemFocus();
            }
            else
            {
                this._ItemContainer.SetSystemFocus();
            }
        }

        private void SettingsButtonClick(object sender, EventArgs e)
        {
            MetroTabStrip containerControl = this.ContainerControl as MetroTabStrip;
            if (containerControl != null)
            {
                MetroShell parent = containerControl.Parent as MetroShell;
                if (parent != null)
                {
                    parent.InvokeSettingsButtonClick(e);
                }
            }
        }

        private void WindowIconDoubleClick(object sender, EventArgs e)
        {
            if (this._TabStrip != null)
            {
                this._TabStrip.CloseParentForm();
            }
        }

        private void WindowIconMouseDown(object sender, MouseEventArgs e)
        {
            MetroTabStrip containerControl = this.ContainerControl as MetroTabStrip;
            if (containerControl != null)
            {
                Point p = new Point(this._WindowIcon.LeftInternal, this._WindowIcon.Bounds.Bottom + 1);
                containerControl.ShowSystemMenu(containerControl.PointToScreen(p));
            }
        }

        public SimpleItemContainer RibbonStripContainer =>
            this._ItemContainer;

        public GenericItemContainer CaptionContainer =>
            this._CaptionContainer;

        public FastReport.DevComponents.DotNetBar.SystemCaptionItem SystemCaptionItem =>
            this._SystemCaptionItem;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.Expanded;
            set
            {
                base.Expanded = value;
                if (!value)
                {
                    foreach (BaseItem item in this.SubItems)
                    {
                        item.Expanded = false;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override Size SubItemsImageSize
        {
            get => 
                base.SubItemsImageSize;
            set
            {
            }
        }

        public bool SettingsButtonVisible
        {
            get => 
                this._Settings.Visible;
            set
            {
                if (value != this._Settings.Visible)
                {
                    this._Settings.Visible = value;
                    this.RecalcSize();
                }
            }
        }

        public bool HelpButtonVisible
        {
            get => 
                this._Help.Visible;
            set
            {
                if (value != this._Help.Visible)
                {
                    this._Help.Visible = value;
                    this.RecalcSize();
                }
            }
        }

        public string SettingsButtonText
        {
            get => 
                this._SettingsButtonText;
            set
            {
                if (value != this._SettingsButtonText)
                {
                    string oldValue = this._SettingsButtonText;
                    this._SettingsButtonText = value;
                    this.OnSettingsButtonTextChanged(oldValue, value);
                }
            }
        }

        public string HelpButtonText
        {
            get => 
                this._HelpButtonText;
            set
            {
                if (value != this._HelpButtonText)
                {
                    string oldValue = this._HelpButtonText;
                    this._HelpButtonText = value;
                    this.OnHelpButtonTextChanged(oldValue, value);
                }
            }
        }
    }
}

