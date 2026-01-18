namespace FastReport.TypeEditors
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    public class BorderEditor : UITypeEditor
    {
        private IWindowsFormsEditorService meE2xyGCr0w;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            this.meE2xyGCr0w = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            Border border = Value as Border;
            return ((border == null) ? Value : Editors.EditBorder(border));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            !(context.Instance is object[]) ? UITypeEditorEditStyle.Modal : base.GetEditStyle(context);
    }
}

