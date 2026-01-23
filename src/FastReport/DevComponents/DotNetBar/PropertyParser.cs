namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;

    internal class PropertyParser
    {
        private const string STR_Misc = "Misc.";
        private object _SelectedObject;
        private object[] _SelectedObjects;
        private System.ComponentModel.TypeConverter _Converter;
        private Attribute[] _AttributeFilter;
        private PropertyNodeFactory _PropertyNodeFactory;
        private List<string> _IgnoredProperties;
        private List<string> _IgnoredCategories;
        private IPropertyGridLocalizer _Localizer;
        private PropertySettingsCollection _PropertySettings;
        private ITypeDescriptorContext _TypeDescriptorContext;
        private static CategoryAttribute _CategoryAttribute = new CategoryAttribute();
        private ePropertyGridHelpType _HelpType;

        public PropertyParser(object selectedObject, Attribute[] attributeFilter, PropertyNodeFactory nodeFactory, List<string> ignoredProperties, List<string> ignoredCategories, IPropertyGridLocalizer localizer, PropertySettingsCollection propertySettings)
        {
            this._SelectedObject = selectedObject;
            this._AttributeFilter = attributeFilter;
            this._PropertyNodeFactory = nodeFactory;
            this._IgnoredProperties = ignoredProperties;
            this._IgnoredCategories = ignoredCategories;
            this._Localizer = localizer;
            this._PropertySettings = propertySettings;
        }

        public PropertyParser(object[] selectedObjects, Attribute[] attributeFilter, PropertyNodeFactory nodeFactory, List<string> ignoredProperties, List<string> ignoredCategories, IPropertyGridLocalizer localizer, PropertySettingsCollection propertySettings)
        {
            this._SelectedObjects = selectedObjects;
            this._AttributeFilter = attributeFilter;
            this._PropertyNodeFactory = nodeFactory;
            this._IgnoredProperties = ignoredProperties;
            this._IgnoredCategories = ignoredCategories;
            this._Localizer = localizer;
            this._PropertySettings = propertySettings;
        }

        public PropertyParser(ITypeDescriptorContext context, object selectedObject, Attribute[] attributeFilter, PropertyNodeFactory nodeFactory, List<string> ignoredProperties, List<string> ignoredCategories, IPropertyGridLocalizer localizer, PropertySettingsCollection propertySettings)
        {
            this._TypeDescriptorContext = context;
            this._SelectedObject = selectedObject;
            this._AttributeFilter = attributeFilter;
            this._PropertyNodeFactory = nodeFactory;
            this._IgnoredProperties = ignoredProperties;
            this._IgnoredCategories = ignoredCategories;
            this._Localizer = localizer;
            this._PropertySettings = propertySettings;
        }

        public PropertyParser(ITypeDescriptorContext context, object[] selectedObjects, Attribute[] attributeFilter, PropertyNodeFactory nodeFactory, List<string> ignoredProperties, List<string> ignoredCategories, IPropertyGridLocalizer localizer, PropertySettingsCollection propertySettings)
        {
            this._TypeDescriptorContext = context;
            this._SelectedObjects = selectedObjects;
            this._AttributeFilter = attributeFilter;
            this._PropertyNodeFactory = nodeFactory;
            this._IgnoredProperties = ignoredProperties;
            this._IgnoredCategories = ignoredCategories;
            this._Localizer = localizer;
            this._PropertySettings = propertySettings;
        }

        private bool ArePropertiesSame(PropertyDescriptor propDesc2, PropertyDescriptor propDesc) => 
            (propDesc2.Name == propDesc.Name) && (propDesc2.PropertyType == propDesc.PropertyType);

        private string GetCategory(PropertyDescriptor item)
        {
            string category = item.Category;
            if (!string.IsNullOrEmpty(category))
            {
                return category;
            }
            CategoryAttribute attribute = item.Attributes[_CategoryAttribute.GetType()] as CategoryAttribute;
            return (((attribute == null) || string.IsNullOrEmpty(attribute.Category)) ? "Misc." : attribute.Category);
        }

        private System.ComponentModel.TypeConverter GetConverter(object component)
        {
            if ((this._Converter != null) && (this._SelectedObject != null))
            {
                return this._Converter;
            }
            System.ComponentModel.TypeConverter converter = TypeDescriptor.GetConverter(component);
            return (!converter.GetPropertiesSupported() ? null : converter);
        }

        private PropertyDescriptorCollection GetProperties()
        {
            Attribute[] attributes = this._AttributeFilter;
            if (this._SelectedObject != null)
            {
                object component = this._SelectedObject;
                return GetProperties(this._TypeDescriptorContext, attributes, component, this.GetConverter(component));
            }
            int length = this._SelectedObjects.Length;
            List<PropertyDescriptor> list = new List<PropertyDescriptor>();
            List<PropertyDescriptorCollection> list2 = new List<PropertyDescriptorCollection>(length);
            foreach (object obj3 in this._SelectedObjects)
            {
                list2.Add(GetProperties(this._TypeDescriptorContext, attributes, obj3, this.GetConverter(obj3)));
            }
            PropertyDescriptorCollection descriptors = list2[0];
            for (int i = 0; i < descriptors.Count; i++)
            {
                PropertyDescriptor item = descriptors[i];
                if (item.Attributes[typeof(MergablePropertyAttribute)].IsDefaultAttribute())
                {
                    int num3 = 1;
                    int num4 = 1;
                    while (true)
                    {
                        if (num4 >= list2.Count)
                        {
                            if (num3 == length)
                            {
                                list.Add(item);
                            }
                            break;
                        }
                        PropertyDescriptorCollection descriptors2 = list2[num4];
                        foreach (PropertyDescriptor descriptor2 in descriptors2)
                        {
                            if (this.ArePropertiesSame(descriptor2, item) && item.Attributes[typeof(MergablePropertyAttribute)].IsDefaultAttribute())
                            {
                                num3++;
                                break;
                            }
                        }
                        num4++;
                    }
                }
            }
            return new PropertyDescriptorCollection(list.ToArray());
        }

        public static PropertyDescriptorCollection GetProperties(Attribute[] attributes, object component, System.ComponentModel.TypeConverter converter) => 
            GetProperties(null, attributes, component, converter);

        public static PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, Attribute[] attributes, object component, System.ComponentModel.TypeConverter converter)
        {
            if (component == null)
            {
                return null;
            }
            if (component is ICustomTypeDescriptor)
            {
                ICustomTypeDescriptor descriptor = (ICustomTypeDescriptor) component;
                return ((attributes == null) ? descriptor.GetProperties() : descriptor.GetProperties(attributes));
            }
            if (converter != null)
            {
                return converter.GetProperties(context, component, attributes);
            }
            component.GetType();
            return ((attributes == null) ? TypeDescriptor.GetProperties(component) : TypeDescriptor.GetProperties(component, attributes));
        }

        public static PropertyDescriptor GetProperty(string propertyName, object component, System.ComponentModel.TypeConverter converter)
        {
            PropertyDescriptor descriptor2;
            using (IEnumerator enumerator = GetProperties(null, component, converter).GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        PropertyDescriptor current = (PropertyDescriptor) enumerator.Current;
                        if (current.Name != propertyName)
                        {
                            continue;
                        }
                        descriptor2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return descriptor2;
        }

        internal static bool GetReadOnlyAttribute(PropertyDescriptor item, object instance)
        {
            bool flag = TypeDescriptor.GetAttributes(instance).Contains(InheritanceAttribute.InheritedReadOnly);
            if (TypeDescriptor.GetAttributes(instance).Contains(ReadOnlyAttribute.Yes))
            {
                bool flag1 = flag;
                flag = true;
            }
            ReadOnlyAttribute attribute = item.Attributes[typeof(ReadOnlyAttribute)] as ReadOnlyAttribute;
            if (!flag && ((attribute != null) && (attribute.IsReadOnly && !attribute.IsDefaultAttribute())))
            {
                bool flag2 = flag;
                flag = true;
            }
            return item.IsReadOnly;
        }

        internal void Parse(NodeCollection nodeCollection, ePropertySort propertySort, SuperTooltip helpTooltip)
        {
            PropertyDescriptorCollection properties = this.GetProperties();
            bool flag = this._IgnoredProperties.Count > 0;
            bool flag2 = this._IgnoredCategories.Count > 0;
            if ((propertySort != ePropertySort.Categorized) && (propertySort != ePropertySort.CategorizedAlphabetical))
            {
                foreach (PropertyDescriptor descriptor2 in properties)
                {
                    if ((descriptor2 != null) && !this._IgnoredProperties.Contains(descriptor2.Name))
                    {
                        object targetComponent = this._SelectedObject;
                        if (this._SelectedObject == null)
                        {
                            object local2 = this._SelectedObject;
                            targetComponent = this._SelectedObjects;
                        }
                        PropertyNode node = this._PropertyNodeFactory.CreatePropertyNode(descriptor2, targetComponent, this._Localizer, this._PropertySettings, this._SelectedObjects != null);
                        nodeCollection.Add(node);
                        node.OnLoaded();
                        if ((this._HelpType == ePropertyGridHelpType.SuperTooltip) && (helpTooltip != null))
                        {
                            node.SetHelpTooltip(helpTooltip);
                        }
                        node.UpdateDisplayedValue();
                    }
                }
                if (propertySort == ePropertySort.Alphabetical)
                {
                    nodeCollection.Sort();
                }
            }
            else
            {
                Dictionary<string, Node> dictionary = new Dictionary<string, Node>();
                foreach (PropertyDescriptor descriptor in properties)
                {
                    if ((descriptor != null) && (!flag || !this._IgnoredProperties.Contains(descriptor.Name)))
                    {
                        string category = this.GetCategory(descriptor);
                        PropertySettings settings = this._PropertySettings[descriptor, descriptor.Name];
                        if ((settings != null) && (settings.Category != null))
                        {
                            category = settings.Category;
                        }
                        if (!flag2 || (string.IsNullOrEmpty(category) || !this._IgnoredCategories.Contains(category)))
                        {
                            Node node = null;
                            if (!dictionary.TryGetValue(category, out node))
                            {
                                node = this._PropertyNodeFactory.CreateCategoryNode(category, this._Localizer);
                                nodeCollection.Add(node);
                                dictionary.Add(category, node);
                            }
                            object targetComponent = this._SelectedObject;
                            if (this._SelectedObject == null)
                            {
                                object local1 = this._SelectedObject;
                                targetComponent = this._SelectedObjects;
                            }
                            PropertyNode node2 = this._PropertyNodeFactory.CreatePropertyNode(descriptor, targetComponent, this._Localizer, settings, this._SelectedObjects != null);
                            node.Nodes.Add(node2);
                            node2.OnLoaded();
                            if ((this._HelpType == ePropertyGridHelpType.SuperTooltip) && (helpTooltip != null))
                            {
                                node2.SetHelpTooltip(helpTooltip);
                            }
                            node2.UpdateDisplayedValue();
                        }
                    }
                }
                if (propertySort == ePropertySort.CategorizedAlphabetical)
                {
                    foreach (Node node3 in dictionary.Values)
                    {
                        node3.Nodes.Sort();
                    }
                    nodeCollection.Sort();
                }
            }
        }

        public ePropertyGridHelpType HelpType
        {
            get => 
                this._HelpType;
            set => 
                this._HelpType = value;
        }

        public System.ComponentModel.TypeConverter TypeConverter
        {
            get => 
                this._Converter;
            set => 
                this._Converter = value;
        }
    }
}

