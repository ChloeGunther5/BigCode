namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class ConvertValueEventArgs : EventArgs
    {
        public string StringValue;
        public object TypedValue;
        public readonly string PropertyName;
        public readonly object TargetComponent;
        public bool IsConverted;
        public readonly System.ComponentModel.PropertyDescriptor PropertyDescriptor;

        public ConvertValueEventArgs(string stringValue, object typedValue, string propertyName, object targetComponent, System.ComponentModel.PropertyDescriptor descriptor);
    }
}

