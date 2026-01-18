namespace TOQvIPWLUElDOcJiWmh
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class t3VopmWwTAYgUtTAEVb : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            Hyperlink hyperlink = ( .Instance is Hyperlink) ? ( .Instance as Hyperlink) : (((object[])  .Instance)[0] as Hyperlink);
            if (hyperlink != null)
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = Res.Get("FileFilters,Report");
                    dialog.FileName = hyperlink.DetailReportName;
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        return dialog.FileName;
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

