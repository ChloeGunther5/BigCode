namespace FastReport.DevComponents.DotNetBar.Metro
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Globalization;

    public class ThicknessConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType);
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType);
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value);
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType);
        public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues);
        public override bool GetCreateInstanceSupported(ITypeDescriptorContext context);
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes);
        public override bool GetPropertiesSupported(ITypeDescriptorContext context);
    }
}

