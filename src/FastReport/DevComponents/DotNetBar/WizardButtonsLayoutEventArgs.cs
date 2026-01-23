namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class WizardButtonsLayoutEventArgs : EventArgs
    {
        public Rectangle BackButtonBounds;
        public Rectangle NextButtonBounds;
        public Rectangle FinishButtonBounds;
        public Rectangle CancelButtonBounds;
        public Rectangle HelpButtonBounds;

        public WizardButtonsLayoutEventArgs();
        public WizardButtonsLayoutEventArgs(Rectangle backBounds, Rectangle nextBounds, Rectangle finishBounds, Rectangle cancelBounds, Rectangle helpBounds);
    }
}

