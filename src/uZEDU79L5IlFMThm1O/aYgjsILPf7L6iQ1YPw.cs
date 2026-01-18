namespace uZEDU79L5IlFMThm1O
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

    internal class aYgjsILPf7L6iQ1YPw : UITypeEditor
    {
        private IWindowsFormsEditorService e8voY034Sn;
        private static Size MZAoAC4jns = new Size(0, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a8AopKRBlV(object  , TreeViewEventArgs  )
        {
            if (( .Action == TreeViewAction.ByMouse) && (( .Node.Tag is Parameter) || ( .Node.Index == 0)))
            {
                this.e8voY034Sn.CloseDropDown();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.e8voY034Sn = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            Base base2 = ( .Instance is Base) ? ( .Instance as Base) : (((object[])  .Instance)[0] as Base);
            if ((base2 == null) || (base2.Report == null))
            {
                return  ;
            }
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
            control.CreateNodes(base2.Report.Dictionary);
            control.SelectedItem = (string)  ;
            control.AfterSelect += new TreeViewEventHandler(this.a8AopKRBlV);
            if (MZAoAC4jns.Width > 0)
            {
                control.Size = MZAoAC4jns;
            }
            this.e8voY034Sn.DropDownControl(control);
            MZAoAC4jns = control.Size;
            return control.SelectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        public override bool IsDropDownResizable =>
            true;
    }
}

