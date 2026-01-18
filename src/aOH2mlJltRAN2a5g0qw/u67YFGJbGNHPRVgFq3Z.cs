namespace aOH2mlJltRAN2a5g0qw
{
    using FastReport.Data;
    using ModmpPA2fBRVaYmgeGH;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class u67YFGJbGNHPRVgFq3Z : UITypeEditor
    {
        private IWindowsFormsEditorService g4MINzeweP3;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.g4MINzeweP3 = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            TableDataSource instance =  .Instance as TableDataSource;
            if (instance != null)
            {
                using (qxfwFPAfQC6OAwL3RXj xj = new qxfwFPAfQC6OAwL3RXj(instance))
                {
                    xj.VisiblePanelIndex = 2;
                    xj.gGBAUeluIe.Enabled = true;
                    if (xj.ShowDialog() == DialogResult.OK)
                    {
                        instance.Report.Designer.SetModified(null, "Change");
                    }
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

