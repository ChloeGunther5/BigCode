namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class WizardPageChangeEventArgs : EventArgs
    {
        public WizardPage NewPage;
        public WizardPage OldPage;
        public eWizardPageChangeSource PageChangeSource = eWizardPageChangeSource.NextButton;

        public WizardPageChangeEventArgs(WizardPage newPage, WizardPage oldPage, eWizardPageChangeSource pageChangeSource)
        {
            this.NewPage = newPage;
            this.OldPage = oldPage;
            this.PageChangeSource = pageChangeSource;
        }
    }
}

