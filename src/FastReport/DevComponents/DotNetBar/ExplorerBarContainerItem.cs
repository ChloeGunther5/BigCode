namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class ExplorerBarContainerItem : ImageItem, IDesignTimeProvider
    {
        internal int m_ItemSpacing = 15;
        internal bool _Animating;

        public ExplorerBarContainerItem()
        {
            base.m_IsContainer = true;
            base.m_SystemItem = true;
            base.m_SupportedOrientation = eSupportedOrientation.Horizontal;
            base.m_AllowOnlyOneSubItemExpanded = false;
        }

        public override BaseItem Copy()
        {
            ExplorerBarContainerItem objCopy = new ExplorerBarContainerItem();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            ExplorerBarContainerItem objCopy = copy as ExplorerBarContainerItem;
            base.CopyToItem(objCopy);
        }

        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before)
        {
        }

        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem)
        {
            InsertPosition position2;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || !(current is IDesignTimeProvider))
                        {
                            continue;
                        }
                        InsertPosition insertPosition = ((IDesignTimeProvider) current).GetInsertPosition(pScreen, dragItem);
                        if (insertPosition == null)
                        {
                            continue;
                        }
                        position2 = insertPosition;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return position2;
        }

        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
        }

        public bool FocusNextItem()
        {
            bool flag = true;
            BaseItem focusItem = ((IOwner) base.GetOwner()).GetFocusItem();
            bool flag2 = false;
            if (focusItem == null)
            {
                flag2 = true;
            }
            for (int i = 0; i < 2; i++)
            {
                foreach (BaseItem item2 in this.SubItems)
                {
                    if (ReferenceEquals(item2, focusItem))
                    {
                        flag2 = true;
                    }
                    else if (item2.Visible && flag2)
                    {
                        ((IOwner) base.GetOwner()).SetFocusItem(item2);
                        i = 2;
                        flag = false;
                        break;
                    }
                    if (item2.Expanded && item2.Visible)
                    {
                        foreach (BaseItem item3 in item2.SubItems)
                        {
                            if (ReferenceEquals(item3, focusItem))
                            {
                                flag2 = true;
                                continue;
                            }
                            if (item2.Visible && flag2)
                            {
                                ((IOwner) base.GetOwner()).SetFocusItem(item3);
                                i = 2;
                                flag = false;
                                break;
                            }
                        }
                        if (i == 2)
                        {
                            break;
                        }
                    }
                }
            }
            return flag;
        }

        public bool FocusPreviousItem()
        {
            int num2;
            BaseItem item2;
            bool flag = true;
            BaseItem focusItem = ((IOwner) base.GetOwner()).GetFocusItem();
            bool flag2 = false;
            if (focusItem == null)
            {
                flag2 = true;
            }
            int num = 0;
            goto TR_0017;
        TR_0001:
            num++;
            goto TR_0017;
        TR_0002:
            num2--;
            goto TR_0014;
        TR_0006:
            if (!ReferenceEquals(item2, focusItem))
            {
                if (!item2.Visible || !flag2)
                {
                    goto TR_0002;
                }
                else
                {
                    ((IOwner) base.GetOwner()).SetFocusItem(item2);
                    num = 2;
                    flag = false;
                }
            }
            else
            {
                flag2 = true;
                goto TR_0002;
            }
            goto TR_0001;
        TR_0014:
            while (true)
            {
                if (num2 >= 0)
                {
                    item2 = this.SubItems[num2];
                    if (!item2.Expanded || !item2.Visible)
                    {
                        goto TR_0006;
                    }
                    else
                    {
                        for (int i = item2.SubItems.Count - 1; i >= 0; i--)
                        {
                            BaseItem objA = item2.SubItems[i];
                            if (ReferenceEquals(objA, focusItem))
                            {
                                flag2 = true;
                            }
                            else if (item2.Visible && flag2)
                            {
                                ((IOwner) base.GetOwner()).SetFocusItem(objA);
                                num = 2;
                                flag = false;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    goto TR_0001;
                }
                break;
            }
            if (num == 2)
            {
                goto TR_0001;
            }
            goto TR_0006;
        TR_0017:
            while (true)
            {
                if (num >= 2)
                {
                    return flag;
                }
                num2 = this.SubItems.Count - 1;
                break;
            }
            goto TR_0014;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            if (this.DesignMode && (this.ItemAtLocation(objArg.X, objArg.Y) == null))
            {
                IOwner owner = base.GetOwner() as IOwner;
                if (owner != null)
                {
                    owner.SetFocusItem(null);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if (base.m_HotSubItem != null)
            {
                base.m_HotSubItem.InternalMouseUp(objArg);
            }
            else
            {
                base.InternalMouseUp(objArg);
            }
        }

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            this.NeedRecalcSize = true;
            if (this.DesignMode)
            {
                ExplorerBar containerControl = this.ContainerControl as ExplorerBar;
                if (containerControl != null)
                {
                    containerControl.RecalcLayout();
                }
            }
        }

        protected internal override void OnItemAdded(BaseItem item)
        {
            base.OnItemAdded(item);
            this.NeedRecalcSize = true;
            if (item is ExplorerBarGroupItem)
            {
                ((ExplorerBarGroupItem) item).VisualPropertyChanged();
            }
            if (this.DesignMode)
            {
                ExplorerBar containerControl = this.ContainerControl as ExplorerBar;
                if (containerControl != null)
                {
                    containerControl.RecalcLayout();
                }
            }
        }

        protected internal override void OnSubItemExpandChange(BaseItem objChildItem)
        {
            base.OnSubItemExpandChange(objChildItem);
            ExplorerBar containerControl = this.ContainerControl as ExplorerBar;
            try
            {
                if ((containerControl != null) && containerControl.AnimationEnabled)
                {
                    TimeSpan span = new TimeSpan(0, 0, 0, 0, containerControl.AnimationTime);
                    this._Animating = true;
                    int num = 1;
                    DateTime now = DateTime.Now;
                    if (objChildItem.Expanded)
                    {
                        objChildItem.RecalcSize();
                        int heightInternal = objChildItem.HeightInternal;
                        int num4 = objChildItem.HeightInternal;
                        while (num4 < heightInternal)
                        {
                            DateTime time2 = DateTime.Now;
                            objChildItem.HeightInternal = num4;
                            foreach (BaseItem item in objChildItem.SubItems)
                            {
                                item.Displayed = objChildItem.DisplayRectangle.Contains(item.DisplayRectangle);
                            }
                            int num5 = this.SubItems.IndexOf(objChildItem) + 1;
                            while (true)
                            {
                                if (num5 >= this.SubItems.Count)
                                {
                                    containerControl.Refresh();
                                    TimeSpan span2 = (TimeSpan) (DateTime.Now - time2);
                                    int totalMilliseconds = (int) (span - (DateTime.Now - now)).TotalMilliseconds;
                                    if (totalMilliseconds <= 0)
                                    {
                                        num = heightInternal - num4;
                                    }
                                    else if (totalMilliseconds == 0)
                                    {
                                        num = 1;
                                    }
                                    else
                                    {
                                        num = ((heightInternal - num4) * ((int) span2.TotalMilliseconds)) / totalMilliseconds;
                                        if (num <= 0)
                                        {
                                            num = 1;
                                        }
                                    }
                                    if (num <= 0)
                                    {
                                        num = heightInternal - num4;
                                    }
                                    num4 += num;
                                    break;
                                }
                                BaseItem item1 = this.SubItems[num5];
                                item1.TopInternal += num;
                                num5++;
                            }
                        }
                    }
                    else
                    {
                        objChildItem.RecalcSize();
                        int heightInternal = objChildItem.HeightInternal;
                        int num9 = objChildItem.HeightInternal;
                        while (num9 > heightInternal)
                        {
                            DateTime time3 = DateTime.Now;
                            objChildItem.HeightInternal = num9;
                            foreach (BaseItem item2 in objChildItem.SubItems)
                            {
                                item2.Displayed = objChildItem.DisplayRectangle.Contains(item2.DisplayRectangle);
                            }
                            int num10 = this.SubItems.IndexOf(objChildItem) + 1;
                            while (true)
                            {
                                if (num10 >= this.SubItems.Count)
                                {
                                    containerControl.Refresh();
                                    TimeSpan span4 = (TimeSpan) (DateTime.Now - time3);
                                    TimeSpan span5 = (TimeSpan) (DateTime.Now - now);
                                    if ((span - span5).TotalMilliseconds <= 0.0)
                                    {
                                        num = num9 - heightInternal;
                                    }
                                    else if ((span - span5).TotalMilliseconds == 0.0)
                                    {
                                        num = 1;
                                    }
                                    else
                                    {
                                        num = ((num9 - heightInternal) * ((int) span4.TotalMilliseconds)) / Math.Max(1, (int) (span - span5).TotalMilliseconds);
                                        if (num <= 0)
                                        {
                                            num = 1;
                                        }
                                    }
                                    if (num <= 0)
                                    {
                                        num = num9 - heightInternal;
                                    }
                                    num9 -= num;
                                    break;
                                }
                                BaseItem item3 = this.SubItems[num10];
                                item3.TopInternal -= num;
                                num10++;
                            }
                        }
                    }
                }
            }
            finally
            {
                this._Animating = false;
            }
            if (containerControl != null)
            {
                containerControl.RecalcLayout();
            }
        }

        protected internal override void OnSubItemsClear()
        {
            base.OnSubItemsClear();
            this.NeedRecalcSize = true;
            if (this.DesignMode)
            {
                ExplorerBar containerControl = this.ContainerControl as ExplorerBar;
                if (containerControl != null)
                {
                    containerControl.RecalcLayout();
                }
            }
        }

        protected override void OnTopLocationChanged(int oldValue)
        {
            int num = base.m_Rect.Top - oldValue;
            if (base.m_SubItems != null)
            {
                foreach (BaseItem item in base.m_SubItems)
                {
                    if (item.Visible)
                    {
                        item.TopInternal += num;
                    }
                }
            }
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                Graphics graphics = pa.Graphics;
                if (base.m_NeedRecalcSize)
                {
                    this.RecalcSize();
                }
                if (base.m_SubItems != null)
                {
                    foreach (BaseItem item in base.m_SubItems)
                    {
                        if (item.Visible && item.Displayed)
                        {
                            if (item is ExplorerBarGroupItem)
                            {
                                if (((ExplorerBarGroupItem) item).WordWrapSubItems)
                                {
                                    pa.ButtonStringFormat &= ~(pa.ButtonStringFormat & eTextFormat.SingleLine);
                                    pa.ButtonStringFormat |= eTextFormat.WordBreak;
                                }
                                else
                                {
                                    pa.ButtonStringFormat |= eTextFormat.SingleLine;
                                    pa.ButtonStringFormat &= ~(pa.ButtonStringFormat & eTextFormat.WordBreak);
                                }
                            }
                            else
                            {
                                pa.ButtonStringFormat &= ~(pa.ButtonStringFormat & eTextFormat.SingleLine);
                                pa.ButtonStringFormat |= eTextFormat.WordBreak;
                            }
                            item.Paint(pa);
                        }
                    }
                }
            }
        }

        public override void RecalcSize()
        {
            int top = base.m_Rect.Top;
            if (base.m_SubItems != null)
            {
                foreach (BaseItem item in base.m_SubItems)
                {
                    if (item.Visible)
                    {
                        item.WidthInternal = this.WidthInternal;
                        item.HeightInternal = 0;
                        item.LeftInternal = base.m_Rect.Left;
                        item.TopInternal = top;
                        item.RecalcSize();
                        if (item.WidthInternal != this.WidthInternal)
                        {
                            item.WidthInternal = this.WidthInternal;
                        }
                        top += item.HeightInternal + this.m_ItemSpacing;
                        item.Displayed = true;
                    }
                }
            }
            top -= this.m_ItemSpacing;
            this.HeightInternal = top;
            base.RecalcSize();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.Expanded;
            set
            {
                if (!value)
                {
                    foreach (BaseItem item in base.m_SubItems)
                    {
                        if (item is ExplorerBarGroupItem)
                        {
                            foreach (BaseItem item2 in item.SubItems)
                            {
                                if ((item2 is PopupItem) && item.Expanded)
                                {
                                    item2.Expanded = false;
                                }
                            }
                        }
                    }
                }
                base.Expanded = value;
            }
        }

        [Browsable(false)]
        public override eOrientation Orientation
        {
            get => 
                eOrientation.Horizontal;
            set
            {
            }
        }
    }
}

