namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.ComponentModel;

    internal class MetroQatCustomizeDialog : MetroForm
    {
        private FastReport.DevComponents.DotNetBar.Ribbon.QatCustomizePanel qatCustomizePanel1;
        internal ButtonX buttonOK;
        internal ButtonX buttonCancel;
        private IContainer components;

        public MetroQatCustomizeDialog();
        protected override void Dispose(bool disposing);
        private void InitializeComponent();
        public void LoadItems(MetroShell tab);

        public FastReport.DevComponents.DotNetBar.Ribbon.QatCustomizePanel QatCustomizePanel { get; }
    }
}

