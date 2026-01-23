namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Globalization;
    using System.Text;

    public class CornerRadiusConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptorContext, Type sourceType)
        {
            switch (Type.GetTypeCode(sourceType))
            {
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.String:
                    return true;
            }
            return false;
        }

        public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type destinationType) => 
            !(destinationType != typeof(InstanceDescriptor)) || !(destinationType != typeof(string));

        public override object ConvertFrom(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object source)
        {
            if (source == null)
            {
                throw base.GetConvertFromException(source);
            }
            return (!(source is string) ? new CornerRadius(Convert.ToInt32(source, cultureInfo)) : FromString((string) source, cultureInfo));
        }

        public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if (!(value is CornerRadius))
            {
                throw new ArgumentException("Unexpected parameter type", "value");
            }
            CornerRadius cr = (CornerRadius) value;
            if (destinationType == typeof(string))
            {
                return ToString(cr, cultureInfo);
            }
            if (destinationType != typeof(InstanceDescriptor))
            {
                throw new ArgumentException("Cannot convert to type " + destinationType.FullName);
            }
            Type[] types = new Type[] { typeof(int), typeof(int), typeof(int), typeof(int) };
            return new InstanceDescriptor(typeof(CornerRadius).GetConstructor(types), new object[] { cr.TopLeft, cr.TopRight, cr.BottomRight, cr.BottomLeft });
        }

        internal static CornerRadius FromString(string s, CultureInfo cultureInfo)
        {
            char[] separator = new char[] { GetNumericListSeparator(cultureInfo) };
            string[] strArray = s.Split(separator);
            int[] numArray = new int[4];
            for (int i = 0; i < strArray.Length; i++)
            {
                numArray[i] = int.Parse(strArray[i], cultureInfo);
            }
            int num3 = Math.Min(5, strArray.Length);
            if (num3 == 1)
            {
                return new CornerRadius(numArray[0]);
            }
            if (num3 != 4)
            {
                throw new FormatException("Invalid string corner radius");
            }
            return new CornerRadius(numArray[0], numArray[1], numArray[2], numArray[3]);
        }

        internal static char GetNumericListSeparator(IFormatProvider provider)
        {
            char ch = ',';
            NumberFormatInfo instance = NumberFormatInfo.GetInstance(provider);
            if ((instance.NumberDecimalSeparator.Length > 0) && (ch == instance.NumberDecimalSeparator[0]))
            {
                ch = ';';
            }
            return ch;
        }

        internal static string ToString(CornerRadius cr, CultureInfo cultureInfo)
        {
            char numericListSeparator = GetNumericListSeparator(cultureInfo);
            StringBuilder builder = new StringBuilder(0x40);
            builder.Append(cr.TopLeft.ToString(cultureInfo));
            builder.Append(numericListSeparator);
            builder.Append(cr.TopRight.ToString(cultureInfo));
            builder.Append(numericListSeparator);
            builder.Append(cr.BottomRight.ToString(cultureInfo));
            builder.Append(numericListSeparator);
            builder.Append(cr.BottomLeft.ToString(cultureInfo));
            return builder.ToString();
        }
    }
}

