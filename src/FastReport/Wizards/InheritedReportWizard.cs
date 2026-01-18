namespace FastReport.Wizards
{
    using FastReport.Design;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class InheritedReportWizard : WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            if (!designer.CreateEmptyReport())
            {
                return false;
            }
            OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(designer);
            Config.DesignerSettings.msJmqlWycA(designer, args);
            if (args.Cancel)
            {
                return false;
            }
            designer.Lock();
            try
            {
                designer.ActiveReport.BaseReport = args.FileName;
            }
            finally
            {
                designer.InitReport();
                designer.Unlock();
            }
            return true;
        }
    }
}

