namespace FastReport.DevComponents.DotNetBar.Metro.ColorTables
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Drawing;
    using System.Globalization;
    using System.Reflection;

    public class MetroColorGeneratorParametersConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => 
            (sourceType == typeof(string)) || base.CanConvertFrom(context, sourceType);

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            (destinationType == typeof(InstanceDescriptor)) || base.CanConvertTo(context, destinationType);

        private static string ColorToString(CultureInfo culture, Color color)
        {
            string[] strArray;
            if (color == Color.Empty)
            {
                return string.Empty;
            }
            if (color.IsKnownColor)
            {
                return color.Name;
            }
            if (color.IsNamedColor)
            {
                return ("'" + color.Name + "'");
            }
            culture ??= CultureInfo.CurrentCulture;
            string separator = "";
            int num = 0;
            if (color.A >= 0xff)
            {
                strArray = new string[3];
            }
            else
            {
                strArray = new string[4];
                strArray[num++] = color.A.ToString("X");
            }
            strArray[num++] = color.R.ToString("X");
            strArray[num++] = color.G.ToString("X");
            strArray[num++] = color.B.ToString("X");
            return ("#" + string.Join(separator, strArray));
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            string str = value as string;
            if (str == null)
            {
                return base.ConvertFrom(context, culture, value);
            }
            string str2 = str.Trim();
            if (str2.Length == 0)
            {
                return null;
            }
            culture ??= CultureInfo.CurrentCulture;
            string[] strArray = str2.Split(new char[] { culture.TextInfo.ListSeparator[0] });
            if (strArray.Length != 2)
            {
                throw new ArgumentException("String parsing failed due to incorrect format.");
            }
            MetroColorGeneratorParameters parameters = new MetroColorGeneratorParameters();
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(Color));
            parameters.CanvasColor = (Color) converter.ConvertFromString(context, culture, strArray[0]);
            parameters.BaseColor = (Color) converter.ConvertFromString(context, culture, strArray[1]);
            return parameters;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if (value is MetroColorGeneratorParameters)
            {
                if (destinationType == typeof(string))
                {
                    MetroColorGeneratorParameters parameters = (MetroColorGeneratorParameters) value;
                    culture ??= CultureInfo.CurrentCulture;
                    string separator = culture.TextInfo.ListSeparator + " ";
                    string[] strArray = new string[2];
                    int num = 0;
                    strArray[num++] = ColorToString(culture, parameters.CanvasColor);
                    strArray[num++] = ColorToString(culture, parameters.BaseColor);
                    return string.Join(separator, strArray);
                }
                if (destinationType == typeof(InstanceDescriptor))
                {
                    MetroColorGeneratorParameters parameters2 = (MetroColorGeneratorParameters) value;
                    Type[] types = new Type[] { typeof(Color), typeof(Color) };
                    ConstructorInfo constructor = typeof(MetroColorGeneratorParameters).GetConstructor(types);
                    if (constructor != null)
                    {
                        return new InstanceDescriptor(constructor, new object[] { parameters2.CanvasColor, parameters2.BaseColor });
                    }
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
        {
            if (propertyValues == null)
            {
                throw new ArgumentNullException("propertyValues");
            }
            object obj2 = propertyValues["CanvasColor"];
            object obj3 = propertyValues["BaseColor"];
            if ((obj2 == null) || (!(obj2 is Color) || ((obj3 == null) || !(obj3 is Color))))
            {
                throw new ArgumentException("Invalid property value entry");
            }
            return new MetroColorGeneratorParameters((Color) obj2, (Color) obj3);
        }

        public override bool GetCreateInstanceSupported(ITypeDescriptorContext context) => 
            true;

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            string[] names = new string[] { "CanvasColor", "BaseColor" };
            return TypeDescriptor.GetProperties(typeof(MetroColorGeneratorParameters), attributes).Sort(names);
        }

        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => 
            true;
    }
}

