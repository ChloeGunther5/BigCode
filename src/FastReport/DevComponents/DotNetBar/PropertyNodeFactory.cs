namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;

    internal class PropertyNodeFactory
    {
        private int _ChildPropertiesIndent;
        private IPropertyElementStyleProvider _StyleProvider;

        public PropertyNodeFactory(IPropertyElementStyleProvider styleProvider);
        public Node CreateCategoryNode(string category, IPropertyGridLocalizer localizer);
        public PropertyNode CreatePropertyNode(PropertyDescriptor item, object targetComponent, IPropertyGridLocalizer localizer, PropertySettings settings, bool isMultiObject);
        public PropertyNode CreatePropertyNode(PropertyDescriptor item, object targetComponent, IPropertyGridLocalizer localizer, PropertySettingsCollection propertySettings, bool isMultiObject);

        public int ChildPropertiesIndent { get; set; }

        public IPropertyElementStyleProvider StyleProvider { get; set; }
    }
}

