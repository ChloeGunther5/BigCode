namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;

    public class SuperTabControlBoxStateColorTableConvertor : ExpandableObjectConverter
    {
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                SuperTabControlBoxStateColorTable table = value as SuperTabControlBoxStateColorTable;
                if (table != null)
                {
                    ColorConverter converter = new ColorConverter();
                    return (table.Background.IsEmpty ? (table.Border.IsEmpty ? (table.Image.IsEmpty ? string.Empty : converter.ConvertToString(table.Image)) : converter.ConvertToString(table.Border)) : converter.ConvertToString(table.Background));
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

