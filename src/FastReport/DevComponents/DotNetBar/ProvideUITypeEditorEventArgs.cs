namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;

    public class ProvideUITypeEditorEventArgs : EventArgs
    {
        public readonly string PropertyName;
        public readonly System.ComponentModel.PropertyDescriptor PropertyDescriptor;
        public System.Drawing.Design.UITypeEditor UITypeEditor;
        public bool EditorSpecified;

        public ProvideUITypeEditorEventArgs(string propertyName, System.ComponentModel.PropertyDescriptor propertyDescriptor);
    }
}

