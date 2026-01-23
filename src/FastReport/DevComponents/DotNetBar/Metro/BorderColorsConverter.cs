namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Drawing;
    using System.Globalization;
    using System.Reflection;

    public class BorderColorsConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => 
            (sourceType == typeof(string)) || base.CanConvertFrom(context, sourceType);

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            (destinationType == typeof(InstanceDescriptor)) || base.CanConvertTo(context, destinationType);

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            string str = value as string;
            if (string.IsNullOrEmpty(str))
            {
                return new BorderColors();
            }
            string str2 = str.Trim();
            if (str2.Length == 0)
            {
                return null;
            }
            culture ??= CultureInfo.CurrentCulture;
            string[] strArray = str2.Split(new char[] { culture.TextInfo.ListSeparator[0] });
            Color[] colorArray = new Color[strArray.Length];
            for (int i = 0; i < colorArray.Length; i++)
            {
                colorArray[i] = ColorScheme.GetColor(strArray[i]);
            }
            if (colorArray.Length == 1)
            {
                return new BorderColors(colorArray[0]);
            }
            if (colorArray.Length != 4)
            {
                throw new ArgumentException("Text Parsing Failed");
            }
            return new BorderColors(colorArray[0], colorArray[1], colorArray[2], colorArray[3]);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if (value is BorderColors)
            {
                if (destinationType == typeof(string))
                {
                    BorderColors colors = (BorderColors) value;
                    if (colors.IsEmpty)
                    {
                        return "";
                    }
                    if (colors.IsUniform)
                    {
                        return this.ToArgbString(colors.Left);
                    }
                    culture ??= CultureInfo.CurrentCulture;
                    string separator = culture.TextInfo.ListSeparator + " ";
                    string[] strArray = new string[4];
                    int num = 0;
                    strArray[num++] = this.ToArgbString(colors.Left);
                    strArray[num++] = this.ToArgbString(colors.Top);
                    strArray[num++] = this.ToArgbString(colors.Right);
                    strArray[num++] = this.ToArgbString(colors.Bottom);
                    return string.Join(separator, strArray);
                }
                if (destinationType == typeof(InstanceDescriptor))
                {
                    BorderColors colors2 = (BorderColors) value;
                    Type[] types = new Type[] { typeof(Color), typeof(Color), typeof(Color), typeof(Color) };
                    ConstructorInfo constructor = typeof(BorderColors).GetConstructor(types);
                    if (constructor != null)
                    {
                        return new InstanceDescriptor(constructor, new object[] { colors2.Left, colors2.Top, colors2.Right, colors2.Bottom });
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
            object obj2 = propertyValues["Left"];
            object obj3 = propertyValues["Top"];
            object obj4 = propertyValues["Right"];
            object obj5 = propertyValues["Bottom"];
            if ((obj2 == null) || ((obj3 == null) || ((obj4 == null) || ((obj5 == null) || (!(obj2 is Color) || (!(obj3 is Color) || (!(obj4 is Color) || !(obj5 is Color))))))))
            {
                throw new ArgumentException($"Property Value Invalid: left={obj2}, top={obj3}, right={obj4}, bottom={obj5}");
            }
            return new BorderColors((Color) obj2, (Color) obj3, (Color) obj4, (Color) obj5);
        }

        public override bool GetCreateInstanceSupported(ITypeDescriptorContext context) => 
            true;

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            string[] names = new string[] { "Left", "Top", "Right", "Bottom" };
            return TypeDescriptor.GetProperties(typeof(BorderColors), attributes).Sort(names);
        }

        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => 
            true;

        private string ToArgbString(Color color) => 
            !color.IsEmpty ? ((color.A != 0xff) ? (color.A.ToString("X2") + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2")) : (color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2"))) : "";
    }
}

