namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.Drawing;

    internal class CaptionItemContainer : GenericItemContainer
    {
        private int m_MinTitleSize = 40;
        private int m_MoreItemsLeft;
        private CustomizeItem m_CustomizeItem;
        private int m_MaxItemHeight;

        public CaptionItemContainer()
        {
            this.FirstItemSpacing = 3;
            base.ToolbarItemsAlign = eContainerVerticalAlignment.Top;
        }

        protected override void CreateMoreItemsButton(bool isRightToLeft)
        {
            if (base.m_MoreItems == null)
            {
                base.m_MoreItems = new QatOverflowItem();
                base.m_MoreItems.Style = base.m_Style;
                base.m_MoreItems.SetParent(this);
                base.m_MoreItems.ThemeAware = this.ThemeAware;
            }
            base.m_MoreItems.PopupType = !base.MoreItemsOnMenu ? ePopupType.ToolBar : ePopupType.Menu;
            base.m_MoreItems.Orientation = base.m_Orientation;
            base.m_MoreItems.Displayed = true;
            if (base.m_Orientation == eOrientation.Vertical)
            {
                base.m_MoreItems.WidthInternal = base.m_Rect.Width - (base.m_PaddingLeft + base.m_PaddingRight);
                base.m_MoreItems.RecalcSize();
            }
            else
            {
                base.m_MoreItems.HeightInternal = base.m_Rect.Height - (base.m_PaddingTop + base.m_PaddingBottom);
                base.m_MoreItems.RecalcSize();
            }
            Point moreItemsLocation = this.GetMoreItemsLocation(isRightToLeft);
            base.m_MoreItems.LeftInternal = moreItemsLocation.X;
            base.m_MoreItems.TopInternal = moreItemsLocation.Y;
        }

        protected override int GetItemLayoutWidth(BaseItem objItem) => 
            ((objItem is QatCustomizeItem) || (objItem is QatOverflowItem)) ? (objItem.WidthInternal + (this.HeightInternal / 2)) : base.GetItemLayoutWidth(objItem);

        protected override int GetItemLayoutX(BaseItem objItem, int iX) => 
            ((objItem is QatCustomizeItem) || (objItem is QatOverflowItem)) ? (iX + (this.HeightInternal / 2)) : base.GetItemLayoutX(objItem, iX);

        protected override int GetItemLayoutY(BaseItem objItem, int iY) => 
            ((objItem is ApplicationButton) || ((objItem is SystemCaptionItem) || (objItem is MetroAppButton))) ? base.GetItemLayoutY(objItem, iY) : (iY + ((this.m_MaxItemHeight - objItem.HeightInternal) / 2));

        protected override Point GetMoreItemsLocation(bool isRightToLeft)
        {
            if (base.m_MoreItems == null)
            {
                return Point.Empty;
            }
            Point empty = Point.Empty;
            if (base.m_Orientation == eOrientation.Vertical)
            {
                empty.X = base.m_Rect.Left + base.m_PaddingLeft;
                empty.Y = this.m_MoreItemsLeft;
            }
            else
            {
                empty.X = !isRightToLeft ? this.m_MoreItemsLeft : (base.m_Rect.X + base.m_PaddingLeft);
                empty.Y = base.m_Rect.Top + base.m_PaddingTop;
            }
            return empty;
        }

        protected internal override void OnAfterItemRemoved(BaseItem objItem)
        {
            if (ReferenceEquals(objItem, this.m_CustomizeItem))
            {
                this.m_CustomizeItem = null;
            }
            base.OnAfterItemRemoved(objItem);
        }

        protected internal override void OnItemAdded(BaseItem objItem)
        {
            base.OnItemAdded(objItem);
            BaseItem item = objItem;
            if (item is CustomizeItem)
            {
                this.m_CustomizeItem = (CustomizeItem) item;
            }
            else if (this.m_CustomizeItem != null)
            {
                bool flag = false;
                if (this.SubItems.Contains(this.m_CustomizeItem))
                {
                    this.SubItems._Remove(this.m_CustomizeItem);
                }
                int num = this.SubItems.Count - 1;
                while (true)
                {
                    if (num > 0)
                    {
                        if ((this.SubItems[num].ItemAlignment != eItemAlignment.Near) || (this.SubItems[num] is SystemCaptionItem))
                        {
                            num--;
                            continue;
                        }
                        this.SubItems._Add(this.m_CustomizeItem, num + 1);
                        flag = true;
                    }
                    if (!flag)
                    {
                        if ((this.SubItems.Count > 0) && (this.SubItems[this.SubItems.Count - 1] is SystemCaptionItem))
                        {
                            this.SubItems._Add(this.m_CustomizeItem, this.SubItems.Count - 2);
                            return;
                        }
                        this.SubItems._Add(this.m_CustomizeItem);
                    }
                    break;
                }
            }
        }

        public override unsafe void RecalcSize()
        {
            if ((base.m_MoreItems != null) && base.m_MoreItems.Expanded)
            {
                base.m_MoreItems.Expanded = false;
            }
            base.m_RecalculatingSize = true;
            int minTitleSize = this.m_MinTitleSize;
            if (this.ContainerControl is QatToolbar)
            {
                minTitleSize = 0;
            }
            int count = this.SubItems.Count;
            int num3 = -1;
            int heightInternal = 0;
            int heightInternal = 0;
            int heightInternal = 0x16;
            bool flag = false;
            int num7 = 0;
            while (true)
            {
                if (num7 >= count)
                {
                    if (flag)
                    {
                        minTitleSize += heightInternal / 2;
                    }
                    this.m_MaxItemHeight = heightInternal;
                    if (minTitleSize < this.WidthInternal)
                    {
                        base.m_RecalculatingSize = false;
                        base.RecalcSize();
                        return;
                    }
                    if (num3 == -1)
                    {
                        num3 = this.SubItems.Count;
                    }
                    for (int j = num3 - 1; j >= 0; j--)
                    {
                        BaseItem item2 = this.SubItems[j];
                        if (item2.Visible)
                        {
                            minTitleSize -= item2.WidthInternal;
                            item2.Displayed = false;
                            if (((minTitleSize + DisplayMoreItem.FixedSize) + (heightInternal / 2)) < this.WidthInternal)
                            {
                                break;
                            }
                        }
                    }
                    break;
                }
                BaseItem item = this.SubItems[num7];
                if (item.Visible)
                {
                    item.RecalcSize();
                    item.Displayed = true;
                    minTitleSize += item.WidthInternal + ((num7 == 0) ? this.FirstItemSpacing : base.m_ItemSpacing);
                    if ((item.ItemAlignment == eItemAlignment.Far) && (num3 == -1))
                    {
                        num3 = num7;
                    }
                    if (num3 == -1)
                    {
                        heightInternal = item.HeightInternal;
                    }
                    if (item.HeightInternal > heightInternal)
                    {
                        heightInternal = item.HeightInternal;
                    }
                    if ((item.HeightInternal > heightInternal) && (!(item is ApplicationButton) && !(item is SystemCaptionItem)))
                    {
                        heightInternal = item.HeightInternal;
                    }
                    if ((item is QatCustomizeItem) || (item is QatOverflowItem))
                    {
                        flag = true;
                    }
                }
                num7++;
            }
            int x = this.LeftInternal + base.m_PaddingLeft;
            int y = this.TopInternal + base.m_PaddingTop;
            int num11 = count;
            if (num3 >= 0)
            {
                num11 = num3 - 1;
            }
            bool flag2 = false;
            for (int i = 0; i < num11; i++)
            {
                BaseItem item3 = this.SubItems[i];
                if (item3.Visible && item3.Displayed)
                {
                    flag2 = true;
                    Rectangle rectangle = new Rectangle(x, y, item3.WidthInternal, item3.HeightInternal);
                    if (!(item3 is ApplicationButton) && !(item3 is SystemCaptionItem))
                    {
                        Rectangle* rectanglePtr1 = &rectangle;
                        rectanglePtr1.Y += (heightInternal - item3.HeightInternal) / 2;
                    }
                    item3.Bounds = rectangle;
                    x += item3.WidthInternal + ((i == 0) ? this.FirstItemSpacing : base.m_ItemSpacing);
                }
            }
            this.m_MoreItemsLeft = x + (heightInternal / 2);
            if (num3 >= 0)
            {
                x = this.DisplayRectangle.Right - base.m_PaddingRight;
                for (int j = count - 1; j >= num3; j--)
                {
                    BaseItem item4 = this.SubItems[j];
                    if (item4.Visible && item4.Displayed)
                    {
                        x -= item4.WidthInternal;
                        item4.Bounds = new Rectangle(x, y, item4.WidthInternal, item4.HeightInternal);
                        x -= base.m_ItemSpacing;
                    }
                }
            }
            base.m_Rect.Height = (heightInternal + base.m_PaddingTop) + base.m_PaddingBottom;
            if (flag2)
            {
                this.CreateMoreItemsButton(this.IsRightToLeft);
                base.m_MoreItems.HeightInternal = heightInternal;
                base.m_MoreItems.RecalcSize();
            }
            else if (base.m_MoreItems != null)
            {
                base.m_MoreItems.Dispose();
                base.m_MoreItems = null;
            }
            base.m_NeedRecalcSize = false;
            base.m_RecalculatingSize = false;
        }

        internal int MaxItemHeight =>
            this.m_MaxItemHeight;
    }
}

