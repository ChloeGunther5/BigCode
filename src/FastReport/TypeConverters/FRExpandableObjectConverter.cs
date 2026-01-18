namespace FastReport.TypeConverters
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class FRExpandableObjectConverter : TypeConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(string)) ? base.CanConvertTo(context, destinationType) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) => 
            ((value == null) || !(destinationType == typeof(string))) ? null : ("(" + value.GetType().Name + ")");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) => 
            TypeDescriptor.GetProperties(value, attributes);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => 
            true;
    }
}

