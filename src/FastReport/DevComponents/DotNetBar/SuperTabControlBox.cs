namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class SuperTabControlBox : BaseItem
    {
        private SuperTabStripItem _TabStripItem;
        private SuperTabCloseBox _CloseBox;
        private SuperTabMenuBox _MenuBox;
        private BaseItem _HotItem;
        private BaseItem _MouseDownItem;
        private bool _IsMouseOver;
        private bool _IsMouseDown;

        public SuperTabControlBox(SuperTabStripItem tabStripItem)
        {
            this._TabStripItem = tabStripItem;
            base.MouseDownCapture = true;
            base.MouseUpNotification = true;
            this.Style = eDotNetBarStyle.Office2007;
            this._MenuBox = new SuperTabMenuBox(this);
            this._CloseBox = new SuperTabCloseBox(this);
            this._MenuBox.Visible = true;
            this._CloseBox.Visible = false;
            this.SetParent(tabStripItem);
            base.SetIsContainer(true);
            this.SubItems.Add(this._MenuBox);
            this.SubItems.Add(this._CloseBox);
        }

        public override BaseItem Copy()
        {
            SuperTabControlBox objCopy = new SuperTabControlBox(this._TabStripItem);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            SuperTabControlBox objCopy = copy as SuperTabControlBox;
            base.CopyToItem(objCopy);
        }

        private BaseItem GetBoxItemFromPoint(Point pt)
        {
            BaseItem item2;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || !current.Bounds.Contains(pt))
                        {
                            continue;
                        }
                        item2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item2;
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            this._IsMouseDown = true;
            this._MouseDownItem = this._HotItem;
        }

        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            this._IsMouseOver = true;
        }

        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this._IsMouseOver = false;
            if (this._HotItem != null)
            {
                this._HotItem.InternalMouseLeave();
                this._HotItem = null;
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            base.InternalMouseMove(objArg);
            this._HotItem = this.GetBoxItemFromPoint(objArg.Location);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            this._IsMouseDown = false;
            if (this._MouseDownItem != null)
            {
                if (!ReferenceEquals(this._MouseDownItem, this._HotItem))
                {
                    this._MouseDownItem.InternalMouseUp(objArg);
                }
                this._MouseDownItem = null;
            }
        }

        private unsafe Size LayoutItem(BaseItem item, Size size, bool recalc)
        {
            if (item.Visible)
            {
                if (recalc)
                {
                    item.RecalcSize();
                }
                if (size.IsEmpty)
                {
                    if (this.Orientation == eOrientation.Horizontal)
                    {
                        Size* sizePtr1 = &size;
                        sizePtr1.Width += 5;
                    }
                    else
                    {
                        Size* sizePtr2 = &size;
                        sizePtr2.Height += 5;
                    }
                }
                Rectangle rectangle = new Rectangle(this.Bounds.X, this.Bounds.Y, item.WidthInternal, item.HeightInternal);
                if (this._TabStripItem.IsVertical)
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Y += size.Height;
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.X += (this.Bounds.Width - rectangle.Width) / 2;
                }
                else
                {
                    Rectangle* rectanglePtr3 = &rectangle;
                    rectanglePtr3.X += size.Width;
                    Rectangle* rectanglePtr4 = &rectangle;
                    rectanglePtr4.Y += (this.Bounds.Height - rectangle.Height) / 2;
                }
                item.Bounds = rectangle;
                if (this._TabStripItem.IsVertical)
                {
                    Size* sizePtr3 = &size;
                    sizePtr3.Height += item.HeightInternal + 2;
                    if (item.WidthInternal > size.Width)
                    {
                        size.Width = item.WidthInternal;
                    }
                }
                else
                {
                    Size* sizePtr4 = &size;
                    sizePtr4.Width += item.WidthInternal + 2;
                    if (item.HeightInternal > size.Height)
                    {
                        size.Height = item.HeightInternal;
                    }
                }
                if (!this.DesignMode)
                {
                    item.Displayed = true;
                }
            }
            return size;
        }

        private void MyRefresh()
        {
            if (this.TabDisplay != null)
            {
                SuperTabStripItem tabStripItem = this.TabDisplay.TabStripItem;
                if (tabStripItem != null)
                {
                    tabStripItem.NeedRecalcSize = true;
                    tabStripItem.Refresh();
                }
            }
        }

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            this.MyRefresh();
        }

        protected internal override void OnItemAdded(BaseItem item)
        {
            base.OnItemAdded(item);
            this.MyRefresh();
        }

        public override void Paint(ItemPaintArgs p)
        {
            foreach (BaseItem item in this.SubItems)
            {
                if (item.Visible)
                {
                    item.Paint(p);
                }
            }
        }

        private void RecalcLayout()
        {
            Size empty = Size.Empty;
            if (this._TabStripItem.IsRightToLeft)
            {
                int index = this.SubItems.IndexOf(this._CloseBox);
                int num2 = this.SubItems.IndexOf(this._MenuBox);
                if ((num2 >= 0) && (index > num2))
                {
                    this.SubItems.Remove(this._CloseBox);
                    this.SubItems.Insert(num2, this._CloseBox);
                }
            }
            foreach (BaseItem item in this.SubItems)
            {
                empty = this.LayoutItem(item, empty, false);
            }
            this.Refresh();
        }

        public override void RecalcSize()
        {
            Size empty = Size.Empty;
            foreach (BaseItem item in this.SubItems)
            {
                empty = this.LayoutItem(item, empty, true);
            }
            this.WidthInternal = empty.Width;
            this.HeightInternal = empty.Height;
        }

        public void RemoveUserItems()
        {
            for (int i = this.SubItems.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(this.SubItems[i], this._MenuBox) && !ReferenceEquals(this.SubItems[i], this._CloseBox))
                {
                    this.SubItems._RemoveAt(i);
                }
            }
            this.MyRefresh();
        }

        [Browsable(false)]
        public override bool BeginGroup
        {
            get => 
                base.BeginGroup;
            set => 
                base.BeginGroup = value;
        }

        [Browsable(false)]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [Browsable(false)]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [Browsable(false)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [Browsable(false)]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(false)]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Browsable(false)]
        public override System.Windows.Forms.Cursor Cursor
        {
            get => 
                base.Cursor;
            set => 
                base.Cursor = value;
        }

        [Browsable(false)]
        public override bool Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        [Browsable(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [Browsable(false)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        [Browsable(false)]
        public override string Tooltip
        {
            get => 
                base.Tooltip;
            set => 
                base.Tooltip = value;
        }

        [Browsable(false)]
        public override eItemAlignment ItemAlignment
        {
            get => 
                base.ItemAlignment;
            set => 
                base.ItemAlignment = value;
        }

        [Browsable(false)]
        public override string KeyTips
        {
            get => 
                base.KeyTips;
            set => 
                base.KeyTips = value;
        }

        [Browsable(false)]
        public override ShortcutsCollection Shortcuts
        {
            get => 
                base.Shortcuts;
            set => 
                base.Shortcuts = value;
        }

        [Browsable(false)]
        public override string Description
        {
            get => 
                base.Description;
            set => 
                base.Description = value;
        }

        [Browsable(false)]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }

        [Browsable(false)]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        [Browsable(false)]
        public override string GlobalName
        {
            get => 
                base.GlobalName;
            set => 
                base.GlobalName = value;
        }

        [Browsable(false)]
        public override FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                base.Command;
            set => 
                base.Command = value;
        }

        [Browsable(false)]
        public override object CommandParameter
        {
            get => 
                base.CommandParameter;
            set => 
                base.CommandParameter = value;
        }

        [Browsable(false)]
        public override Rectangle Bounds
        {
            get => 
                base.Bounds;
            set
            {
                if (!base.Bounds.Equals(value))
                {
                    base.Bounds = value;
                    this.RecalcLayout();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SuperTabCloseBox CloseBox =>
            this._CloseBox;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SuperTabMenuBox MenuBox =>
            this._MenuBox;

        public override bool Visible
        {
            get => 
                base.Visible;
            set
            {
                if (base.Visible != value)
                {
                    base.Visible = value;
                    this.MyRefresh();
                }
            }
        }

        internal bool IsMouseDown =>
            this._IsMouseDown;

        internal bool IsMouseOver =>
            this._IsMouseOver;

        internal SuperTabStripBaseDisplay TabDisplay =>
            this._TabStripItem.TabDisplay;
    }
}

