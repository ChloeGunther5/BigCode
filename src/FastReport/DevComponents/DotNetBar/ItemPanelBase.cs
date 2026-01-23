namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using FastReport.DevComponents.DotNetBar.Touch;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class ItemPanelBase : ItemControl, IScrollableItemControl, IBindingSupport
    {
        protected FastReport.DevComponents.DotNetBar.ItemContainer m_ItemContainer = new FastReport.DevComponents.DotNetBar.ItemContainer();
        private bool m_EnableDragDrop;
        private Point m_MouseDownPoint = Point.Empty;
        private TouchHandler _TouchHandler;
        private eScrollBarAppearance _ScrollBarAppearance;
        private bool _MouseClientScrollEnabled = true;
        private bool _MouseScrollDrag;
        private int _EntryCount;
        private VScrollBarAdv _VScrollBar;
        private HScrollBarAdv _HScrollBar;
        private Control _Thumb;
        private bool _AutoScroll;
        private Size _AutoScrollMinSize = Size.Empty;
        private Point _AutoScrollPosition = Point.Empty;
        private bool _RepositioningScrollbars;
        private bool _SuspendPaint;
        private string m_LicenseKey = "";
        protected int _SelectedIndex = -1;
        private BaseItem _ItemTemplate;
        private ItemVisualGenerator _BindingGenerator;
        private EventHandler DataSourceChanged;
        private DataItemVisualEventHandler DataItemVisualCreated;
        private bool _AllowSelection = true;
        private CurrencyManager _DataManager;
        private EventHandler SelectedIndexChanged;
        private bool _TouchEnabled = true;
        private bool _TouchDrag;
        private Point _TouchStartLocation = Point.Empty;
        private Point _TouchStartScrollPosition = Point.Empty;
        private Rectangle _TouchInnerBounds = Rectangle.Empty;

        [Description("Occurs when a item for an data-bound object item has been created and provides you with opportunity to modify the created item")]
        public event DataItemVisualEventHandler DataItemVisualCreated
        {
            add
            {
                DataItemVisualEventHandler dataItemVisualCreated = this.DataItemVisualCreated;
                while (true)
                {
                    DataItemVisualEventHandler comparand = dataItemVisualCreated;
                    DataItemVisualEventHandler handler3 = comparand + value;
                    dataItemVisualCreated = Interlocked.CompareExchange<DataItemVisualEventHandler>(ref this.DataItemVisualCreated, handler3, comparand);
                    if (ReferenceEquals(dataItemVisualCreated, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DataItemVisualEventHandler dataItemVisualCreated = this.DataItemVisualCreated;
                while (true)
                {
                    DataItemVisualEventHandler comparand = dataItemVisualCreated;
                    DataItemVisualEventHandler handler3 = comparand - value;
                    dataItemVisualCreated = Interlocked.CompareExchange<DataItemVisualEventHandler>(ref this.DataItemVisualCreated, handler3, comparand);
                    if (ReferenceEquals(dataItemVisualCreated, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the DataSource changes.")]
        public event EventHandler DataSourceChanged
        {
            add
            {
                EventHandler dataSourceChanged = this.DataSourceChanged;
                while (true)
                {
                    EventHandler comparand = dataSourceChanged;
                    EventHandler handler3 = comparand + value;
                    dataSourceChanged = Interlocked.CompareExchange<EventHandler>(ref this.DataSourceChanged, handler3, comparand);
                    if (ReferenceEquals(dataSourceChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler dataSourceChanged = this.DataSourceChanged;
                while (true)
                {
                    EventHandler comparand = dataSourceChanged;
                    EventHandler handler3 = comparand - value;
                    dataSourceChanged = Interlocked.CompareExchange<EventHandler>(ref this.DataSourceChanged, handler3, comparand);
                    if (ReferenceEquals(dataSourceChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when value of SelectedIndex property has changed.")]
        public event EventHandler SelectedIndexChanged
        {
            add
            {
                EventHandler selectedIndexChanged = this.SelectedIndexChanged;
                while (true)
                {
                    EventHandler comparand = selectedIndexChanged;
                    EventHandler handler3 = comparand + value;
                    selectedIndexChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedIndexChanged, handler3, comparand);
                    if (ReferenceEquals(selectedIndexChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectedIndexChanged = this.SelectedIndexChanged;
                while (true)
                {
                    EventHandler comparand = selectedIndexChanged;
                    EventHandler handler3 = comparand - value;
                    selectedIndexChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedIndexChanged, handler3, comparand);
                    if (ReferenceEquals(selectedIndexChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ItemPanelBase()
        {
            this.m_ItemContainer.GlobalItem = false;
            this.m_ItemContainer.ContainerControl = this;
            this.m_ItemContainer.Stretch = false;
            this.m_ItemContainer.Displayed = true;
            this.m_ItemContainer.Style = eDotNetBarStyle.Office2007;
            base.ColorScheme.Style = eDotNetBarStyle.Office2007;
            this.m_ItemContainer.SetOwner(this);
            this.m_ItemContainer.SetSystemContainer(true);
            base.SetBaseItemContainer(this.m_ItemContainer);
            this.m_ItemContainer.Style = eDotNetBarStyle.Office2007;
            this.DragDropSupport = true;
            if (BarFunctions.IsWindows7 && TouchHandler.IsTouchEnabled)
            {
                this._TouchHandler = new TouchHandler(this, eTouchHandlerType.Gesture);
                this._TouchHandler.PanBegin += new EventHandler<GestureEventArgs>(this.TouchHandlerPanBegin);
                this._TouchHandler.Pan += new EventHandler<GestureEventArgs>(this.TouchHandlerPan);
                this._TouchHandler.PanEnd += new EventHandler<GestureEventArgs>(this.TouchHandlerPanEnd);
            }
        }

        private unsafe void ApplyScrollChange()
        {
            if (this.AutoScroll)
            {
                if (this.m_ItemContainer.NeedRecalcSize)
                {
                    this.RecalcSize();
                }
                else
                {
                    Rectangle itemContainerRectangle = base.GetItemContainerRectangle();
                    if (this.AutoScrollPosition.Y != 0)
                    {
                        Rectangle* rectanglePtr1 = &itemContainerRectangle;
                        rectanglePtr1.Y += this.AutoScrollPosition.Y;
                    }
                    if (this.AutoScrollPosition.X != 0)
                    {
                        Rectangle* rectanglePtr2 = &itemContainerRectangle;
                        rectanglePtr2.X += this.AutoScrollPosition.X;
                    }
                    itemContainerRectangle.Height = this.m_ItemContainer.HeightInternal;
                    itemContainerRectangle.Width = this.m_ItemContainer.WidthInternal;
                    this.m_ItemContainer.Bounds = itemContainerRectangle;
                }
            }
        }

        private void EndTouchPan()
        {
            this._TouchDrag = false;
            if (this.m_ItemContainer.LayoutOrientation == eOrientation.Horizontal)
            {
                if ((this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width) < -this._AutoScrollPosition.X)
                {
                    this.AutoScrollPosition = new Point(this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width, 0);
                }
                else if (-this._AutoScrollPosition.X < 0)
                {
                    this.AutoScrollPosition = new Point(0, 0);
                }
            }
            else if ((this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height) < -this._AutoScrollPosition.Y)
            {
                this.AutoScrollPosition = new Point(0, this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height);
            }
            else if (-this._AutoScrollPosition.Y < 0)
            {
                this.AutoScrollPosition = new Point(0, 0);
            }
            this.ApplyScrollChange();
        }

        protected virtual void EnsureBindingGenerator()
        {
            if (this._BindingGenerator == null)
            {
                this._BindingGenerator = new ItemVisualGenerator(this);
                this._BindingGenerator.VisualTemplate = this.GetItemTemplate();
            }
        }

        public void EnsureVisible(BaseItem item)
        {
            if ((item.ContainerControl == this) && this.AutoScroll)
            {
                Rectangle displayRectangle = item.DisplayRectangle;
                Rectangle clientRectangle = base.ClientRectangle;
                if (!clientRectangle.Contains(displayRectangle))
                {
                    Point autoScrollPosition = this.AutoScrollPosition;
                    if ((displayRectangle.Y < clientRectangle.Y) || (displayRectangle.Bottom > clientRectangle.Height))
                    {
                        if (displayRectangle.Y < 0)
                        {
                            autoScrollPosition = new Point(autoScrollPosition.X, Math.Abs((int) (this.AutoScrollPosition.Y - displayRectangle.Y)) - 2);
                        }
                        else
                        {
                            autoScrollPosition = new Point(autoScrollPosition.X, (displayRectangle.Bottom + (this.HScrollBarVisible ? (SystemInformation.HorizontalScrollBarHeight + 2) : 0)) - (this.AutoScrollPosition.Y + base.ClientRectangle.Height));
                        }
                    }
                    if ((displayRectangle.X < clientRectangle.X) || (displayRectangle.Right > clientRectangle.Width))
                    {
                        if (displayRectangle.Y < 0)
                        {
                            autoScrollPosition = new Point(Math.Abs((int) (this.AutoScrollPosition.X - displayRectangle.X)) - 2, autoScrollPosition.Y);
                        }
                        else
                        {
                            autoScrollPosition = new Point((displayRectangle.Right + (this.VScrollBarVisible ? (SystemInformation.VerticalScrollBarWidth + 2) : 0)) - (this.AutoScrollPosition.X + base.ClientRectangle.Width), autoScrollPosition.Y);
                        }
                    }
                    base.InvalidateLayout();
                    this.AutoScrollPosition = autoScrollPosition;
                    this.RecalcLayout();
                }
            }
        }

        void IBindingSupport.InvokeDataNodeCreated(DataItemVisualEventArgs e)
        {
            this.OnDataNodeCreated(e);
        }

        void IScrollableItemControl.KeyboardItemSelected(BaseItem item)
        {
            this.OnKeyboardItemSelected(item);
        }

        protected virtual BaseItem GetDefaultItemTemplate() => 
            new ButtonItem { 
                Shape = new RoundRectangleShapeDescriptor(),
                OptionGroup = "items",
                GlobalItem = false,
                ColorTable = eButtonColor.Flat
            };

        protected override unsafe Rectangle GetItemContainerRectangle()
        {
            Rectangle itemContainerRectangle = base.GetItemContainerRectangle();
            if (this.AutoScroll && (this.AutoScrollPosition.Y != 0))
            {
                Rectangle* rectanglePtr1 = &itemContainerRectangle;
                rectanglePtr1.Y += this.AutoScrollPosition.Y;
            }
            if (this.AutoScroll && (this.AutoScrollPosition.X != 0))
            {
                Rectangle* rectanglePtr2 = &itemContainerRectangle;
                rectanglePtr2.X += this.AutoScrollPosition.X;
            }
            if (this._VScrollBar != null)
            {
                Rectangle* rectanglePtr3 = &itemContainerRectangle;
                rectanglePtr3.Width -= this._VScrollBar.Width;
            }
            if (this._HScrollBar != null)
            {
                Rectangle* rectanglePtr4 = &itemContainerRectangle;
                rectanglePtr4.Height -= this._HScrollBar.Height;
            }
            return itemContainerRectangle;
        }

        protected virtual IList GetItemsCollection() => 
            this.m_ItemContainer.SubItems;

        protected virtual BaseItem GetItemTemplate() => 
            (this._ItemTemplate != null) ? this._ItemTemplate : this.GetDefaultItemTemplate();

        protected override unsafe Rectangle GetPaintClipRectangle()
        {
            Rectangle clientRectangle = base.ClientRectangle;
            if (base.BackgroundStyle != null)
            {
                Rectangle* rectanglePtr1 = &clientRectangle;
                rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(base.BackgroundStyle);
                Rectangle* rectanglePtr2 = &clientRectangle;
                rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(base.BackgroundStyle);
                Rectangle* rectanglePtr3 = &clientRectangle;
                rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(base.BackgroundStyle);
                Rectangle* rectanglePtr4 = &clientRectangle;
                rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(base.BackgroundStyle);
                if (this._VScrollBar != null)
                {
                    Rectangle* rectanglePtr5 = &clientRectangle;
                    rectanglePtr5.Width -= this._VScrollBar.Width;
                }
                if (this._HScrollBar != null)
                {
                    Rectangle* rectanglePtr6 = &clientRectangle;
                    rectanglePtr6.Height -= this._HScrollBar.Height;
                }
            }
            return clientRectangle;
        }

        private void HScrollBarScroll(object sender, ScrollEventArgs e)
        {
            this._AutoScrollPosition.X = -e.NewValue;
            this.ApplyScrollChange();
            base.Invalidate();
        }

        public void InvalidateNonClient()
        {
            if (BarFunctions.IsHandleValid(this))
            {
                FastReport.DevComponents.DotNetBar.WinApi.RedrawWindow(base.Handle, IntPtr.Zero, IntPtr.Zero, FastReport.DevComponents.DotNetBar.WinApi.RedrawWindowFlags.RDW_FRAME | FastReport.DevComponents.DotNetBar.WinApi.RedrawWindowFlags.RDW_INVALIDATE);
            }
        }

        protected virtual void OnDataNodeCreated(DataItemVisualEventArgs dataNodeEventArgs)
        {
            if (this.DataItemVisualCreated != null)
            {
                this.DataItemVisualCreated(this, dataNodeEventArgs);
            }
        }

        protected virtual void OnDataSourceChanged(EventArgs e)
        {
            EventHandler dataSourceChanged = this.DataSourceChanged;
            if (dataSourceChanged != null)
            {
                dataSourceChanged(this, e);
            }
        }

        protected virtual void OnDataSourceChanged(object newDataSource)
        {
            if ((newDataSource != null) || (this._BindingGenerator != null))
            {
                this.EnsureBindingGenerator();
                if (this._BindingGenerator.DataSource != newDataSource)
                {
                    this._BindingGenerator.DataSource = newDataSource;
                    this.OnDataSourceChanged(EventArgs.Empty);
                }
            }
        }

        private void OnItemTemplateChanged()
        {
            if (this._ItemTemplate != null)
            {
                this._ItemTemplate.GlobalItem = false;
            }
            if (this._BindingGenerator != null)
            {
                this._BindingGenerator.VisualTemplate = this.GetItemTemplate();
            }
        }

        protected virtual void OnKeyboardItemSelected(BaseItem item)
        {
            if (item != null)
            {
                this.EnsureVisible(item);
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            this.RepositionScrollBars();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!this.Focused && this.IsSelectable)
            {
                base.Select();
            }
            this.m_MouseDownPoint.X = e.X;
            this.m_MouseDownPoint.Y = e.Y;
            if ((e.Button == MouseButtons.Left) && ((this._TouchHandler == null) && this._MouseClientScrollEnabled))
            {
                Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.BackgroundStyle, base.ClientRectangle);
                if ((this._AutoScrollMinSize.Width > innerRect.Width) || (this._AutoScrollMinSize.Height > innerRect.Height))
                {
                    BaseItem item = this.HitTest(e.X, e.Y);
                    if ((item == null) || item.IsContainer)
                    {
                        this._MouseScrollDrag = true;
                        this._TouchInnerBounds = ElementStyleLayout.GetInnerRect(base.BackgroundStyle, base.ClientRectangle);
                        this._TouchStartLocation = e.Location;
                        this._TouchStartScrollPosition = this._AutoScrollPosition;
                    }
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!this._MouseScrollDrag)
            {
                base.OnMouseMove(e);
                if ((this.m_EnableDragDrop && (!base.DragInProgress && ((e.Button == MouseButtons.Left) || ((e.Button == MouseButtons.Right) && (this._TouchHandler != null))))) && ((Math.Abs((int) (e.X - this.m_MouseDownPoint.X)) > SystemInformation.DragSize.Width) || (Math.Abs((int) (e.Y - this.m_MouseDownPoint.Y)) > SystemInformation.DragSize.Height)))
                {
                    BaseItem objItem = this.HitTest(e.X, e.Y);
                    if ((objItem != null) && objItem.CanCustomize)
                    {
                        this.StartItemDrag(objItem);
                    }
                }
            }
            else
            {
                if (this._AutoScrollMinSize.Width > this._TouchInnerBounds.Width)
                {
                    int num2 = (e.Location.X - this._TouchStartLocation.X) + this._TouchStartScrollPosition.X;
                    this._AutoScrollPosition.X = ((Math.Abs(num2) + this.MaximumReversePageOffset) <= (this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width)) ? ((num2 <= this.MaximumReversePageOffset) ? num2 : this.MaximumReversePageOffset) : -((this._AutoScrollMinSize.Width + this.MaximumReversePageOffset) - this._TouchInnerBounds.Width);
                    base.Invalidate();
                    this.ApplyScrollChange();
                    base.Update();
                }
                else if (this._AutoScrollMinSize.Height > this._TouchInnerBounds.Height)
                {
                    int num4 = (e.Location.Y - this._TouchStartLocation.Y) + this._TouchStartScrollPosition.Y;
                    this._AutoScrollPosition.Y = ((Math.Abs(num4) + this.MaximumReversePageOffset) <= (this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height)) ? ((num4 <= this.MaximumReversePageOffset) ? num4 : this.MaximumReversePageOffset) : -((this._AutoScrollMinSize.Height + this.MaximumReversePageOffset) - this._TouchInnerBounds.Height);
                    base.Invalidate();
                    this.ApplyScrollChange();
                    base.Update();
                }
                if ((this._VScrollBar != null) && (this._VScrollBar.Value != -this._AutoScrollPosition.Y))
                {
                    this._VScrollBar.Value = Math.Min(this._VScrollBar.Maximum, Math.Max(0, -this._AutoScrollPosition.Y));
                }
                if ((this._HScrollBar != null) && (this._HScrollBar.Value != -this._AutoScrollPosition.X))
                {
                    this._HScrollBar.Value = Math.Min(this._HScrollBar.Maximum, Math.Max(0, -this._AutoScrollPosition.X));
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (!this._MouseScrollDrag)
            {
                base.OnMouseUp(e);
            }
            else
            {
                this._MouseScrollDrag = false;
                if (this._AutoScrollMinSize.Width > this._TouchInnerBounds.Width)
                {
                    if ((this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width) < -this._AutoScrollPosition.X)
                    {
                        this.AutoScrollPosition = new Point(this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width, 0);
                    }
                    else if (-this._AutoScrollPosition.X < 0)
                    {
                        this.AutoScrollPosition = new Point(0, 0);
                    }
                }
                else if (this._AutoScrollMinSize.Height > this._TouchInnerBounds.Height)
                {
                    if ((this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height) < -this._AutoScrollPosition.Y)
                    {
                        this.AutoScrollPosition = new Point(0, this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height);
                    }
                    else if (-this._AutoScrollPosition.Y < 0)
                    {
                        this.AutoScrollPosition = new Point(0, 0);
                    }
                }
                this.ApplyScrollChange();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((this._VScrollBar != null) && this._VScrollBar.Visible)
            {
                int newValue = this._VScrollBar.Value + (this._VScrollBar.SmallChange * ((e.Delta < 0) ? 1 : -1));
                if (newValue < this._VScrollBar.Minimum)
                {
                    newValue = this._VScrollBar.Minimum;
                }
                if (newValue > ((this._VScrollBar.Maximum - this._VScrollBar.LargeChange) + 1))
                {
                    newValue = (this._VScrollBar.Maximum - this._VScrollBar.LargeChange) + 1;
                }
                this._VScrollBar.DoScroll(newValue, (e.Delta < 0) ? ScrollEventType.SmallIncrement : ScrollEventType.SmallDecrement);
            }
            else if ((this._HScrollBar != null) && this._HScrollBar.Visible)
            {
                int newValue = this._HScrollBar.Value + (this._HScrollBar.SmallChange * ((e.Delta < 0) ? 1 : -1));
                if (newValue < this._HScrollBar.Minimum)
                {
                    newValue = this._HScrollBar.Minimum;
                }
                if (newValue > ((this._HScrollBar.Maximum - this._HScrollBar.LargeChange) + 1))
                {
                    newValue = (this._HScrollBar.Maximum - this._HScrollBar.LargeChange) + 1;
                }
                this._HScrollBar.DoScroll(newValue, (e.Delta < 0) ? ScrollEventType.SmallIncrement : ScrollEventType.SmallDecrement);
            }
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!this._SuspendPaint)
            {
                base.OnPaint(e);
                if (NativeFunctions.keyValidated2 != 0x10a)
                {
                    TextDrawing.DrawString(e.Graphics, "Invalid License", this.Font, Color.FromArgb(180, Color.Red), base.ClientRectangle, eTextFormat.Bottom | eTextFormat.HorizontalCenter);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.UpdateScrollBars();
            this.RepositionScrollBars();
        }

        private void OnScrollBarAppearanceChanged()
        {
            if (this._VScrollBar != null)
            {
                this._VScrollBar.Appearance = this._ScrollBarAppearance;
            }
            if (this._HScrollBar != null)
            {
                this._HScrollBar.Appearance = this._ScrollBarAppearance;
            }
        }

        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            EventHandler selectedIndexChanged = this.SelectedIndexChanged;
            if (selectedIndexChanged != null)
            {
                selectedIndexChanged(this, e);
            }
        }

        protected virtual void OnTouchEnabledChanged(bool oldValue, bool newValue)
        {
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (this.Focused)
            {
                KeyEventArgs objArg = new KeyEventArgs(keyData);
                this.m_ItemContainer.InternalKeyDown(objArg);
                if (objArg.Handled)
                {
                    return true;
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        protected override unsafe void RecalcSize()
        {
            this._EntryCount++;
            try
            {
                this.m_ItemContainer.MinimumSize = new Size(this.GetItemContainerRectangle().Width, 0);
                base.RecalcSize();
                if (!this.AutoSize && this.AutoScroll)
                {
                    int num = (this.m_ItemContainer.HeightInternal + ElementStyleLayout.TopWhiteSpace(base.BackgroundStyle, eSpacePart.Margin | eSpacePart.Padding)) + ElementStyleLayout.BottomWhiteSpace(base.BackgroundStyle, eSpacePart.Margin | eSpacePart.Padding);
                    int num2 = (this.m_ItemContainer.WidthInternal + ElementStyleLayout.LeftWhiteSpace(base.BackgroundStyle, eSpacePart.Margin | eSpacePart.Padding)) + ElementStyleLayout.RightWhiteSpace(base.BackgroundStyle, eSpacePart.Margin | eSpacePart.Padding);
                    if ((num <= base.ClientRectangle.Height) && (num2 <= base.ClientRectangle.Width))
                    {
                        if (!this.AutoScrollMinSize.IsEmpty)
                        {
                            this.AutoScrollMinSize = Size.Empty;
                        }
                    }
                    else
                    {
                        Size empty = Size.Empty;
                        int height = base.ClientRectangle.Height;
                        if (num2 > base.ClientRectangle.Width)
                        {
                            height -= SystemInformation.HorizontalScrollBarHeight;
                        }
                        if (num > height)
                        {
                            empty.Height = num;
                        }
                        height = base.ClientRectangle.Width;
                        if (num > base.ClientRectangle.Height)
                        {
                            height -= SystemInformation.VerticalScrollBarWidth;
                        }
                        if (num2 > height)
                        {
                            empty.Width = num2 + SystemInformation.VerticalScrollBarWidth;
                        }
                        if (base.BackgroundStyle != null)
                        {
                            Size* sizePtr1 = &empty;
                            sizePtr1.Width += ElementStyleLayout.HorizontalStyleWhiteSpace(base.BackgroundStyle);
                            Size* sizePtr2 = &empty;
                            sizePtr2.Height += ElementStyleLayout.VerticalStyleWhiteSpace(base.BackgroundStyle);
                            if (empty.Width > base.ClientRectangle.Width)
                            {
                                Size* sizePtr3 = &empty;
                                sizePtr3.Height += SystemInformation.HorizontalScrollBarHeight + 1;
                            }
                        }
                        bool flag = ReferenceEquals(this._VScrollBar, null);
                        bool flag2 = ReferenceEquals(this._HScrollBar, null);
                        if (this.AutoScrollMinSize != empty)
                        {
                            base.Invalidate();
                            this.AutoScrollMinSize = empty;
                        }
                        flag ^= ReferenceEquals(this._VScrollBar, null);
                        flag2 ^= ReferenceEquals(this._HScrollBar, null);
                        if ((this._EntryCount < 4) && (flag || flag2))
                        {
                            this.RecalcSize();
                        }
                    }
                }
            }
            finally
            {
                this._EntryCount--;
            }
        }

        public virtual void RefreshItems()
        {
            if (this._BindingGenerator != null)
            {
                this._BindingGenerator.RefreshItems();
            }
        }

        private void RemoveHScrollBar()
        {
            if (this._HScrollBar != null)
            {
                Rectangle bounds = this._HScrollBar.Bounds;
                base.Controls.Remove(this._HScrollBar);
                this._HScrollBar.Dispose();
                this._HScrollBar = null;
                base.Invalidate(bounds);
                this._AutoScrollPosition.X = 0;
                if (this.m_ItemContainer != null)
                {
                    this.m_ItemContainer.NeedRecalcSize = true;
                }
            }
        }

        private void RemoveVScrollBar()
        {
            if (this._VScrollBar != null)
            {
                Rectangle bounds = this._VScrollBar.Bounds;
                base.Controls.Remove(this._VScrollBar);
                this._VScrollBar.Dispose();
                this._VScrollBar = null;
                base.Invalidate(bounds);
                this._AutoScrollPosition.Y = 0;
                if (this.m_ItemContainer != null)
                {
                    this.m_ItemContainer.NeedRecalcSize = true;
                }
            }
        }

        private void RepositionScrollBars()
        {
            if (!this._RepositioningScrollbars)
            {
                this._RepositioningScrollbars = true;
                try
                {
                    Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.BackgroundStyle, base.ClientRectangle);
                    if (this._HScrollBar != null)
                    {
                        int width = innerRect.Width;
                        if (this._VScrollBar != null)
                        {
                            width -= this._VScrollBar.Width;
                        }
                        this._HScrollBar.Bounds = new Rectangle(innerRect.X, (innerRect.Bottom - this._HScrollBar.Height) + 1, width, this._HScrollBar.Height);
                    }
                    if (this._VScrollBar != null)
                    {
                        int height = innerRect.Height;
                        if (this._HScrollBar != null)
                        {
                            height -= this._HScrollBar.Height;
                        }
                        this._VScrollBar.Bounds = new Rectangle((innerRect.Right - this._VScrollBar.Width) + 1, innerRect.Y, this._VScrollBar.Width, height);
                    }
                    if ((this._VScrollBar == null) || (this._HScrollBar == null))
                    {
                        if (this._Thumb != null)
                        {
                            Control control = this._Thumb;
                            this._Thumb = null;
                            base.Controls.Remove(control);
                            control.Dispose();
                        }
                    }
                    else
                    {
                        if (this._Thumb == null)
                        {
                            this._Thumb = new Control();
                            this._Thumb.BackColor = (this.BackColor.A != 0xff) ? Color.White : this.BackColor;
                            if (!base.BackgroundStyle.BackColor.IsEmpty && (base.BackgroundStyle.BackColor.A == 0xff))
                            {
                                this._Thumb.BackColor = base.BackgroundStyle.BackColor;
                            }
                            base.Controls.Add(this._Thumb);
                        }
                        this._Thumb.Bounds = new Rectangle(this._HScrollBar.Bounds.Right, this._VScrollBar.Bounds.Bottom, this._VScrollBar.Width, this._HScrollBar.Height);
                        this._Thumb.BringToFront();
                    }
                }
                finally
                {
                    this._RepositioningScrollbars = false;
                }
            }
        }

        private void TouchHandlerPan(object sender, GestureEventArgs e)
        {
            if (this._TouchDrag)
            {
                if (this.m_ItemContainer.LayoutOrientation == eOrientation.Horizontal)
                {
                    int num2 = (e.Location.X - this._TouchStartLocation.X) + this._TouchStartScrollPosition.X;
                    bool flag = false;
                    if ((Math.Abs(num2) + this.MaximumReversePageOffset) > (this._AutoScrollMinSize.Width - this._TouchInnerBounds.Width))
                    {
                        this._AutoScrollPosition.X = -((this._AutoScrollMinSize.Width + this.MaximumReversePageOffset) - this._TouchInnerBounds.Width);
                        flag = true;
                    }
                    else if (num2 <= this.MaximumReversePageOffset)
                    {
                        this._AutoScrollPosition.X = num2;
                    }
                    else
                    {
                        this._AutoScrollPosition.X = this.MaximumReversePageOffset;
                        flag = true;
                    }
                    base.Invalidate();
                    this.ApplyScrollChange();
                    base.Update();
                    if (flag && e.IsInertia)
                    {
                        this.EndTouchPan();
                    }
                }
                else
                {
                    int num4 = (e.Location.Y - this._TouchStartLocation.Y) + this._TouchStartScrollPosition.Y;
                    bool flag2 = false;
                    if ((num4 < 0) && ((Math.Abs(num4) + this.MaximumReversePageOffset) > (this._AutoScrollMinSize.Height - this._TouchInnerBounds.Height)))
                    {
                        this._AutoScrollPosition.Y = -((this._AutoScrollMinSize.Height + this.MaximumReversePageOffset) - this._TouchInnerBounds.Height);
                        flag2 = true;
                    }
                    else if (num4 <= this.MaximumReversePageOffset)
                    {
                        this._AutoScrollPosition.Y = num4;
                    }
                    else
                    {
                        this._AutoScrollPosition.Y = this.MaximumReversePageOffset;
                        flag2 = true;
                    }
                    base.Invalidate();
                    this.ApplyScrollChange();
                    base.Update();
                    if (flag2 && e.IsInertia)
                    {
                        this.EndTouchPan();
                    }
                }
                if ((this._VScrollBar != null) && (this._VScrollBar.Value != -this._AutoScrollPosition.Y))
                {
                    this._VScrollBar.Value = Math.Min(this._VScrollBar.Maximum, Math.Max(0, -this._AutoScrollPosition.Y));
                }
                if ((this._HScrollBar != null) && (this._HScrollBar.Value != -this._AutoScrollPosition.X))
                {
                    this._HScrollBar.Value = Math.Min(this._HScrollBar.Maximum, Math.Max(0, -this._AutoScrollPosition.X));
                }
                e.Handled = true;
            }
        }

        private void TouchHandlerPanBegin(object sender, GestureEventArgs e)
        {
            Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.BackgroundStyle, base.ClientRectangle);
            if (this._TouchEnabled && (((this.m_ItemContainer.LayoutOrientation == eOrientation.Horizontal) && (this._AutoScrollMinSize.Width > innerRect.Width)) || ((this.m_ItemContainer.LayoutOrientation == eOrientation.Vertical) && (this._AutoScrollMinSize.Height > innerRect.Height))))
            {
                this._TouchInnerBounds = innerRect;
                this._TouchStartLocation = e.Location;
                this._TouchStartScrollPosition = this._AutoScrollPosition;
                this._TouchDrag = true;
                e.Handled = true;
            }
        }

        private void TouchHandlerPanEnd(object sender, GestureEventArgs e)
        {
            if (this._TouchDrag)
            {
                this.EndTouchPan();
                e.Handled = true;
            }
        }

        private void UpdateScrollBars()
        {
            if (!this._AutoScroll)
            {
                this.RemoveHScrollBar();
                this.RemoveVScrollBar();
                if (this._Thumb != null)
                {
                    base.Controls.Remove(this._Thumb);
                    this._Thumb.Dispose();
                    this._Thumb = null;
                }
            }
            else
            {
                Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.BackgroundStyle, base.ClientRectangle);
                Size size = this._AutoScrollMinSize;
                if (size.Height <= innerRect.Height)
                {
                    this.RemoveVScrollBar();
                }
                else
                {
                    if (this._VScrollBar == null)
                    {
                        this._VScrollBar = new VScrollBarAdv();
                        this._VScrollBar.TabStop = false;
                        this._VScrollBar.Appearance = this._ScrollBarAppearance;
                        this._VScrollBar.Width = SystemInformation.VerticalScrollBarWidth;
                        base.Controls.Add(this._VScrollBar);
                        this._VScrollBar.BringToFront();
                        this._VScrollBar.Scroll += new ScrollEventHandler(this.VScrollBarScroll);
                    }
                    if (this._VScrollBar.Minimum != 0)
                    {
                        this._VScrollBar.Minimum = 0;
                    }
                    if ((this._VScrollBar.LargeChange != innerRect.Height) && (innerRect.Height > 0))
                    {
                        this._VScrollBar.LargeChange = innerRect.Height;
                    }
                    this._VScrollBar.SmallChange = 0x16;
                    if (this._VScrollBar.Maximum != this._AutoScrollMinSize.Height)
                    {
                        this._VScrollBar.Maximum = this._AutoScrollMinSize.Height;
                    }
                    if (this._VScrollBar.Value != -this._AutoScrollPosition.Y)
                    {
                        this._VScrollBar.Value = Math.Min(this._VScrollBar.Maximum, Math.Abs(this._AutoScrollPosition.Y));
                    }
                }
                if (size.Width <= innerRect.Width)
                {
                    this.RemoveHScrollBar();
                }
                else
                {
                    if (this._HScrollBar == null)
                    {
                        this._HScrollBar = new HScrollBarAdv();
                        this._HScrollBar.Appearance = this._ScrollBarAppearance;
                        this._HScrollBar.TabStop = false;
                        this._HScrollBar.Height = SystemInformation.HorizontalScrollBarHeight;
                        base.Controls.Add(this._HScrollBar);
                        this._HScrollBar.BringToFront();
                        this._HScrollBar.Scroll += new ScrollEventHandler(this.HScrollBarScroll);
                    }
                    if (this._HScrollBar.Minimum != 0)
                    {
                        this._HScrollBar.Minimum = 0;
                    }
                    if ((this._HScrollBar.LargeChange != innerRect.Width) && (innerRect.Width > 0))
                    {
                        this._HScrollBar.LargeChange = innerRect.Width;
                    }
                    if (this._HScrollBar.Maximum != this._AutoScrollMinSize.Width)
                    {
                        this._HScrollBar.Maximum = this._AutoScrollMinSize.Width;
                    }
                    if (this._HScrollBar.Value != -this._AutoScrollPosition.X)
                    {
                        this._HScrollBar.Value = Math.Min(this._HScrollBar.Maximum, Math.Abs(this._AutoScrollPosition.X));
                    }
                    this._HScrollBar.SmallChange = 0x16;
                }
                this.RepositionScrollBars();
            }
        }

        private void VScrollBarScroll(object sender, ScrollEventArgs e)
        {
            this._AutoScrollPosition.Y = -e.NewValue;
            this.ApplyScrollChange();
            base.Invalidate();
            this.OnScroll(e);
        }

        protected virtual FastReport.DevComponents.DotNetBar.ItemContainer ItemContainer =>
            this.m_ItemContainer;

        [Description("Gets or sets the scroll-bar visual style."), DefaultValue(0), Category("Appearance")]
        public eScrollBarAppearance ScrollBarAppearance
        {
            get => 
                this._ScrollBarAppearance;
            set
            {
                this._ScrollBarAppearance = value;
                this.OnScrollBarAppearanceChanged();
            }
        }

        [DevCoBrowsable(true), Description("Specifies the visual style of the control."), Category("Appearance"), Browsable(true), DefaultValue(4)]
        public eDotNetBarStyle Style
        {
            get => 
                this.m_ItemContainer.Style;
            set
            {
                base.ColorScheme.SwitchStyle(value);
                this.m_ItemContainer.Style = value;
                base.Invalidate();
                this.RecalcLayout();
            }
        }

        [DefaultValue(1), Browsable(true), Category("Layout"), Description("Indicates spacing in pixels between items.")]
        public virtual int ItemSpacing
        {
            get => 
                this.m_ItemContainer.ItemSpacing;
            set => 
                this.m_ItemContainer.ItemSpacing = value;
        }

        private bool HScrollBarVisible =>
            (this._HScrollBar != null) && this._HScrollBar.Visible;

        private bool VScrollBarVisible =>
            (this._VScrollBar != null) && this._VScrollBar.Visible;

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether control can be scrolled when client area is dragged using mouse.")]
        public bool MouseClientScrollEnabled
        {
            get => 
                this._MouseClientScrollEnabled;
            set => 
                this._MouseClientScrollEnabled = value;
        }

        private bool IsSelectable =>
            base.GetStyle(ControlStyles.Selectable);

        [Browsable(false)]
        public VScrollBarAdv VScrollBar =>
            this._VScrollBar;

        [Browsable(false)]
        public HScrollBarAdv HScrollBar =>
            this._HScrollBar;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Size AutoScrollMargin
        {
            get => 
                base.AutoScrollMargin;
            set => 
                base.AutoScrollMargin = value;
        }

        [DefaultValue(false), Browsable(true)]
        public virtual bool AutoScroll
        {
            get => 
                this._AutoScroll;
            set
            {
                if (this._AutoScroll != value)
                {
                    this._AutoScroll = value;
                    this.RecalcLayout();
                    this.UpdateScrollBars();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Size AutoScrollMinSize
        {
            get => 
                this._AutoScrollMinSize;
            set
            {
                this._AutoScrollMinSize = value;
                this.UpdateScrollBars();
            }
        }

        [Description("Indicates location of the auto-scroll position."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point AutoScrollPosition
        {
            get => 
                this._AutoScrollPosition;
            set
            {
                if (value.X > 0)
                {
                    value.X = -value.X;
                }
                if (value.Y > 0)
                {
                    value.Y = -value.Y;
                }
                if (this._AutoScrollPosition != value)
                {
                    this._AutoScrollPosition = value;
                    if (this._AutoScroll)
                    {
                        if ((this._VScrollBar != null) && (this._VScrollBar.Value != -this._AutoScrollPosition.Y))
                        {
                            this._VScrollBar.Value = Math.Min(this._VScrollBar.Maximum, -this._AutoScrollPosition.Y);
                        }
                        if ((this._HScrollBar != null) && (this._HScrollBar.Value != -this._AutoScrollPosition.X))
                        {
                            this._HScrollBar.Value = Math.Min(this._HScrollBar.Maximum, -this._AutoScrollPosition.X);
                        }
                        base.Invalidate();
                    }
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SuspendPaint
        {
            get => 
                this._SuspendPaint;
            set => 
                this._SuspendPaint = value;
        }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey
        {
            get => 
                this.m_LicenseKey;
            set
            {
                if (!NativeFunctions.ValidateLicenseKey(value))
                {
                    this.m_LicenseKey = !NativeFunctions.CheckLicenseKey(value) ? "9dsjkhds7" : value;
                }
            }
        }

        [Description("Gets or sets the index specifying the currently selected item."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual int SelectedIndex
        {
            get => 
                this._SelectedIndex;
            set => 
                this._SelectedIndex = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        IList IBindingSupport.ItemsCollection =>
            this.GetItemsCollection();

        [Browsable(true), DefaultValue((string) null), Editor("FastReport.DevComponents.DotNetBar.Design.ItemSelectorTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public BaseItem ItemTemplate
        {
            get => 
                this._ItemTemplate;
            set
            {
                this._ItemTemplate = value;
                this.OnItemTemplateChanged();
            }
        }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<BindingDef> ItemTemplateBindings
        {
            get
            {
                this.EnsureBindingGenerator();
                return this._BindingGenerator.Bindings;
            }
        }

        [DefaultValue(false), Browsable(true), Description("Gets or sets whether external ButtonItem object is accepted in drag and drop operation."), Category("Behavior")]
        public override bool AllowExternalDrop
        {
            get => 
                base.AllowExternalDrop;
            set => 
                base.AllowExternalDrop = value;
        }

        [DefaultValue(false), Category("Behavior"), Description("Specifies whether native .NET Drag and Drop is used by control to perform drag and drop operations."), Browsable(true)]
        public override bool UseNativeDragDrop
        {
            get => 
                base.UseNativeDragDrop;
            set => 
                base.UseNativeDragDrop = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Specifies whether automatic drag & drop support is enabled."), Browsable(true)]
        public virtual bool EnableDragDrop
        {
            get => 
                this.m_EnableDragDrop;
            set => 
                this.m_EnableDragDrop = value;
        }

        protected override Size DefaultSize =>
            new Size(200, 200);

        [RefreshProperties(RefreshProperties.Repaint), DefaultValue((string) null), AttributeProvider(typeof(IListSource)), Description("Indicates data source for the ComboTree."), Category("Data")]
        public object DataSource
        {
            get => 
                ((this._BindingGenerator == null) || this._BindingGenerator.IsCustomCollection) ? null : this._BindingGenerator.DataSource;
            set => 
                this.OnDataSourceChanged(value);
        }

        protected virtual ItemVisualGenerator ItemGenerator
        {
            get => 
                this._BindingGenerator;
            set => 
                this._BindingGenerator = value;
        }

        bool IBindingSupport.AllowSelection
        {
            get => 
                this._AllowSelection;
            set => 
                this._AllowSelection = value;
        }

        protected CurrencyManager DataManager =>
            this._DataManager;

        [DefaultValue(true), Description("Indicates whether touch support for scrolling is enabled."), Category("Behavior")]
        public bool TouchEnabled
        {
            get => 
                this._TouchEnabled;
            set
            {
                if (value != this._TouchEnabled)
                {
                    bool oldValue = this._TouchEnabled;
                    this._TouchEnabled = value;
                    this.OnTouchEnabledChanged(oldValue, value);
                }
            }
        }

        private int TriggerPageChangeOffset =>
            0x20;

        private int MaximumReversePageOffset =>
            Math.Min(0x20, base.Width / 6);
    }
}

