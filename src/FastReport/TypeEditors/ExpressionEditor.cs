namespace FastReport.TypeEditors
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class ExpressionEditor : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            string expression = (string) Value;
            Report report = ((context == null) || !(context.Instance is Base)) ? null : (context.Instance as Base).Report;
            return ((report == null) ? Value : Editors.EditExpression(report, expression));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.Modal;
    }
}

