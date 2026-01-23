namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Globalization;
    using System.Reflection;

    public class DocumentDockContainerConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(InstanceDescriptor)) ? base.CanConvertTo(context, destinationType) : true;

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if ((destinationType == typeof(InstanceDescriptor)) && (value is DocumentDockContainer))
            {
                DocumentDockContainer container = (DocumentDockContainer) value;
                Type[] types = null;
                MemberInfo member = null;
                object[] arguments = null;
                if (container.Documents.Count == 0)
                {
                    types = new Type[0];
                    member = typeof(DocumentDockContainer).GetConstructor(types);
                    arguments = new object[0];
                }
                else
                {
                    types = new Type[] { typeof(DocumentBaseContainer[]), typeof(eOrientation) };
                    member = typeof(DocumentDockContainer).GetConstructor(types);
                    DocumentBaseContainer[] array = new DocumentBaseContainer[container.Documents.Count];
                    container.Documents.CopyTo(array);
                    arguments = new object[] { array, container.Orientation };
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

