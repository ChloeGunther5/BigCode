namespace FastReport.Wizards
{
    using FastReport.Design;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using V6Q2xYRocOrReouwCXW;

    public class NewDataSourceWizard : WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            if (designer.Restrictions.DontCreateData)
            {
                return false;
            }
            using (MLLWgjRDW0VQarwgnQK nqk = new MLLWgjRDW0VQarwgnQK(designer.ActiveReport))
            {
                bool flag = nqk.ShowDialog() == DialogResult.OK;
                if (flag)
                {
                    designer.SetModified(this, "EditData");
                }
                return flag;
            }
        }
    }
}

