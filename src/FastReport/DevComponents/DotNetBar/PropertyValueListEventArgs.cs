namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    public class PropertyValueListEventArgs : EventArgs
    {
        public readonly string PropertyName;
        public readonly object TargetComponent;
        public bool IsListValid;
        public List<string> ValueList;
        public readonly System.ComponentModel.PropertyDescriptor PropertyDescriptor;

        public PropertyValueListEventArgs(string propertyName, object targetComponent, System.ComponentModel.PropertyDescriptor descriptor);
    }
}

