namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Windows.Forms.Design;

    public class ContextExMenuTypeEditor : UITypeEditor
    {
        private IWindowsFormsEditorService edSvc;

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value);
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context);
        private void SelectedChanged(object sender, EventArgs e);
    }
}

