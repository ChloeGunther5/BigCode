namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Drawing;
    using System.Globalization;
    using System.Reflection;

    public class BackgroundColorBlendConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(InstanceDescriptor)) ? base.CanConvertTo(context, destinationType) : true;

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if ((destinationType == typeof(InstanceDescriptor)) && (value is BackgroundColorBlend))
            {
                BackgroundColorBlend blend = (BackgroundColorBlend) value;
                Type[] types = null;
                MemberInfo member = null;
                object[] arguments = null;
                types = new Type[] { typeof(Color), typeof(float) };
                member = typeof(BackgroundColorBlend).GetConstructor(types);
                arguments = new object[] { blend.Color, blend.Position };
                if (member != null)
                {
                    return new InstanceDescriptor(member, arguments);
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}

