namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Windows.Forms;

    public interface IBindingSupport
    {
        void BeginUpdate();
        void EndUpdate();
        void InvokeDataNodeCreated(DataItemVisualEventArgs e);

        bool AllowSelection { get; set; }

        int SelectedIndex { get; set; }

        System.Windows.Forms.BindingContext BindingContext { get; set; }

        IList ItemsCollection { get; }
    }
}

