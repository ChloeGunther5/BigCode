namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class RibbonStripContainerItem : ImageItem, IDesignTimeProvider
    {
        private RibbonTabItemContainer m_ItemContainer;
        private CaptionItemContainer m_CaptionContainer;
        private FastReport.DevComponents.DotNetBar.SystemCaptionItem m_SystemCaptionItem;
        private RibbonStrip m_RibbonStrip;
        private FastReport.DevComponents.DotNetBar.SystemCaptionItem _WindowIcon;
        private Separator _IconSeparator;
        private List<BaseItem> _HiddenCaptionItems = new List<BaseItem>();
        private bool _MetroBackstageOpen;

        public RibbonStripContainerItem(RibbonStrip parent)
        {
            this.m_RibbonStrip = parent;
            base.m_IsContainer = true;
            this.AccessibleRole = AccessibleRole.Grouping;
            this.m_ItemContainer = new RibbonTabItemContainer();
            this.m_ItemContainer.ContainerControl = parent;
            this.m_ItemContainer.GlobalItem = false;
            this.m_ItemContainer.WrapItems = false;
            this.m_ItemContainer.EventHeight = false;
            this.m_ItemContainer.UseMoreItemsButton = false;
            this.m_ItemContainer.Stretch = true;
            this.m_ItemContainer.Displayed = true;
            this.m_ItemContainer.SystemContainer = true;
            this.m_ItemContainer.PaddingTop = 0;
            this.m_ItemContainer.PaddingBottom = 0;
            this.m_ItemContainer.ItemSpacing = 1;
            this.m_CaptionContainer = new CaptionItemContainer();
            this.m_CaptionContainer.ContainerControl = parent;
            this.m_CaptionContainer.GlobalItem = false;
            this.m_CaptionContainer.WrapItems = false;
            this.m_CaptionContainer.EventHeight = false;
            this.m_CaptionContainer.EqualButtonSize = false;
            this.m_CaptionContainer.ToolbarItemsAlign = eContainerVerticalAlignment.Top;
            this.m_CaptionContainer.UseMoreItemsButton = false;
            this.m_CaptionContainer.Stretch = true;
            this.m_CaptionContainer.Displayed = true;
            this.m_CaptionContainer.SystemContainer = true;
            this.m_CaptionContainer.PaddingBottom = 0;
            this.m_CaptionContainer.PaddingTop = 0;
            this.m_CaptionContainer.ItemSpacing = 1;
            this.m_CaptionContainer.TrackSubItemsImageSize = false;
            this.m_CaptionContainer.ItemAdded += new EventHandler(this.CaptionContainerNewItemAdded);
            this.SubItems.Add(this.m_CaptionContainer);
            this.SubItems.Add(this.m_ItemContainer);
            FastReport.DevComponents.DotNetBar.SystemCaptionItem item = new FastReport.DevComponents.DotNetBar.SystemCaptionItem {
                RestoreEnabled = false,
                IsSystemIcon = false,
                ItemAlignment = eItemAlignment.Far
            };
            this.m_CaptionContainer.SubItems.Add(item);
            this.m_SystemCaptionItem = item;
        }

        private void CaptionContainerNewItemAdded(object sender, EventArgs e)
        {
            if ((sender is BaseItem) && (!((sender as BaseItem) is FastReport.DevComponents.DotNetBar.SystemCaptionItem) && this.m_CaptionContainer.SubItems.Contains(this.m_SystemCaptionItem)))
            {
                this.m_CaptionContainer.SubItems._Remove(this.m_SystemCaptionItem);
                this.m_CaptionContainer.SubItems._Add(this.m_SystemCaptionItem);
            }
        }

        public override void ContainerLostFocus(bool appLostFocus)
        {
            base.ContainerLostFocus(appLostFocus);
            this.m_ItemContainer.ContainerLostFocus(appLostFocus);
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.ContainerLostFocus(appLostFocus);
            }
        }

        public override BaseItem Copy()
        {
            RibbonStripContainerItem objCopy = new RibbonStripContainerItem(this.m_RibbonStrip);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            RibbonStripContainerItem objCopy = copy as RibbonStripContainerItem;
            base.CopyToItem(objCopy);
        }

        protected override void Dispose(bool disposing)
        {
            this.m_CaptionContainer.ItemAdded -= new EventHandler(this.CaptionContainerNewItemAdded);
            base.Dispose(disposing);
        }

        public void DrawReversibleMarker(int iPos, bool Before)
        {
        }

        private Rectangle GetCaptionContainerBounds() => 
            this.m_RibbonStrip.GetCaptionContainerBounds();

        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem)
        {
            InsertPosition insertPosition = this.m_ItemContainer.GetInsertPosition(pScreen, DragItem);
            if ((insertPosition == null) && this.m_RibbonStrip.CaptionVisible)
            {
                insertPosition = this.m_CaptionContainer.GetInsertPosition(pScreen, DragItem);
            }
            return insertPosition;
        }

        private Rectangle GetItemContainerBounds() => 
            this.m_RibbonStrip.GetItemContainerBounds();

        public void InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
        }

        public override void InternalClick(MouseButtons mb, Point mpos)
        {
            this.m_ItemContainer.InternalClick(mb, mpos);
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalClick(mb, mpos);
            }
        }

        public override void InternalDoubleClick(MouseButtons mb, Point mpos)
        {
            this.m_ItemContainer.InternalDoubleClick(mb, mpos);
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalDoubleClick(mb, mpos);
            }
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            BaseItem item = this.ExpandedItem();
            item ??= this.m_CaptionContainer.ExpandedItem();
            item ??= this.m_ItemContainer.ExpandedItem();
            if ((item != null) && this.m_RibbonStrip.CaptionVisible)
            {
                if (ReferenceEquals(item.Parent, this.m_ItemContainer))
                {
                    this.m_ItemContainer.InternalKeyDown(objArg);
                }
                else
                {
                    this.m_CaptionContainer.InternalKeyDown(objArg);
                }
            }
            else
            {
                this.m_ItemContainer.InternalKeyDown(objArg);
                if (!objArg.Handled && this.m_RibbonStrip.CaptionVisible)
                {
                    this.m_CaptionContainer.InternalKeyDown(objArg);
                }
            }
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            this.m_ItemContainer.InternalMouseDown(objArg);
            if (this.m_RibbonStrip.CaptionVisible && ((this.DesignMode && (this.m_CaptionContainer.ItemAtLocation(objArg.X, objArg.Y) != null)) || !this.DesignMode))
            {
                this.m_CaptionContainer.InternalMouseDown(objArg);
            }
        }

        public override void InternalMouseHover()
        {
            this.m_ItemContainer.InternalMouseHover();
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalMouseHover();
            }
        }

        public override void InternalMouseLeave()
        {
            this.m_ItemContainer.InternalMouseLeave();
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalMouseLeave();
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            this.m_ItemContainer.InternalMouseMove(objArg);
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalMouseMove(objArg);
            }
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            this.m_ItemContainer.InternalMouseUp(objArg);
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.InternalMouseUp(objArg);
            }
        }

        public override BaseItem ItemAtLocation(int x, int y) => 
            !this.m_ItemContainer.DisplayRectangle.Contains(x, y) ? (!this.m_CaptionContainer.DisplayRectangle.Contains(x, y) ? null : this.m_CaptionContainer.ItemAtLocation(x, y)) : this.m_ItemContainer.ItemAtLocation(x, y);

        protected override void OnStyleChanged()
        {
            if ((this.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this.EffectiveStyle))
            {
                if (this._WindowIcon == null)
                {
                    this._IconSeparator = new Separator("sys_caption_separator");
                    this._IconSeparator.SetSystemItem(true);
                    this.m_CaptionContainer.SubItems._Add(this._IconSeparator, 0);
                    this._WindowIcon = new FastReport.DevComponents.DotNetBar.SystemCaptionItem();
                    this._WindowIcon.Name = "sys_caption_icon";
                    this._WindowIcon.Enabled = false;
                    this._WindowIcon.Style = this.Style;
                    this._WindowIcon.IsSystemIcon = true;
                    this._WindowIcon.QueryIconOnPaint = true;
                    this.m_CaptionContainer.SubItems._Add(this._WindowIcon, 0);
                }
            }
            else if (this.EffectiveStyle == eDotNetBarStyle.Windows7)
            {
                if (this._WindowIcon == null)
                {
                    this._IconSeparator = new Separator("sys_caption_separator");
                    this._IconSeparator.FixedSize = new Size(3, 12);
                    this._IconSeparator.SetSystemItem(true);
                    this.m_CaptionContainer.SubItems._Add(this._IconSeparator, 0);
                    this._WindowIcon = new FastReport.DevComponents.DotNetBar.SystemCaptionItem();
                    this._WindowIcon.Name = "sys_caption_icon";
                    this._WindowIcon.Enabled = false;
                    this._WindowIcon.Style = this.Style;
                    this._WindowIcon.IsSystemIcon = true;
                    this._WindowIcon.QueryIconOnPaint = true;
                    this.m_CaptionContainer.SubItems._Add(this._WindowIcon, 0);
                }
            }
            else if (this._WindowIcon != null)
            {
                if (this.m_CaptionContainer.SubItems.Contains(this._WindowIcon))
                {
                    this.m_CaptionContainer.SubItems._Remove(this._WindowIcon);
                }
                this._WindowIcon.Dispose();
                this._WindowIcon = null;
                if (this.m_CaptionContainer.SubItems.Contains(this._IconSeparator))
                {
                    this.m_CaptionContainer.SubItems._Remove(this._IconSeparator);
                }
                this._IconSeparator.Dispose();
                this._IconSeparator = null;
            }
            base.OnStyleChanged();
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                this.m_ItemContainer.Paint(pa);
                if (this.m_RibbonStrip.CaptionVisible)
                {
                    this.m_CaptionContainer.Paint(pa);
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                this.m_ItemContainer.Bounds = this.GetItemContainerBounds();
                this.m_ItemContainer.RecalcSize();
                if (this.m_ItemContainer.HeightInternal < 0)
                {
                    this.m_ItemContainer.HeightInternal = 0;
                }
                bool flag = false;
                bool isGlassEnabled = this.IsGlassEnabled;
                if (!this.m_RibbonStrip.CaptionVisible)
                {
                    int heightInternal = this.m_ItemContainer.HeightInternal;
                    if (this.m_RibbonStrip.TabGroupsVisible)
                    {
                        heightInternal += this.m_RibbonStrip.TabGroupHeight + 1;
                    }
                    this.HeightInternal = heightInternal;
                }
                else
                {
                    Size frameBorderSize = SystemInformation.FrameBorderSize;
                    Control containerControl = this.ContainerControl as Control;
                    Form form = null;
                    if (containerControl != null)
                    {
                        form = containerControl.FindForm();
                    }
                    if (form != null)
                    {
                        flag = form.WindowState == FormWindowState.Maximized;
                        if (this._WindowIcon != null)
                        {
                            this._WindowIcon.SetVisibleDirect(form.ShowIcon);
                        }
                    }
                    if (form is RibbonForm)
                    {
                        NonClientInfo nonClientInfo = ((RibbonForm) form).GetNonClientInfo();
                        frameBorderSize.Width = nonClientInfo.LeftBorder;
                        frameBorderSize.Height = nonClientInfo.BottomBorder;
                        if (this._WindowIcon != null)
                        {
                            this._WindowIcon.SetVisibleDirect(form.ShowIcon && ((RibbonForm) form).RenderFormIcon);
                        }
                    }
                    if (this._IconSeparator != null)
                    {
                        this._IconSeparator.SetVisibleDirect(this._WindowIcon.Visible);
                    }
                    this.m_CaptionContainer.Bounds = this.GetCaptionContainerBounds();
                    this.m_CaptionContainer.RecalcSize();
                    if ((this.m_RibbonStrip.CaptionHeight == 0) && (this.m_SystemCaptionItem.TopInternal < (frameBorderSize.Height - 1)))
                    {
                        if ((Environment.OSVersion.Version.Major >= 6) && !isGlassEnabled)
                        {
                            if (flag)
                            {
                                this.m_SystemCaptionItem.TopInternal = 1;
                                if (this._WindowIcon != null)
                                {
                                    this._WindowIcon.TopInternal = 1;
                                }
                            }
                            else
                            {
                                this.m_SystemCaptionItem.TopInternal = frameBorderSize.Height - 4;
                                if (this._WindowIcon != null)
                                {
                                    this._WindowIcon.TopInternal = Math.Max(0, frameBorderSize.Height - 5);
                                }
                            }
                        }
                        else
                        {
                            this.m_SystemCaptionItem.TopInternal = ((this.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this.EffectiveStyle)) ? 1 : 0;
                            if (isGlassEnabled)
                            {
                                if (this._WindowIcon != null)
                                {
                                    this._WindowIcon.TopInternal = frameBorderSize.Height - 2;
                                }
                                if (this._IconSeparator != null)
                                {
                                    this._IconSeparator.TopInternal = frameBorderSize.Height - 4;
                                }
                            }
                            else
                            {
                                if (this._WindowIcon != null)
                                {
                                    this._WindowIcon.TopInternal = frameBorderSize.Height + 2;
                                }
                                if (this._IconSeparator != null)
                                {
                                    this._IconSeparator.TopInternal = frameBorderSize.Height;
                                }
                            }
                        }
                    }
                    if (Environment.OSVersion.Version.Major < 6)
                    {
                        int num3 = 0;
                        foreach (BaseItem item2 in this.m_CaptionContainer.SubItems)
                        {
                            if ((item2.HeightInternal < this.m_SystemCaptionItem.HeightInternal) && (!ReferenceEquals(item2, this._IconSeparator) && !ReferenceEquals(item2, this._WindowIcon)))
                            {
                                item2.TopInternal = this.m_SystemCaptionItem.Bounds.Bottom - (item2.HeightInternal + ((item2 is LabelItem) ? 2 : 0));
                                num3 = Math.Max(item2.Bounds.Bottom, num3);
                            }
                        }
                        if (this.m_CaptionContainer.MoreItems != null)
                        {
                            DisplayMoreItem moreItems = this.m_CaptionContainer.MoreItems;
                            moreItems.TopInternal += this.m_SystemCaptionItem.HeightInternal - this.m_CaptionContainer.MoreItems.HeightInternal;
                        }
                        if (num3 > this.m_CaptionContainer.HeightInternal)
                        {
                            this.m_CaptionContainer.SetDisplayRectangle(new Rectangle(this.m_CaptionContainer.Bounds.X, this.m_CaptionContainer.Bounds.Y, this.m_CaptionContainer.Bounds.Width, num3));
                        }
                    }
                    else
                    {
                        int num = 2;
                        if (!isGlassEnabled)
                        {
                            num++;
                        }
                        else if (flag)
                        {
                            num++;
                        }
                        int num2 = 0;
                        foreach (BaseItem item in this.m_CaptionContainer.SubItems)
                        {
                            if (!(item is ApplicationButton) && !ReferenceEquals(item, this.m_SystemCaptionItem))
                            {
                                item.TopInternal += num;
                            }
                            num2 = Math.Max(item.Bounds.Bottom, num2);
                        }
                        if (this.m_CaptionContainer.MoreItems != null)
                        {
                            DisplayMoreItem moreItems = this.m_CaptionContainer.MoreItems;
                            moreItems.TopInternal += num;
                        }
                        if (num2 > this.m_CaptionContainer.HeightInternal)
                        {
                            this.m_CaptionContainer.SetDisplayRectangle(new Rectangle(this.m_CaptionContainer.Bounds.X, this.m_CaptionContainer.Bounds.Y, this.m_CaptionContainer.Bounds.Width, num2));
                        }
                    }
                    this.HeightInternal = (this.m_ItemContainer.HeightInternal != 0) ? this.m_ItemContainer.Bounds.Bottom : this.m_CaptionContainer.HeightInternal;
                }
                base.RecalcSize();
            }
        }

        internal void ReleaseSystemFocus()
        {
            this.m_ItemContainer.ReleaseSystemFocus();
            if (this.m_RibbonStrip.CaptionVisible)
            {
                this.m_CaptionContainer.ReleaseSystemFocus();
            }
        }

        internal void SetSystemFocus()
        {
            if (this.m_RibbonStrip.CaptionVisible && (this.m_ItemContainer.ExpandedItem() == null))
            {
                this.m_CaptionContainer.SetSystemFocus();
            }
            else
            {
                this.m_ItemContainer.SetSystemFocus();
            }
        }

        public bool MetroBackstageOpen
        {
            get => 
                this._MetroBackstageOpen;
            internal set
            {
                if (this._MetroBackstageOpen != value)
                {
                    this._MetroBackstageOpen = value;
                    if (!value)
                    {
                        foreach (BaseItem item2 in this._HiddenCaptionItems)
                        {
                            item2.Displayed = true;
                            item2.LockDisplayedChange = false;
                        }
                        this._HiddenCaptionItems.Clear();
                        this.NeedRecalcSize = true;
                    }
                    else
                    {
                        foreach (BaseItem item in this.m_CaptionContainer.SubItems)
                        {
                            if (item.Visible && !ReferenceEquals(item, this.m_SystemCaptionItem))
                            {
                                item.Displayed = false;
                                item.LockDisplayedChange = true;
                                this._HiddenCaptionItems.Add(item);
                            }
                        }
                    }
                }
            }
        }

        private bool IsGlassEnabled
        {
            get
            {
                if (this.DesignMode || !this.m_RibbonStrip.CanSupportGlass)
                {
                    return false;
                }
                RibbonForm form = this.m_RibbonStrip.FindForm() as RibbonForm;
                return ((form == null) ? WinApi.IsGlassEnabled : form.IsGlassEnabled);
            }
        }

        public GenericItemContainer RibbonStripContainer =>
            this.m_ItemContainer;

        public GenericItemContainer CaptionContainer =>
            this.m_CaptionContainer;

        public FastReport.DevComponents.DotNetBar.SystemCaptionItem SystemCaptionItem =>
            this.m_SystemCaptionItem;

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
    }
}

