namespace huTdSGGqEXXJfaZmocs
{
    using FastReport;
    using hZKjbK601L6aYC7SOP1;
    using S8o6Unx5fnSkGSAba4w;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class u0lyGGGANkOORwOeXmC : UITypeEditor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            Report report = ( .Instance is Base) ? ( .Instance as Base).Report : (((object[])  .Instance)[0] as Base).Report;
            r5coR66qRaposbevNCQ vncq = new r5coR66qRaposbevNCQ(report.Designer);
            vncq.Bdi25NliMpH();
            using (wGEqpPxmAghDutr63FL dutrfl = new wGEqpPxmAghDutr63FL())
            {
                dutrfl.QV7Nr0mmWZ(vncq.First);
                if (dutrfl.ShowDialog() == DialogResult.OK)
                {
                    vncq.RYl25v5IXxj(dutrfl.Formats);
                    report.Designer.SetModified(null, "Change");
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

