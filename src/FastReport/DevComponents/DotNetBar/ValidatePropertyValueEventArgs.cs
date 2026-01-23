namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ValidatePropertyValueEventArgs : EventArgs
    {
        public bool Cancel;
        public readonly string PropertyName;
        public readonly object NewValue;
        public readonly object Target;
        public string Message;

        public ValidatePropertyValueEventArgs(string propertyName, object newValue, object target);
    }
}

