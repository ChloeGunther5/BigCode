namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Threading;

    [ToolboxItem(false)]
    public class PropertySettings : Component, INotifyPropertyChanged
    {
        private ConvertValueEventHandler ConvertPropertyValueToString;
        private ConvertValueEventHandler ConvertFromStringToPropertyValue;
        private PropertyValueListEventHandler ProvidePropertyValueList;
        private ElementStyle _ReadOnlyStyle;
        private bool _ReadOnly;
        private SuperTooltipInfo _ReadOnlyTooltip;
        private SuperTooltipInfo _Tooltip;
        private System.Drawing.Image _Image;
        private eCellPartAlignment _ImageAlignment;
        private string _Category;
        private string _DisplayName;
        private string _PropertyName;
        private System.ComponentModel.PropertyDescriptor _PropertyDescriptor;
        private ElementStyle _Style;
        private System.Drawing.Design.UITypeEditor _UITypeEditor;
        private PropertyValueEditor _ValueEditor;
        private bool _Visible;
        private ePropertyNodeType _PropertyNodeType;
        private string _Description;
        private System.ComponentModel.TypeConverter _TypeConverter;
        internal static string NamePropertyName = "PropertyName";
        internal static string NamePropertyDescriptor = "PropertyDescriptor";
        internal static string NameVisible = "Visible";
        private PropertyChangedEventHandler PropertyChanged;

        [Description("Occurs when text entered by user is being converted to typed property value to be assigned to the property.")]
        public event ConvertValueEventHandler ConvertFromStringToPropertyValue
        {
            add
            {
                ConvertValueEventHandler convertFromStringToPropertyValue = this.ConvertFromStringToPropertyValue;
                while (true)
                {
                    ConvertValueEventHandler comparand = convertFromStringToPropertyValue;
                    ConvertValueEventHandler handler3 = comparand + value;
                    convertFromStringToPropertyValue = Interlocked.CompareExchange<ConvertValueEventHandler>(ref this.ConvertFromStringToPropertyValue, handler3, comparand);
                    if (ReferenceEquals(convertFromStringToPropertyValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ConvertValueEventHandler convertFromStringToPropertyValue = this.ConvertFromStringToPropertyValue;
                while (true)
                {
                    ConvertValueEventHandler comparand = convertFromStringToPropertyValue;
                    ConvertValueEventHandler handler3 = comparand - value;
                    convertFromStringToPropertyValue = Interlocked.CompareExchange<ConvertValueEventHandler>(ref this.ConvertFromStringToPropertyValue, handler3, comparand);
                    if (ReferenceEquals(convertFromStringToPropertyValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when property value is being converted to text representation for display.")]
        public event ConvertValueEventHandler ConvertPropertyValueToString
        {
            add
            {
                ConvertValueEventHandler convertPropertyValueToString = this.ConvertPropertyValueToString;
                while (true)
                {
                    ConvertValueEventHandler comparand = convertPropertyValueToString;
                    ConvertValueEventHandler handler3 = comparand + value;
                    convertPropertyValueToString = Interlocked.CompareExchange<ConvertValueEventHandler>(ref this.ConvertPropertyValueToString, handler3, comparand);
                    if (ReferenceEquals(convertPropertyValueToString, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ConvertValueEventHandler convertPropertyValueToString = this.ConvertPropertyValueToString;
                while (true)
                {
                    ConvertValueEventHandler comparand = convertPropertyValueToString;
                    ConvertValueEventHandler handler3 = comparand - value;
                    convertPropertyValueToString = Interlocked.CompareExchange<ConvertValueEventHandler>(ref this.ConvertPropertyValueToString, handler3, comparand);
                    if (ReferenceEquals(convertPropertyValueToString, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand + value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand - value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when property looks for the list of valid values for the property to show on either drop-down or use in auto-complete list.")]
        public event PropertyValueListEventHandler ProvidePropertyValueList
        {
            add
            {
                PropertyValueListEventHandler providePropertyValueList = this.ProvidePropertyValueList;
                while (true)
                {
                    PropertyValueListEventHandler comparand = providePropertyValueList;
                    PropertyValueListEventHandler handler3 = comparand + value;
                    providePropertyValueList = Interlocked.CompareExchange<PropertyValueListEventHandler>(ref this.ProvidePropertyValueList, handler3, comparand);
                    if (ReferenceEquals(providePropertyValueList, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                PropertyValueListEventHandler providePropertyValueList = this.ProvidePropertyValueList;
                while (true)
                {
                    PropertyValueListEventHandler comparand = providePropertyValueList;
                    PropertyValueListEventHandler handler3 = comparand - value;
                    providePropertyValueList = Interlocked.CompareExchange<PropertyValueListEventHandler>(ref this.ProvidePropertyValueList, handler3, comparand);
                    if (ReferenceEquals(providePropertyValueList, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PropertySettings()
        {
            this._PropertyName = "";
            this._Visible = true;
        }

        public PropertySettings(System.ComponentModel.PropertyDescriptor propertyDescriptor)
        {
            this._PropertyName = "";
            this._Visible = true;
            this._PropertyDescriptor = propertyDescriptor;
        }

        public PropertySettings(string propertyName)
        {
            this._PropertyName = "";
            this._Visible = true;
            this._PropertyName = propertyName;
        }

        protected override void Dispose(bool disposing)
        {
            if (BarUtilities.DisposeItemImages && !base.DesignMode)
            {
                BarUtilities.DisposeImage(ref this._Image);
            }
            base.Dispose(disposing);
        }

        internal void InvokeConvertFromStringToPropertyValue(ConvertValueEventArgs e)
        {
            this.OnConvertFromStringToPropertyValue(e);
        }

        internal void InvokeConvertPropertyValueToString(ConvertValueEventArgs e)
        {
            this.OnConvertPropertyValueToString(e);
        }

        internal void InvokeProvidePropertyValueList(PropertyValueListEventArgs e)
        {
            this.OnProvidePropertyValueList(e);
        }

        private void OnCategoryChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Category"));
        }

        protected virtual void OnConvertFromStringToPropertyValue(ConvertValueEventArgs e)
        {
            ConvertValueEventHandler convertFromStringToPropertyValue = this.ConvertFromStringToPropertyValue;
            if (convertFromStringToPropertyValue != null)
            {
                convertFromStringToPropertyValue(this, e);
            }
        }

        protected virtual void OnConvertPropertyValueToString(ConvertValueEventArgs e)
        {
            ConvertValueEventHandler convertPropertyValueToString = this.ConvertPropertyValueToString;
            if (convertPropertyValueToString != null)
            {
                convertPropertyValueToString(this, e);
            }
        }

        private void OnDescriptionChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Description"));
        }

        private void OnDisplayNameChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("DisplayName"));
        }

        private void OnImageAlignmentChanged(eCellPartAlignment oldValue, eCellPartAlignment newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ImageAlignment"));
        }

        private void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Image"));
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
            if (propertyChanged != null)
            {
                propertyChanged(this, e);
            }
        }

        private void OnPropertyDescriptorChanged()
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("PropertyDescriptor"));
        }

        private void OnPropertyNameChanged()
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("PropertyName"));
        }

        private void OnPropertyNodeTypeChanged(ePropertyNodeType oldValue, ePropertyNodeType newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("PropertyNodeType"));
        }

        protected virtual void OnProvidePropertyValueList(PropertyValueListEventArgs e)
        {
            PropertyValueListEventHandler providePropertyValueList = this.ProvidePropertyValueList;
            if (providePropertyValueList != null)
            {
                providePropertyValueList(this, e);
            }
        }

        private void OnReadOnlyChanged(bool oldValue, bool newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ReadOnly"));
        }

        private void OnReadOnlyTooltipChanged(SuperTooltipInfo oldValue, SuperTooltipInfo newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ReadOnlyTooltip"));
        }

        private void OnTooltipChanged(SuperTooltipInfo oldValue, SuperTooltipInfo newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Tooltip"));
        }

        protected virtual void OnTypeConverterChanged(System.ComponentModel.TypeConverter oldValue, System.ComponentModel.TypeConverter newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("TypeConverter"));
        }

        private void OnUITypeEditorChanged(System.Drawing.Design.UITypeEditor oldValue, System.Drawing.Design.UITypeEditor newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("UITypeEditor"));
        }

        private void OnValueEditorChanged(PropertyValueEditor oldValue, PropertyValueEditor newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ValueEditor"));
        }

        private void OnVisibleChanged(bool oldValue, bool newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Visible"));
        }

        private void ReadOnlyStyleChanged(object sender, EventArgs e)
        {
        }

        private void StyleChanged(object sender, EventArgs e)
        {
        }

        [Description("Indicates read-only property style."), DefaultValue((string) null)]
        public ElementStyle ReadOnlyStyle
        {
            get => 
                this._ReadOnlyStyle;
            set
            {
                if (!ReferenceEquals(this._ReadOnlyStyle, value))
                {
                    if (this._ReadOnlyStyle != null)
                    {
                        this._ReadOnlyStyle.StyleChanged -= new EventHandler(this.ReadOnlyStyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.ReadOnlyStyleChanged);
                    }
                    this._ReadOnlyStyle = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("ReadOnlyStyle"));
                }
            }
        }

        [Description("Indicates whether property is in read-only state."), DefaultValue(false), Category("Behavior")]
        public bool ReadOnly
        {
            get => 
                this._ReadOnly;
            set
            {
                if (value != this._ReadOnly)
                {
                    bool oldValue = this._ReadOnly;
                    this._ReadOnly = value;
                    this.OnReadOnlyChanged(oldValue, value);
                }
            }
        }

        [Category("Behavior"), DefaultValue((string) null), Description("Indicates SuperTooltip that is displayed when property is in read-only state (ReadOnly=true)")]
        public SuperTooltipInfo ReadOnlyTooltip
        {
            get => 
                this._ReadOnlyTooltip;
            set
            {
                if (!ReferenceEquals(value, this._ReadOnlyTooltip))
                {
                    SuperTooltipInfo oldValue = this._ReadOnlyTooltip;
                    this._ReadOnlyTooltip = value;
                    this.OnReadOnlyTooltipChanged(oldValue, value);
                }
            }
        }

        internal bool HasConvertPropertyValueToStringHandler =>
            !ReferenceEquals(this.ConvertPropertyValueToString, null);

        internal bool HasConvertFromStringToPropertyValueHandler =>
            !ReferenceEquals(this.ConvertFromStringToPropertyValue, null);

        internal bool HasProvidePropertyValueListHandler =>
            !ReferenceEquals(this.ProvidePropertyValueList, null);

        [Localizable(true), Description("Indicates SuperTooltip that is assigned to the property."), DefaultValue((string) null), Category("Appearance")]
        public SuperTooltipInfo Tooltip
        {
            get => 
                this._Tooltip;
            set
            {
                if (!ReferenceEquals(value, this._Tooltip))
                {
                    SuperTooltipInfo oldValue = this._Tooltip;
                    this._Tooltip = value;
                    this.OnTooltipChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates image that is displayed next to the property name in the grid."), Localizable(true), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(value, this._Image))
                {
                    System.Drawing.Image oldValue = this._Image;
                    this._Image = value;
                    this.OnImageChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates image alignment in relation to the property name inside of the grid cell."), DefaultValue(0)]
        public eCellPartAlignment ImageAlignment
        {
            get => 
                this._ImageAlignment;
            set
            {
                if (value != this._ImageAlignment)
                {
                    eCellPartAlignment oldValue = this._ImageAlignment;
                    this._ImageAlignment = value;
                    this.OnImageAlignmentChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Category("Appearance"), Localizable(true), Description("Indicates custom category node will be placed in instead of category specified by Category attribute.")]
        public string Category
        {
            get => 
                this._Category;
            set
            {
                if (value != this._Category)
                {
                    string oldValue = this._Category;
                    this._Category = value;
                    this.OnCategoryChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Description("Indicates custom property name that is displayed in the grid instead of the real property name."), Category("Appearance"), Localizable(true)]
        public string DisplayName
        {
            get => 
                this._DisplayName;
            set
            {
                if (value != this._DisplayName)
                {
                    string oldValue = this._DisplayName;
                    this._DisplayName = value;
                    this.OnDisplayNameChanged(oldValue, value);
                }
            }
        }

        [DefaultValue("Indicates the name of the properties that settings are applied to.")]
        public string PropertyName
        {
            get => 
                (this._PropertyDescriptor == null) ? this._PropertyName : this._PropertyDescriptor.Name;
            set
            {
                if (this._PropertyName != value)
                {
                    this._PropertyName = value;
                    this.OnPropertyNameChanged();
                }
            }
        }

        [DefaultValue((string) null), Description("Indicates property descriptor that identifies the property that uses these settings.")]
        public System.ComponentModel.PropertyDescriptor PropertyDescriptor
        {
            get => 
                this._PropertyDescriptor;
            set
            {
                if (!ReferenceEquals(this._PropertyDescriptor, value))
                {
                    this._PropertyDescriptor = value;
                    this.OnPropertyDescriptorChanged();
                }
            }
        }

        [Description("Indicates default property style."), DefaultValue((string) null)]
        public ElementStyle Style
        {
            get => 
                this._Style;
            set
            {
                if (!ReferenceEquals(this._Style, value))
                {
                    if (this._Style != null)
                    {
                        this._Style.StyleChanged -= new EventHandler(this.StyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.StyleChanged);
                    }
                    this._Style = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("Style"));
                }
            }
        }

        [DefaultValue((string) null), Browsable(false), Category("Behavior")]
        public System.Drawing.Design.UITypeEditor UITypeEditor
        {
            get => 
                this._UITypeEditor;
            set
            {
                if (!ReferenceEquals(value, this._UITypeEditor))
                {
                    System.Drawing.Design.UITypeEditor oldValue = this._UITypeEditor;
                    this._UITypeEditor = value;
                    this.OnUITypeEditorChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), DefaultValue((string) null)]
        public PropertyValueEditor ValueEditor
        {
            get => 
                this._ValueEditor;
            set
            {
                if (!ReferenceEquals(value, this._ValueEditor))
                {
                    PropertyValueEditor oldValue = this._ValueEditor;
                    this._ValueEditor = value;
                    this.OnValueEditorChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates whether node is visible in property grid."), DefaultValue(true)]
        public bool Visible
        {
            get => 
                this._Visible;
            set
            {
                if (value != this._Visible)
                {
                    bool oldValue = this._Visible;
                    this._Visible = value;
                    this.OnVisibleChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates property node type that is used to edit this property value."), DefaultValue(0)]
        public ePropertyNodeType PropertyNodeType
        {
            get => 
                this._PropertyNodeType;
            set
            {
                if (value != this._PropertyNodeType)
                {
                    ePropertyNodeType oldValue = this._PropertyNodeType;
                    this._PropertyNodeType = value;
                    this.OnPropertyNodeTypeChanged(oldValue, value);
                }
            }
        }

        [Localizable(true), Description("Indicates property description that overrides description specified on property through DescriptionAttribute. "), DefaultValue((string) null)]
        public string Description
        {
            get => 
                this._Description;
            set
            {
                if (value != this._Description)
                {
                    string oldValue = this._Description;
                    this._Description = value;
                    this.OnDescriptionChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Browsable(false)]
        public System.ComponentModel.TypeConverter TypeConverter
        {
            get => 
                this._TypeConverter;
            set
            {
                if (!ReferenceEquals(value, this._TypeConverter))
                {
                    System.ComponentModel.TypeConverter oldValue = this._TypeConverter;
                    this._TypeConverter = value;
                    this.OnTypeConverterChanged(oldValue, value);
                }
            }
        }
    }
}

