namespace LouKcxMLWRWrYwMhl4
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    internal class wiS43BpBtUhwqOnhG6 : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            string expression = (string)  ;
            Report report = ((  == null) || !( .Instance is Hyperlink)) ? null : ( .Instance as Hyperlink).Report;
            return ((report == null) ?   : Editors.EditExpression(report, expression));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

