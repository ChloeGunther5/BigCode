namespace FastReport.Wizards
{
    using FastReport.Design;
    using System;
    using System.Runtime.CompilerServices;

    public class BlankReportWizard : WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            designer.CreateEmptyReport();
            return true;
        }
    }
}

