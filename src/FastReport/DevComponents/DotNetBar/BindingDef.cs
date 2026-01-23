namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [TypeConverter(typeof(BindingDefConverer)), ToolboxItem(false), DesignTimeVisible(false)]
    public class BindingDef : INotifyPropertyChanged
    {
        private DataConvertEventHandler Format;
        private static TypeConverter stringTypeConverter;
        private string[] _PropertyPath;
        private string _PropertyName;
        private System.Windows.Forms.BindingMemberInfo _BindingMemberInfo;
        private string _DataMember;
        private bool _FormattingEnabled;
        private string _FormatString;
        private IFormatProvider _FormatInfo;
        private object _NullValue;
        private PropertyChangedEventHandler PropertyChanged;

        public event DataConvertEventHandler Format;

        [Description("Occurs when property on BindingDef object has changed.Occurs when property on BindingDef object has changed.")]
        public event PropertyChangedEventHandler PropertyChanged;

        public BindingDef();
        public BindingDef(string propertyName, string dataMember);
        private string GetDataText(ItemVisualGenerator generator, object data, string fieldName);
        private string GetDataText(ItemVisualGenerator generator, object data, string fieldName, object propertyValue);
        private object GetDataValue(ItemVisualGenerator generator, object data, string fieldName, object propertyValue);
        private object GetPropertyValue(ItemVisualGenerator generator, object data, string fieldName);
        private static bool IsCriticalException(Exception ex);
        protected virtual void OnDataMemberChanged(string oldValue, string newValue);
        protected virtual void OnFormat(DataConvertEventArgs e);
        protected virtual void OnFormatInfoChanged(IFormatProvider oldValue, IFormatProvider newValue);
        protected virtual void OnFormatStringChanged(string oldValue, string newValue);
        protected virtual void OnFormattingEnabledChanged(bool oldValue, bool newValue);
        protected virtual void OnNullValueChanged(object oldValue, object newValue);
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        protected virtual void OnPropertyNameChanged(string oldValue, string newValue);
        public void Update(object item, object data);
        public void Update(ItemVisualGenerator generator, object item, object data);

        [DefaultValue(""), Category("Data"), Description("Indicates property name binding is attached to.")]
        public string PropertyName { get; set; }

        [Browsable(false)]
        public System.Windows.Forms.BindingMemberInfo BindingMemberInfo { get; }

        [DefaultValue(""), Description("Indicates data member name which holds data that PropertyName is populated with."), Category("Data")]
        public string DataMember { get; set; }

        [Description("Indicates whether type conversion and formatting is applied to the property data."), DefaultValue(false), Category("Data")]
        public bool FormattingEnabled { get; set; }

        [Category("Data"), DefaultValue(""), Description("Indicates format specifier characters that indicate how a value is to be displayed.")]
        public string FormatString { get; set; }

        [DefaultValue((string) null), Category("Data"), Description("Indicates IFormatProvider that provides custom formatting behavior.")]
        public IFormatProvider FormatInfo { get; set; }

        [DefaultValue((string) null), Category("Data"), Description("Indicates Object to be set as the control property when the data source contains a DBNull value. "), TypeConverter(typeof(StringConverter))]
        public object NullValue { get; set; }
    }
}

