namespace FastReport.TypeEditors
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class FillEditor : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            FillBase fill = Value as FillBase;
            return ((fill == null) ? Value : Editors.EditFill(fill));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            !(context.Instance is object[]) ? UITypeEditorEditStyle.Modal : base.GetEditStyle(context);
    }
}

