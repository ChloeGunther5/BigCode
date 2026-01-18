namespace MVS7CG6x5JCSQGycXXH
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

    internal class IhoFrW6soUkmVVRfoI8 : UITypeEditor
    {
        private IWindowsFormsEditorService ev6284U2B1m;
        private static Size U90281THfJv = new Size(0, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.ev6284U2B1m = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            if ((  == null) || ( .Instance == null))
            {
                return  ;
            }
            DataTreeView control = new DataTreeView {
                BorderStyle = BorderStyle.None,
                ShowEnabledOnly = true,
                ShowNone = true,
                ShowRelations = true,
                ShowDataSources = false,
                ShowVariables = false,
                ShowParameters = false,
                ShowTotals = false
            };
            control.CreateNodes((( .Instance is Base) ? ((Dictionary) ( .Instance as Base)) : ((Dictionary) (((object[])  .Instance)[0] as Base))).Report.Dictionary);
            control.SelectedItem = (  == null) ? "" : (  as Relation).Alias;
            control.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.GBy287oTjA4);
            if (U90281THfJv.Width > 0)
            {
                control.Size = U90281THfJv;
            }
            this.ev6284U2B1m.DropDownControl(control);
            U90281THfJv = control.Size;
            return (control.SelectedNode.Tag as Relation);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GBy287oTjA4(object  , TreeNodeMouseClickEventArgs  )
        {
            if (( .Node.Tag is Relation) || ( .Node.Tag == null))
            {
                this.ev6284U2B1m.CloseDropDown();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        public override bool IsDropDownResizable =>
            true;
    }
}

