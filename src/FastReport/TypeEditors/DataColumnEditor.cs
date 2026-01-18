namespace FastReport.TypeEditors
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

    public class DataColumnEditor : UITypeEditor
    {
        private IWindowsFormsEditorService PZW2Yuab5Ve;
        private static Size rFO2YrJvSvT = new Size(0, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            this.PZW2Yuab5Ve = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            if ((context == null) || !(context.Instance is Base))
            {
                return Value;
            }
            DataTreeView control = new DataTreeView {
                BorderStyle = BorderStyle.None,
                ShowRelations = true,
                ShowColumns = true,
                ShowEnabledOnly = true,
                ShowNone = true
            };
            control.CreateNodes((context.Instance as Base).Report.Dictionary);
            control.SelectedItem = (string) Value;
            control.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.TE12YyUpgJZ);
            if (rFO2YrJvSvT.Width > 0)
            {
                control.Size = rFO2YrJvSvT;
            }
            this.PZW2Yuab5Ve.DropDownControl(control);
            rFO2YrJvSvT = control.Size;
            return control.SelectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TE12YyUpgJZ(object  , TreeNodeMouseClickEventArgs  )
        {
            if ((( .Node.Tag is Column) && (!( .Node.Tag is DataSourceBase) && (( .Node.Tag as Column).Columns.Count == 0))) || ( .Node.Tag == null))
            {
                this.PZW2Yuab5Ve.CloseDropDown();
            }
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

