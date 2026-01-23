namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Windows.Forms;

    internal class ErrorProviderWrapper : IErrorProvider
    {
        private ErrorProvider _ErrorProvider;
        private int _IconPadding;

        public ErrorProviderWrapper(ErrorProvider errorProvider)
        {
            this._ErrorProvider = errorProvider;
        }

        public ErrorProviderWrapper(ErrorProvider errorProvider, int iconPadding)
        {
            this._ErrorProvider = errorProvider;
            this._IconPadding = iconPadding;
        }

        public void ClearError(Control control)
        {
            this._ErrorProvider.SetError(control, null);
            if (this._IconPadding != 0)
            {
                this._ErrorProvider.SetIconPadding(control, 0);
            }
        }

        public void SetError(Control control, string value)
        {
            this._ErrorProvider.SetError(control, value);
            if (this._IconPadding != 0)
            {
                this._ErrorProvider.SetIconPadding(control, this._IconPadding);
            }
        }

        public int IconPadding
        {
            get => 
                this._IconPadding;
            set => 
                this._IconPadding = value;
        }
    }
}

