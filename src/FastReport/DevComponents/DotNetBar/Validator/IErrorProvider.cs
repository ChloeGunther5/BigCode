namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Windows.Forms;

    public interface IErrorProvider
    {
        void ClearError(Control control);
        void SetError(Control control, string value);
    }
}

