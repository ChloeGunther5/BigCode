namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ItemContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false), ToolboxItem(false)]
    public class ItemContainer : ImageItem, IDesignTimeProvider, IBlockExtended, IBlock
    {
        private eOrientation m_LayoutOrientation;
        private Size m_EmptyDesignTimeSize = new Size(0x18, 0x18);
        private bool m_SystemContainer;
        private int m_ItemSpacing = 1;
        private Rectangle m_DesignerSelectionRectangle = Rectangle.Empty;
        private bool m_ResizeItemsToFit = true;
        private eHorizontalItemsAlignment m_HorizontalItemAlignment;
        private eVerticalItemsAlignment m_VerticalItemAlignment;
        private Size m_MinimumSize = Size.Empty;
        private ElementStyle m_BackgroundStyle = new ElementStyle();
        private int m_BeginGroupSpacing;
        private bool m_MultiLine;
        private Size _FixedSize = Size.Empty;
        private Size _TitleSize = Size.Empty;
        private bool _FitOversizeItemIntoAvailableWidth;
        private bool _Offsetting;
        private SerialContentLayoutManager m_LayoutManager;
        private ItemDisplay m_ItemDisplay;
        private ElementStyle _TitleStyle;
        private bool _TitleVisible = true;
        private string _TitleText = "";
        private eTitlePosition _TitlePosition;

        public ItemContainer()
        {
            base.m_IsContainer = true;
            this.AutoCollapseOnClick = true;
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.m_BackgroundStyle.StyleChanged += new EventHandler(this.BackgroundStyleChanged);
            this._TitleStyle = new ElementStyle();
            this._TitleStyle.StyleChanged += new EventHandler(this.TitleStyleChanged);
        }

        private void BackgroundStyleChanged(object sender, EventArgs e)
        {
            base.OnAppearanceChanged();
        }

        private bool CanGetMouseFocus(BaseItem item) => 
            !(item is LabelItem);

        public override BaseItem Copy()
        {
            ItemContainer objCopy = new ItemContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem c)
        {
            ItemContainer objCopy = c as ItemContainer;
            objCopy.BackgroundStyle.ApplyStyle(this.m_BackgroundStyle);
            objCopy.HorizontalItemAlignment = this.HorizontalItemAlignment;
            objCopy.ItemSpacing = this.ItemSpacing;
            objCopy.LayoutOrientation = this.LayoutOrientation;
            objCopy.MinimumSize = this.MinimumSize;
            objCopy.MultiLine = this.MultiLine;
            objCopy.ResizeItemsToFit = this.ResizeItemsToFit;
            objCopy.VerticalItemAlignment = this.VerticalItemAlignment;
            base.CopyToItem(objCopy);
        }

        protected override void Dispose(bool disposing)
        {
            this.m_BackgroundStyle.StyleChanged -= new EventHandler(this.BackgroundStyleChanged);
            this.m_BackgroundStyle.Dispose();
            this._TitleStyle.StyleChanged -= new EventHandler(this.TitleStyleChanged);
            this._TitleStyle.Dispose();
            base.Dispose(disposing);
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

        private BlockLayoutManager GetBlockLayoutManager() => 
            new ItemBlockLayoutManager();

        protected virtual unsafe Rectangle GetClipRectangle()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this.m_BackgroundStyle, out dispose);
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

        private eContentAlignment GetContentAlignment() => 
            (this.m_HorizontalItemAlignment != eHorizontalItemsAlignment.Left) ? ((this.m_HorizontalItemAlignment != eHorizontalItemsAlignment.Center) ? eContentAlignment.Right : eContentAlignment.Center) : eContentAlignment.Left;

        protected virtual IContentLayout GetContentLayout()
        {
            if (this.m_LayoutManager == null)
            {
                this.m_LayoutManager = new SerialContentLayoutManager();
                this.m_LayoutManager.BlockSpacing = 1;
                this.m_LayoutManager.FitContainerOversize = false;
                this.m_LayoutManager.FitContainer = false;
                this.m_LayoutManager.BeforeNewBlockLayout += new LayoutManagerLayoutEventHandler(this.LayoutManager_BeforeNewBlockLayout);
            }
            this.m_LayoutManager.MultiLine = this.m_MultiLine;
            this.m_LayoutManager.EvenHeight = this.m_ResizeItemsToFit;
            this.m_LayoutManager.VerticalFitContainerWidth = (this.m_MinimumSize.Width > 0) && (this.m_LayoutOrientation == eOrientation.Vertical);
            this.m_LayoutManager.HorizontalFitContainerHeight = (this.m_MinimumSize.Height > 0) && (this.m_LayoutOrientation == eOrientation.Horizontal);
            this.m_LayoutManager.BlockLineAlignment = eContentVerticalAlignment.Top;
            this.m_LayoutManager.ContentAlignment = this.GetContentAlignment();
            this.m_LayoutManager.ContentVerticalAlignment = this.GetVerticalContentAlignment();
            this.m_LayoutManager.ContentOrientation = (this.LayoutOrientation == eOrientation.Horizontal) ? eContentOrientation.Horizontal : eContentOrientation.Vertical;
            this.m_LayoutManager.RightToLeft = false;
            Control containerControl = this.ContainerControl as Control;
            this.m_LayoutManager.RightToLeft = (containerControl != null) && (containerControl.RightToLeft == RightToLeft.Yes);
            this.m_LayoutManager.BlockSpacing = this.m_ItemSpacing - (this.IsGroupingContainer ? 1 : 0);
            return this.m_LayoutManager;
        }

        protected virtual unsafe Size GetEmptyDesignTimeSize()
        {
            Size emptyDesignTimeSize = this.m_EmptyDesignTimeSize;
            if (this.m_LayoutOrientation == eOrientation.Horizontal)
            {
                Size* sizePtr1 = &emptyDesignTimeSize;
                sizePtr1.Width += 12;
            }
            else
            {
                Size* sizePtr2 = &emptyDesignTimeSize;
                sizePtr2.Height += 12;
            }
            return emptyDesignTimeSize;
        }

        internal ItemDisplay GetItemDisplay()
        {
            this.m_ItemDisplay ??= new ItemDisplay();
            return this.m_ItemDisplay;
        }

        protected virtual unsafe Rectangle GetLayoutRectangle(Rectangle bounds)
        {
            bounds.Width ??= 0x10;
            bounds.Height ??= 0x10;
            if (this._FixedSize.Width > 0)
            {
                bounds.Width = this._FixedSize.Width;
            }
            else if (this.m_MinimumSize.Width > 0)
            {
                bounds.Width = this.m_MinimumSize.Width;
            }
            if (this._FixedSize.Height > 0)
            {
                bounds.Height = this._FixedSize.Height;
            }
            else if (this.m_MinimumSize.Height > 0)
            {
                bounds.Height = this.m_MinimumSize.Height;
            }
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this.m_BackgroundStyle, out dispose);
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(elementStyle);
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Y += ElementStyleLayout.TopWhiteSpace(elementStyle);
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(elementStyle);
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
            if (dispose)
            {
                elementStyle.Dispose();
            }
            if (!this._TitleSize.IsEmpty)
            {
                if (this._TitlePosition == eTitlePosition.Top)
                {
                    Rectangle* rectanglePtr5 = &bounds;
                    rectanglePtr5.Y += this._TitleSize.Height;
                    Rectangle* rectanglePtr6 = &bounds;
                    rectanglePtr6.Height -= this._TitleSize.Height;
                }
                else if (this._TitlePosition == eTitlePosition.Bottom)
                {
                    Rectangle* rectanglePtr7 = &bounds;
                    rectanglePtr7.Height -= this._TitleSize.Height;
                }
            }
            return bounds;
        }

        private eContentVerticalAlignment GetVerticalContentAlignment() => 
            (this.m_VerticalItemAlignment != eVerticalItemsAlignment.Top) ? ((this.m_VerticalItemAlignment != eVerticalItemsAlignment.Middle) ? ((this.m_VerticalItemAlignment != eVerticalItemsAlignment.Bottom) ? eContentVerticalAlignment.Top : eContentVerticalAlignment.Bottom) : eContentVerticalAlignment.Middle) : eContentVerticalAlignment.Top;

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            base.InternalKeyDown(objArg);
            ContainerKeyboardNavigation.ProcessKeyDown(this, objArg);
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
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

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            if (!this.DisplayRectangle.Contains(objArg.X, objArg.Y))
            {
                this.LeaveHotSubItem(null);
                if (!this.SystemContainer)
                {
                    return;
                }
            }
            base.InternalMouseMove(objArg);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if (this.DisplayRectangle.Contains(objArg.X, objArg.Y))
            {
                base.InternalMouseUp(objArg);
            }
        }

        internal void InternalPaintBackground(ItemPaintArgs p)
        {
            this.PaintBackground(p);
        }

        public override BaseItem ItemAtLocation(int x, int y)
        {
            if (this.DesignMode && (!this.SystemContainer && (!this.m_DesignerSelectionRectangle.IsEmpty && this.m_DesignerSelectionRectangle.Contains(x, y))))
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

        protected virtual unsafe Rectangle LayoutItems(Rectangle bounds)
        {
            IContentLayout contentLayout = this.GetContentLayout();
            BlockLayoutManager blockLayoutManager = this.GetBlockLayoutManager();
            this.LayoutTitle(bounds);
            Rectangle layoutRectangle = this.GetLayoutRectangle(bounds);
            BaseItem[] array = new BaseItem[this.SubItems.Count];
            if (!this._FitOversizeItemIntoAvailableWidth)
            {
                this.SubItems.CopyTo(array, 0);
            }
            else
            {
                for (int i = 0; i < this.SubItems.Count; i++)
                {
                    ButtonItem item = this.SubItems[i] as ButtonItem;
                    if (item != null)
                    {
                        item._FitContainer = true;
                        item.WidthInternal = layoutRectangle.Width;
                    }
                    array[i] = this.SubItems[i];
                }
            }
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this.m_BackgroundStyle, out dispose);
            layoutRectangle = contentLayout.Layout(layoutRectangle, array, blockLayoutManager);
            if (!this.Displayed)
            {
                for (int i = 0; i < this.SubItems.Count; i++)
                {
                    this.SubItems[i].Displayed = false;
                }
            }
            if (!this.SystemContainer)
            {
                if (!this._FixedSize.IsEmpty)
                {
                    layoutRectangle = new Rectangle(bounds.X, bounds.Y, (this._FixedSize.Width > 0) ? this._FixedSize.Width : layoutRectangle.Width, (this._FixedSize.Height > 0) ? this._FixedSize.Height : layoutRectangle.Height);
                }
                else
                {
                    layoutRectangle = new Rectangle(bounds.Location, layoutRectangle.Size);
                }
            }
            Rectangle* rectanglePtr1 = &layoutRectangle;
            rectanglePtr1.Height += this._TitleSize.Height;
            if ((this.m_MinimumSize.Width > 0) && (this.m_MinimumSize.Width > layoutRectangle.Width))
            {
                layoutRectangle.Width = this.m_MinimumSize.Width;
            }
            else
            {
                Rectangle* rectanglePtr2 = &layoutRectangle;
                rectanglePtr2.Width += ElementStyleLayout.HorizontalStyleWhiteSpace(elementStyle);
            }
            if ((this.m_MinimumSize.Height > 0) && (this.m_MinimumSize.Height > layoutRectangle.Height))
            {
                layoutRectangle.Height = this.m_MinimumSize.Height;
            }
            else
            {
                Rectangle* rectanglePtr3 = &layoutRectangle;
                rectanglePtr3.Height += ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
            }
            if (dispose)
            {
                elementStyle.Dispose();
            }
            return layoutRectangle;
        }

        private unsafe void LayoutManager_BeforeNewBlockLayout(object sender, LayoutManagerLayoutEventArgs e)
        {
            BaseItem block = e.Block as BaseItem;
            if ((block != null) && (this.IsGroupingContainer && (!(block is ItemContainer) && (e.BlockVisibleIndex > 0))))
            {
                if (this.m_LayoutOrientation == eOrientation.Horizontal)
                {
                    Point* pointPtr1 = &e.CurrentPosition;
                    pointPtr1.X += this.m_BeginGroupSpacing;
                }
                else
                {
                    Point* pointPtr2 = &e.CurrentPosition;
                    pointPtr2.Y += this.m_BeginGroupSpacing;
                }
            }
        }

        private void LayoutTitle(Rectangle bounds)
        {
            this._TitleSize = Size.Empty;
            if (this.IsTitleVisible)
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    if (!this._TitleStyle.Custom)
                    {
                        Font font = containerControl.Font;
                        using (Graphics graphics2 = BarFunctions.CreateGraphics(containerControl))
                        {
                            Size size2 = TextDrawing.MeasureString(graphics2, this._TitleText, font, bounds.Width);
                            this._TitleSize.Width = (bounds.Width <= 0) ? size2.Width : bounds.Width;
                            this._TitleSize.Height = size2.Height + 1;
                        }
                    }
                    else
                    {
                        bool dispose = false;
                        ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this._TitleStyle, out dispose);
                        Font font = containerControl.Font;
                        if (elementStyle.Font != null)
                        {
                            font = elementStyle.Font;
                        }
                        Size empty = Size.Empty;
                        using (Graphics graphics = BarFunctions.CreateGraphics(containerControl))
                        {
                            empty = TextDrawing.MeasureString(graphics, this._TitleText, font, (int) (bounds.Width - ElementStyleLayout.HorizontalStyleWhiteSpace(elementStyle)), elementStyle.TextFormat);
                        }
                        this._TitleSize.Width = (bounds.Width <= 0) ? empty.Width : bounds.Width;
                        this._TitleSize.Height = empty.Height + ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
                        if (dispose)
                        {
                            elementStyle.Dispose();
                        }
                    }
                }
            }
        }

        private void MarginChanged(object sender, EventArgs e)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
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
                    BaseItem[] itemArray2 = array;
                    for (int i = 0; i < itemArray2.Length; i++)
                    {
                        IBlock block = itemArray2[i];
                        Rectangle bounds = block.Bounds;
                        bounds.Offset(offset);
                        block.Bounds = bounds;
                    }
                }
                finally
                {
                    this._Offsetting = false;
                }
            }
        }

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            if ((item is ButtonItem) && this._FitOversizeItemIntoAvailableWidth)
            {
                ((ButtonItem) item)._FitContainer = false;
            }
            base.OnAfterItemRemoved(item);
        }

        protected override void OnDisplayedChanged()
        {
            base.OnDisplayedChanged();
            foreach (BaseItem item in this.SubItems)
            {
                if (item.Visible)
                {
                    item.Displayed = this.Displayed;
                }
            }
            if (!this.Displayed)
            {
                this.InternalMouseLeave();
            }
        }

        protected override void OnExternalSizeChange()
        {
            base.OnExternalSizeChange();
            if ((((this.m_VerticalItemAlignment != eVerticalItemsAlignment.Top) || this.IsRightToLeft) && (this.SubItems.Count > 0)) && !this.SuspendLayout)
            {
                this.LayoutItems(base.m_Rect);
            }
        }

        protected virtual void OnFixedSizeChanged(Size oldValue, Size newValue)
        {
            if ((oldValue.Width != newValue.Width) || (oldValue.Height != newValue.Height))
            {
                this.NeedRecalcSize = true;
                this.Refresh();
            }
        }

        protected override void OnLeftLocationChanged(int oldValue)
        {
            base.OnLeftLocationChanged(oldValue);
            Point offset = new Point(this.LeftInternal - oldValue, 0);
            this.OffsetSubItems(offset);
        }

        private void OnLineAlignmentChanged()
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        private void OnOrientationChanged()
        {
            this.NeedRecalcSize = true;
            if (this.m_LayoutManager != null)
            {
                this.m_LayoutManager.ContentOrientation = (this.LayoutOrientation == eOrientation.Horizontal) ? eContentOrientation.Horizontal : eContentOrientation.Vertical;
            }
            base.OnAppearanceChanged();
        }

        protected internal override void OnSubItemExpandChange(BaseItem item)
        {
            base.OnSubItemExpandChange(item);
            if (item.Expanded)
            {
                this.Expanded = true;
            }
        }

        protected internal override void OnSubItemsClear()
        {
            this.RefreshImageSize();
            base.OnSubItemsClear();
        }

        protected virtual void OnTitlePositionChanged(eTitlePosition oldValue, eTitlePosition newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        protected virtual void OnTitleTextChanged(string oldValue, string newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        protected virtual void OnTitleVisibleChanged(bool oldValue, bool newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        protected override void OnTopLocationChanged(int oldValue)
        {
            base.OnTopLocationChanged(oldValue);
            Point offset = new Point(0, this.TopInternal - oldValue);
            this.OffsetSubItems(offset);
        }

        private void PaddingChanged(object sender, EventArgs e)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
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
            if (!this.IsGroupingContainer)
            {
                clip = g.Clip;
                g.SetClip(this.GetClipRectangle(), CombineMode.Intersect);
                flag = true;
            }
            else
            {
                Rectangle displayRectangle = this.DisplayRectangle;
                displayRectangle.Inflate(-1, -1);
                clip = g.Clip;
                g.SetClip(displayRectangle, CombineMode.Replace);
                flag = true;
            }
            this.PaintTitle(p);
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
            if (clip != null)
            {
                clip.Dispose();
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
            this.m_DesignerSelectionRectangle = new Rectangle(displayRectangle.X + 1, displayRectangle.Y + 1, image.Width, image.Height);
            g.DrawImageUnscaled(image, this.m_DesignerSelectionRectangle.Location);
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
            this.m_BackgroundStyle.SetColorScheme(p.Colors);
            Graphics g = p.Graphics;
            BaseRenderer renderer = p.Renderer;
            if (renderer == null)
            {
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(this.m_BackgroundStyle, g, this.DisplayRectangle));
            }
            else
            {
                ItemContainerRendererEventArgs e = new ItemContainerRendererEventArgs(p.Graphics, this) {
                    ItemPaintArgs = p
                };
                renderer.DrawItemContainer(e);
            }
        }

        private void PaintTitle(ItemPaintArgs p)
        {
            if (this.IsTitleVisible)
            {
                Rectangle bounds = new Rectangle(this.DisplayRectangle.X, this.DisplayRectangle.Y, this.DisplayRectangle.Width, this._TitleSize.Height);
                if (this._TitlePosition == eTitlePosition.Bottom)
                {
                    bounds.Y = this.DisplayRectangle.Bottom - this._TitleSize.Height;
                }
                Graphics g = p.Graphics;
                Font font = p.Font;
                if (!this._TitleStyle.Custom)
                {
                    TextDrawing.DrawString(g, this._TitleText, font, SystemColors.ControlText, bounds, eTextFormat.Default);
                }
                else
                {
                    bool dispose = false;
                    ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this._TitleStyle, out dispose);
                    ElementStyleDisplayInfo e = new ElementStyleDisplayInfo(elementStyle, g, bounds);
                    ElementStyleDisplay.Paint(e);
                    ElementStyleDisplay.PaintText(e, this._TitleText, font);
                    if (dispose)
                    {
                        elementStyle.Dispose();
                    }
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                if (this.SubItems.Count != 0)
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
                    else if (!this._FixedSize.IsEmpty)
                    {
                        this.m_Rect = new Rectangle(base.m_Rect.X, base.m_Rect.Y, (this._FixedSize.Width > 0) ? this._FixedSize.Width : this.m_MinimumSize.Width, (this._FixedSize.Height > 0) ? this._FixedSize.Height : this.m_MinimumSize.Height);
                    }
                    else
                    {
                        base.m_Rect = !this.m_MinimumSize.IsEmpty ? new Rectangle(base.m_Rect.X, base.m_Rect.Y, this.m_MinimumSize.Width, this.m_MinimumSize.Height) : Rectangle.Empty;
                    }
                    base.RecalcSize();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedSize()
        {
            TypeDescriptor.GetProperties(this)["FixedSize"].SetValue(this, Size.Empty);
        }

        internal bool SelectFirstItem()
        {
            bool flag;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || !current.Displayed)
                        {
                            continue;
                        }
                        if (!(current is ItemContainer))
                        {
                            if (!this.CanGetMouseFocus(current))
                            {
                                continue;
                            }
                            this.SetHotSubItem(current);
                            flag = true;
                        }
                        else
                        {
                            if (!((ItemContainer) current).SelectFirstItem())
                            {
                                continue;
                            }
                            this.SetHotSubItem(null);
                            base.HotSubItem = current;
                            flag = true;
                        }
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        public void SetHotSubItem(BaseItem item)
        {
            if (!ReferenceEquals(item, base.m_HotSubItem))
            {
                if (base.m_HotSubItem != null)
                {
                    base.m_HotSubItem.InternalMouseLeave();
                    if (base.m_AutoExpand && base.m_HotSubItem.Expanded)
                    {
                        base.m_HotSubItem.Expanded = false;
                    }
                    base.HotSubItem = null;
                }
                if (item != null)
                {
                    base.HotSubItem = item;
                    base.m_HotSubItem.InternalMouseEnter();
                    base.m_HotSubItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, base.m_HotSubItem.LeftInternal + 1, base.m_HotSubItem.TopInternal + 1, 0));
                    IScrollableItemControl containerControl = this.ContainerControl as IScrollableItemControl;
                    if (containerControl != null)
                    {
                        containerControl.KeyboardItemSelected(base.m_HotSubItem);
                    }
                }
            }
        }

        internal void SetSystemContainer(bool b)
        {
            this.m_SystemContainer = b;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedSize() => 
            !this._FixedSize.IsEmpty;

        private bool ShouldSerializeMinimumSize() => 
            !this.m_MinimumSize.IsEmpty;

        private void TitleStyleChanged(object sender, EventArgs e)
        {
            base.OnAppearanceChanged();
        }

        public Size MinimumSize
        {
            get => 
                this.m_MinimumSize;
            set
            {
                this.m_MinimumSize = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Gets or sets container background style."), DevCoBrowsable(true)]
        public ElementStyle BackgroundStyle =>
            this.m_BackgroundStyle;

        [DevCoBrowsable(true), Browsable(true), DefaultValue(0), Category("Layout"), Description("Indicates item alignment when container is in horizontal layout.")]
        public virtual eHorizontalItemsAlignment HorizontalItemAlignment
        {
            get => 
                this.m_HorizontalItemAlignment;
            set
            {
                this.m_HorizontalItemAlignment = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates item item vertical alignment.")]
        public virtual eVerticalItemsAlignment VerticalItemAlignment
        {
            get => 
                this.m_VerticalItemAlignment;
            set
            {
                this.m_VerticalItemAlignment = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [DefaultValue(false), Category("Layout"), Description("Indicates whether items in horizontal layout are wrapped into the new line when they cannot fit allotted container size."), Browsable(true)]
        public virtual bool MultiLine
        {
            get => 
                this.m_MultiLine;
            set
            {
                this.m_MultiLine = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Browsable(true), Description("Indicates spacing in pixels between items."), DefaultValue(1), Category("Layout")]
        public int ItemSpacing
        {
            get => 
                this.m_ItemSpacing;
            set
            {
                if (this.m_ItemSpacing != value)
                {
                    this.m_ItemSpacing = value;
                    this.NeedRecalcSize = true;
                    base.OnAppearanceChanged();
                }
            }
        }

        private bool IsGroupingContainer =>
            BarFunctions.IsOffice2007StyleOnly(this.EffectiveStyle) && this.BeginGroup;

        [Description("Indicates suggested fixed size of the container. Width or Height or both may be set to suggest fixed size for the container."), Category("Appearance")]
        public Size FixedSize
        {
            get => 
                this._FixedSize;
            set
            {
                if (value != this._FixedSize)
                {
                    Size oldValue = this._FixedSize;
                    this._FixedSize = value;
                    this.OnFixedSizeChanged(oldValue, value);
                }
            }
        }

        internal bool FitOversizeItemIntoAvailableWidth
        {
            get => 
                this._FitOversizeItemIntoAvailableWidth;
            set => 
                this._FitOversizeItemIntoAvailableWidth = value;
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override eOrientation Orientation
        {
            get => 
                eOrientation.Horizontal;
            set
            {
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DevCoBrowsable(true), Category("Layout"), DefaultValue(0), Browsable(true)]
        public virtual eOrientation LayoutOrientation
        {
            get => 
                this.m_LayoutOrientation;
            set
            {
                this.m_LayoutOrientation = value;
                this.OnOrientationChanged();
            }
        }

        [Category("Layout"), Browsable(true), Description("Indicates whether items contained by container are resized to fit the container bounds. When container is in horizontal layout mode then all items will have the same height. When container is in vertical layout mode then all items will have the same width."), DevCoBrowsable(true), DefaultValue(true)]
        public virtual bool ResizeItemsToFit
        {
            get => 
                this.m_ResizeItemsToFit;
            set
            {
                this.m_ResizeItemsToFit = value;
                base.OnAppearanceChanged();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Rectangle Bounds
        {
            get => 
                base.Bounds;
            set
            {
                Point offset = new Point(value.X - base.m_Rect.X, value.Y - base.m_Rect.Y);
                base.Bounds = value;
                if ((this.m_HorizontalItemAlignment != eHorizontalItemsAlignment.Left) || ((this.m_LayoutManager != null) && this.m_LayoutManager.RightToLeft))
                {
                    this.LayoutItems(value);
                }
                else if (!offset.IsEmpty)
                {
                    this.OffsetSubItems(offset);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.m_Expanded;
            set
            {
                base.Expanded = value;
                if (!value)
                {
                    CollapseSubItems(this);
                }
            }
        }

        [Browsable(false)]
        public bool SystemContainer =>
            this.m_SystemContainer;

        [DefaultValue(20), DevCoBrowsable(true), Browsable(true), Category("Accessibility"), Description("Gets or sets the accessible role of the item.")]
        public override System.Windows.Forms.AccessibleRole AccessibleRole
        {
            get => 
                base.AccessibleRole;
            set => 
                base.AccessibleRole = value;
        }

        [Description("Gets or sets title style."), DevCoBrowsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Browsable(true)]
        public ElementStyle TitleStyle =>
            this._TitleStyle;

        private bool IsTitleVisible =>
            this._TitleVisible && !string.IsNullOrEmpty(this._TitleText);

        [DefaultValue(true), Description("Indicates whether TitleText is visible if set."), Category("Appearance")]
        public bool TitleVisible
        {
            get => 
                this._TitleVisible;
            set
            {
                if (value != this._TitleVisible)
                {
                    bool oldValue = this._TitleVisible;
                    this._TitleVisible = value;
                    this.OnTitleVisibleChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates title text for the container."), DefaultValue("")]
        public string TitleText
        {
            get => 
                this._TitleText;
            set
            {
                value ??= "";
                if (value != this._TitleText)
                {
                    string oldValue = this._TitleText;
                    this._TitleText = value;
                    this.OnTitleTextChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates the position of title text."), Category("Appearance"), DefaultValue(0)]
        public eTitlePosition TitlePosition
        {
            get => 
                this._TitlePosition;
            set
            {
                if (value != this._TitlePosition)
                {
                    eTitlePosition oldValue = this._TitlePosition;
                    this._TitlePosition = value;
                    this.OnTitlePositionChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), Category("Appearance"), DefaultValue(""), Description("Indicates the Key Tips access key or keys for the item when on Ribbon Control or Ribbon Bar.")]
        public override string KeyTips
        {
            get => 
                base.KeyTips;
            set => 
                base.KeyTips = value;
        }

        [DefaultValue(true), DevCoBrowsable(false), Description("Indicates whether the item will auto-collapse (fold) when clicked."), Browsable(false), Category("Behavior")]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [Browsable(false), Description("Indicates whether item can be customized by user."), DevCoBrowsable(false), DefaultValue(true), Category("Behavior")]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [Category("Design"), DefaultValue(""), DevCoBrowsable(false), Description("Indicates item category used to group similar items at design-time."), Browsable(false)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), DevCoBrowsable(false), Browsable(false)]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [DefaultValue(600), Browsable(false), DevCoBrowsable(false), Category("Behavior"), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item.")]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Browsable(false), Description("Specifies the mouse cursor displayed when mouse is over the item."), DevCoBrowsable(false), Category("Appearance"), DefaultValue((string) null)]
        public override System.Windows.Forms.Cursor Cursor
        {
            get => 
                base.Cursor;
            set => 
                base.Cursor = value;
        }

        [Category("Design"), DevCoBrowsable(false), DefaultValue(""), Browsable(false), Description("Indicates description of the item that is displayed during design.")]
        public override string Description
        {
            get => 
                base.Description;
            set => 
                base.Description = value;
        }

        [Category("Behavior"), Browsable(false), DefaultValue(true), DevCoBrowsable(false), Description("Indicates whether is item enabled.")]
        public override bool Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        [Description("Indicates whether certain global properties are propagated to all items with the same name when changed."), DevCoBrowsable(false), Category("Behavior"), Browsable(false), DefaultValue(true)]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }

        [Category("Appearance"), Description("Determines alignment of the item inside the container."), DefaultValue(0), Browsable(false), DevCoBrowsable(false)]
        public override eItemAlignment ItemAlignment
        {
            get => 
                base.ItemAlignment;
            set => 
                base.ItemAlignment = value;
        }

        [TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Category("Design"), Description("Indicates list of shortcut keys for this item.")]
        public override ShortcutsCollection Shortcuts
        {
            get => 
                base.Shortcuts;
            set => 
                base.Shortcuts = value;
        }

        [Browsable(false), DefaultValue(true), DevCoBrowsable(false), Category("Behavior"), Description("Determines whether sub-items are displayed.")]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        [Category("Appearance"), DevCoBrowsable(false), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), DefaultValue(false), Browsable(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [DevCoBrowsable(false), DefaultValue(false), Category("Appearance"), Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        [DefaultValue(""), Category("Appearance"), Description("Indicates the text that is displayed when mouse hovers over the item."), Localizable(true), DevCoBrowsable(false), Browsable(false)]
        public override string Tooltip
        {
            get => 
                base.Tooltip;
            set => 
                base.Tooltip = value;
        }

        bool IBlockExtended.IsBlockElement =>
            false;

        bool IBlockExtended.IsNewLineAfterElement =>
            false;

        bool IBlockExtended.CanStartNewLine =>
            true;

        [Browsable(false)]
        public bool IsBlockContainer =>
            true;

        Rectangle IBlock.Bounds
        {
            get => 
                this.Bounds;
            set => 
                this.Bounds = value;
        }

        bool IBlock.Visible
        {
            get => 
                this.Visible;
            set => 
                this.Visible = value;
        }
    }
}

