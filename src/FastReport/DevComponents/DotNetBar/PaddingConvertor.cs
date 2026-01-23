namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Globalization;

    public class PaddingConvertor : ExpandableObjectConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => 
            !(sourceType == typeof(string)) ? base.CanConvertFrom(context, sourceType) : true;

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(string)) ? base.CanConvertTo(context, destinationType) : true;

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            object obj2;
            if (!(value is string))
            {
                return base.ConvertFrom(context, culture, value);
            }
            string[] strArray = ((string) value).Split(new char[] { ',' });
            if (strArray.Length != 4)
            {
                throw new ArgumentException("Invalid value to convert.");
            }
            try
            {
                obj2 = new Padding(int.Parse(strArray[1]), int.Parse(strArray[2]), int.Parse(strArray[3]), int.Parse(strArray[0]));
            }
            catch (Exception)
            {
                throw new ArgumentException("Invalid value to convert.");
            }
            return obj2;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                Padding padding = value as Padding;
                if (padding != null)
                {
                    return $"{padding.Bottom:D}, {padding.Left:D}, {padding.Right:D}, {padding.Top:D}";
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

