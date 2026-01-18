namespace pAGvuHiPyJkKWotIiG
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    internal class H2bsc2UPKCunpy6DMX : UITypeEditor
    {
        private IWindowsFormsEditorService adeolhGx6B;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.adeolhGx6B = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            (( .Instance is Base) ? ( .Instance as Base).Report : (((object[])  .Instance)[0] as Base).Report).Designer.SelectedReportComponents.InvokeHyperlinkEditor();
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

