namespace lhhSrIGTfLqLKnc1xIf
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class i339AjGyMXfqlZGOKAG : UITypeEditor
    {
        private IWindowsFormsEditorService IJnIzigKSBN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.IJnIzigKSBN = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Images");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    return Image.FromFile(dialog.FileName);
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

