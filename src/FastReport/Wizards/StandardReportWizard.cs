namespace FastReport.Wizards
{
    using FastReport.Design;
    using IxOSsBVYo80aEW7wF9;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class StandardReportWizard : WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            if (!designer.CreateEmptyReport())
            {
                return false;
            }
            using (LVyPO75KxJXVEpFo03 fo = new LVyPO75KxJXVEpFo03())
            {
                fo.InitWizard(designer.ActiveReport);
                return (fo.ShowDialog() == DialogResult.OK);
            }
        }
    }
}

