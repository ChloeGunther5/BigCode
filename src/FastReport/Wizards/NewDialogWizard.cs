namespace FastReport.Wizards
{
    using FastReport.Design;
    using System;
    using System.Runtime.CompilerServices;

    public class NewDialogWizard : WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            if (designer.Restrictions.DontCreatePage)
            {
                return false;
            }
            designer.cmdNewDialog.Invoke();
            return true;
        }
    }
}

