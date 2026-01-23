namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class PropertyValueChangingEventArgs : EventArgs
    {
        public readonly string PropertyName;
        public readonly object NewValue;
        public bool Handled;
        public readonly System.ComponentModel.PropertyDescriptor PropertyDescriptor;
        public readonly string PropertyPath;

        public PropertyValueChangingEventArgs(string propertyName, object newValue);
        public PropertyValueChangingEventArgs(string propertyName, object newValue, System.ComponentModel.PropertyDescriptor propertyDesc, string propertyPath);
    }
}

