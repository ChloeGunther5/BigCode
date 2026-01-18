namespace FastReport.TypeEditors
{
    using FastReport;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using xJtWvGHVacoywdZNpas;

    public class ItemsEditor : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            if ((context != null) && (context.Instance != null))
            {
                using (De2NDCH5fR7apLCmakl cmakl = new De2NDCH5fR7apLCmakl())
                {
                    cmakl.kcM2pH0CQ7g(Value as IList);
                    if ((cmakl.ShowDialog() == DialogResult.OK) && (context.Instance is Base))
                    {
                        (context.Instance as Base).Report.Designer.SetModified(null, "Change");
                    }
                }
            }
            return Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.Modal;
    }
}

