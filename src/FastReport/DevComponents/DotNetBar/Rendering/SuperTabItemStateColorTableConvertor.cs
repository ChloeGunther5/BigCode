namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;

    public class SuperTabItemStateColorTableConvertor : ExpandableObjectConverter
    {
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                SuperTabItemStateColorTable table = value as SuperTabItemStateColorTable;
                if (table != null)
                {
                    ColorConverter converter = new ColorConverter();
                    return ((table.Background.Colors == null) ? (table.InnerBorder.IsEmpty ? (table.OuterBorder.IsEmpty ? (table.Text.IsEmpty ? string.Empty : converter.ConvertToString(table.Text)) : converter.ConvertToString(table.OuterBorder)) : converter.ConvertToString(table.InnerBorder)) : converter.ConvertToString(table.Background.Colors[0]));
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

