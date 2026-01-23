namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ItemPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(ItemPanel), "Ribbon.ItemPanel.ico"), ComVisible(false), ToolboxItem(true)]
    public class ItemPanel : ItemPanelBase, IScrollableItemControl, IBindingSupport
    {
        public BaseItem AddItem(string text)
        {
            BaseItem itemTemplate = this.GetItemTemplate();
            if (itemTemplate == null)
            {
                throw new NullReferenceException("ItemTemplate property not set.");
            }
            BaseItem item = itemTemplate.Copy();
            item.Text = text;
            this.Items.Add(item);
            return item;
        }

        public ButtonItem GetChecked()
        {
            ButtonItem item2;
            using (IEnumerator enumerator = this.Items.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || (!(current is ButtonItem) || !((ButtonItem) current).Checked))
                        {
                            continue;
                        }
                        item2 = current as ButtonItem;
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

        private static void GetSelectedItems(List<BaseItem> items, SubItemsCollection itemsCollection)
        {
            foreach (BaseItem item in itemsCollection)
            {
                if (item is ItemContainer)
                {
                    GetSelectedItems(items, item.SubItems);
                    continue;
                }
                ButtonItem item2 = item as ButtonItem;
                if ((item2 != null) && item2.Checked)
                {
                    items.Add(item2);
                    continue;
                }
                CheckBoxItem item3 = item as CheckBoxItem;
                if ((item3 != null) && item3.Checked)
                {
                    items.Add(item3);
                    continue;
                }
                if ((item is MetroTileItem) && ((MetroTileItem) item).Checked)
                {
                    items.Add(item);
                }
            }
        }

        protected override void OnButtonCheckedChanged(ButtonItem item, EventArgs e)
        {
            if (item.Checked)
            {
                base._SelectedIndex = this.Items.IndexOf(item);
                this.OnSelectedIndexChanged(e);
            }
            base.OnButtonCheckedChanged(item, e);
        }

        private bool SetItemSelection(BaseItem item, bool isSelected)
        {
            if (item == null)
            {
                return false;
            }
            bool flag = true;
            if (item is CheckBoxItem)
            {
                ((CheckBoxItem) item).Checked = isSelected;
            }
            else if (item is ButtonItem)
            {
                ((ButtonItem) item).Checked = isSelected;
            }
            else if (item is MetroTileItem)
            {
                ((MetroTileItem) item).Checked = isSelected;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        [Category("Layout"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), DefaultValue(0), DevCoBrowsable(true)]
        public virtual eOrientation LayoutOrientation
        {
            get => 
                this.ItemContainer.LayoutOrientation;
            set
            {
                this.ItemContainer.LayoutOrientation = value;
                if (base.DesignMode)
                {
                    this.RecalcLayout();
                }
            }
        }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Category("Layout")]
        public virtual bool ResizeItemsToFit
        {
            get => 
                this.ItemContainer.ResizeItemsToFit;
            set => 
                this.ItemContainer.ResizeItemsToFit = value;
        }

        [Description("Indicates whether ButtonItem buttons when in vertical layout are fit into the available width so any text inside of them is wrapped if needed."), DefaultValue(false), Category("Layout")]
        public bool FitButtonsToContainerWidth
        {
            get => 
                this.ItemContainer.FitOversizeItemIntoAvailableWidth;
            set
            {
                this.ItemContainer.FitOversizeItemIntoAvailableWidth = value;
                if (base.DesignMode)
                {
                    this.RecalcLayout();
                }
            }
        }

        [DevCoBrowsable(true), Description("Indicates item alignment when container is in horizontal layout."), Browsable(true), DefaultValue(0), Category("Layout")]
        public eHorizontalItemsAlignment HorizontalItemAlignment
        {
            get => 
                this.ItemContainer.HorizontalItemAlignment;
            set => 
                this.ItemContainer.HorizontalItemAlignment = value;
        }

        [Description("Indicates whether items in horizontal layout are wrapped into the new line when they cannot fit allotted container size."), DefaultValue(false), Category("Layout"), Browsable(true)]
        public virtual bool MultiLine
        {
            get => 
                this.ItemContainer.MultiLine;
            set => 
                this.ItemContainer.MultiLine = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection Items =>
            base.m_ItemContainer.SubItems;

        [Browsable(false), Description("Gets or sets the index specifying the currently selected item."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override int SelectedIndex
        {
            get => 
                base._SelectedIndex;
            set
            {
                if (value != base._SelectedIndex)
                {
                    if (value == -1)
                    {
                        base._SelectedIndex = -1;
                        this.SetItemSelection(this.SelectedItem, false);
                    }
                    else
                    {
                        BaseItem item = null;
                        if (base._SelectedIndex >= this.Items.Count)
                        {
                            base._SelectedIndex = -1;
                            return;
                        }
                        if (base._SelectedIndex > -1)
                        {
                            item = this.Items[base._SelectedIndex];
                        }
                        this.SetItemSelection(this.SelectedItem, false);
                        this.SetItemSelection(item, true);
                        base._SelectedIndex = value;
                    }
                    this.OnSelectedIndexChanged(EventArgs.Empty);
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<BaseItem> SelectedItems
        {
            get
            {
                List<BaseItem> items = new List<BaseItem>();
                GetSelectedItems(items, this.Items);
                return items;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public BaseItem SelectedItem
        {
            get
            {
                int selectedIndex = this.SelectedIndex;
                return ((selectedIndex != -1) ? this.Items[selectedIndex] : null);
            }
            set
            {
                this.SetItemSelection(this.SelectedItem, false);
                this.SetItemSelection(value, true);
                if (value != null)
                {
                    base._SelectedIndex = this.Items.IndexOf(value);
                }
                else
                {
                    base._SelectedIndex = -1;
                }
            }
        }
    }
}

