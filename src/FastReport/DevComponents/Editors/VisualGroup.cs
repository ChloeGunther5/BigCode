namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class VisualGroup : VisualItem
    {
        private VisualItem _MouseDownItem;
        private VisualItem _MouseOverItem;
        private VisualItemCollection _Items;
        private VisualItem _FocusedItem;
        private int _HorizontalItemSpacing;
        private bool _IsRootVisual;
        private eVerticalAlignment _VerticalItemAlignment = eVerticalAlignment.Middle;
        private eHorizontalAlignment _HorizontalItemAlignment;

        public VisualGroup()
        {
            this._Items = new VisualItemCollection(this);
        }

        protected virtual bool CanFocus(VisualItem v) => 
            (v != null) && (v.Visible && ((v.Focusable || (v is VisualInputGroup)) && v.Enabled));

        private VisualItem GetFirstVisibleItem()
        {
            VisualItem item2;
            using (IEnumerator enumerator = new VisualCollectionEnumerator(this._Items, base.IsRightToLeft).GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        VisualItem current = (VisualItem) enumerator.Current;
                        if (!current.Visible)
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

        public VisualItem GetItemAt(int x, int y)
        {
            for (int i = this._Items.Count - 1; i >= 0; i--)
            {
                VisualItem item = this._Items[i];
                if (item.Visible && item.RenderBounds.Contains(x, y))
                {
                    return item;
                }
            }
            return null;
        }

        internal void OnChildItemVisibleChanged(VisualItem visualItem)
        {
            this.InvalidateArrange();
        }

        protected override void OnClick(EventArgs e)
        {
            if (this._MouseDownItem != null)
            {
                this._MouseDownItem.ProcessClick();
            }
            base.OnClick(EventArgs.Empty);
        }

        protected override bool OnCmdKey(ref Message msg, Keys keyData)
        {
            bool flag;
            if ((this._FocusedItem != null) && this._FocusedItem.ProcessCmdKey(ref msg, keyData))
            {
                return true;
            }
            using (IEnumerator enumerator = this.Items.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        VisualItem current = (VisualItem) enumerator.Current;
                        if (!(current is VisualButtonBase) || !current.ProcessCmdKey(ref msg, keyData))
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return base.OnCmdKey(ref msg, keyData);
                    }
                    break;
                }
            }
            return flag;
        }

        protected virtual void OnFocusedItemChanged(VisualItem previousFocus)
        {
        }

        protected override void OnGotFocus()
        {
            this.OnGroupFocused();
            base.OnGotFocus();
        }

        protected virtual void OnGroupFocused()
        {
            if (this.FocusedItem == null)
            {
                VisualItem firstVisibleItem = this.GetFirstVisibleItem();
                if (firstVisibleItem != null)
                {
                    this.FocusedItem = firstVisibleItem;
                }
            }
        }

        protected virtual void OnInputChanged(VisualInputBase input)
        {
        }

        protected virtual void OnInputComplete()
        {
        }

        protected override void OnIsRightToLeftChanged()
        {
            foreach (VisualItem item in this._Items)
            {
                item.IsRightToLeft = base.IsRightToLeft;
            }
            base.OnIsRightToLeftChanged();
        }

        protected virtual void OnItemsCollectionChanged(CollectionChangedInfo collectionChangedInfo)
        {
            if ((collectionChangedInfo.ChangeType == eCollectionChangeType.Adding) || ((collectionChangedInfo.ChangeType == eCollectionChangeType.Removing) || (collectionChangedInfo.ChangeType == eCollectionChangeType.Clearing)))
            {
                if (collectionChangedInfo.Removed != null)
                {
                    foreach (VisualItem item in collectionChangedInfo.Removed)
                    {
                        item.Parent = null;
                    }
                }
                if (collectionChangedInfo.ChangeType == eCollectionChangeType.Clearing)
                {
                    foreach (VisualItem item2 in this.Items)
                    {
                        item2.Parent = null;
                    }
                }
                if (collectionChangedInfo.Added != null)
                {
                    foreach (VisualItem item3 in collectionChangedInfo.Added)
                    {
                        if ((item3.Parent != null) && !ReferenceEquals(item3.Parent, this))
                        {
                            item3.Parent.Items.Remove(item3);
                        }
                        item3.Parent = this;
                    }
                }
            }
            this.InvalidateArrange();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (this._FocusedItem != null)
            {
                this._FocusedItem.ProcessKeyDown(e);
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (this._FocusedItem != null)
            {
                this._FocusedItem.ProcessKeyPress(e);
            }
            base.OnKeyPress(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (this._FocusedItem != null)
            {
                this._FocusedItem.ProcessKeyUp(e);
            }
            base.OnKeyUp(e);
        }

        protected override void OnLostFocus()
        {
            this.FocusedItem = null;
            base.OnLostFocus();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (this._MouseDownItem != null)
            {
                this._MouseDownItem.ProcessMouseClick(e);
            }
            base.OnMouseClick(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            VisualItem itemAt = this.GetItemAt(e.X, e.Y);
            if (itemAt != null)
            {
                this._MouseDownItem = itemAt;
                this._MouseOverItem = itemAt;
                itemAt.ProcessMouseDown(e);
                if (ReferenceEquals(this._MouseDownItem, itemAt) && this.CanFocus(itemAt))
                {
                    this.FocusedItem = itemAt;
                }
            }
            else if ((itemAt == null) && base.IsFocused)
            {
                foreach (VisualItem item2 in this._Items)
                {
                    if ((item2 is VisualInputBase) && this.CanFocus(item2))
                    {
                        this.FocusedItem = item2;
                        break;
                    }
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            if (this._MouseOverItem != null)
            {
                this._MouseOverItem.ProcessMouseHover(e);
            }
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave()
        {
            if (this._MouseDownItem != null)
            {
                this._MouseDownItem.ProcessMouseLeave();
            }
            else if (this._MouseOverItem != null)
            {
                this._MouseOverItem.ProcessMouseLeave();
                this._MouseOverItem = null;
            }
            base.OnMouseLeave();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this._MouseDownItem != null)
            {
                this._MouseDownItem.ProcessMouseMove(e);
            }
            else
            {
                VisualItem itemAt = this.GetItemAt(e.X, e.Y);
                if (!ReferenceEquals(itemAt, this._MouseOverItem) && (this._MouseOverItem != null))
                {
                    this._MouseOverItem.ProcessMouseLeave();
                    this._MouseOverItem = null;
                }
                if ((itemAt != null) && (this._MouseOverItem == null))
                {
                    this._MouseOverItem = itemAt;
                    this._MouseOverItem.ProcessMouseEnter();
                }
                if (this._MouseOverItem != null)
                {
                    this._MouseOverItem.ProcessMouseMove(e);
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this._MouseDownItem != null)
            {
                this._MouseDownItem.ProcessMouseUp(e);
                this._MouseDownItem = null;
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (this.FocusedItem != null)
            {
                this.FocusedItem.ProcessMouseWheel(e);
            }
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintInfo p)
        {
            if (!this.IsLayoutValid)
            {
                this.PerformLayout(p);
            }
            Point renderOffset = p.RenderOffset;
            Point point2 = p.RenderOffset;
            point2.Offset(base.RenderBounds.Location);
            p.RenderOffset = point2;
            Graphics graphics = p.Graphics;
            Region clip = null;
            bool flag = false;
            clip = graphics.Clip;
            Rectangle renderBounds = base.RenderBounds;
            renderBounds.Offset(renderOffset);
            graphics.SetClip(renderBounds, CombineMode.Intersect);
            flag = true;
            bool parentEnabled = p.ParentEnabled;
            p.ParentEnabled = p.ParentEnabled && base.Enabled;
            bool renderSystemItemsOnly = p.RenderSystemItemsOnly;
            foreach (VisualItem item in this._Items)
            {
                if (!renderSystemItemsOnly || (item.ItemType == eSystemItemType.SystemButton))
                {
                    item.RenderBounds = (this._VerticalItemAlignment != eVerticalAlignment.Middle) ? ((this._VerticalItemAlignment != eVerticalAlignment.Bottom) ? new Rectangle(p.RenderOffset.X + item.Location.X, p.RenderOffset.Y + item.Location.Y, item.Size.Width, item.Size.Height) : new Rectangle(p.RenderOffset.X + item.Location.X, (p.RenderOffset.Y + item.Location.Y) + (base.Size.Height - item.Size.Height), item.Size.Width, item.Size.Height)) : new Rectangle(p.RenderOffset.X + item.Location.X, (p.RenderOffset.Y + item.Location.Y) + ((base.Size.Height - item.Size.Height) / 2), item.Size.Width, item.Size.Height);
                    if (item.RenderBounds.IntersectsWith(renderBounds))
                    {
                        p.RenderOffset = Point.Empty;
                        item.ProcessPaint(p);
                        p.RenderOffset = point2;
                    }
                }
            }
            p.ParentEnabled = parentEnabled;
            if (flag)
            {
                if (clip != null)
                {
                    graphics.Clip = clip;
                }
                else
                {
                    graphics.ResetClip();
                }
            }
            if (clip != null)
            {
                clip.Dispose();
            }
            p.RenderOffset = renderOffset;
            base.OnPaint(p);
        }

        public override unsafe void PerformLayout(PaintInfo pi)
        {
            Point empty = Point.Empty;
            Size size = Size.Empty;
            Size availableSize = pi.AvailableSize;
            Size size3 = availableSize;
            bool flag = false;
            Size size4 = Size.Empty;
            foreach (VisualItem item in new VisualCollectionEnumerator(this._Items, base.IsRightToLeft))
            {
                if (item.Visible)
                {
                    item.Location = empty;
                    pi.AvailableSize = new Size(availableSize.Width - empty.X, availableSize.Height);
                    item.PerformLayout(pi);
                    if (item.Alignment == eItemAlignment.Right)
                    {
                        item.Location = new Point(size3.Width - item.Size.Width, empty.Y);
                        Size* sizePtr1 = &size3;
                        sizePtr1.Width -= item.Size.Width + this._HorizontalItemSpacing;
                        Size* sizePtr2 = &size4;
                        sizePtr2.Width += item.Size.Width + this._HorizontalItemSpacing;
                        flag = true;
                    }
                    else
                    {
                        Point* pointPtr1 = &empty;
                        pointPtr1.X += item.Size.Width + this._HorizontalItemSpacing;
                        Size* sizePtr3 = &size;
                        sizePtr3.Width += item.Size.Width + this._HorizontalItemSpacing;
                        Size* sizePtr4 = &size4;
                        sizePtr4.Width += item.Size.Width + this._HorizontalItemSpacing;
                    }
                    if (item.Size.Height > size.Height)
                    {
                        size.Height = item.Size.Height;
                    }
                }
            }
            if (size.Width > 0)
            {
                Size* sizePtr5 = &size;
                sizePtr5.Width -= this._HorizontalItemSpacing;
            }
            if (flag && (this._HorizontalItemAlignment != eHorizontalAlignment.Left))
            {
                if (this._HorizontalItemAlignment != eHorizontalAlignment.Right)
                {
                    int num = (size3.Width - size.Width) / 2;
                    foreach (VisualItem item3 in new VisualCollectionEnumerator(this._Items, base.IsRightToLeft))
                    {
                        if (item3.Visible && ((item3.Alignment != eItemAlignment.Right) && !(item3 is LockUpdateCheckBox)))
                        {
                            item3.Location = new Point(item3.Location.X + num, item3.Location.Y);
                        }
                    }
                }
                else
                {
                    if (size3.Width < availableSize.Width)
                    {
                        Size* sizePtr6 = &size3;
                        sizePtr6.Width--;
                    }
                    foreach (VisualItem item2 in new VisualCollectionEnumerator(this._Items, !base.IsRightToLeft))
                    {
                        if (item2.Visible && ((item2.Alignment != eItemAlignment.Right) && !(item2 is LockUpdateCheckBox)))
                        {
                            item2.Location = new Point(size3.Width - item2.Size.Width, empty.Y);
                            Size* sizePtr7 = &size3;
                            sizePtr7.Width -= item2.Size.Width + this._HorizontalItemSpacing;
                        }
                    }
                }
            }
            base.CalculatedSize = size4;
            if (flag)
            {
                size.Width = availableSize.Width;
            }
            pi.AvailableSize = availableSize;
            base.Size = size;
            base.RenderBounds = new Rectangle(pi.RenderOffset, size);
            base.PerformLayout(pi);
        }

        internal void ProcessInputChanged(VisualInputBase input)
        {
            this.OnInputChanged(input);
        }

        internal virtual void ProcessInputComplete()
        {
            this.OnInputComplete();
        }

        internal virtual void ProcessItemsCollectionChanged(CollectionChangedInfo collectionChangedInfo)
        {
            this.OnItemsCollectionChanged(collectionChangedInfo);
        }

        public virtual VisualItemCollection Items =>
            this._Items;

        public VisualItem FocusedItem
        {
            get => 
                this._FocusedItem;
            internal set
            {
                if (!ReferenceEquals(this._FocusedItem, value))
                {
                    if (this._FocusedItem != null)
                    {
                        this._FocusedItem.ProcessLostFocus();
                    }
                    VisualItem previousFocus = this._FocusedItem;
                    this._FocusedItem = value;
                    if (this._FocusedItem != null)
                    {
                        this._FocusedItem.ProcessGotFocus();
                    }
                    this.OnFocusedItemChanged(previousFocus);
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue(0)]
        public int HorizontalItemSpacing
        {
            get => 
                this._HorizontalItemSpacing;
            set
            {
                if (this._HorizontalItemSpacing != value)
                {
                    this._HorizontalItemSpacing = value;
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue(false)]
        public bool IsRootVisual
        {
            get => 
                this._IsRootVisual;
            set => 
                this._IsRootVisual = value;
        }

        [DefaultValue(1)]
        public eVerticalAlignment VerticalItemAlignment
        {
            get => 
                this._VerticalItemAlignment;
            set
            {
                if (this._VerticalItemAlignment != value)
                {
                    this._VerticalItemAlignment = value;
                    this.OnArrangeInvalid();
                }
            }
        }

        [DefaultValue(0)]
        public eHorizontalAlignment HorizontalItemAlignment
        {
            get => 
                this._HorizontalItemAlignment;
            set
            {
                if (this._HorizontalItemAlignment != value)
                {
                    this._HorizontalItemAlignment = value;
                    this.OnArrangeInvalid();
                }
            }
        }
    }
}

