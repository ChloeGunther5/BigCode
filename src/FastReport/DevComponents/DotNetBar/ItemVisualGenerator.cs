namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Primitives;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.Reflection;
    using System.Windows.Forms;

    public class ItemVisualGenerator
    {
        private IBindingSupport _Parent;
        private object _DataSource;
        private bool _InSetDataConnection;
        private List<BindingDef> _Bindings = new List<BindingDef>();
        private CurrencyManager _DataManager;
        private bool _IsDataSourceInitEventHooked;
        private bool _IsDataSourceInitialized;
        private ICloneable _VisualTemplate;
        private Hashtable _Converters = new Hashtable();
        private bool _CustomCollectionBinding;

        public ItemVisualGenerator(IBindingSupport parent)
        {
            this._Parent = parent;
        }

        private bool BindingMemberInfoInDataManager(BindingMemberInfo bindingMemberInfo)
        {
            if (this._DataManager != null)
            {
                PropertyDescriptorCollection itemProperties = this._DataManager.GetItemProperties();
                int count = itemProperties.Count;
                int num2 = 0;
                while (true)
                {
                    if (num2 >= count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!typeof(IList).IsAssignableFrom(itemProperties[i].PropertyType) && (string.Compare(itemProperties[i].Name, bindingMemberInfo.BindingField, true, CultureInfo.CurrentCulture) == 0))
                            {
                                return true;
                            }
                        }
                        break;
                    }
                    if (!typeof(IList).IsAssignableFrom(itemProperties[num2].PropertyType) && itemProperties[num2].Name.Equals(bindingMemberInfo.BindingField))
                    {
                        return true;
                    }
                    num2++;
                }
            }
            return false;
        }

        private object CreateVisualItem(IList parent, object item, int itemIndex, List<BindingDef> bindings)
        {
            if (!this.IsCustomCollection || !(item is ListBoxItem))
            {
                object obj2 = this._VisualTemplate.Clone();
                if (parent.Count <= itemIndex)
                {
                    parent.Add(obj2);
                }
                else
                {
                    parent.Insert(itemIndex, obj2);
                }
                this.SetVisualItemData(obj2, item, bindings, itemIndex);
                DataItemVisualEventArgs e = new DataItemVisualEventArgs(obj2, item);
                this._Parent.InvokeDataNodeCreated(e);
                return e.Visual;
            }
            if (parent.Count <= itemIndex)
            {
                parent.Add(item);
            }
            else
            {
                parent.Insert(itemIndex, item);
            }
            if (bindings.Count != 0)
            {
                this.SetVisualItemData(item, item, bindings, itemIndex);
            }
            return item;
        }

        private void CustomCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            this._Parent.BeginUpdate();
            try
            {
                if (e.Action != NotifyCollectionChangedAction.Add)
                {
                    if (e.Action == NotifyCollectionChangedAction.Remove)
                    {
                        this._Parent.ItemsCollection.RemoveAt(e.OldStartingIndex);
                    }
                    else if (e.Action == NotifyCollectionChangedAction.Replace)
                    {
                        this.SetItemCore(e.NewStartingIndex, e.NewItems[0]);
                    }
                    else if (e.Action == NotifyCollectionChangedAction.Reset)
                    {
                        this.RefreshItems();
                    }
                }
                else
                {
                    int newStartingIndex = e.NewStartingIndex;
                    foreach (object obj2 in e.NewItems)
                    {
                        this.CreateVisualItem(this._Parent.ItemsCollection, obj2, newStartingIndex, this._Bindings);
                        newStartingIndex++;
                    }
                }
            }
            finally
            {
                this._Parent.EndUpdate();
            }
        }

        private void DataManager_ItemChanged(object sender, ItemChangedEventArgs e)
        {
            if (this._Parent is Control)
            {
                Control control = (Control) this._Parent;
                if (control.InvokeRequired)
                {
                    object[] args = new object[] { sender, e };
                    control.Invoke(new ItemChangedEventHandler(this.DataManager_ItemChanged), args);
                    return;
                }
            }
            if (this._DataManager != null)
            {
                if ((e != null) && (e.Index != -1))
                {
                    this.SetItemCore(e.Index, this._DataManager.List[e.Index]);
                }
                else
                {
                    this.SetItemsCore(this._DataManager.List);
                    if (this._Parent.AllowSelection)
                    {
                        this._Parent.SelectedIndex = this._DataManager.Position;
                    }
                }
            }
        }

        private void DataManager_PositionChanged(object sender, EventArgs e)
        {
            if ((this._DataManager != null) && this._Parent.AllowSelection)
            {
                this._Parent.SelectedIndex = this._DataManager.Position;
            }
        }

        private void DataSourceDisposed(object sender, EventArgs e)
        {
            this.SetDataConnection(null, true);
        }

        private void DataSourceInitialized(object sender, EventArgs e)
        {
            this.SetDataConnection(this._DataSource, true);
        }

        internal TypeConverter GetFieldConverter(string fieldName)
        {
            if (this._Converters.ContainsKey(fieldName))
            {
                return (TypeConverter) this._Converters[fieldName];
            }
            if (this._DataManager != null)
            {
                PropertyDescriptorCollection itemProperties = this._DataManager.GetItemProperties();
                if (itemProperties != null)
                {
                    PropertyDescriptor descriptor = itemProperties.Find(fieldName, true);
                    if (descriptor != null)
                    {
                        this._Converters.Add(fieldName, descriptor.Converter);
                        return descriptor.Converter;
                    }
                }
            }
            return null;
        }

        protected virtual void OnBindingsChanged(List<BindingDef> oldValue, List<BindingDef> newValue)
        {
        }

        protected virtual void OnVisualTemplateChanged(ICloneable oldValue, ICloneable newValue)
        {
        }

        public virtual void RefreshItems()
        {
            this._Parent.ItemsCollection.Clear();
            if (this._DataManager != null)
            {
                this.SetItemsCore(this._DataManager.List);
                if (this._Parent.AllowSelection)
                {
                    this._Parent.SelectedIndex = this._DataManager.Position;
                }
            }
        }

        private void SetDataConnection(object newDataSource, bool force)
        {
            bool flag = this._DataSource != newDataSource;
            if (!this._InSetDataConnection)
            {
                try
                {
                    if (force || flag)
                    {
                        this._InSetDataConnection = true;
                        IList objA = this.DataManager?.List;
                        bool flag2 = ReferenceEquals(this.DataManager, null);
                        this.UnwireDataSource();
                        this._DataSource = newDataSource;
                        this.WireDataSource();
                        if (this._IsDataSourceInitialized && !this.IsCustomCollection)
                        {
                            CurrencyManager objB = null;
                            if ((newDataSource != null) && ((this._Parent.BindingContext != null) && (newDataSource != Convert.DBNull)))
                            {
                                string bindingPath = "";
                                if ((this._Bindings != null) && (this._Bindings.Count > 0))
                                {
                                    bindingPath = this._Bindings[0].BindingMemberInfo.BindingPath;
                                }
                                objB = (CurrencyManager) this._Parent.BindingContext[newDataSource, bindingPath];
                            }
                            if (!ReferenceEquals(this._DataManager, objB))
                            {
                                if (this._DataManager != null)
                                {
                                    this._DataManager.ItemChanged -= new ItemChangedEventHandler(this.DataManager_ItemChanged);
                                    this._DataManager.PositionChanged -= new EventHandler(this.DataManager_PositionChanged);
                                }
                                this._DataManager = objB;
                                if (this._DataManager != null)
                                {
                                    this._DataManager.ItemChanged += new ItemChangedEventHandler(this.DataManager_ItemChanged);
                                    this._DataManager.PositionChanged += new EventHandler(this.DataManager_PositionChanged);
                                }
                            }
                            if ((this._DataManager != null) && (flag && !this.ValidateDisplayMembers(this._Bindings)))
                            {
                                throw new ArgumentException("Wrong Bindings parameter", "newBindings");
                            }
                            if (((this._DataManager != null) && (flag || force)) && (flag || (force && (!ReferenceEquals(objA, this._DataManager.List) || flag2))))
                            {
                                this.DataManager_ItemChanged(this._DataManager, null);
                            }
                        }
                        this._Converters.Clear();
                    }
                }
                finally
                {
                    this._InSetDataConnection = false;
                }
            }
        }

        protected virtual void SetItemCore(int index, object value)
        {
            object visualItem = this._Parent.ItemsCollection[index];
            if (visualItem != null)
            {
                this._Parent.BeginUpdate();
                this.SetVisualItemData(visualItem, value, this._Bindings, index);
                this._Parent.EndUpdate();
            }
        }

        protected virtual void SetItemsCore(IList items)
        {
            this._Parent.BeginUpdate();
            this._Parent.ItemsCollection.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                object item = items[i];
                this.CreateVisualItem(this._Parent.ItemsCollection, item, i, this._Bindings);
            }
            this._Parent.EndUpdate();
        }

        private void SetVisualItemData(object visualItem, object item, List<BindingDef> bindings, int bindingIndex)
        {
            PropertyInfo property = visualItem.GetType().GetProperty("Tag");
            if (property != null)
            {
                property.SetValue(visualItem, new ItemBindingData(item, bindingIndex), null);
            }
            if (bindings.Count == 0)
            {
                if (visualItem is BaseItem)
                {
                    if (item is string)
                    {
                        ((BaseItem) visualItem).Text = (string) item;
                    }
                    else if (item != null)
                    {
                        ((BaseItem) visualItem).Text = item.ToString();
                    }
                }
            }
            else
            {
                foreach (BindingDef def in bindings)
                {
                    def.Update(this, visualItem, item);
                }
            }
        }

        private void UnwireDataSource()
        {
            if (this.IsCustomCollection)
            {
                ((CustomCollection<object>) this._DataSource).CollectionChanged -= new NotifyCollectionChangedEventHandler(this.CustomCollectionChanged);
            }
            else
            {
                if (this._DataSource is IComponent)
                {
                    ((IComponent) this._DataSource).Disposed -= new EventHandler(this.DataSourceDisposed);
                }
                ISupportInitializeNotification notification = this._DataSource as ISupportInitializeNotification;
                if ((notification != null) && this._IsDataSourceInitEventHooked)
                {
                    notification.Initialized -= new EventHandler(this.DataSourceInitialized);
                    this._IsDataSourceInitEventHooked = false;
                }
            }
        }

        private bool ValidateDisplayMembers(List<BindingDef> members)
        {
            bool flag;
            if ((members == null) || (members.Count == 0))
            {
                return true;
            }
            using (List<BindingDef>.Enumerator enumerator = members.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BindingDef current = enumerator.Current;
                        BindingMemberInfo bindingMemberInfo = current.BindingMemberInfo;
                        if (this.BindingMemberInfoInDataManager(current.BindingMemberInfo))
                        {
                            continue;
                        }
                        flag = false;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
            }
            return flag;
        }

        private void WireDataSource()
        {
            if (this.IsCustomCollection)
            {
                ((CustomCollection<object>) this._DataSource).CollectionChanged += new NotifyCollectionChangedEventHandler(this.CustomCollectionChanged);
                this._IsDataSourceInitialized = true;
            }
            else
            {
                if (this._DataSource is IComponent)
                {
                    ((IComponent) this._DataSource).Disposed += new EventHandler(this.DataSourceDisposed);
                }
                ISupportInitializeNotification notification = this._DataSource as ISupportInitializeNotification;
                if ((notification == null) || notification.IsInitialized)
                {
                    this._IsDataSourceInitialized = true;
                }
                else
                {
                    notification.Initialized += new EventHandler(this.DataSourceInitialized);
                    this._IsDataSourceInitEventHooked = true;
                    this._IsDataSourceInitialized = false;
                }
            }
        }

        [Category("Data"), AttributeProvider(typeof(IListSource)), Description("Indicates data source for the ComboTree."), DefaultValue((string) null), RefreshProperties(RefreshProperties.Repaint)]
        public object DataSource
        {
            get => 
                this._DataSource;
            set
            {
                if ((value != null) && (!(value is IList) && !(value is IListSource)))
                {
                    throw new ArgumentException("Data type is not supported for complex data binding");
                }
                if (this._DataSource != value)
                {
                    if (this.DesignMode)
                    {
                        this._DataSource = value;
                    }
                    else
                    {
                        this.SetDataConnection(value, true);
                    }
                }
            }
        }

        private bool DesignMode =>
            (!(this._Parent is IComponent) || (((IComponent) this._Parent).Site == null)) ? ((this._Parent is Control) && ((((Control) this._Parent).Site != null) && ((Control) this._Parent).Site.DesignMode)) : ((IComponent) this._Parent).Site.DesignMode;

        public List<BindingDef> Bindings
        {
            get => 
                this._Bindings;
            set
            {
                if (!ReferenceEquals(value, this._Bindings))
                {
                    List<BindingDef> oldValue = this._Bindings;
                    this._Bindings = value;
                    this.OnBindingsChanged(oldValue, value);
                }
            }
        }

        internal CurrencyManager DataManager =>
            this._DataManager;

        public ICloneable VisualTemplate
        {
            get => 
                this._VisualTemplate;
            set
            {
                if (!ReferenceEquals(value, this._VisualTemplate))
                {
                    ICloneable oldValue = this._VisualTemplate;
                    this._VisualTemplate = value;
                    this.OnVisualTemplateChanged(oldValue, value);
                }
            }
        }

        public bool CustomCollectionBinding
        {
            get => 
                this._CustomCollectionBinding;
            set => 
                this._CustomCollectionBinding = value;
        }

        public bool IsCustomCollection =>
            this._CustomCollectionBinding && (this._DataSource is CustomCollection<object>);
    }
}

