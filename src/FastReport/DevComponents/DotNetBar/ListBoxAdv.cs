namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Primitives;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data.SqlTypes;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), ComVisible(false), ToolboxBitmap(typeof(ToolboxIconResFinder), "ListBoxAdv.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.ListBoxAdvDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class ListBoxAdv : ItemPanelBase
    {
        private string _CheckStateMember;
        private CustomCollection<object> _Items = new CustomCollection<object>();
        private bool _CheckBoxesVisible;
        private int _ItemHeight = 20;
        private eSelectionMode _SelectionMode = eSelectionMode.One;
        private bool _HandlingSelectedChanged;
        private CustomCollection<ListBoxItem> _SelectedItems = new CustomCollection<ListBoxItem>();
        private ListBoxItem _FocusItem;
        private string _DisplayMember = "";
        private CheckStateConvertEventHandler CheckStateConvert;
        private string _ValueMember = "";
        private Dictionary<string, PropertyDescriptor> _DescriptorsCache = new Dictionary<string, PropertyDescriptor>();
        private ListBoxAdvItemCheckEventHandler ItemCheck;

        [Description("Occurs when using data-binding with CheckStateMember specified and it allows you to convert a property value to CheckState.")]
        public event CheckStateConvertEventHandler CheckStateConvert
        {
            add
            {
                CheckStateConvertEventHandler checkStateConvert = this.CheckStateConvert;
                while (true)
                {
                    CheckStateConvertEventHandler comparand = checkStateConvert;
                    CheckStateConvertEventHandler handler3 = comparand + value;
                    checkStateConvert = Interlocked.CompareExchange<CheckStateConvertEventHandler>(ref this.CheckStateConvert, handler3, comparand);
                    if (ReferenceEquals(checkStateConvert, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CheckStateConvertEventHandler checkStateConvert = this.CheckStateConvert;
                while (true)
                {
                    CheckStateConvertEventHandler comparand = checkStateConvert;
                    CheckStateConvertEventHandler handler3 = comparand - value;
                    checkStateConvert = Interlocked.CompareExchange<CheckStateConvertEventHandler>(ref this.CheckStateConvert, handler3, comparand);
                    if (ReferenceEquals(checkStateConvert, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when CheckState of an ListBoxItem changes and it allows you to cancel the change.")]
        public event ListBoxAdvItemCheckEventHandler ItemCheck
        {
            add
            {
                ListBoxAdvItemCheckEventHandler itemCheck = this.ItemCheck;
                while (true)
                {
                    ListBoxAdvItemCheckEventHandler comparand = itemCheck;
                    ListBoxAdvItemCheckEventHandler handler3 = comparand + value;
                    itemCheck = Interlocked.CompareExchange<ListBoxAdvItemCheckEventHandler>(ref this.ItemCheck, handler3, comparand);
                    if (ReferenceEquals(itemCheck, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ListBoxAdvItemCheckEventHandler itemCheck = this.ItemCheck;
                while (true)
                {
                    ListBoxAdvItemCheckEventHandler comparand = itemCheck;
                    ListBoxAdvItemCheckEventHandler handler3 = comparand - value;
                    itemCheck = Interlocked.CompareExchange<ListBoxAdvItemCheckEventHandler>(ref this.ItemCheck, handler3, comparand);
                    if (ReferenceEquals(itemCheck, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ListBoxAdv()
        {
            base.m_ItemContainer.LayoutOrientation = eOrientation.Vertical;
            this.EnsureBindingGenerator();
            ItemVisualGenerator itemGenerator = this.ItemGenerator;
            itemGenerator.CustomCollectionBinding = true;
            itemGenerator.DataSource = this._Items;
        }

        private void CheckStateBindingFormat(object sender, DataConvertEventArgs e)
        {
            if (this.CheckStateConvert != null)
            {
                CheckStateConvertEventArgs args = new CheckStateConvertEventArgs(e.Value);
                this.OnCheckStateConvert(args);
                if (args.CheckState != null)
                {
                    e.Value = args.CheckState.Value;
                    return;
                }
            }
            e.Value = this.GetCheckState(e.Value);
        }

        public void ClearDescriptorsCache()
        {
            this._DescriptorsCache.Clear();
        }

        internal void ClearSelectedItems(eEventSource source)
        {
            if (this._SelectedItems.Count != 0)
            {
                ListBoxItem[] array = new ListBoxItem[this._SelectedItems.Count];
                this._SelectedItems.CopyTo(array);
                foreach (ListBoxItem item in array)
                {
                    item.SetIsSelected(false, source);
                }
                this._SelectedItems.Clear();
            }
        }

        private ListBoxItem FindListBoxItem(object value)
        {
            ListBoxItem item3;
            if (value is ListBoxItem)
            {
                return (ListBoxItem) value;
            }
            using (IEnumerator enumerator = base.m_ItemContainer.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        ListBoxItem item2 = current as ListBoxItem;
                        if ((item2 == null) || (!(item2.Tag is ItemBindingData) || (((ItemBindingData) item2.Tag).DataItem != value)))
                        {
                            continue;
                        }
                        item3 = item2;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item3;
        }

        public int FindString(string s) => 
            this.FindString(s, 0);

        public int FindString(string s, int startIndex)
        {
            if (startIndex < 0)
            {
                startIndex = 0;
            }
            for (int i = startIndex; i < base.m_ItemContainer.SubItems.Count; i++)
            {
                if (base.m_ItemContainer.SubItems[i].Text.StartsWith(s))
                {
                    return i;
                }
            }
            return -1;
        }

        public int FindStringExact(string s) => 
            this.FindStringExact(s, 0);

        public int FindStringExact(string s, int startIndex)
        {
            if (startIndex < 0)
            {
                startIndex = 0;
            }
            for (int i = startIndex; i < base.m_ItemContainer.SubItems.Count; i++)
            {
                if (base.m_ItemContainer.SubItems[i].Text == s)
                {
                    return i;
                }
            }
            return -1;
        }

        private int FindValueMemberIndexOf(object value)
        {
            ItemVisualGenerator itemGenerator = this.ItemGenerator;
            if ((itemGenerator.DataManager != null) && (itemGenerator.DataManager.List != null))
            {
                IList list = itemGenerator.DataManager.List;
                for (int i = 0; i < list.Count; i++)
                {
                    object propertyValue = this.GetPropertyValue(list[i], this._ValueMember);
                    if (propertyValue.Equals(value))
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        private CheckState GetCheckState(object value)
        {
            if (!(value is SqlBoolean))
            {
                return (!(value is int?) ? (!(value is int) ? (!(value is long) ? (!(value is short) ? (!(value is float) ? (!(value is double) ? (!(value is byte) ? (!(value is uint) ? (!(value is ulong) ? (!(value as bool) ? CheckState.Indeterminate : (!((bool) value) ? CheckState.Unchecked : CheckState.Checked)) : ((((ulong) value) == 0L) ? CheckState.Unchecked : CheckState.Checked)) : ((((uint) value) == 0) ? CheckState.Unchecked : CheckState.Checked)) : ((((byte) value) == 0) ? CheckState.Unchecked : CheckState.Checked)) : ((((double) value) != -1.0) ? ((((double) value) == 0.0) ? CheckState.Unchecked : CheckState.Checked) : CheckState.Indeterminate)) : ((((float) value) != -1f) ? ((((float) value) == 0f) ? CheckState.Unchecked : CheckState.Checked) : CheckState.Indeterminate)) : ((((short) value) != -1) ? ((((short) value) == 0) ? CheckState.Unchecked : CheckState.Checked) : CheckState.Indeterminate)) : ((((long) value) != -1L) ? ((((long) value) == 0L) ? CheckState.Unchecked : CheckState.Checked) : CheckState.Indeterminate)) : ((((int) value) != -1) ? ((((int) value) == 0) ? CheckState.Unchecked : CheckState.Checked) : CheckState.Indeterminate)) : ((value != null) ? ((((int?) value).Value != 0) ? CheckState.Checked : CheckState.Unchecked) : CheckState.Indeterminate));
            }
            SqlBoolean flag = (SqlBoolean) value;
            return (!flag.IsTrue ? (!flag.IsNull ? CheckState.Unchecked : CheckState.Indeterminate) : CheckState.Checked);
        }

        protected override BaseItem GetDefaultItemTemplate() => 
            new ListBoxItem();

        protected object GetPropertyValue(object item, string fieldName)
        {
            if ((item != null) && (fieldName.Length > 0))
            {
                try
                {
                    PropertyDescriptor descriptor = null;
                    string key = item.GetType().ToString() + ":" + fieldName;
                    if (!this._DescriptorsCache.TryGetValue(key, out descriptor))
                    {
                        ItemVisualGenerator itemGenerator = this.ItemGenerator;
                        descriptor = (itemGenerator.DataManager == null) ? TypeDescriptor.GetProperties(item).Find(fieldName, true) : itemGenerator.DataManager.GetItemProperties().Find(fieldName, true);
                        if (descriptor != null)
                        {
                            this._DescriptorsCache.Add(key, descriptor);
                        }
                    }
                    if (descriptor != null)
                    {
                        item = descriptor.GetValue(item);
                    }
                }
                catch
                {
                }
            }
            return item;
        }

        private List<int> GetSelectedIndices()
        {
            List<int> list = new List<int>();
            if (this._SelectedItems.Count != 0)
            {
                foreach (ListBoxItem item in this._SelectedItems)
                {
                    list.Add(base.m_ItemContainer.SubItems.IndexOf(item));
                }
            }
            return list;
        }

        private bool IsNull(object value) => 
            (value == null) || (value == DBNull.Value);

        internal void ListItemCheckStateChanged(ListBoxAdvItemCheckEventArgs e)
        {
            this.OnItemCheck(e);
        }

        protected virtual void OnCheckBoxesVisibleChanged(bool oldValue, bool newValue)
        {
            base.m_ItemContainer.NeedRecalcSize = true;
            this.RecalcLayout();
        }

        protected virtual void OnCheckStateConvert(CheckStateConvertEventArgs e)
        {
            CheckStateConvertEventHandler checkStateConvert = this.CheckStateConvert;
            if (checkStateConvert != null)
            {
                checkStateConvert(this, e);
            }
        }

        protected virtual void OnCheckStateMemberChanged(string oldValue, string newValue)
        {
            this.EnsureBindingGenerator();
            ItemVisualGenerator itemGenerator = this.ItemGenerator;
            foreach (BindingDef def in itemGenerator.Bindings)
            {
                if (def.PropertyName == "CheckState")
                {
                    def.Format -= new DataConvertEventHandler(this.CheckStateBindingFormat);
                    itemGenerator.Bindings.Remove(def);
                    break;
                }
            }
            if (!string.IsNullOrEmpty(newValue))
            {
                BindingDef item = new BindingDef("CheckState", newValue) {
                    FormattingEnabled = true
                };
                item.Format += new DataConvertEventHandler(this.CheckStateBindingFormat);
                itemGenerator.Bindings.Add(item);
            }
            itemGenerator.RefreshItems();
        }

        protected override void OnDataSourceChanged(object newDataSource)
        {
            this.ClearDescriptorsCache();
            this.EnsureBindingGenerator();
            ItemVisualGenerator itemGenerator = this.ItemGenerator;
            if ((newDataSource != null) || !itemGenerator.CustomCollectionBinding)
            {
                if (newDataSource == null)
                {
                    itemGenerator.CustomCollectionBinding = true;
                    itemGenerator.DataSource = this._Items;
                }
                else
                {
                    itemGenerator.CustomCollectionBinding = false;
                    itemGenerator.DataSource = newDataSource;
                }
                if (itemGenerator.DataSource != newDataSource)
                {
                    itemGenerator.DataSource = newDataSource;
                    this.OnDataSourceChanged(EventArgs.Empty);
                }
            }
        }

        protected virtual void OnDisplayMemberChanged(string oldValue, string newValue)
        {
            this.EnsureBindingGenerator();
            ItemVisualGenerator itemGenerator = this.ItemGenerator;
            foreach (BindingDef def in itemGenerator.Bindings)
            {
                if (def.PropertyName == "Text")
                {
                    itemGenerator.Bindings.Remove(def);
                    break;
                }
            }
            if (!string.IsNullOrEmpty(newValue))
            {
                BindingDef item = new BindingDef("Text", newValue);
                itemGenerator.Bindings.Add(item);
            }
            itemGenerator.RefreshItems();
        }

        protected override void OnItemAdded(BaseItem item, EventArgs e)
        {
            ListBoxItem item2 = item as ListBoxItem;
            bool flag = false;
            if ((item2 != null) && item2.IsSelected)
            {
                if (this._SelectionMode != eSelectionMode.One)
                {
                    if (this._SelectionMode == eSelectionMode.MultiSimple)
                    {
                        this._SelectedItems.Add(item2);
                        this.UpdateSelectedIndex();
                        flag = true;
                    }
                }
                else
                {
                    if (this._SelectedItems.Count > 0)
                    {
                        ListBoxItem[] array = new ListBoxItem[this._SelectedItems.Count];
                        this._SelectedItems.CopyTo(array);
                        foreach (ListBoxItem item3 in array)
                        {
                            item3.IsSelected = false;
                        }
                    }
                    this._SelectedItems.Add(item2);
                    this.UpdateSelectedIndex();
                    flag = true;
                }
            }
            if (flag)
            {
                this.RaiseSelectionChangedEvents();
            }
            base.OnItemAdded(item, e);
        }

        protected virtual void OnItemCheck(ListBoxAdvItemCheckEventArgs e)
        {
            ListBoxAdvItemCheckEventHandler itemCheck = this.ItemCheck;
            if (itemCheck != null)
            {
                itemCheck(this, e);
            }
        }

        protected virtual void OnItemHeightChanged(int oldValue, int newValue)
        {
        }

        protected override void OnItemRemoved(BaseItem item, ItemRemovedEventArgs e)
        {
            ListBoxItem item2 = item as ListBoxItem;
            bool flag = false;
            if ((item2 != null) && (item2.IsSelected && this._SelectedItems.Contains(item2)))
            {
                this._SelectedItems.Remove(item2);
                this.UpdateSelectedIndex();
                flag = true;
            }
            if (flag)
            {
                this.RaiseSelectionChangedEvents();
            }
            base.OnItemRemoved(item, e);
        }

        protected override void OnKeyboardItemSelected(BaseItem item)
        {
            base.OnKeyboardItemSelected(item);
            if (!(item is ListBoxItem))
            {
                if (this._FocusItem != null)
                {
                    this._FocusItem.OnLostFocus();
                }
                this._FocusItem = null;
            }
            else
            {
                ListBoxItem item2 = (ListBoxItem) item;
                if (this._SelectionMode == eSelectionMode.One)
                {
                    item2.SetIsSelected(true, eEventSource.Keyboard);
                }
                else
                {
                    if (this._SelectionMode == eSelectionMode.MultiExtended)
                    {
                        if ((Control.ModifierKeys & Keys.Shift) == Keys.None)
                        {
                            this.ClearSelectedItems(eEventSource.Keyboard);
                            item2.SetIsSelected(true, eEventSource.Keyboard);
                        }
                        else if (item2.IsSelected && ((this._FocusItem != null) && this._FocusItem.IsSelected))
                        {
                            this._FocusItem.SetIsSelected(false, eEventSource.Keyboard);
                        }
                        else
                        {
                            item2.SetIsSelected(true, eEventSource.Keyboard);
                        }
                    }
                    if (this._FocusItem != null)
                    {
                        this._FocusItem.OnLostFocus();
                    }
                    this._FocusItem = item2;
                    this._FocusItem.OnGotFocus();
                }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && ((this._SelectionMode == eSelectionMode.MultiSimple) && (this._FocusItem != null)))
            {
                this._FocusItem.SetIsSelected(!this._FocusItem.IsSelected, eEventSource.Keyboard);
            }
            base.OnKeyDown(e);
        }

        internal void OnListBoxItemSelectedChanged(ListBoxItem item, eEventSource source)
        {
            if (!this._HandlingSelectedChanged)
            {
                this._HandlingSelectedChanged = true;
                bool flag = false;
                if (!item.IsSelected)
                {
                    if (this._SelectedItems.Contains(item))
                    {
                        this._SelectedItems.Remove(item);
                        flag = true;
                        this.UpdateSelectedIndex();
                    }
                }
                else
                {
                    if ((this._SelectionMode == eSelectionMode.One) && (this._SelectedItems.Count > 0))
                    {
                        this.ClearSelectedItems(source);
                    }
                    if (!this._SelectedItems.Contains(item))
                    {
                        this._SelectedItems.Add(item);
                        flag = true;
                        this.UpdateSelectedIndex();
                    }
                }
                if (flag)
                {
                    base.Invalidate();
                    this.RaiseSelectionChangedEvents();
                }
                this._HandlingSelectedChanged = false;
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            if (this._FocusItem != null)
            {
                this._FocusItem.OnLostFocus();
            }
            this._FocusItem = null;
            base.OnLostFocus(e);
        }

        protected virtual void OnSelectionModeChanged(eSelectionMode oldValue, eSelectionMode newValue)
        {
        }

        protected virtual void OnValueMemberChanged(string oldValue, string newValue)
        {
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if ((keyData & (Keys.Alt | Keys.Control)) == Keys.None)
            {
                Keys keys = keyData & Keys.KeyCode;
                if ((keys == Keys.Left) || ((keys == Keys.Right) || ((keys == Keys.Up) || (keys == Keys.Down))))
                {
                    this.ExKeyDown(new KeyEventArgs(keys));
                    return true;
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        private void RaiseSelectionChangedEvents()
        {
            this.OnSelectedIndexChanged(EventArgs.Empty);
        }

        public void SetItemCheckState(int index, CheckState value)
        {
            (base.m_ItemContainer.SubItems[index] as ListBoxItem).CheckState = value;
        }

        public void SetSelected(int index, bool value)
        {
            this.SetSelected(index, value, eEventSource.Code);
        }

        public void SetSelected(int index, bool value, eEventSource source)
        {
            if (index == -1)
            {
                this.ClearSelectedItems(source);
            }
            else
            {
                ListBoxItem item = base.m_ItemContainer.SubItems[index] as ListBoxItem;
                if (item != null)
                {
                    item.SetIsSelected(value, source);
                }
            }
        }

        private void UpdateSelectedIndex()
        {
            if (this._SelectedItems.Count == 0)
            {
                base._SelectedIndex = -1;
            }
            else
            {
                ListBoxItem item = this._SelectedItems[this._SelectedItems.Count - 1];
                base._SelectedIndex = base.m_ItemContainer.SubItems.IndexOf(item);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), MergableProperty(false), Localizable(true), Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("List of items displayed in list box."), Category("Appearance")]
        public CustomCollection<object> Items =>
            this._Items;

        [DefaultValue(false), Category("Appearance"), Description("Indicates whether check-boxes are visible inside list box items.")]
        public bool CheckBoxesVisible
        {
            get => 
                this._CheckBoxesVisible;
            set
            {
                if (value != this._CheckBoxesVisible)
                {
                    bool oldValue = this._CheckBoxesVisible;
                    this._CheckBoxesVisible = value;
                    this.OnCheckBoxesVisibleChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(20), Category("Appearance"), Description("Indicates fixed item height. Maybe set to 0 to indicate that each item should be sized based on its content.")]
        public int ItemHeight
        {
            get => 
                this._ItemHeight;
            set
            {
                if (value != this._ItemHeight)
                {
                    int oldValue = this._ItemHeight;
                    this._ItemHeight = value;
                    this.OnItemHeightChanged(oldValue, value);
                }
            }
        }

        [Category("Behavior"), Description("Specifies the selection mode used by the control."), DefaultValue(1)]
        public eSelectionMode SelectionMode
        {
            get => 
                this._SelectionMode;
            set
            {
                if (value != this._SelectionMode)
                {
                    eSelectionMode oldValue = this._SelectionMode;
                    this._SelectionMode = value;
                    this.OnSelectionModeChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), Bindable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override int SelectedIndex
        {
            get => 
                base._SelectedIndex;
            set
            {
                if (this._SelectedItems.Count > 0)
                {
                    this.ClearSelectedItems(eEventSource.Code);
                }
                this.SetSelected(value, true);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<int> SelectedIndices =>
            this.GetSelectedIndices();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public CustomCollection<ListBoxItem> SelectedItems =>
            this._SelectedItems;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedItem
        {
            get
            {
                if (this._SelectedItems.Count == 0)
                {
                    return null;
                }
                ListBoxItem item = this._SelectedItems[0];
                return (!(item.Tag is ItemBindingData) ? item : ((ItemBindingData) item.Tag).DataItem);
            }
            set
            {
                if (value != null)
                {
                    ListBoxItem item2 = this.FindListBoxItem(value);
                    if (item2 == null)
                    {
                        throw new InvalidOperationException("SelectedValue set cannot be found in Items collection");
                    }
                    item2.SetIsSelected(true, eEventSource.Code);
                }
                else
                {
                    foreach (ListBoxItem item in this._SelectedItems)
                    {
                        item.SetIsSelected(false, eEventSource.Code);
                    }
                }
            }
        }

        [Category("Data"), Description("Indicates property name which will provide the value to display for this list box when data-binding is used and DataSource is set."), Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), DefaultValue(""), TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
        public string DisplayMember
        {
            get => 
                this._DisplayMember;
            set
            {
                value ??= "";
                if (value != this._DisplayMember)
                {
                    string oldValue = this._DisplayMember;
                    this._DisplayMember = value;
                    this.OnDisplayMemberChanged(oldValue, value);
                }
            }
        }

        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("Indicates property name which will provide the value for CheckState of the list box item when data-binding is used and DataSource is set."), TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DefaultValue(""), Category("Data")]
        public string CheckStateMember
        {
            get => 
                this._CheckStateMember;
            set
            {
                value ??= "";
                if (value != this._CheckStateMember)
                {
                    string oldValue = this._CheckStateMember;
                    this._CheckStateMember = value;
                    this.OnCheckStateMemberChanged(oldValue, value);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public object SelectedValue
        {
            get
            {
                if (base.DataSource == null)
                {
                    return null;
                }
                int selectedIndex = this.SelectedIndex;
                if (selectedIndex < 0)
                {
                    return null;
                }
                ItemVisualGenerator itemGenerator = this.ItemGenerator;
                if ((itemGenerator.DataManager == null) || (itemGenerator.DataManager.List == null))
                {
                    return null;
                }
                object item = itemGenerator.DataManager.List[selectedIndex];
                return this.GetPropertyValue(item, this._ValueMember);
            }
            set
            {
                if (string.IsNullOrEmpty(this._ValueMember))
                {
                    throw new InvalidOperationException("ValueMember property not set");
                }
                int num = this.FindValueMemberIndexOf(value);
                if (num < 0)
                {
                    throw new InvalidPropertyValueException("value not found.");
                }
                this.SelectedItem = base.m_ItemContainer.SubItems[num];
            }
        }

        [Category("Data"), Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("Indicates property name which will return the value for the selected item when SelectedValue property is accessed."), DefaultValue("")]
        public string ValueMember
        {
            get => 
                this._ValueMember;
            set
            {
                value ??= "";
                if (value != this._ValueMember)
                {
                    string oldValue = this._ValueMember;
                    this._ValueMember = value;
                    this.OnValueMemberChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ListBoxItem> CheckedItems
        {
            get
            {
                List<ListBoxItem> list = new List<ListBoxItem>();
                foreach (BaseItem item in base.m_ItemContainer.SubItems)
                {
                    ListBoxItem item2 = item as ListBoxItem;
                    if ((item2 != null) && (item2.CheckState != CheckState.Unchecked))
                    {
                        list.Add(item2);
                    }
                }
                return list;
            }
        }
    }
}

