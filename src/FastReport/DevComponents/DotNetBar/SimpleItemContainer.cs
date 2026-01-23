namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class SimpleItemContainer : ImageItem, IDesignTimeProvider
    {
        private int _ItemSpacing;
        private Size _MinimumSize = Size.Empty;
        private bool _SystemContainer;
        private int _BeginGroupSpacing = 6;

        public SimpleItemContainer()
        {
            base.m_IsContainer = true;
            this.AccessibleRole = AccessibleRole.Grouping;
        }

        public override BaseItem Copy()
        {
            SimpleItemContainer objCopy = new SimpleItemContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            SimpleItemContainer objCopy = copy as SimpleItemContainer;
            base.CopyToItem(objCopy);
        }

        public void DrawReversibleMarker(int iPos, bool Before)
        {
            DesignTimeProviderContainer.DrawReversibleMarker(this, iPos, Before);
        }

        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem) => 
            DesignTimeProviderContainer.GetInsertPosition(this, pScreen, DragItem);

        public void InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
            DesignTimeProviderContainer.InsertItemAt(this, objItem, iPos, Before);
        }

        internal void InternalCopyToItem(SimpleItemContainer copy)
        {
            this.CopyToItem(copy);
        }

        private bool IsVerticallyCentered(BaseItem item) => 
            !(item is MetroTabItem);

        protected virtual void OnItemSpacingChanged(int oldValue, int newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
        }

        public override void Paint(ItemPaintArgs p)
        {
            foreach (BaseItem item in this.SubItems)
            {
                if (item.Displayed)
                {
                    if (item.BeginGroup)
                    {
                        DisplayHelp.DrawLine(p.Graphics, item.LeftInternal - 3, this.TopInternal + 4, item.LeftInternal - 3, this.Bounds.Bottom - 8, p.Colors.ItemSeparator, 1);
                    }
                    item.Paint(p);
                }
            }
        }

        public override unsafe void RecalcSize()
        {
            List<BaseItem> leftItems = new List<BaseItem>();
            List<BaseItem> centerItems = new List<BaseItem>();
            List<BaseItem> rightItems = new List<BaseItem>();
            int centerWidth = 0;
            Size size = this.SplitItems(leftItems, centerItems, rightItems, out centerWidth);
            Point location = this.Bounds.Location;
            int bottom = this.Bounds.Bottom;
            if ((this.WidthInternal == 0) || (this.WidthInternal <= size.Width))
            {
                BaseItem[] array = new BaseItem[(leftItems.Count + centerItems.Count) + rightItems.Count];
                leftItems.CopyTo(array);
                centerItems.CopyTo(array, leftItems.Count);
                rightItems.CopyTo(array, leftItems.Count + centerItems.Count);
                BaseItem[] itemArray2 = array;
                int index = 0;
                while (true)
                {
                    if (index >= itemArray2.Length)
                    {
                        base.m_Rect.Size = size;
                        break;
                    }
                    BaseItem item = itemArray2[index];
                    if (item.Visible)
                    {
                        item.Displayed = true;
                        item.LeftInternal = location.X;
                        item.TopInternal = !this.IsVerticallyCentered(item) ? (location.Y + (size.Height - item.HeightInternal)) : (location.Y + ((size.Height - item.HeightInternal) / 2));
                        Point* pointPtr1 = &location;
                        pointPtr1.X += item.WidthInternal + this._ItemSpacing;
                    }
                    index++;
                }
            }
            else
            {
                int x = 0;
                foreach (BaseItem item2 in leftItems)
                {
                    item2.Displayed = true;
                    if (item2.BeginGroup)
                    {
                        Point* pointPtr2 = &location;
                        pointPtr2.X += this._BeginGroupSpacing;
                    }
                    item2.LeftInternal = location.X;
                    item2.TopInternal = !this.IsVerticallyCentered(item2) ? (location.Y + (size.Height - item2.HeightInternal)) : (location.Y + ((size.Height - item2.HeightInternal) / 2));
                    Point* pointPtr3 = &location;
                    pointPtr3.X += item2.WidthInternal + this._ItemSpacing;
                }
                x = location.X;
                int num3 = 0;
                location = new Point(this.Bounds.Right, this.Bounds.Y);
                int num4 = rightItems.Count - 1;
                while (true)
                {
                    if (num4 < 0)
                    {
                        num3 = location.X;
                        location = new Point((this.WidthInternal - centerWidth) / 2, this.Bounds.Y);
                        if ((location.X < x) || ((location.X + centerWidth) > num3))
                        {
                            location.X = x + (((num3 - x) - centerWidth) / 2);
                        }
                        foreach (BaseItem item4 in centerItems)
                        {
                            item4.Displayed = true;
                            if (item4.BeginGroup)
                            {
                                Point* pointPtr6 = &location;
                                pointPtr6.X += this._BeginGroupSpacing;
                            }
                            item4.LeftInternal = location.X;
                            item4.TopInternal = !this.IsVerticallyCentered(item4) ? (location.Y + (size.Height - item4.HeightInternal)) : (location.Y + ((size.Height - item4.HeightInternal) / 2));
                            Point* pointPtr7 = &location;
                            pointPtr7.X += item4.WidthInternal + this._ItemSpacing;
                        }
                        base.m_Rect.Height = size.Height;
                        break;
                    }
                    BaseItem item = rightItems[num4];
                    Point* pointPtr4 = &location;
                    pointPtr4.X -= item.WidthInternal;
                    item.Displayed = true;
                    item.LeftInternal = location.X;
                    Point* pointPtr5 = &location;
                    pointPtr5.X -= this._ItemSpacing + (item.BeginGroup ? this._BeginGroupSpacing : 0);
                    item.TopInternal = !this.IsVerticallyCentered(item) ? (location.Y + (size.Height - item.HeightInternal)) : (location.Y + ((size.Height - item.HeightInternal) / 2));
                    num4--;
                }
            }
            if (base.m_Rect.Width < this._MinimumSize.Width)
            {
                base.m_Rect.Width = this._MinimumSize.Width;
            }
            if (base.m_Rect.Height < this._MinimumSize.Height)
            {
                base.m_Rect.Height = this._MinimumSize.Height;
            }
            base.RecalcSize();
        }

        internal void ReleaseSystemFocus()
        {
            CollapseSubItems(this);
            if (base.m_HotSubItem != null)
            {
                Control containerControl = this.ContainerControl as Control;
                if ((containerControl == null) || !base.m_HotSubItem.DisplayRectangle.Contains(containerControl.PointToClient(Control.MousePosition)))
                {
                    base.m_HotSubItem.InternalMouseLeave();
                    base.m_HotSubItem = null;
                }
            }
        }

        internal void SetSystemContainer(bool b)
        {
            this._SystemContainer = b;
        }

        internal void SetSystemFocus()
        {
            if ((base.m_HotSubItem == null) && (this.SubItems.Count != 0))
            {
                BaseItem item = this.ExpandedItem();
                if (item != null)
                {
                    base.m_HotSubItem = item;
                    base.m_HotSubItem.InternalMouseEnter();
                    base.m_HotSubItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, base.m_HotSubItem.LeftInternal + 2, base.m_HotSubItem.TopInternal + 2, 0));
                }
                else
                {
                    foreach (BaseItem item2 in this.SubItems)
                    {
                        if (!item2.SystemItem && (item2.Displayed && item2.Visible))
                        {
                            base.m_HotSubItem = item2;
                            base.m_HotSubItem.InternalMouseEnter();
                            base.m_HotSubItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, base.m_HotSubItem.LeftInternal + 2, base.m_HotSubItem.TopInternal + 2, 0));
                            break;
                        }
                    }
                }
            }
        }

        private unsafe Size SplitItems(List<BaseItem> leftItems, List<BaseItem> centerItems, List<BaseItem> rightItems, out int centerWidth)
        {
            Size size = new Size();
            centerWidth = 0;
            foreach (BaseItem item in this.SubItems)
            {
                if (!item.Visible)
                {
                    item.Displayed = false;
                    continue;
                }
                item.RecalcSize();
                Size* sizePtr1 = &size;
                sizePtr1.Width += (item.WidthInternal + this._ItemSpacing) + (item.BeginGroup ? this._BeginGroupSpacing : 0);
                size.Height = Math.Max(item.HeightInternal, size.Height);
                if (item.ItemAlignment == eItemAlignment.Near)
                {
                    leftItems.Add(item);
                    continue;
                }
                if (item.ItemAlignment == eItemAlignment.Center)
                {
                    centerItems.Add(item);
                    centerWidth += item.WidthInternal + this._ItemSpacing;
                    continue;
                }
                if (item.ItemAlignment == eItemAlignment.Far)
                {
                    rightItems.Add(item);
                }
            }
            if (size.Width > 0)
            {
                Size* sizePtr2 = &size;
                sizePtr2.Width -= this._ItemSpacing;
            }
            if (centerWidth > 0)
            {
                centerWidth -= this._ItemSpacing;
            }
            return size;
        }

        [Browsable(false)]
        public Size MinimumSize
        {
            get => 
                this._MinimumSize;
            set
            {
                this._MinimumSize = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Browsable(false)]
        public bool SystemContainer =>
            this._SystemContainer;

        public int ItemSpacing
        {
            get => 
                this._ItemSpacing;
            set
            {
                if (value != this._ItemSpacing)
                {
                    int oldValue = this._ItemSpacing;
                    this._ItemSpacing = value;
                    this.OnItemSpacingChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates additional spacing between item when its BeginGroup property is set."), DefaultValue(6), Category("Appearance")]
        public int BeginGroupSpacing
        {
            get => 
                this._BeginGroupSpacing;
            set => 
                this._BeginGroupSpacing = value;
        }
    }
}

