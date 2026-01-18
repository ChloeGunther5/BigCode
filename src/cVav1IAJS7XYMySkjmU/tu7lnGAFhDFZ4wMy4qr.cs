namespace cVav1IAJS7XYMySkjmU
{
    using FastReport;
    using RUBZS80LQJG8GPdJ4g9;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class tu7lnGAFhDFZ4wMy4qr : UITypeEditor
    {
        private IWindowsFormsEditorService S5s2G1XmLvs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.S5s2G1XmLvs = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            Watermark watermark =   as Watermark;
            using (KrcFSW0wJoTlv5Idbmd idbmd = new KrcFSW0wJoTlv5Idbmd())
            {
                idbmd.Watermark = watermark;
                idbmd.jv72QrqiJ4Z();
                if (idbmd.ShowDialog() == DialogResult.OK)
                {
                    watermark = idbmd.Watermark;
                }
            }
            return watermark;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

