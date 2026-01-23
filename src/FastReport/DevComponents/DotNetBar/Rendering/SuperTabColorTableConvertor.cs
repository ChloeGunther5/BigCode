namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;

    public class SuperTabColorTableConvertor : ExpandableObjectConverter
    {
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                SuperTabColorTable table = value as SuperTabColorTable;
                if (table != null)
                {
                    ColorConverter converter = new ColorConverter();
                    return ((table.Background.Colors == null) ? (table.InnerBorder.IsEmpty ? (table.OuterBorder.IsEmpty ? string.Empty : converter.ConvertToString(table.OuterBorder)) : converter.ConvertToString(table.InnerBorder)) : converter.ConvertToString(table.Background.Colors));
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

