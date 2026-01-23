namespace FastReport.DevComponents.DotNetBar.Schedule
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;

    public class ColorDefConvertor : ExpandableObjectConverter
    {
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (!(destinationType == typeof(string)))
            {
                return base.ConvertTo(context, culture, value, destinationType);
            }
            ColorDef def = value as ColorDef;
            if (def != null)
            {
                ColorConverter converter = new ColorConverter();
                if (def.Colors != null)
                {
                    if (def.Colors[0] != Color.Empty)
                    {
                        return converter.ConvertToString(def.Colors[0]);
                    }
                    if ((def.Colors.Length > 1) && (def.Colors[1] != Color.Empty))
                    {
                        return converter.ConvertToString(def.Colors[1]);
                    }
                }
                if (def.Angle != 0f)
                {
                    return def.Angle.ToString();
                }
            }
            return string.Empty;
        }
    }
}

