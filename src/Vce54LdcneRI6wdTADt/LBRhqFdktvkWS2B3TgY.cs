namespace Vce54LdcneRI6wdTADt
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class LBRhqFdktvkWS2B3TgY : UITypeEditor
    {
        private IWindowsFormsEditorService enmKeRmkQw;
        private static Size TI4KbgNpMC = new Size(0, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.enmKeRmkQw = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            Hyperlink hyperlink = ( .Instance is Hyperlink) ? ( .Instance as Hyperlink) : (((object[])  .Instance)[0] as Hyperlink);
            if ((hyperlink == null) || ((hyperlink.Kind != HyperlinkKind.DetailReport) && (hyperlink.Kind != HyperlinkKind.DetailPage)))
            {
                return  ;
            }
            Report report = null;
            bool flag = (hyperlink.Kind == HyperlinkKind.DetailReport) && !string.IsNullOrEmpty(hyperlink.DetailReportName);
            report = !flag ? hyperlink.Report : hyperlink.piZ2LQ14vRs(false);
            DataTreeView control = new DataTreeView {
                BorderStyle = BorderStyle.None,
                ShowDataSources = false,
                ShowRelations = false,
                ShowColumns = false,
                ShowNone = true,
                ShowVariables = false,
                ShowParameters = true,
                ShowTotals = false
            };
            control.CreateNodes(report.Dictionary);
            control.SelectedItem = (string)  ;
            control.AfterSelect += new TreeViewEventHandler(this.jptKWRuBEM);
            if (TI4KbgNpMC.Width > 0)
            {
                control.Size = TI4KbgNpMC;
            }
            this.enmKeRmkQw.DropDownControl(control);
            if (flag)
            {
                report.Dispose();
            }
            TI4KbgNpMC = control.Size;
            return control.SelectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jptKWRuBEM(object  , TreeViewEventArgs  )
        {
            if (( .Action == TreeViewAction.ByMouse) && (( .Node.Tag is Parameter) || ( .Node.Index == 0)))
            {
                this.enmKeRmkQw.CloseDropDown();
            }
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

