namespace VqyODe0pvj9dvgalicY
{
    using FastReport.Dialog;
    using Is4qgmJwC7K2Kckn5Pi;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class SUB0g809ijOhrms8vfg : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            if ((  != null) && ( .Instance is GridControl))
            {
                using (mieNoKJodIagRLbhrKm km = new mieNoKJodIagRLbhrKm())
                {
                    km.Grid =  .Instance as GridControl;
                    if (km.ShowDialog() == DialogResult.OK)
                    {
                        ( .Instance as GridControl).Report.Designer.SetModified(null, "Change");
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

