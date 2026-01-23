namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class SideBarContainerItem : ImageItem, IDesignTimeProvider
    {
        private eSideBarAppearance m_Appearance;
        private bool m_ProcessingExpanded;
        private int m_ItemSpacing = 1;

        public SideBarContainerItem()
        {
            base.m_IsContainer = true;
            base.m_SystemItem = true;
            base.m_SupportedOrientation = eSupportedOrientation.Horizontal;
            base.m_AllowOnlyOneSubItemExpanded = false;
        }

        public override BaseItem Copy()
        {
            SideBarContainerItem objCopy = new SideBarContainerItem();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            SideBarContainerItem objCopy = copy as SideBarContainerItem;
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

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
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

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            this.NeedRecalcSize = true;
            if (this.DesignMode)
            {
                this.Refresh();
            }
        }

        protected internal override void OnItemAdded(BaseItem item)
        {
            base.OnItemAdded(item);
            this.NeedRecalcSize = true;
            if ((this.ContainerControl is SideBar) && (item is SideBarPanelItem))
            {
                SideBarPanelItem item2 = item as SideBarPanelItem;
                item2.Appearance = ((SideBar) this.ContainerControl).Appearance;
                item2.RefreshItemStyleSystemColors();
            }
            if (base.m_SubItems.Count == 1)
            {
                item.Expanded = true;
            }
            if (this.DesignMode)
            {
                this.Refresh();
            }
        }

        protected internal override void OnSubItemExpandChange(BaseItem item)
        {
            if (!this.m_ProcessingExpanded)
            {
                this.m_ProcessingExpanded = true;
                try
                {
                    if (item.Expanded)
                    {
                        foreach (BaseItem item2 in base.m_SubItems)
                        {
                            if (item2.Expanded && !ReferenceEquals(item2, item))
                            {
                                item2.Expanded = false;
                            }
                        }
                    }
                    else
                    {
                        bool flag = false;
                        foreach (BaseItem item3 in base.m_SubItems)
                        {
                            if (item3.Expanded)
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            item.Expanded = true;
                        }
                    }
                    this.RecalcSize();
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        containerControl.Refresh();
                    }
                }
                finally
                {
                    this.m_ProcessingExpanded = false;
                }
            }
        }

        protected internal override void OnSubItemsClear()
        {
            base.OnSubItemsClear();
            this.NeedRecalcSize = true;
            if (this.DesignMode)
            {
                this.Refresh();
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
                            item.Paint(pa);
                        }
                    }
                }
            }
        }

        public override void RecalcSize()
        {
            int num = 0;
            int num2 = 0;
            bool flag = false;
            if (base.m_SubItems != null)
            {
                SideBarPanelItem item = null;
                foreach (BaseItem item2 in base.m_SubItems)
                {
                    if (item2.Visible)
                    {
                        if (num2 > this.HeightInternal)
                        {
                            item2.Displayed = false;
                            flag = true;
                            continue;
                        }
                        item2.WidthInternal = this.WidthInternal;
                        item2.HeightInternal = 0;
                        item2.RecalcSize();
                        if (item2.WidthInternal != this.WidthInternal)
                        {
                            item2.WidthInternal = this.WidthInternal;
                        }
                        if (item2.Expanded && (item2 is SideBarPanelItem))
                        {
                            item ??= (item2 as SideBarPanelItem);
                        }
                        item2.LeftInternal = base.m_Rect.Left;
                        item2.TopInternal = base.m_Rect.Top + num2;
                        num2 += this.m_ItemSpacing;
                        if (!item2.Expanded)
                        {
                            num += item2.HeightInternal + this.m_ItemSpacing;
                        }
                        num2 += item2.HeightInternal;
                        item2.Displayed = true;
                    }
                }
                if ((item != null) && !flag)
                {
                    item.HeightInternal = base.m_Rect.Height - num;
                    item.RecalcSize();
                    int num3 = item.DisplayRectangle.Bottom + this.m_ItemSpacing;
                    if (this.m_Appearance == eSideBarAppearance.Flat)
                    {
                        num3--;
                    }
                    for (int i = base.m_SubItems.IndexOf(item) + 1; i < base.m_SubItems.Count; i++)
                    {
                        BaseItem item3 = base.m_SubItems[i];
                        if (item3.Visible)
                        {
                            item3.TopInternal = num3;
                            num3 += item3.HeightInternal + this.m_ItemSpacing;
                        }
                    }
                }
            }
            base.RecalcSize();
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

        internal eSideBarAppearance Appearance
        {
            get => 
                this.m_Appearance;
            set
            {
                if (this.m_Appearance != value)
                {
                    this.m_Appearance = value;
                    this.m_ItemSpacing = (this.m_Appearance != eSideBarAppearance.Flat) ? 1 : -1;
                    foreach (SideBarPanelItem item in this.SubItems)
                    {
                        item.Appearance = value;
                    }
                }
            }
        }

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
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
                        if (item is SideBarPanelItem)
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
    }
}

