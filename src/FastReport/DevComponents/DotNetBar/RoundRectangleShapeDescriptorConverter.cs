namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Globalization;
    using System.Reflection;

    public class RoundRectangleShapeDescriptorConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(InstanceDescriptor)) ? base.CanConvertTo(context, destinationType) : true;

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if ((destinationType == typeof(InstanceDescriptor)) && (value is RoundRectangleShapeDescriptor))
            {
                RoundRectangleShapeDescriptor descriptor = (RoundRectangleShapeDescriptor) value;
                Type[] types = null;
                MemberInfo member = null;
                object[] arguments = null;
                if (descriptor.IsEmpty)
                {
                    types = new Type[0];
                    member = typeof(RoundRectangleShapeDescriptor).GetConstructor(types);
                    arguments = new object[0];
                }
                else if (descriptor.IsUniform)
                {
                    types = new Type[] { typeof(int) };
                    member = typeof(RoundRectangleShapeDescriptor).GetConstructor(types);
                    arguments = new object[] { descriptor.TopLeft };
                }
                else
                {
                    types = new Type[] { typeof(int), typeof(int), typeof(int), typeof(int) };
                    member = typeof(RoundRectangleShapeDescriptor).GetConstructor(types);
                    arguments = new object[] { descriptor.TopLeft, descriptor.TopRight, descriptor.BottomLeft, descriptor.BottomRight };
                }
                if (member != null)
                {
                    return new InstanceDescriptor(member, arguments);
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

