namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Windows.Forms.Design;

    public sealed class ColorSchemeVSEditor : UITypeEditor
    {
        private IWindowsFormsEditorService m_EditorService;

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value);
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context);
    }
}

