namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ProvideProperty("Dock", typeof(BaseItem)), Designer("FastReport.DevComponents.DotNetBar.Design.ItemContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class ItemDockContainer : ImageItem, IExtenderProvider, IDesignTimeProvider
    {
        private ElementStyle _BackgroundStyle = new ElementStyle();
        private Rectangle _DesignerSelectionRectangle = Rectangle.Empty;
        private Size _EmptyDesignTimeSize = new Size(0x18, 0x18);
        private bool _Offsetting;
        private ItemDisplay _ItemDisplay;
        private Dictionary<BaseItem, eItemDock> _ItemDock = new Dictionary<BaseItem, eItemDock>();
        private bool _LastChildFill = true;
        private bool _SystemContainer;

        public ItemDockContainer()
        {
            base.m_IsContainer = true;
            this._BackgroundStyle.StyleChanged += new EventHandler(this.BackgroundStyleChanged);
        }

        private unsafe void ArrangeItems(Rectangle bounds)
        {
            BaseItem lastVisibleItem = this.LastVisibleItem;
            Rectangle rectangle = bounds;
            foreach (BaseItem item2 in base.m_SubItems)
            {
                if (!item2.Visible)
                {
                    continue;
                }
                eItemDock dock = this.GetDock(item2);
                if (this._LastChildFill && ReferenceEquals(item2, lastVisibleItem))
                {
                    item2.LeftInternal = rectangle.Left;
                    item2.TopInternal = rectangle.Top;
                    item2.WidthInternal = rectangle.Width;
                    item2.HeightInternal = rectangle.Height;
                    continue;
                }
                if (dock == eItemDock.Left)
                {
                    item2.LeftInternal = rectangle.Left;
                    item2.TopInternal = rectangle.Top;
                    item2.HeightInternal = rectangle.Height;
                    if (item2.WidthInternal <= rectangle.Width)
                    {
                        Rectangle* rectanglePtr1 = &rectangle;
                        rectanglePtr1.Width -= item2.WidthInternal;
                        Rectangle* rectanglePtr2 = &rectangle;
                        rectanglePtr2.X += item2.WidthInternal;
                        continue;
                    }
                    if (rectangle.Width <= 0)
                    {
                        continue;
                    }
                    Rectangle* rectanglePtr3 = &rectangle;
                    rectanglePtr3.X += rectangle.Width;
                    rectangle.Width = 0;
                    continue;
                }
                if (dock == eItemDock.Right)
                {
                    item2.HeightInternal = rectangle.Height;
                    if (item2.WidthInternal <= rectangle.Width)
                    {
                        item2.LeftInternal = rectangle.Right - item2.WidthInternal;
                        item2.TopInternal = rectangle.Top;
                        Rectangle* rectanglePtr4 = &rectangle;
                        rectanglePtr4.Width -= item2.WidthInternal;
                        continue;
                    }
                    item2.LeftInternal = rectangle.Left;
                    item2.TopInternal = rectangle.Top;
                    if (rectangle.Width <= 0)
                    {
                        continue;
                    }
                    Rectangle* rectanglePtr5 = &rectangle;
                    rectanglePtr5.X += rectangle.Width;
                    rectangle.Width = 0;
                    continue;
                }
                if (dock == eItemDock.Top)
                {
                    item2.LeftInternal = rectangle.Left;
                    item2.TopInternal = rectangle.Top;
                    item2.WidthInternal = rectangle.Width;
                    if (item2.HeightInternal <= rectangle.Height)
                    {
                        Rectangle* rectanglePtr6 = &rectangle;
                        rectanglePtr6.Height -= item2.HeightInternal;
                        Rectangle* rectanglePtr7 = &rectangle;
                        rectanglePtr7.Y += item2.HeightInternal;
                        continue;
                    }
                    if (rectangle.Height <= 0)
                    {
                        continue;
                    }
                    Rectangle* rectanglePtr8 = &rectangle;
                    rectanglePtr8.Y += rectangle.Height;
                    rectangle.Height = 0;
                    continue;
                }
                if (dock == eItemDock.Bottom)
                {
                    item2.WidthInternal = rectangle.Width;
                    if (item2.HeightInternal <= rectangle.Height)
                    {
                        item2.LeftInternal = rectangle.Left;
                        item2.TopInternal = rectangle.Bottom - item2.HeightInternal;
                        Rectangle* rectanglePtr9 = &rectangle;
                        rectanglePtr9.Height -= item2.HeightInternal;
                        continue;
                    }
                    item2.LeftInternal = rectangle.Left;
                    item2.TopInternal = rectangle.Top;
                    if (rectangle.Height > 0)
                    {
                        Rectangle* rectanglePtr10 = &rectangle;
                        rectanglePtr10.Y += rectangle.Height;
                        rectangle.Height = 0;
                    }
                }
            }
        }

        private void BackgroundStyleChanged(object sender, EventArgs e)
        {
            base.OnAppearanceChanged();
        }

        public override BaseItem Copy()
        {
            ItemDockContainer objCopy = new ItemDockContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            base.CopyToItem(copy);
            ((ItemDockContainer) copy).LastChildFill = this._LastChildFill;
        }

        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before)
        {
            DesignTimeProviderContainer.DrawReversibleMarker(this, iPos, Before);
        }

        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem) => 
            this.GetContainerInsertPosition(pScreen, dragItem);

        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
            DesignTimeProviderContainer.InsertItemAt(this, objItem, iPos, Before);
        }

        protected virtual unsafe Rectangle GetClipRectangle()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this._BackgroundStyle, out dispose);
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(elementStyle);
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(elementStyle);
            Rectangle* rectanglePtr3 = &displayRectangle;
            rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(elementStyle);
            Rectangle* rectanglePtr4 = &displayRectangle;
            rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
            if (dispose)
            {
                elementStyle.Dispose();
            }
            return displayRectangle;
        }

        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem) => 
            DesignTimeProviderContainer.GetInsertPosition(this, pScreen, dragItem);

        [DefaultValue(0)]
        public eItemDock GetDock(BaseItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item cannot be null");
            }
            eItemDock left = eItemDock.Left;
            return (!this._ItemDock.TryGetValue(item, out left) ? eItemDock.Left : left);
        }

        protected virtual Size GetEmptyDesignTimeSize() => 
            this._EmptyDesignTimeSize;

        internal ItemDisplay GetItemDisplay()
        {
            this._ItemDisplay ??= new ItemDisplay();
            return this._ItemDisplay;
        }

        internal void InternalCopyToItem(ButtonItem copy)
        {
            this.CopyToItem(copy);
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if (this.DesignMode && !this.SystemContainer)
            {
                BaseItem objA = this.ItemAtLocation(objArg.X, objArg.Y);
                if (ReferenceEquals(objA, this) && (!objA.DesignMode || objA.DesignTimeVisible))
                {
                    IOwner owner = base.GetOwner() as IOwner;
                    if (owner != null)
                    {
                        owner.SetFocusItem(this);
                        return;
                    }
                }
            }
            else if (!this.DisplayRectangle.Contains(objArg.X, objArg.Y))
            {
                if (this.DesignMode)
                {
                    IOwner owner = base.GetOwner() as IOwner;
                    if (owner != null)
                    {
                        owner.SetFocusItem(null);
                    }
                    this.LeaveHotSubItem(null);
                }
                return;
            }
            base.InternalMouseDown(objArg);
        }

        public override BaseItem ItemAtLocation(int x, int y)
        {
            if (this.DesignMode && (!this.SystemContainer && (!this._DesignerSelectionRectangle.IsEmpty && this._DesignerSelectionRectangle.Contains(x, y))))
            {
                return this;
            }
            if (!this.Visible || !this.DisplayRectangle.Contains(x, y))
            {
                return null;
            }
            if (base.m_SubItems != null)
            {
                using (IEnumerator enumerator = base.m_SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        BaseItem item3;
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (current.IsContainer)
                        {
                            BaseItem item2 = current.ItemAtLocation(x, y);
                            if (item2 == null)
                            {
                                continue;
                            }
                            item3 = item2;
                        }
                        else
                        {
                            if (!current.Visible && !base.IsOnCustomizeMenu)
                            {
                                continue;
                            }
                            if (!current.Displayed || (!current.DisplayRectangle.Contains(x, y) || (this.DesignMode && !this.DisplayRectangle.IntersectsWith(current.DisplayRectangle))))
                            {
                                continue;
                            }
                            item3 = current;
                        }
                        return item3;
                    }
                }
            }
            return ((!this.DisplayRectangle.Contains(x, y) || this.SystemContainer) ? null : this);
        }

        private unsafe Rectangle LayoutItems(Rectangle bounds)
        {
            Rectangle rectangle = new Rectangle();
            BaseItem lastVisibleItem = this.LastVisibleItem;
            foreach (BaseItem item2 in base.m_SubItems)
            {
                if (!item2.Visible)
                {
                    item2.Displayed = false;
                    continue;
                }
                item2.Displayed = true;
                item2.RecalcSize();
                eItemDock dock = this.GetDock(item2);
                if (this._LastChildFill && ReferenceEquals(item2, lastVisibleItem))
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Width += item2.WidthInternal;
                    if (item2.HeightInternal <= rectangle.Height)
                    {
                        continue;
                    }
                    rectangle.Height = item2.HeightInternal;
                    continue;
                }
                if ((dock == eItemDock.Left) || (dock == eItemDock.Right))
                {
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.Width += item2.WidthInternal;
                    if (item2.HeightInternal <= rectangle.Height)
                    {
                        continue;
                    }
                    rectangle.Height = item2.HeightInternal;
                    continue;
                }
                if ((dock == eItemDock.Top) || (dock == eItemDock.Bottom))
                {
                    Rectangle* rectanglePtr3 = &rectangle;
                    rectanglePtr3.Height += item2.HeightInternal;
                    if (item2.WidthInternal > rectangle.Width)
                    {
                        rectangle.Width = item2.WidthInternal;
                    }
                }
            }
            if (bounds.Width < rectangle.Width)
            {
                bounds.Width = rectangle.Width;
            }
            if (bounds.Height < rectangle.Height)
            {
                bounds.Height = rectangle.Height;
            }
            if (!this.Stretch && (rectangle.Height < bounds.Height))
            {
                bounds.Height = rectangle.Height;
            }
            this.ArrangeItems(bounds);
            return bounds;
        }

        internal void OffsetSubItems(Point offset)
        {
            if (!this._Offsetting && !offset.IsEmpty)
            {
                try
                {
                    this._Offsetting = true;
                    BaseItem[] array = new BaseItem[this.SubItems.Count];
                    this.SubItems.CopyTo(array, 0);
                    foreach (BaseItem item in array)
                    {
                        Rectangle bounds = item.Bounds;
                        bounds.Offset(offset);
                        item.Bounds = bounds;
                    }
                }
                finally
                {
                    this._Offsetting = false;
                }
            }
        }

        protected override void OnExternalSizeChange()
        {
            if (!this.SuspendLayout)
            {
                this.ArrangeItems(base.m_Rect);
            }
            base.OnExternalSizeChange();
        }

        protected override void OnLeftLocationChanged(int oldValue)
        {
            base.OnLeftLocationChanged(oldValue);
            Point offset = new Point(this.LeftInternal - oldValue, 0);
            this.OffsetSubItems(offset);
        }

        protected override void OnTopLocationChanged(int oldValue)
        {
            base.OnTopLocationChanged(oldValue);
            Point offset = new Point(0, this.TopInternal - oldValue);
            this.OffsetSubItems(offset);
        }

        public override unsafe void Paint(ItemPaintArgs p)
        {
            Rectangle displayRectangle;
            Image image;
            ItemContainer parent;
            Graphics g = p.Graphics;
            Region clip = null;
            bool flag = false;
            this.PaintBackground(p);
            clip = g.Clip;
            g.SetClip(this.GetClipRectangle(), CombineMode.Intersect);
            flag = true;
            this.GetItemDisplay().Paint(this, p);
            if (flag)
            {
                if (clip != null)
                {
                    g.Clip = clip;
                }
                else
                {
                    g.ResetClip();
                }
            }
            if (!this.DesignMode || (this.SystemContainer || !p.DesignerSelection))
            {
                goto TR_0003;
            }
            else
            {
                displayRectangle = this.DisplayRectangle;
                Pen pen = null;
                pen = !this.Focused ? new Pen(Color.FromArgb(80, Color.Black), 1f) : new Pen(Color.FromArgb(190, Color.Navy), 1f);
                pen.DashStyle = DashStyle.Dot;
                DisplayHelp.DrawRoundedRectangle(g, pen, displayRectangle, 3);
                pen.Dispose();
                pen = null;
                image = BarFunctions.LoadBitmap("SystemImages.AddMoreItemsContainer.png");
                if (!(this.Parent is ItemContainer) || ((ItemContainer) this.Parent).SystemContainer)
                {
                    goto TR_0004;
                }
                else
                {
                    parent = this.Parent as ItemContainer;
                }
            }
            goto TR_000A;
        TR_0000:
            parent = parent.Parent as ItemContainer;
            goto TR_000A;
        TR_0001:
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.X += image.Width + 1;
            goto TR_0000;
        TR_0003:
            base.DrawInsertMarker(p.Graphics);
            return;
        TR_0004:
            this._DesignerSelectionRectangle = new Rectangle(displayRectangle.X + 1, displayRectangle.Y + 1, image.Width, image.Height);
            g.DrawImageUnscaled(image, this._DesignerSelectionRectangle.Location);
            goto TR_0003;
        TR_000A:
            while (true)
            {
                if ((parent != null) && !parent.SystemContainer)
                {
                    if (!new Rectangle(parent.DisplayRectangle.Location, image.Size).Contains(this.DisplayRectangle.Location))
                    {
                        goto TR_0000;
                    }
                    else if (((displayRectangle.X + image.Width) + 1) <= this.DisplayRectangle.Right)
                    {
                        goto TR_0001;
                    }
                    else
                    {
                        displayRectangle.X = this.DisplayRectangle.X;
                        if ((displayRectangle.Y + image.Height) < this.DisplayRectangle.Bottom)
                        {
                            Rectangle* rectanglePtr1 = &displayRectangle;
                            rectanglePtr1.Y += image.Height + 1;
                            goto TR_0001;
                        }
                    }
                }
                break;
            }
            goto TR_0004;
        }

        protected virtual void PaintBackground(ItemPaintArgs p)
        {
            this._BackgroundStyle.SetColorScheme(p.Colors);
            Graphics g = p.Graphics;
            ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(this._BackgroundStyle, g, this.DisplayRectangle));
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                if ((this.SubItems.Count != 0) && (base.VisibleSubItems != 0))
                {
                    base.m_Rect = this.LayoutItems(base.m_Rect);
                    base.RecalcSize();
                }
                else
                {
                    if (this.DesignMode && !this.SystemContainer)
                    {
                        base.m_Rect.Size = this.GetEmptyDesignTimeSize();
                    }
                    else
                    {
                        base.m_Rect = Rectangle.Empty;
                    }
                    base.RecalcSize();
                }
            }
        }

        [Localizable(true)]
        public void SetDock(BaseItem item, eItemDock dock)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item cannot be null");
            }
            if (dock == eItemDock.Left)
            {
                if (this._ItemDock.ContainsKey(item))
                {
                    this._ItemDock.Remove(item);
                }
            }
            else if (this._ItemDock.ContainsKey(item))
            {
                this._ItemDock[item] = dock;
            }
            else
            {
                this._ItemDock.Add(item, dock);
            }
            if (this.DesignMode)
            {
                this.NeedRecalcSize = true;
                this.Refresh();
            }
        }

        bool IExtenderProvider.CanExtend(object extendee)
        {
            BaseItem item = extendee as BaseItem;
            return ((item != null) && this.SubItems.Contains(item));
        }

        private BaseItem LastVisibleItem
        {
            get
            {
                for (int i = this.SubItems.Count - 1; i >= 0; i--)
                {
                    BaseItem item = this.SubItems[i];
                    if (item.Visible)
                    {
                        return item;
                    }
                }
                return null;
            }
        }

        [Category("Appearance"), Description("Indicates whether the last child element within a ItemDockContainer stretches to fill the remaining available space."), DefaultValue(true)]
        public bool LastChildFill
        {
            get => 
                this._LastChildFill;
            set
            {
                this._LastChildFill = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Browsable(false)]
        public bool SystemContainer
        {
            get => 
                this._SystemContainer;
            internal set => 
                this._SystemContainer = value;
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Rectangle Bounds
        {
            get => 
                base.Bounds;
            set
            {
                Point offset = new Point(value.X - base.m_Rect.X, value.Y - base.m_Rect.Y);
                base.Bounds = value;
                if (!offset.IsEmpty)
                {
                    this.OffsetSubItems(offset);
                }
            }
        }
    }
}

