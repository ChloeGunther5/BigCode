namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class QatCustomizeDialogEventArgs : EventArgs
    {
        public bool Cancel;
        public Form Dialog;

        public QatCustomizeDialogEventArgs(Form dialog)
        {
            this.Dialog = dialog;
        }
    }
}

