namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public abstract class PropertyValueEditor : Attribute
    {
        protected PropertyValueEditor()
        {
        }

        public abstract IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject);
    }
}

