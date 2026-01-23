namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class GenericItemContainer : ImageItem, IDesignTimeProvider
    {
        protected int m_PaddingLeft;
        protected int m_PaddingTop;
        protected int m_PaddingBottom;
        protected int m_PaddingRight;
        protected int m_ItemSpacing;
        private int m_FirstItemSpacing;
        protected eBorderType m_BorderType;
        protected internal Color m_BackgroundColor;
        protected bool m_WrapItems;
        protected DisplayMoreItem m_MoreItems;
        private bool m_MoreItemsOnMenu;
        private bool m_EqualButtonSize;
        private int m_DisplayedItems;
        private bool m_SystemContainer;
        private bool m_HaveCustomizeItem;
        private eLayoutType m_LayoutType;
        private bool m_Scroll;
        private int m_ScrollTopPosition;
        private bool m_TopScroll;
        private bool m_BottomScroll;
        private FastReport.DevComponents.DotNetBar.ScrollButton m_TopScrollButton;
        private FastReport.DevComponents.DotNetBar.ScrollButton m_BottomScrollButton;
        private bool m_IgnoreDuplicateMouseMove;
        private MouseEventArgs m_LastMouseMoveEvent;
        private int m_MinWidth;
        private int m_MinHeight;
        private bool m_Painting;
        private bool m_EventHeight = true;
        private bool m_UseMoreItemsButton = true;
        private eContainerVerticalAlignment m_ToolbarItemsAlign = eContainerVerticalAlignment.Bottom;
        private bool m_TrackSubItemsImageSize = true;
        internal bool OverflowEnabled = true;
        internal EventHandler ItemAdded;
        private bool _FillsContainerControl;

        public GenericItemContainer()
        {
            base.m_IsContainer = true;
            this.m_PaddingLeft = 1;
            this.m_PaddingTop = 1;
            this.m_PaddingBottom = 1;
            this.m_PaddingRight = 1;
            this.m_ItemSpacing = 0;
            this.m_BackgroundColor = Color.Empty;
            this.m_BorderType = eBorderType.None;
            this.m_WrapItems = false;
            this.m_MoreItems = null;
            this.m_EqualButtonSize = false;
            this.m_MoreItemsOnMenu = false;
            this.m_SystemContainer = false;
            this.AccessibleRole = AccessibleRole.Grouping;
        }

        private bool AccessKeyDown(int KeyCode)
        {
            bool flag;
            char[] chars = new char[1];
            byte[] bytes = new byte[1];
            try
            {
                bytes[0] = Convert.ToByte(KeyCode);
                Encoding.Default.GetDecoder().GetChars(bytes, 0, 1, chars, 0);
            }
            catch (Exception)
            {
                return false;
            }
            string str = chars[0].ToString();
            if (str == "")
            {
                return false;
            }
            chars[0] = str.ToLower()[0];
            BaseItem item = this.ExpandedItem();
            if ((item != null) && ((item is PopupItem) && (((PopupItem) item).PopupType == ePopupType.Menu)))
            {
                KeyEventArgs objArg = new KeyEventArgs((Keys) KeyCode);
                item.InternalKeyDown(objArg);
                if (objArg.Handled)
                {
                    this.m_IgnoreDuplicateMouseMove = true;
                    return true;
                }
            }
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || (!current.GetEnabled() || (!current.Displayed || ((current.AccessKey != chars[0]) || ((current is ButtonItem) && ((((ButtonItem) current).ButtonStyle == eButtonStyle.Default) && (!this.IsOnMenuBar && !base.IsOnMenu)))))))
                        {
                            continue;
                        }
                        if ((current.SubItems.Count <= 0) || (!current.ShowSubItems || !current.GetEnabled()))
                        {
                            current.RaiseClick();
                        }
                        else if (current.Expanded)
                        {
                            current.InternalKeyDown(new KeyEventArgs((Keys) KeyCode));
                        }
                        else
                        {
                            this.ExpandItem(current);
                        }
                        this.m_IgnoreDuplicateMouseMove = true;
                        flag = true;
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

        private void AlignItemsFar(ArrayList FarAlignLines)
        {
            this.AlignItemsFar(FarAlignLines, this.Orientation);
        }

        private void AlignItemsFar(ArrayList FarAlignLines, eOrientation orientation)
        {
            if (orientation == eOrientation.Horizontal)
            {
                foreach (Stack stack in FarAlignLines)
                {
                    this.AlignItemsFar(stack, orientation);
                }
            }
            else
            {
                foreach (Stack stack2 in FarAlignLines)
                {
                    this.AlignItemsFar(stack2, orientation);
                }
            }
        }

        private void AlignItemsFar(Stack FarAlignItems, eOrientation orientation)
        {
            int num = 0;
            int groupLineSize = this.GroupLineSize;
            if (orientation == eOrientation.Horizontal)
            {
                num = base.m_Rect.Right - this.m_PaddingRight;
                if (this.m_MoreItems != null)
                {
                    num -= this.m_MoreItems.WidthInternal;
                }
                while (FarAlignItems.Count > 0)
                {
                    BaseItem objItem = FarAlignItems.Pop() as BaseItem;
                    if (objItem.Displayed && objItem.Visible)
                    {
                        objItem.LeftInternal = num - this.GetItemLayoutWidth(objItem);
                        num = objItem.LeftInternal - this.m_ItemSpacing;
                        if (objItem.BeginGroup)
                        {
                            num -= groupLineSize;
                        }
                    }
                }
            }
            else
            {
                num = base.m_Rect.Bottom - this.m_PaddingBottom;
                if (this.m_MoreItems != null)
                {
                    num -= this.m_MoreItems.HeightInternal;
                }
                while (FarAlignItems.Count > 0)
                {
                    BaseItem objItem = FarAlignItems.Pop() as BaseItem;
                    if (objItem.Displayed && objItem.Visible)
                    {
                        objItem.TopInternal = num - this.GetItemLayoutHeight(objItem);
                        num = objItem.TopInternal - this.m_ItemSpacing;
                        if (objItem.BeginGroup)
                        {
                            num -= groupLineSize;
                        }
                    }
                }
            }
        }

        public override void ContainerLostFocus(bool appLostFocus)
        {
            base.ContainerLostFocus(appLostFocus);
            if (this.m_MoreItems != null)
            {
                this.m_MoreItems.ContainerLostFocus(appLostFocus);
            }
            IOwnerMenuSupport owner = base.GetOwner() as IOwnerMenuSupport;
            if (this.IsOnMenuBar && (owner != null))
            {
                owner.PersonalizedAllVisible = false;
            }
        }

        public override BaseItem Copy()
        {
            GenericItemContainer objCopy = new GenericItemContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            GenericItemContainer objCopy = copy as GenericItemContainer;
            base.CopyToItem(objCopy);
            objCopy.WrapItems = this.m_WrapItems;
            objCopy.EqualButtonSize = this.m_EqualButtonSize;
        }

        protected virtual void CreateMoreItemsButton(bool isRightToLeft)
        {
            if (this.m_MoreItems == null)
            {
                this.m_MoreItems = new DisplayMoreItem();
                this.m_MoreItems.Style = base.m_Style;
                this.m_MoreItems.SetParent(this);
                this.m_MoreItems.ThemeAware = this.ThemeAware;
            }
            this.m_MoreItems.PopupType = !this.m_MoreItemsOnMenu ? ePopupType.ToolBar : ePopupType.Menu;
            this.m_MoreItems.Orientation = base.m_Orientation;
            this.m_MoreItems.Displayed = true;
            if (base.m_Orientation == eOrientation.Vertical)
            {
                this.m_MoreItems.WidthInternal = base.m_Rect.Width - (this.m_PaddingLeft + this.m_PaddingRight);
                this.m_MoreItems.RecalcSize();
            }
            else
            {
                this.m_MoreItems.HeightInternal = base.m_Rect.Height - (this.m_PaddingTop + this.m_PaddingBottom);
                this.m_MoreItems.RecalcSize();
            }
            Point moreItemsLocation = this.GetMoreItemsLocation(isRightToLeft);
            this.m_MoreItems.LeftInternal = moreItemsLocation.X;
            this.m_MoreItems.TopInternal = moreItemsLocation.Y;
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_TopScrollButton != null)
            {
                if (this.m_TopScrollButton.Parent != null)
                {
                    this.m_TopScrollButton.Parent.Controls.Remove(this.m_TopScrollButton);
                }
                this.m_TopScrollButton.Dispose();
                this.m_TopScrollButton = null;
            }
            if (this.m_BottomScrollButton != null)
            {
                if (this.m_BottomScrollButton.Parent != null)
                {
                    this.m_BottomScrollButton.Parent.Controls.Remove(this.m_BottomScrollButton);
                }
                this.m_BottomScrollButton.Dispose();
                this.m_BottomScrollButton = null;
            }
            base.Dispose(disposing);
        }

        public void DrawReversibleMarker(int iPos, bool Before)
        {
            DesignTimeProviderContainer.DrawReversibleMarker(this, iPos, Before);
        }

        private void ExpandItem(BaseItem objItem)
        {
            Control containerControl = this.ContainerControl as Control;
            if ((containerControl is Bar) && !containerControl.Focused)
            {
                ((Bar) containerControl).MenuFocus = true;
            }
            if (base.m_HotSubItem != null)
            {
                base.m_HotSubItem.InternalMouseLeave();
            }
            base.m_HotSubItem = objItem;
            objItem.InternalMouseEnter();
            objItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, objItem.LeftInternal + 2, objItem.TopInternal + 2, 0));
            objItem.Expanded = true;
            if (objItem is PopupItem)
            {
                this.AutoExpand = true;
                PopupItem item = objItem as PopupItem;
                if ((item.PopupType == ePopupType.Menu) && (item.PopupControl is MenuPanel))
                {
                    ((MenuPanel) item.PopupControl).SelectFirstItem();
                }
            }
        }

        private int GetAppendPosition(BaseItem objParent)
        {
            int num = -1;
            for (int i = objParent.SubItems.Count - 1; (i >= 0) && objParent.SubItems[i].SystemItem; i--)
            {
                num = i;
            }
            return num;
        }

        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem) => 
            DesignTimeProviderContainer.GetInsertPosition(this, pScreen, DragItem);

        protected virtual int GetItemLayoutHeight(BaseItem objItem) => 
            objItem.HeightInternal;

        protected virtual int GetItemLayoutWidth(BaseItem objItem) => 
            objItem.WidthInternal;

        protected virtual int GetItemLayoutX(BaseItem objItem, int iX) => 
            iX;

        protected virtual int GetItemLayoutY(BaseItem objItem, int iY) => 
            iY;

        protected virtual Point GetMoreItemsLocation(bool isRightToLeft)
        {
            if (this.m_MoreItems == null)
            {
                return Point.Empty;
            }
            Point empty = Point.Empty;
            if (base.m_Orientation == eOrientation.Vertical)
            {
                empty.X = base.m_Rect.Left + this.m_PaddingLeft;
                empty.Y = (base.m_Rect.Bottom - this.m_MoreItems.HeightInternal) - this.m_PaddingBottom;
            }
            else
            {
                empty.X = !isRightToLeft ? ((base.m_Rect.Right - this.m_MoreItems.WidthInternal) - this.m_PaddingRight) : (base.m_Rect.X + this.m_PaddingLeft);
                empty.Y = base.m_Rect.Top + this.m_PaddingTop;
            }
            return empty;
        }

        public void InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
            DesignTimeProviderContainer.InsertItemAt(this, objItem, iPos, Before);
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            base.InternalKeyDown(objArg);
            if ((this.SubItems.Count == 0) || objArg.Handled)
            {
                return;
            }
            BaseItem item = this.ExpandedItem();
            if (item != null)
            {
                item.InternalKeyDown(objArg);
                if (objArg.Handled)
                {
                    return;
                }
            }
            if ((objArg.KeyCode == Keys.Right) || ((objArg.KeyCode == Keys.Tab) || (objArg.KeyCode == Keys.Left)))
            {
                this.m_IgnoreDuplicateMouseMove = true;
                if (base.m_HotSubItem != null)
                {
                    base.m_HotSubItem.InternalMouseLeave();
                    if (base.m_AutoExpand && base.m_HotSubItem.Expanded)
                    {
                        base.m_HotSubItem.Expanded = false;
                    }
                }
                if (objArg.KeyCode != Keys.Left)
                {
                    int num3 = 0;
                    if (base.m_HotSubItem != null)
                    {
                        num3 = this.SubItems.IndexOf(base.m_HotSubItem) + 1;
                    }
                    while (true)
                    {
                        if ((num3 >= this.SubItems.Count) || (this.SubItems[num3].Visible && this.SubItems[num3].GetEnabled()))
                        {
                            if (num3 >= this.SubItems.Count)
                            {
                                num3 = 0;
                            }
                            BaseItem item3 = null;
                            int num4 = num3;
                            while (true)
                            {
                                if (num4 < this.SubItems.Count)
                                {
                                    item3 = this.SubItems[num4];
                                    if (!item3.Visible || !item3.GetEnabled())
                                    {
                                        num4++;
                                        continue;
                                    }
                                    num3 = num4;
                                }
                                base.m_HotSubItem = this.SubItems[num3];
                                break;
                            }
                            break;
                        }
                        num3++;
                    }
                }
                else
                {
                    int num = 0;
                    if (base.m_HotSubItem != null)
                    {
                        num = this.SubItems.IndexOf(base.m_HotSubItem) - 1;
                    }
                    if (num < 0)
                    {
                        num = this.SubItems.Count - 1;
                    }
                    BaseItem item2 = null;
                    bool flag = false;
                    while (true)
                    {
                        int num2 = num;
                        while (true)
                        {
                            if (num2 >= 0)
                            {
                                item2 = this.SubItems[num2];
                                if (!item2.Visible || !item2.GetEnabled())
                                {
                                    num2--;
                                    continue;
                                }
                                num = num2;
                            }
                            if (this.SubItems[num].Visible && this.SubItems[num].GetEnabled())
                            {
                                flag = false;
                            }
                            else if (flag)
                            {
                                flag = false;
                            }
                            else
                            {
                                num = this.SubItems.Count - 1;
                                flag = true;
                            }
                            if (!flag)
                            {
                                base.m_HotSubItem = this.SubItems[num];
                            }
                            break;
                        }
                    }
                }
            }
            else
            {
                goto TR_002B;
            }
            base.m_HotSubItem.InternalMouseEnter();
            base.m_HotSubItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, base.m_HotSubItem.LeftInternal + 2, base.m_HotSubItem.TopInternal + 2, 0));
            BaseItem objA = this.ExpandedItem();
            if ((objA != null) && !ReferenceEquals(objA, base.m_HotSubItem))
            {
                objA.Expanded = false;
            }
            if (base.m_AutoExpand && (base.m_HotSubItem.ShowSubItems && (this.IsOnMenuBar || (base.IsOnMenu && (base.m_HotSubItem.SubItems.Count > 0)))))
            {
                base.m_HotSubItem.Expanded = true;
                if ((base.m_HotSubItem is PopupItem) && (((PopupItem) base.m_HotSubItem).PopupControl is MenuPanel))
                {
                    ((MenuPanel) ((PopupItem) base.m_HotSubItem).PopupControl).SelectFirstItem();
                }
            }
            objArg.Handled = true;
        TR_002B:
            if ((objArg.KeyCode == Keys.Down) && this.IsOnMenuBar)
            {
                this.m_IgnoreDuplicateMouseMove = true;
                if ((base.m_HotSubItem != null) && (!base.m_HotSubItem.Expanded && (base.m_HotSubItem.VisibleSubItems > 0)))
                {
                    base.m_HotSubItem.Expanded = true;
                    return;
                }
            }
            else if (objArg.KeyCode != Keys.Escape)
            {
                BaseItem item5 = this.ExpandedItem();
                if (item5 != null)
                {
                    item5.InternalKeyDown(objArg);
                    return;
                }
                int keyCode = 0;
                if (objArg.Shift)
                {
                    try
                    {
                        byte[] state = new byte[0x100];
                        if (NativeFunctions.GetKeyboardState(state))
                        {
                            byte[] lpChar = new byte[2];
                            if (NativeFunctions.ToAscii((uint) objArg.KeyValue, 0, state, lpChar, 0) != 0)
                            {
                                keyCode = lpChar[0];
                            }
                        }
                    }
                    catch (Exception)
                    {
                        keyCode = 0;
                    }
                }
                keyCode ??= ((int) NativeFunctions.MapVirtualKey((uint) objArg.KeyValue, 2));
                bool flag2 = false;
                if (keyCode > 0)
                {
                    flag2 = this.AccessKeyDown(keyCode);
                }
                if (flag2)
                {
                    objArg.Handled = true;
                }
                if (!flag2 && (base.m_HotSubItem != null))
                {
                    base.m_HotSubItem.InternalKeyDown(objArg);
                }
            }
            else
            {
                if (item != null)
                {
                    item.Expanded = false;
                    objArg.Handled = true;
                    return;
                }
                Control containerControl = this.ContainerControl as Control;
                if (containerControl is Bar)
                {
                    Bar bar = containerControl as Bar;
                    if (bar.BarState == eBarState.Popup)
                    {
                        bar.ParentItem.Expanded = false;
                    }
                    else if (this.AutoExpand)
                    {
                        this.AutoExpand = false;
                    }
                    else if (bar.Focused || bar.MenuFocus)
                    {
                        bar.MenuFocus = false;
                        bar.ReleaseFocus();
                    }
                    objArg.Handled = true;
                    return;
                }
                if (containerControl is ItemControl)
                {
                    ItemControl control2 = containerControl as ItemControl;
                    if (this.AutoExpand)
                    {
                        this.AutoExpand = false;
                        return;
                    }
                    if (control2.Focused || control2.MenuFocus)
                    {
                        control2.MenuFocus = false;
                        control2.ReleaseFocus();
                        return;
                    }
                }
            }
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if ((this.m_MoreItems != null) && (this.m_MoreItems.Expanded && (!ReferenceEquals(base.m_HotSubItem, this.m_MoreItems) && !this.DesignMode)))
            {
                this.m_MoreItems.Expanded = false;
            }
            base.InternalMouseDown(objArg);
        }

        public override void InternalMouseHover()
        {
            if ((this.m_MoreItems != null) && (this.m_MoreItems.Expanded && (!ReferenceEquals(base.m_HotSubItem, this.m_MoreItems) && this.DesignMode)))
            {
                this.m_MoreItems.Expanded = false;
            }
            base.InternalMouseHover();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            if (this.m_IgnoreDuplicateMouseMove)
            {
                if (this.m_LastMouseMoveEvent == null)
                {
                    this.m_LastMouseMoveEvent = new MouseEventArgs(objArg.Button, objArg.Clicks, objArg.X, objArg.Y, objArg.Delta);
                    return;
                }
                if ((this.m_LastMouseMoveEvent.X == objArg.X) && ((this.m_LastMouseMoveEvent.Y == objArg.Y) && (this.m_LastMouseMoveEvent.Button == objArg.Button)))
                {
                    return;
                }
                this.m_IgnoreDuplicateMouseMove = false;
                this.m_LastMouseMoveEvent = null;
            }
            if ((this.m_MoreItems == null) || (!this.m_MoreItems.DisplayRectangle.Contains(objArg.X, objArg.Y) || this.DesignMode))
            {
                bool isOnMenuBar = this.IsOnMenuBar;
                if (!isOnMenuBar && (this.LayoutType != eLayoutType.Toolbar))
                {
                    base.m_CheckMouseMovePressed = false;
                }
                else
                {
                    BaseItem item = this.ExpandedItem();
                    if (item != null)
                    {
                        item.InternalMouseMove(objArg);
                    }
                    base.m_CheckMouseMovePressed = true;
                }
                if ((objArg.Button == MouseButtons.None) || (this.DesignMode || (isOnMenuBar || (this.LayoutType == eLayoutType.Toolbar))))
                {
                    base.InternalMouseMove(objArg);
                }
            }
            else
            {
                BaseItem moreItems = this.m_MoreItems;
                if (ReferenceEquals(moreItems, base.m_HotSubItem))
                {
                    if (base.m_HotSubItem != null)
                    {
                        base.m_HotSubItem.InternalMouseMove(objArg);
                    }
                }
                else
                {
                    if (base.m_HotSubItem != null)
                    {
                        base.m_HotSubItem.InternalMouseLeave();
                        if ((moreItems != null) && base.m_HotSubItem.Expanded)
                        {
                            base.m_HotSubItem.Expanded = false;
                        }
                    }
                    if (moreItems == null)
                    {
                        base.m_HotSubItem = null;
                    }
                    else
                    {
                        if (base.m_AutoExpand)
                        {
                            BaseItem objA = this.ExpandedItem();
                            if ((objA != null) && !ReferenceEquals(objA, moreItems))
                            {
                                objA.Expanded = false;
                            }
                        }
                        moreItems.InternalMouseEnter();
                        moreItems.InternalMouseMove(objArg);
                        if (base.m_AutoExpand && (moreItems.GetEnabled() && moreItems.ShowSubItems))
                        {
                            if (!(moreItems is PopupItem))
                            {
                                moreItems.Expanded = true;
                            }
                            else
                            {
                                PopupItem item4 = moreItems as PopupItem;
                                item4.PopupAnimation = ePopupAnimation.None;
                                moreItems.Expanded = true;
                                item4.PopupAnimation = item4.PopupAnimation;
                            }
                        }
                        base.m_HotSubItem = moreItems;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            if ((base.m_HotSubItem == null) && (this.IsOnMenuBar || (this.LayoutType == eLayoutType.Toolbar)))
            {
                BaseItem item = this.ExpandedItem();
                if ((item != null) && (item is PopupItem))
                {
                    item.InternalMouseUp(objArg);
                }
            }
        }

        protected internal override bool IsAnyOnHandle(IntPtr iHandle) => 
            ((this.m_MoreItems == null) || !this.m_MoreItems.IsAnyOnHandle(iHandle)) ? base.IsAnyOnHandle(iHandle) : true;

        public override BaseItem ItemAtLocation(int x, int y)
        {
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
                            if (!current.Displayed || !current.DisplayRectangle.Contains(x, y))
                            {
                                continue;
                            }
                            item3 = current;
                        }
                        return item3;
                    }
                }
            }
            return null;
        }

        protected void MirrorPositionItems()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            foreach (BaseItem item in this.SubItems)
            {
                Rectangle rectangle2 = item.DisplayRectangle;
                Rectangle rectangle3 = item.DisplayRectangle;
                item.LeftInternal = displayRectangle.Right - ((rectangle2.X - displayRectangle.X) + rectangle3.Width);
            }
        }

        protected internal override void OnAfterItemRemoved(BaseItem objItem)
        {
            base.OnAfterItemRemoved(objItem);
            if (objItem is CustomizeItem)
            {
                this.m_HaveCustomizeItem = false;
            }
            else if (this.SystemContainer)
            {
                Bar containerControl = this.ContainerControl as Bar;
                if (containerControl != null)
                {
                    containerControl.OnSubItemRemoved(objItem);
                }
            }
        }

        protected virtual bool OnBeforeLayout() => 
            true;

        protected internal override void OnItemAdded(BaseItem objItem)
        {
            base.OnItemAdded(objItem);
            if (this.ItemAdded != null)
            {
                this.ItemAdded(objItem, new EventArgs());
            }
            if (objItem is CustomizeItem)
            {
                this.m_HaveCustomizeItem = true;
            }
            else if (this.SystemContainer && (objItem is DockContainerItem))
            {
                Bar containerControl = this.ContainerControl as Bar;
                if ((containerControl != null) && (containerControl.LayoutType == eLayoutType.DockContainer))
                {
                    if (base.VisibleSubItems > 1)
                    {
                        objItem.Displayed = false;
                    }
                    containerControl.RefreshDockTab(true);
                }
            }
        }

        protected override void OnOwnerChanged()
        {
            base.OnOwnerChanged();
            if (base.GetOwner() is Bar)
            {
                this.RefreshImageSize();
            }
        }

        protected internal override void OnSubItemExpandChange(BaseItem objItem)
        {
            base.OnSubItemExpandChange(objItem);
            if (objItem.Expanded)
            {
                foreach (BaseItem item in this.SubItems)
                {
                    if (!ReferenceEquals(item, objItem) && ((item is PopupItem) && item.Expanded))
                    {
                        item.Expanded = false;
                    }
                }
            }
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout && !this.m_Painting)
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                this.m_Painting = true;
                try
                {
                    BaseItem item;
                    int num;
                    ThemeToolbar themeToolbar;
                    ThemeToolbarStates normal;
                    int num2;
                    Graphics g = pa.Graphics;
                    if (base.m_NeedRecalcSize)
                    {
                        this.RecalcSize();
                    }
                    int left = base.m_Rect.Left;
                    int top = base.m_Rect.Top;
                    Rectangle rect = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Width, base.m_Rect.Height);
                    switch (this.m_BorderType)
                    {
                        case eBorderType.SingleLine:
                        {
                            Pen pen = new Pen(SystemBrushes.ControlDark, 1f);
                            NativeFunctions.DrawRectangle(g, pen, base.m_Rect);
                            pen.Dispose();
                            rect.Inflate(-1, -1);
                            break;
                        }
                        case eBorderType.Sunken:
                            ControlPaint.DrawBorder3D(g, base.m_Rect, Border3DStyle.SunkenOuter, Border3DSide.All);
                            rect.Inflate(-2, -2);
                            break;

                        case eBorderType.Raised:
                            ControlPaint.DrawBorder3D(g, base.m_Rect, Border3DStyle.RaisedInner, Border3DSide.All);
                            rect.Inflate(-2, -2);
                            break;

                        case eBorderType.Etched:
                            ControlPaint.DrawBorder3D(g, base.m_Rect, Border3DStyle.Etched, Border3DSide.All);
                            rect.Inflate(-2, -2);
                            break;

                        case eBorderType.Bump:
                            ControlPaint.DrawBorder3D(g, base.m_Rect, Border3DStyle.Bump, Border3DSide.All);
                            rect.Inflate(-2, -2);
                            break;

                        default:
                            break;
                    }
                    if (!this.m_BackgroundColor.IsEmpty)
                    {
                        SolidBrush brush = new SolidBrush(this.m_BackgroundColor);
                        g.FillRectangle(brush, rect);
                        brush.Dispose();
                    }
                    g.SetClip(rect);
                    if (base.m_SubItems == null)
                    {
                        goto TR_0002;
                    }
                    else
                    {
                        item = null;
                        num = 0;
                        themeToolbar = null;
                        normal = ThemeToolbarStates.Normal;
                        if (base.IsThemed)
                        {
                            themeToolbar = pa.ThemeToolbar;
                        }
                        num2 = 0;
                    }
                    goto TR_0048;
                TR_0002:
                    g.ResetClip();
                    return;
                TR_0005:
                    if (this.m_MoreItems != null)
                    {
                        this.m_MoreItems.Paint(pa);
                    }
                    num2++;
                    goto TR_0048;
                TR_0008:
                    if (g.ClipBounds.IntersectsWith(item.DisplayRectangle))
                    {
                        item.Paint(pa);
                    }
                    num++;
                    goto TR_0005;
                TR_0048:
                    while (true)
                    {
                        if (num2 < base.m_SubItems.Count)
                        {
                            item = base.m_SubItems[num2];
                            if (!item.Visible || !item.Displayed)
                            {
                                goto TR_0005;
                            }
                            else if (item.BeginGroup && ((num > 0) && ((this.m_LayoutType != eLayoutType.DockContainer) && (!(item is ItemContainer) || !BarFunctions.IsOffice2007Style(item.EffectiveStyle)))))
                            {
                                if ((base.m_Orientation != eOrientation.Vertical) && (this.m_LayoutType != eLayoutType.TaskList))
                                {
                                    if ((item.TopInternal != (this.m_PaddingTop + base.m_Rect.Top)) && (item.LeftInternal <= (this.m_PaddingLeft + base.m_Rect.Left)))
                                    {
                                        if (effectiveStyle == eDotNetBarStyle.Office2000)
                                        {
                                            ControlPaint.DrawBorder3D(g, (base.m_Rect.Left + this.m_PaddingLeft) + 2, item.TopInternal - 4, ((base.m_Rect.Width - this.m_PaddingLeft) - this.m_PaddingRight) - 4, 2, Border3DStyle.Etched, Border3DSide.Top);
                                        }
                                        else if (themeToolbar != null)
                                        {
                                            themeToolbar.DrawBackground(g, ThemeToolbarParts.SeparatorVert, normal, new Rectangle((base.m_Rect.Left + this.m_PaddingLeft) + 2, item.TopInternal - 4, (base.m_Rect.Width - this.m_PaddingRight) - 2, 6));
                                        }
                                        else
                                        {
                                            using (Pen pen8 = new Pen(pa.Colors.ItemSeparator))
                                            {
                                                if (effectiveStyle == eDotNetBarStyle.OfficeXP)
                                                {
                                                    g.DrawLine(pen8, (int) ((base.m_Rect.Left + this.m_PaddingLeft) + 2), (int) (item.TopInternal - 2), (int) ((base.m_Rect.Right - this.m_PaddingRight) - 2), (int) (item.TopInternal - 2));
                                                }
                                                else
                                                {
                                                    g.DrawLine(pen8, (int) ((base.m_Rect.Left + this.m_PaddingLeft) + 2), (int) (item.TopInternal - 2), (int) ((base.m_Rect.Right - this.m_PaddingRight) - 2), (int) (item.TopInternal - 2));
                                                    Pen pen9 = new Pen(pa.Colors.ItemSeparatorShade, 1f);
                                                    g.DrawLine(pen9, (int) ((base.m_Rect.Left + this.m_PaddingLeft) + 6), (int) (item.TopInternal - 1), (int) ((base.m_Rect.Right - this.m_PaddingRight) - 4), (int) (item.TopInternal - 1));
                                                    pen9.Dispose();
                                                }
                                            }
                                        }
                                    }
                                    else if (effectiveStyle == eDotNetBarStyle.Office2000)
                                    {
                                        ControlPaint.DrawBorder3D(g, item.LeftInternal - 4, item.TopInternal + 1, 2, item.HeightInternal - 2, Border3DStyle.Etched, Border3DSide.Left);
                                    }
                                    else if (themeToolbar != null)
                                    {
                                        themeToolbar.DrawBackground(g, ThemeToolbarParts.Separator, normal, new Rectangle(item.LeftInternal - 4, item.TopInternal + 1, 6, item.HeightInternal - 3));
                                    }
                                    else
                                    {
                                        using (Pen pen6 = new Pen(pa.Colors.ItemSeparator))
                                        {
                                            if (effectiveStyle == eDotNetBarStyle.OfficeXP)
                                            {
                                                g.DrawLine(pen6, (int) (item.LeftInternal - 2), (int) (item.TopInternal + 1), (int) (item.LeftInternal - 2), (int) (((item.TopInternal + 1) + item.HeightInternal) - 3));
                                            }
                                            else
                                            {
                                                g.DrawLine(pen6, (int) (item.LeftInternal - 2), (int) (item.TopInternal + 4), (int) (item.LeftInternal - 2), (int) (((item.TopInternal + 4) + item.HeightInternal) - 8));
                                                Pen pen7 = new Pen(pa.Colors.ItemSeparatorShade, 1f);
                                                g.DrawLine(pen7, (int) (item.LeftInternal - 1), (int) (item.TopInternal + 5), (int) (item.LeftInternal - 1), (int) (((item.TopInternal + 5) + item.HeightInternal) - 8));
                                                pen7.Dispose();
                                            }
                                        }
                                    }
                                }
                                else if ((item.TopInternal == (this.m_PaddingTop + base.m_Rect.Top)) || (item.LeftInternal > (this.m_PaddingLeft + base.m_Rect.Left)))
                                {
                                    if (effectiveStyle == eDotNetBarStyle.Office2000)
                                    {
                                        ControlPaint.DrawBorder3D(g, item.LeftInternal - 4, item.TopInternal + 1, 2, ((base.m_Rect.Height - this.m_PaddingTop) - this.m_PaddingBottom) - 4, Border3DStyle.Etched, Border3DSide.Left);
                                    }
                                    else if (themeToolbar != null)
                                    {
                                        themeToolbar.DrawBackground(g, ThemeToolbarParts.Separator, normal, new Rectangle(item.LeftInternal - 4, item.TopInternal + 1, 6, (base.m_Rect.Height - this.m_PaddingBottom) - 2));
                                    }
                                    else
                                    {
                                        using (Pen pen2 = new Pen(pa.Colors.ItemSeparator))
                                        {
                                            if (effectiveStyle == eDotNetBarStyle.OfficeXP)
                                            {
                                                g.DrawLine(pen2, (int) (item.LeftInternal - 2), (int) (item.TopInternal + 1), (int) (item.LeftInternal - 2), (int) ((base.m_Rect.Bottom - this.m_PaddingBottom) - 2));
                                            }
                                            else
                                            {
                                                g.DrawLine(pen2, (int) (item.LeftInternal - 2), (int) (item.TopInternal + 2), (int) (item.LeftInternal - 2), (int) ((base.m_Rect.Bottom - this.m_PaddingBottom) - 4));
                                                Pen pen3 = new Pen(pa.Colors.ItemSeparatorShade, 1f);
                                                g.DrawLine(pen3, (int) (item.LeftInternal - 1), (int) (item.TopInternal + 3), (int) (item.LeftInternal - 1), (int) ((base.m_Rect.Bottom - this.m_PaddingBottom) - 5));
                                                pen3.Dispose();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    Point point = new Point(item.LeftInternal + this.m_PaddingLeft, item.TopInternal - 2);
                                    Point point2 = new Point(item.DisplayRectangle.Right - this.m_PaddingRight, item.TopInternal - 2);
                                    if (this.LayoutType == eLayoutType.TaskList)
                                    {
                                        point.X = this.LeftInternal + 1;
                                        point2.X = this.DisplayRectangle.Right - 2;
                                    }
                                    if (effectiveStyle == eDotNetBarStyle.Office2000)
                                    {
                                        ControlPaint.DrawBorder3D(g, (base.m_Rect.Left + this.m_PaddingLeft) + 2, item.TopInternal - 4, item.WidthInternal - 2, 2, Border3DStyle.Etched, Border3DSide.Top);
                                    }
                                    else if (themeToolbar != null)
                                    {
                                        themeToolbar.DrawBackground(g, ThemeToolbarParts.SeparatorVert, normal, new Rectangle(point.X, point.Y, point2.X - point.X, 6));
                                    }
                                    else
                                    {
                                        using (Pen pen4 = new Pen(pa.Colors.ItemSeparator))
                                        {
                                            if (effectiveStyle == eDotNetBarStyle.OfficeXP)
                                            {
                                                g.DrawLine(pen4, point, point2);
                                            }
                                            else
                                            {
                                                g.DrawLine(pen4, point, point2);
                                                point.Offset(0, 1);
                                                point2.Offset(0, 1);
                                                using (Pen pen5 = new Pen(pa.Colors.ItemSeparatorShade, 1f))
                                                {
                                                    g.DrawLine(pen5, point, point2);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            goto TR_0002;
                        }
                        break;
                    }
                    goto TR_0008;
                }
                finally
                {
                    this.m_Painting = false;
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                base.m_RecalculatingSize = true;
                switch (this.m_LayoutType)
                {
                    case eLayoutType.Toolbar:
                        this.RecalcSizeToolbar();
                        break;

                    case eLayoutType.TaskList:
                        this.RecalcSizeTaskList();
                        break;

                    case eLayoutType.DockContainer:
                        this.RecalcSizeDockContainer(false);
                        break;

                    default:
                        break;
                }
                base.RecalcSize();
                base.m_RecalculatingSize = false;
            }
        }

        private void RecalcSizeDockContainer(bool bFitContainer)
        {
            int num = 0;
            int num2 = 0;
            int width = 0;
            int height = 0;
            bool flag = false;
            if (!this.SuspendLayout)
            {
                this.m_DisplayedItems = 0;
                num = this.m_PaddingLeft + base.m_Rect.Left;
                num2 = this.m_PaddingTop + base.m_Rect.Top;
                if (base.m_SubItems != null)
                {
                    int num5 = 0;
                    while (true)
                    {
                        if (num5 >= this.SubItems.Count)
                        {
                            if (!flag)
                            {
                                foreach (BaseItem item2 in base.m_SubItems)
                                {
                                    if (item2.Visible)
                                    {
                                        item2.Displayed = true;
                                        break;
                                    }
                                }
                            }
                            break;
                        }
                        BaseItem item = this.SubItems[num5];
                        item.RecalcSize();
                        if (item.WidthInternal > width)
                        {
                            width = item.WidthInternal;
                        }
                        if (item.HeightInternal > height)
                        {
                            height = item.HeightInternal;
                        }
                        item.LeftInternal = num;
                        item.TopInternal = num2;
                        if (!item.Visible)
                        {
                            item.Displayed = false;
                        }
                        else
                        {
                            this.m_DisplayedItems++;
                            if (flag || (!item.Displayed && (num5 != (this.SubItems.Count - 1))))
                            {
                                item.Displayed = false;
                            }
                            else
                            {
                                item.Displayed = true;
                                flag = true;
                            }
                        }
                        num5++;
                    }
                }
                if (bFitContainer || this.Stretch)
                {
                    if ((((width + this.m_PaddingLeft) + this.m_PaddingRight) < base.m_Rect.Width) || (((height + this.m_PaddingTop) + this.m_PaddingBottom) < base.m_Rect.Height))
                    {
                        if (((width + this.m_PaddingLeft) + this.m_PaddingRight) < base.m_Rect.Width)
                        {
                            width = (base.m_Rect.Width - this.m_PaddingLeft) - this.m_PaddingRight;
                        }
                        if (((height + this.m_PaddingTop) + this.m_PaddingBottom) < base.m_Rect.Height)
                        {
                            height = (base.m_Rect.Height - this.m_PaddingTop) - this.m_PaddingBottom;
                        }
                    }
                    Bar containerControl = this.ContainerControl as Bar;
                    if ((containerControl != null) && ((containerControl.BarState == eBarState.Docked) || (containerControl.BarState == eBarState.AutoHide)))
                    {
                        if ((this.MinWidth > 0) && ((((width + this.m_PaddingLeft) + this.m_PaddingRight) < this.MinWidth) && (this.Orientation == eOrientation.Vertical)))
                        {
                            width = this.MinWidth - (this.m_PaddingLeft + this.m_PaddingRight);
                        }
                        else if ((this.MinHeight > 0) && ((((height + this.m_PaddingTop) + this.m_PaddingBottom) < this.MinHeight) && (this.Orientation == eOrientation.Horizontal)))
                        {
                            height = this.MinHeight - (this.m_PaddingTop + this.m_PaddingBottom);
                        }
                    }
                }
                Size size = new Size(width, height);
                foreach (BaseItem item3 in base.m_SubItems)
                {
                    item3.Size = size;
                }
                if (!this.Stretch)
                {
                    base.m_Rect.Width = (this.m_PaddingLeft + width) + this.m_PaddingRight;
                    base.m_Rect.Height = (this.m_PaddingTop + height) + this.m_PaddingBottom;
                }
                else if (base.m_Orientation == eOrientation.Horizontal)
                {
                    base.m_Rect.Height = (this.m_PaddingTop + height) + this.m_PaddingBottom;
                    if (base.m_Rect.Width < ((width + this.m_PaddingLeft) + this.m_PaddingRight))
                    {
                        base.m_Rect.Width = (this.m_PaddingLeft + width) + this.m_PaddingRight;
                    }
                }
                else if (base.m_Orientation == eOrientation.Vertical)
                {
                    base.m_Rect.Width = (this.m_PaddingLeft + width) + this.m_PaddingRight;
                    if (base.m_Rect.Height < ((height + this.m_PaddingBottom) + this.m_PaddingTop))
                    {
                        base.m_Rect.Height = (this.m_PaddingTop + height) + this.m_PaddingBottom;
                    }
                }
            }
        }

        private void RecalcSizeTaskList()
        {
            int num = base.m_Rect.Left + this.m_PaddingLeft;
            int num2 = base.m_Rect.Top + this.m_PaddingTop;
            int widthInternal = 0;
            int heightInternal = 0;
            int num5 = 0;
            int num6 = 0;
            int num7 = 3;
            bool flag = true;
            int num8 = 0;
            Stack farAlignItems = null;
            if (this.EffectiveStyle == eDotNetBarStyle.Office2000)
            {
                num7 = 6;
            }
            if (this.m_EqualButtonSize)
            {
                foreach (BaseItem item in base.m_SubItems)
                {
                    item.Orientation = eOrientation.Horizontal;
                    item.RecalcSize();
                    if (item.WidthInternal > widthInternal)
                    {
                        widthInternal = item.WidthInternal;
                    }
                    if (item.HeightInternal > heightInternal)
                    {
                        heightInternal = item.HeightInternal;
                    }
                }
            }
            for (int i = 0; i < base.m_SubItems.Count; i++)
            {
                BaseItem item2 = base.m_SubItems[i];
                item2.Orientation = eOrientation.Horizontal;
                if ((item2 != null) && item2.Visible)
                {
                    if (!this.m_EqualButtonSize)
                    {
                        item2.RecalcSize();
                    }
                    if (item2.BeginGroup && (num8 > 0))
                    {
                        num2 += num7;
                    }
                    if (this.m_EqualButtonSize)
                    {
                        item2.WidthInternal = widthInternal;
                        item2.HeightInternal = heightInternal;
                    }
                    else
                    {
                        if (item2.WidthInternal > widthInternal)
                        {
                            widthInternal = item2.WidthInternal;
                        }
                        if (item2.HeightInternal > heightInternal)
                        {
                            heightInternal = item2.HeightInternal;
                        }
                    }
                    item2.TopInternal = num2;
                    item2.LeftInternal = num;
                    num2 += item2.HeightInternal;
                    item2.Displayed = flag;
                    if (flag)
                    {
                        if (num2 > base.m_Rect.Bottom)
                        {
                            flag = false;
                            farAlignItems = null;
                            item2.Displayed = false;
                        }
                        else
                        {
                            if ((farAlignItems != null) && (farAlignItems.Count > 0))
                            {
                                farAlignItems.Push(item2);
                            }
                            num8++;
                            if (item2.ItemAlignment == eItemAlignment.Far)
                            {
                                farAlignItems = new Stack(10);
                                farAlignItems.Push(item2);
                            }
                        }
                    }
                }
            }
            num5 = (widthInternal + this.m_PaddingLeft) + this.m_PaddingRight;
            num6 = (num2 + this.m_PaddingBottom) - base.m_Rect.Top;
            this.m_DisplayedItems = num8;
            if (!this.Stretch)
            {
                base.m_Rect.Width = num5;
                if ((base.m_Rect.Height > num6) && flag)
                {
                    base.m_Rect.Height = num6;
                }
                if (flag)
                {
                    this.m_Scroll = false;
                    this.m_ScrollTopPosition = 0;
                }
                else
                {
                    if (base.m_Rect.Height < 0x24)
                    {
                        base.m_Rect.Height = 0x24;
                    }
                    this.m_Scroll = true;
                    this.RepositionItems();
                }
            }
            else
            {
                if (flag && ((farAlignItems != null) && (farAlignItems.Count > 0)))
                {
                    this.AlignItemsFar(farAlignItems, eOrientation.Vertical);
                }
                Bar containerControl = this.ContainerControl as Bar;
                if ((containerControl == null) || ((containerControl != null) && ((containerControl.DockSide != eDockSide.Top) && (containerControl.DockSide != eDockSide.Bottom))))
                {
                    base.m_Rect.Width = num5;
                }
                if (base.m_Rect.Height >= num6)
                {
                    this.m_Scroll = false;
                    this.m_ScrollTopPosition = 0;
                }
                else
                {
                    if (base.m_Rect.Height < 0x24)
                    {
                        base.m_Rect.Height = 0x24;
                    }
                    this.m_Scroll = true;
                    this.RepositionItems();
                }
            }
            if (this.m_MoreItems != null)
            {
                this.m_MoreItems.Dispose();
                this.m_MoreItems = null;
            }
            this.SetupScrollButtons();
        }

        private void RecalcSizeToolbar()
        {
            if (!this.SuspendLayout)
            {
                bool isRightToLeft = false;
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    isRightToLeft = containerControl.RightToLeft == RightToLeft.Yes;
                }
                int iX = 0;
                int iY = 0;
                int heightInternal = 0;
                int widthInternal = 0;
                int heightInternal = 0;
                int num6 = 0;
                int num7 = 0;
                int num8 = 3;
                int num9 = 0;
                bool flag2 = true;
                bool flag3 = false;
                bool flag4 = false;
                int num10 = 0;
                BaseItem objItem = null;
                ArrayList farAlignLines = null;
                Stack stack = null;
                ArrayList stretchLines = null;
                ArrayList stretchLinesISCount = null;
                ArrayList list4 = null;
                if ((this.m_MoreItems != null) && this.m_MoreItems.Expanded)
                {
                    this.m_MoreItems.Expanded = false;
                }
                if (this.EffectiveStyle == eDotNetBarStyle.Office2000)
                {
                    num8 = 6;
                }
                iX = this.m_PaddingLeft + base.m_Rect.Left;
                iY = this.m_PaddingTop + base.m_Rect.Top;
                int visibleSubItems = base.VisibleSubItems;
                int num12 = 0;
                if (base.m_SubItems != null)
                {
                    bool flag5 = false;
                    int num13 = 0;
                    if (this.m_WrapItems || this.Stretch)
                    {
                        farAlignLines = new ArrayList(3);
                    }
                    if (this.Stretch)
                    {
                        stretchLines = new ArrayList(3);
                        stretchLinesISCount = new ArrayList(3);
                    }
                    bool flag6 = this.OnBeforeLayout();
                    while (true)
                    {
                        num10 = 0;
                        int num14 = 0;
                        while (true)
                        {
                            if (num14 < base.m_SubItems.Count)
                            {
                                objItem = base.m_SubItems[num14];
                                if ((objItem == null) || !objItem.Visible)
                                {
                                    if (objItem != null)
                                    {
                                        objItem.Displayed = false;
                                    }
                                }
                                else
                                {
                                    num12++;
                                    if (((objItem.SupportedOrientation == eSupportedOrientation.Horizontal) && (base.m_Orientation == eOrientation.Vertical)) || ((objItem.SupportedOrientation == eSupportedOrientation.Vertical) && (base.m_Orientation == eOrientation.Horizontal)))
                                    {
                                        objItem.Displayed = false;
                                    }
                                    else
                                    {
                                        int num15 = ((num10 > 1) || (this.m_FirstItemSpacing == 0)) ? this.m_ItemSpacing : this.m_FirstItemSpacing;
                                        if (flag6)
                                        {
                                            objItem.RecalcSize();
                                        }
                                        if (flag4)
                                        {
                                            if (base.m_Orientation == eOrientation.Vertical)
                                            {
                                                objItem.WidthInternal = widthInternal;
                                            }
                                            else
                                            {
                                                objItem.HeightInternal = heightInternal;
                                            }
                                        }
                                        switch (base.m_Orientation)
                                        {
                                            case eOrientation.Horizontal:
                                                if (!this.m_WrapItems)
                                                {
                                                    if (flag2)
                                                    {
                                                        if (objItem.BeginGroup && (num10 > 0))
                                                        {
                                                            iX += num8;
                                                        }
                                                        if (this.OverflowEnabled && (((((iX + objItem.WidthInternal) + num15) > (base.m_Rect.Right - this.m_PaddingRight)) && (iX > (this.m_PaddingLeft + base.m_Rect.Left))) || (((((iX + objItem.WidthInternal) + num15) + DisplayMoreItem.FixedSize) > base.m_Rect.Right) && (((num14 + 1) < base.m_SubItems.Count) && (num12 < visibleSubItems)))))
                                                        {
                                                            if (num14 == 0)
                                                            {
                                                                heightInternal = objItem.HeightInternal;
                                                            }
                                                            iX += num15 + DisplayMoreItem.FixedSize;
                                                            flag2 = false;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (objItem.BeginGroup && (num10 > 0))
                                                    {
                                                        iX += num8;
                                                    }
                                                    if ((((iX + objItem.WidthInternal) + num15) > base.m_Rect.Right) && (iX > (this.m_PaddingLeft + base.m_Rect.Left)))
                                                    {
                                                        iY += heightInternal + num15;
                                                        if (objItem.BeginGroup)
                                                        {
                                                            iY += num8;
                                                        }
                                                        iX = this.m_PaddingLeft + base.m_Rect.Left;
                                                        heightInternal = 0;
                                                        num9++;
                                                        if (stack != null)
                                                        {
                                                            stack = null;
                                                        }
                                                        if (list4 != null)
                                                        {
                                                            list4 = null;
                                                        }
                                                    }
                                                }
                                                if (flag2)
                                                {
                                                    if (num10 > 0)
                                                    {
                                                        iX += num15;
                                                    }
                                                    objItem.LeftInternal = this.GetItemLayoutX(objItem, iX);
                                                    objItem.TopInternal = this.GetItemLayoutY(objItem, iY);
                                                    iX += this.GetItemLayoutWidth(objItem);
                                                    if (objItem.HeightInternal > heightInternal)
                                                    {
                                                        heightInternal = objItem.HeightInternal;
                                                    }
                                                }
                                                break;

                                            case eOrientation.Vertical:
                                                if (!this.m_WrapItems)
                                                {
                                                    if (flag2)
                                                    {
                                                        if (objItem.BeginGroup && (num10 > 0))
                                                        {
                                                            iY += num8;
                                                        }
                                                        if (((((iY + objItem.HeightInternal) + num15) > base.m_Rect.Bottom) && (iY > (this.m_PaddingTop + base.m_Rect.Top))) || (((((iY + objItem.HeightInternal) + num15) + DisplayMoreItem.FixedSize) > base.m_Rect.Bottom) && (((num14 + 1) < base.m_SubItems.Count) && (num12 < visibleSubItems))))
                                                        {
                                                            if (num14 == 0)
                                                            {
                                                                heightInternal = objItem.WidthInternal;
                                                            }
                                                            iY += num15 + DisplayMoreItem.FixedSize;
                                                            flag2 = false;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (objItem.BeginGroup && (num10 > 0))
                                                    {
                                                        iY += num8;
                                                    }
                                                    if ((((iY + objItem.HeightInternal) + num15) > base.m_Rect.Bottom) && (iY > (this.m_PaddingTop + base.m_Rect.Top)))
                                                    {
                                                        iX += heightInternal + num15;
                                                        if (objItem.BeginGroup)
                                                        {
                                                            iX += num8;
                                                        }
                                                        iY = this.m_PaddingTop + base.m_Rect.Top;
                                                        heightInternal = 0;
                                                        num9++;
                                                        if (stack != null)
                                                        {
                                                            stack = null;
                                                        }
                                                        if (list4 != null)
                                                        {
                                                            list4 = null;
                                                        }
                                                    }
                                                }
                                                if (flag2)
                                                {
                                                    if (num10 > 0)
                                                    {
                                                        iY += num15;
                                                    }
                                                    objItem.LeftInternal = iX;
                                                    objItem.TopInternal = iY;
                                                    iY += this.GetItemLayoutHeight(objItem);
                                                    if (objItem.WidthInternal > heightInternal)
                                                    {
                                                        heightInternal = objItem.WidthInternal;
                                                    }
                                                }
                                                break;

                                            default:
                                                break;
                                        }
                                        if (flag2)
                                        {
                                            if (objItem.WidthInternal != widthInternal)
                                            {
                                                if ((base.m_Orientation == eOrientation.Vertical) && ((widthInternal != 0) && !flag4))
                                                {
                                                    flag3 = true;
                                                }
                                                if (objItem.WidthInternal > widthInternal)
                                                {
                                                    widthInternal = objItem.WidthInternal;
                                                }
                                            }
                                            if (objItem.HeightInternal != heightInternal)
                                            {
                                                if ((base.m_Orientation == eOrientation.Horizontal) && ((heightInternal != 0) && !flag4))
                                                {
                                                    flag3 = true;
                                                }
                                                if (objItem.HeightInternal > heightInternal)
                                                {
                                                    heightInternal = objItem.HeightInternal;
                                                }
                                            }
                                            num10++;
                                        }
                                        objItem.Displayed = flag2;
                                        if ((flag2 && ((farAlignLines != null) && (objItem.ItemAlignment == eItemAlignment.Far))) || (stack != null))
                                        {
                                            if (stack == null)
                                            {
                                                stack = new Stack();
                                                farAlignLines.Add(stack);
                                            }
                                            stack.Push(objItem);
                                            stretchLines = null;
                                        }
                                        if ((flag2 && (objItem.Stretch && (stretchLines != null))) || (list4 != null))
                                        {
                                            if (list4 == null)
                                            {
                                                list4 = new ArrayList(5);
                                                stretchLines.Add(list4);
                                                stretchLinesISCount.Add(0);
                                            }
                                            list4.Add(objItem);
                                            if (objItem.Stretch)
                                            {
                                                stretchLinesISCount[stretchLinesISCount.Count - 1] = ((int) stretchLinesISCount[stretchLinesISCount.Count - 1]) + 1;
                                            }
                                        }
                                        if (iX > num6)
                                        {
                                            num6 = iX;
                                        }
                                        if (iY > num7)
                                        {
                                            num7 = iY;
                                        }
                                    }
                                }
                                num14++;
                                continue;
                            }
                            if (this.m_WrapItems && ((num9 > 0) && (num13 < 1)))
                            {
                                if ((base.m_Orientation == eOrientation.Horizontal) && ((num6 > base.m_Rect.Width) || flag3))
                                {
                                    flag5 = true;
                                    base.m_Rect.Width = (num6 + this.m_PaddingLeft) + this.m_PaddingRight;
                                    iX = this.m_PaddingLeft + base.m_Rect.Left;
                                    iY = this.m_PaddingTop + base.m_Rect.Top;
                                    num6 = 0;
                                    num7 = 0;
                                }
                                else if ((base.m_Orientation == eOrientation.Vertical) && ((num7 > base.m_Rect.Height) || flag3))
                                {
                                    flag5 = true;
                                    base.m_Rect.Height = (num7 + this.m_PaddingTop) + this.m_PaddingBottom;
                                    iX = this.m_PaddingLeft + base.m_Rect.Left;
                                    iY = this.m_PaddingTop + base.m_Rect.Top;
                                    num6 = 0;
                                    num7 = 0;
                                }
                                if (flag3)
                                {
                                    if (this.m_EventHeight)
                                    {
                                        flag4 = true;
                                    }
                                    flag3 = false;
                                }
                                if (flag5 && ((num13 + 1) < 2))
                                {
                                    if ((farAlignLines != null) && (farAlignLines.Count > 0))
                                    {
                                        farAlignLines = new ArrayList(3);
                                    }
                                    if ((stretchLines != null) && (stretchLines.Count > 0))
                                    {
                                        stretchLines = new ArrayList(3);
                                        stretchLinesISCount = new ArrayList(3);
                                    }
                                }
                            }
                            num13++;
                            if (flag5 && (num13 < 2))
                            {
                                break;
                            }
                            break;
                        }
                    }
                }
                if (this.m_EqualButtonSize)
                {
                    iX = this.m_PaddingLeft + base.m_Rect.Left;
                    iY = this.m_PaddingTop + base.m_Rect.Top;
                    num6 = 0;
                    num7 = 0;
                    flag2 = true;
                    num9 = 0;
                    flag3 = false;
                    num10 = 0;
                    if ((farAlignLines != null) && (farAlignLines.Count > 0))
                    {
                        farAlignLines = new ArrayList(3);
                    }
                    if ((stretchLines != null) && (stretchLines.Count > 0))
                    {
                        stretchLines = new ArrayList(3);
                        stretchLinesISCount = new ArrayList(3);
                    }
                    for (int i = 0; i < base.m_SubItems.Count; i++)
                    {
                        objItem = base.m_SubItems[i];
                        if ((objItem != null) && objItem.Visible)
                        {
                            if (((objItem.SupportedOrientation == eSupportedOrientation.Horizontal) && (base.m_Orientation == eOrientation.Vertical)) || ((objItem.SupportedOrientation == eSupportedOrientation.Vertical) && (base.m_Orientation == eOrientation.Horizontal)))
                            {
                                objItem.Displayed = false;
                            }
                            else
                            {
                                int num17 = ((num10 > 1) || (this.m_FirstItemSpacing == 0)) ? this.m_ItemSpacing : this.m_FirstItemSpacing;
                                if (!objItem.SystemItem)
                                {
                                    objItem.WidthInternal = widthInternal;
                                    objItem.HeightInternal = heightInternal;
                                }
                                else if (base.m_Orientation == eOrientation.Vertical)
                                {
                                    objItem.WidthInternal = widthInternal;
                                }
                                else
                                {
                                    objItem.HeightInternal = heightInternal;
                                }
                                switch (base.m_Orientation)
                                {
                                    case eOrientation.Horizontal:
                                        if (!this.m_WrapItems)
                                        {
                                            if (flag2)
                                            {
                                                if (objItem.BeginGroup)
                                                {
                                                    iX += num8;
                                                }
                                                if (((((iX + objItem.WidthInternal) + num17) > base.m_Rect.Right) && (iX > (this.m_PaddingLeft + base.m_Rect.Left))) || (((((iX + objItem.WidthInternal) + num17) + DisplayMoreItem.FixedSize) > base.m_Rect.Right) && (((i + 1) < base.m_SubItems.Count) && (num12 < visibleSubItems))))
                                                {
                                                    iX += num17 + DisplayMoreItem.FixedSize;
                                                    flag2 = false;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (objItem.BeginGroup)
                                            {
                                                iX += num8;
                                            }
                                            if ((((iX + objItem.WidthInternal) + num17) > base.m_Rect.Right) && (iX > (this.m_PaddingLeft + this.m_PaddingRight)))
                                            {
                                                iY += heightInternal + num17;
                                                if (objItem.BeginGroup)
                                                {
                                                    iY += num8;
                                                }
                                                iX = this.m_PaddingLeft + base.m_Rect.Left;
                                                heightInternal = 0;
                                                num9++;
                                                if (stack != null)
                                                {
                                                    stack = null;
                                                }
                                                if (list4 != null)
                                                {
                                                    list4 = null;
                                                }
                                            }
                                        }
                                        if (flag2)
                                        {
                                            objItem.LeftInternal = iX;
                                            objItem.TopInternal = iY;
                                            iX += objItem.WidthInternal + num17;
                                            if (objItem.HeightInternal > heightInternal)
                                            {
                                                heightInternal = objItem.HeightInternal;
                                            }
                                        }
                                        break;

                                    case eOrientation.Vertical:
                                        if (!this.m_WrapItems)
                                        {
                                            if (flag2 && (((((iY + objItem.HeightInternal) + num17) > base.m_Rect.Bottom) && (iY > (this.m_PaddingTop + base.m_Rect.Top))) || (((((iY + objItem.HeightInternal) + num17) + DisplayMoreItem.FixedSize) > base.m_Rect.Bottom) && (((i + 1) < base.m_SubItems.Count) && (num12 < visibleSubItems)))))
                                            {
                                                iY += num17 + DisplayMoreItem.FixedSize;
                                                flag2 = false;
                                            }
                                        }
                                        else if ((((iY + objItem.HeightInternal) + num17) > base.m_Rect.Bottom) && (iY > (this.m_PaddingTop + this.m_PaddingBottom)))
                                        {
                                            iX += heightInternal + num17;
                                            iY = this.m_PaddingTop + base.m_Rect.Top;
                                            heightInternal = 0;
                                            num9++;
                                            if (stack != null)
                                            {
                                                stack = null;
                                            }
                                            if (list4 != null)
                                            {
                                                list4 = null;
                                            }
                                        }
                                        if (flag2)
                                        {
                                            objItem.LeftInternal = iX;
                                            objItem.TopInternal = iY;
                                            iY += objItem.HeightInternal + num17;
                                            if (objItem.WidthInternal > heightInternal)
                                            {
                                                heightInternal = objItem.WidthInternal;
                                            }
                                        }
                                        break;

                                    default:
                                        break;
                                }
                                objItem.Displayed = flag2;
                                if (flag2)
                                {
                                    num10++;
                                }
                                if ((flag2 && ((farAlignLines != null) && (objItem.ItemAlignment == eItemAlignment.Far))) || (stack != null))
                                {
                                    if (stack == null)
                                    {
                                        stack = new Stack();
                                        farAlignLines.Add(stack);
                                    }
                                    stack.Push(objItem);
                                    stretchLines = null;
                                }
                                if ((flag2 && (objItem.Stretch && (stretchLines != null))) || (list4 != null))
                                {
                                    if (list4 == null)
                                    {
                                        list4 = new ArrayList(5);
                                        stretchLines.Add(list4);
                                        stretchLinesISCount.Add(0);
                                    }
                                    list4.Add(objItem);
                                    if (objItem.Stretch)
                                    {
                                        stretchLinesISCount[stretchLinesISCount.Count - 1] = ((int) stretchLinesISCount[stretchLinesISCount.Count - 1]) + 1;
                                    }
                                }
                                if (iX > num6)
                                {
                                    num6 = iX;
                                }
                                if (iY > num7)
                                {
                                    num7 = iY;
                                }
                            }
                        }
                    }
                }
                this.m_DisplayedItems = num10;
                if (this._FillsContainerControl)
                {
                    if (base.m_Orientation == eOrientation.Vertical)
                    {
                        widthInternal = base.m_Rect.Width - this.m_PaddingLeft;
                    }
                    else
                    {
                        heightInternal = base.m_Rect.Height - this.m_PaddingTop;
                    }
                    flag3 = true;
                }
                if (flag3)
                {
                    if (base.m_Orientation == eOrientation.Vertical)
                    {
                        foreach (BaseItem item2 in this.SubItems)
                        {
                            if (this.m_EventHeight)
                            {
                                item2.WidthInternal = widthInternal;
                                continue;
                            }
                            if (this.m_ToolbarItemsAlign == eContainerVerticalAlignment.Bottom)
                            {
                                item2.LeftInternal += widthInternal - item2.WidthInternal;
                                continue;
                            }
                            if (this.m_ToolbarItemsAlign == eContainerVerticalAlignment.Middle)
                            {
                                item2.LeftInternal += (widthInternal - item2.WidthInternal) / 2;
                            }
                        }
                    }
                    else
                    {
                        foreach (BaseItem item3 in this.SubItems)
                        {
                            if (this.m_EventHeight)
                            {
                                item3.HeightInternal = heightInternal;
                                continue;
                            }
                            if (this.m_ToolbarItemsAlign == eContainerVerticalAlignment.Bottom)
                            {
                                item3.TopInternal += heightInternal - item3.HeightInternal;
                                continue;
                            }
                            if ((this.m_ToolbarItemsAlign == eContainerVerticalAlignment.Middle) && (heightInternal != item3.HeightInternal))
                            {
                                item3.TopInternal += (int) Math.Ceiling((double) (((float) (heightInternal - item3.HeightInternal)) / 2f));
                            }
                        }
                    }
                }
                switch (base.m_Orientation)
                {
                    case eOrientation.Horizontal:
                        num7 += heightInternal;
                        break;

                    case eOrientation.Vertical:
                        num6 += heightInternal;
                        break;

                    default:
                        break;
                }
                if (!this.Stretch)
                {
                    if (this.m_WrapItems || flag2)
                    {
                        if (this.m_DisplayedItems > 0)
                        {
                            base.m_Rect.Width = (num6 + this.m_PaddingRight) - base.m_Rect.Left;
                            base.m_Rect.Height = (num7 + this.m_PaddingBottom) - base.m_Rect.Top;
                        }
                    }
                    else if (base.m_Orientation == eOrientation.Horizontal)
                    {
                        base.m_Rect.Height = (num7 + this.m_PaddingBottom) - base.m_Rect.Top;
                    }
                    else if (base.m_Orientation == eOrientation.Vertical)
                    {
                        base.m_Rect.Width = (num6 + this.m_PaddingRight) - base.m_Rect.Left;
                    }
                }
                else if (base.m_Orientation == eOrientation.Horizontal)
                {
                    base.m_Rect.Height = (num7 + this.m_PaddingBottom) - base.m_Rect.Top;
                    if ((stretchLines != null) && (stretchLines.Count > 0))
                    {
                        this.StretchItems(stretchLines, stretchLinesISCount, (num6 + this.m_PaddingRight) - base.m_Rect.Left);
                    }
                    if (base.m_Rect.Width < ((num6 + this.m_PaddingRight) - base.m_Rect.Left))
                    {
                        base.m_Rect.Width = (num6 + this.m_PaddingRight) - base.m_Rect.Left;
                    }
                }
                else if (base.m_Orientation != eOrientation.Vertical)
                {
                    base.m_Rect.Width = (num6 + this.m_PaddingRight) - base.m_Rect.Left;
                    base.m_Rect.Height = (num7 + this.m_PaddingBottom) - base.m_Rect.Top;
                }
                else
                {
                    base.m_Rect.Width = (num6 + this.m_PaddingRight) - base.m_Rect.Left;
                    if ((stretchLines != null) && (stretchLines.Count > 0))
                    {
                        this.StretchItems(stretchLines, stretchLinesISCount, (num7 + this.m_PaddingBottom) - base.m_Rect.Top);
                    }
                    if (base.m_Rect.Height < ((num7 + this.m_PaddingBottom) - base.m_Rect.Top))
                    {
                        base.m_Rect.Height = (num7 + this.m_PaddingBottom) - base.m_Rect.Top;
                    }
                }
                if (!this.m_WrapItems && (!flag2 && this.m_UseMoreItemsButton))
                {
                    this.CreateMoreItemsButton(isRightToLeft);
                }
                else if (this.m_MoreItems != null)
                {
                    this.m_MoreItems.Dispose();
                    this.m_MoreItems = null;
                }
                if ((farAlignLines != null) && (farAlignLines.Count > 0))
                {
                    this.AlignItemsFar(farAlignLines);
                }
                if (isRightToLeft && (base.m_Orientation == eOrientation.Horizontal))
                {
                    this.MirrorPositionItems();
                }
                base.m_NeedRecalcSize = false;
                if (base.m_Parent != null)
                {
                    base.m_Parent.SubItemSizeChanged(this);
                }
            }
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

        private void RepositionItems()
        {
            int top = 0;
            int num2 = 0;
            int groupLineSize = this.GroupLineSize;
            bool flag = true;
            this.m_TopScroll = false;
            this.m_BottomScroll = false;
            for (int i = this.m_ScrollTopPosition - 1; i >= 0; i--)
            {
                BaseItem item = base.m_SubItems[i];
                if (item.Visible)
                {
                    top -= item.HeightInternal;
                    item.TopInternal = top;
                    item.Displayed = false;
                    if (item.BeginGroup && (i > 0))
                    {
                        top -= groupLineSize;
                    }
                }
            }
            top = base.m_Rect.Top;
            for (int j = this.m_ScrollTopPosition; j < base.m_SubItems.Count; j++)
            {
                BaseItem item2 = base.m_SubItems[j];
                if (item2.Visible)
                {
                    item2.Displayed = flag;
                    if (flag)
                    {
                        if (item2.BeginGroup && (num2 > 0))
                        {
                            top += groupLineSize;
                        }
                        item2.TopInternal = top;
                        if ((top + item2.HeightInternal) <= base.m_Rect.Bottom)
                        {
                            num2++;
                        }
                        else
                        {
                            item2.Displayed = false;
                            flag = false;
                        }
                    }
                }
            }
            this.m_DisplayedItems = num2;
            if (!flag)
            {
                this.m_BottomScroll = true;
            }
            if (this.m_ScrollTopPosition > 0)
            {
                this.m_TopScroll = true;
            }
        }

        private void ScrollClick(object sender, EventArgs e)
        {
            this.m_ScrollTopPosition = (sender != this.m_TopScrollButton) ? (this.m_ScrollTopPosition + 1) : (this.m_ScrollTopPosition - 1);
            this.RepositionItems();
            this.SetupScrollButtons();
            this.Refresh();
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

        private void SetupScrollButtons()
        {
            bool flag = false;
            bool flag2 = false;
            if (!this.m_Scroll)
            {
                flag = true;
                flag2 = true;
            }
            else
            {
                if (!this.m_TopScroll)
                {
                    flag = true;
                }
                if (!this.m_BottomScroll)
                {
                    flag2 = true;
                }
            }
            if (flag)
            {
                if (this.m_TopScrollButton != null)
                {
                    if (this.m_TopScrollButton.Parent != null)
                    {
                        this.m_TopScrollButton.Parent.Controls.Remove(this.m_TopScrollButton);
                    }
                    this.m_TopScrollButton.Dispose();
                    this.m_TopScrollButton = null;
                }
            }
            else
            {
                if (this.m_TopScrollButton == null)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        this.m_TopScrollButton = new FastReport.DevComponents.DotNetBar.ScrollButton();
                        this.m_TopScrollButton.Orientation = eOrientation.Vertical;
                        this.m_TopScrollButton.ButtonAlignment = eItemAlignment.Near;
                        containerControl.Controls.Add(this.m_TopScrollButton);
                        this.m_TopScrollButton.Click += new EventHandler(this.ScrollClick);
                    }
                }
                if (this.m_TopScrollButton != null)
                {
                    this.m_TopScrollButton.Location = base.m_Rect.Location;
                    this.m_TopScrollButton.Size = new Size(base.m_Rect.Width, 10);
                    this.m_TopScrollButton.BringToFront();
                }
            }
            if (flag2)
            {
                if (this.m_BottomScrollButton != null)
                {
                    if (this.m_BottomScrollButton.Parent != null)
                    {
                        this.m_BottomScrollButton.Parent.Controls.Remove(this.m_BottomScrollButton);
                    }
                    this.m_BottomScrollButton.Dispose();
                    this.m_BottomScrollButton = null;
                }
            }
            else
            {
                if (this.m_BottomScrollButton == null)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        this.m_BottomScrollButton = new FastReport.DevComponents.DotNetBar.ScrollButton();
                        this.m_BottomScrollButton.Orientation = eOrientation.Vertical;
                        this.m_BottomScrollButton.ButtonAlignment = eItemAlignment.Far;
                        containerControl.Controls.Add(this.m_BottomScrollButton);
                        this.m_BottomScrollButton.Click += new EventHandler(this.ScrollClick);
                    }
                }
                if (this.m_BottomScrollButton != null)
                {
                    this.m_BottomScrollButton.Location = new Point(base.m_Rect.X, base.m_Rect.Bottom - 10);
                    this.m_BottomScrollButton.Size = new Size(base.m_Rect.Width, 10);
                    this.m_BottomScrollButton.BringToFront();
                }
            }
        }

        private void StretchItems(ArrayList StretchLines, ArrayList StretchLinesISCount, int CalculatedSize)
        {
            int num = 0;
            int num2 = 0;
            for (int i = 0; i < StretchLines.Count; i++)
            {
                ArrayList list = StretchLines[i] as ArrayList;
                num2 = (base.m_Orientation != eOrientation.Horizontal) ? ((this.HeightInternal - CalculatedSize) / ((int) StretchLinesISCount[i])) : ((this.WidthInternal - CalculatedSize) / ((int) StretchLinesISCount[i]));
                foreach (BaseItem item in list)
                {
                    if (!item.Stretch)
                    {
                        if (base.m_Orientation == eOrientation.Horizontal)
                        {
                            item.LeftInternal += num;
                            continue;
                        }
                        item.TopInternal += num;
                        continue;
                    }
                    if (base.m_Orientation == eOrientation.Horizontal)
                    {
                        item.LeftInternal += num;
                        item.WidthInternal += num2;
                    }
                    else
                    {
                        item.TopInternal += num;
                        item.HeightInternal += num2;
                    }
                    num += num2;
                }
            }
        }

        public override void SubItemSizeChanged(BaseItem objChildItem)
        {
            this.NeedRecalcSize = true;
            if (!this.Displayed)
            {
                if (base.m_Parent == null)
                {
                    this.RecalcSize();
                }
                else
                {
                    base.m_Parent.SubItemSizeChanged(this);
                }
            }
            else if (base.m_Parent != null)
            {
                base.m_Parent.SubItemSizeChanged(this);
            }
            else if (this.ContainerControl is Bar)
            {
                ((Bar) this.ContainerControl).RecalcLayout();
            }
            else if (this.ContainerControl is MenuPanel)
            {
                ((MenuPanel) this.ContainerControl).RecalcSize();
            }
        }

        internal bool SysKeyDown(int KeyCode) => 
            this.AccessKeyDown(KeyCode);

        internal int MinHeight
        {
            get => 
                this.m_MinHeight;
            set => 
                this.m_MinHeight = value;
        }

        internal int MinWidth
        {
            get => 
                this.m_MinWidth;
            set => 
                this.m_MinWidth = value;
        }

        public eBorderType BorderType
        {
            get => 
                this.m_BorderType;
            set => 
                this.m_BorderType = value;
        }

        public bool WrapItems
        {
            get => 
                this.m_WrapItems;
            set => 
                this.m_WrapItems = value;
        }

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
                }
            }
        }

        protected virtual int FirstItemSpacing
        {
            get => 
                this.m_FirstItemSpacing;
            set => 
                this.m_FirstItemSpacing = value;
        }

        public bool MoreItemsOnMenu
        {
            get => 
                this.m_MoreItemsOnMenu;
            set => 
                this.m_MoreItemsOnMenu = value;
        }

        internal DisplayMoreItem MoreItems =>
            this.m_MoreItems;

        private int GroupLineSize =>
            (this.EffectiveStyle != eDotNetBarStyle.Office2000) ? 3 : 6;

        public bool EqualButtonSize
        {
            get => 
                this.m_EqualButtonSize;
            set
            {
                if (this.m_EqualButtonSize != value)
                {
                    this.m_EqualButtonSize = value;
                    this.NeedRecalcSize = true;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(false), Browsable(false)]
        public override bool Expanded
        {
            get => 
                base.m_Expanded;
            set
            {
                base.Expanded = value;
                if (!value && (this.ContainerControl is ItemControl))
                {
                    CollapseSubItems(this);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), Browsable(false)]
        public bool SystemContainer
        {
            get => 
                this.m_SystemContainer;
            set => 
                this.m_SystemContainer = value;
        }

        public bool HaveCustomizeItem =>
            this.m_HaveCustomizeItem;

        public override bool AutoExpand
        {
            get => 
                base.AutoExpand;
            set
            {
                base.AutoExpand = value;
                if (this.SystemContainer)
                {
                    Bar containerControl = this.ContainerControl as Bar;
                    if (containerControl != null)
                    {
                        if (this.AutoExpand && !containerControl.MenuFocus)
                        {
                            containerControl.MenuFocus = true;
                        }
                        else if (!this.AutoExpand && containerControl.MenuFocus)
                        {
                            containerControl.MenuFocus = false;
                        }
                    }
                }
            }
        }

        internal bool EventHeight
        {
            get => 
                this.m_EventHeight;
            set => 
                this.m_EventHeight = value;
        }

        internal bool UseMoreItemsButton
        {
            get => 
                this.m_UseMoreItemsButton;
            set => 
                this.m_UseMoreItemsButton = value;
        }

        internal eContainerVerticalAlignment ToolbarItemsAlign
        {
            get => 
                this.m_ToolbarItemsAlign;
            set => 
                this.m_ToolbarItemsAlign = value;
        }

        public virtual eLayoutType LayoutType
        {
            get => 
                this.m_LayoutType;
            set
            {
                if (this.m_LayoutType != value)
                {
                    this.m_LayoutType = value;
                    this.NeedRecalcSize = true;
                    if (this.m_LayoutType == eLayoutType.TaskList)
                    {
                        base.Orientation = eOrientation.Horizontal;
                    }
                    else if ((this.ContainerControl != null) && (this.ContainerControl is Bar))
                    {
                        Bar containerControl = this.ContainerControl as Bar;
                        if ((containerControl.DockedSite != null) && (containerControl.DockedSite is DockSite))
                        {
                            base.Orientation = ((DockSite) containerControl.DockedSite).DockOrientation;
                        }
                    }
                }
            }
        }

        [Browsable(false)]
        public override eOrientation Orientation
        {
            get => 
                (this.m_LayoutType != eLayoutType.TaskList) ? base.Orientation : eOrientation.Vertical;
            set
            {
                if (this.m_LayoutType != eLayoutType.TaskList)
                {
                    base.Orientation = value;
                }
            }
        }

        public Color BackColor
        {
            get => 
                this.m_BackgroundColor.IsEmpty ? (((this.EffectiveStyle == eDotNetBarStyle.Office2000) || this.IsOnMenuBar) ? SystemColors.Control : ColorFunctions.ToolMenuFocusBackColor()) : this.m_BackgroundColor;
            set
            {
                if (this.m_BackgroundColor != value)
                {
                    this.m_BackgroundColor = value;
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Size SubItemsImageSize
        {
            get => 
                base.SubItemsImageSize;
            set
            {
                if (this.m_TrackSubItemsImageSize)
                {
                    base.SubItemsImageSize = value;
                }
            }
        }

        internal bool TrackSubItemsImageSize
        {
            get => 
                this.m_TrackSubItemsImageSize;
            set
            {
                this.m_TrackSubItemsImageSize = value;
                if (!this.m_TrackSubItemsImageSize)
                {
                    base.SubItemsImageSize = new Size(0x10, 0x10);
                }
            }
        }

        public int PaddingLeft
        {
            get => 
                this.m_PaddingLeft;
            set => 
                this.m_PaddingLeft = value;
        }

        public int PaddingRight
        {
            get => 
                this.m_PaddingRight;
            set => 
                this.m_PaddingRight = value;
        }

        public int PaddingTop
        {
            get => 
                this.m_PaddingTop;
            set => 
                this.m_PaddingTop = value;
        }

        public int PaddingBottom
        {
            get => 
                this.m_PaddingBottom;
            set => 
                this.m_PaddingBottom = value;
        }

        public bool FillsContainerControl
        {
            get => 
                this._FillsContainerControl;
            set => 
                this._FillsContainerControl = value;
        }
    }
}

