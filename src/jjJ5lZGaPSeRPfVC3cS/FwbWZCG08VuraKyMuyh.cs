namespace jjJ5lZGaPSeRPfVC3cS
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

    internal class FwbWZCG08VuraKyMuyh : UITypeEditor
    {
        private IWindowsFormsEditorService aPVIcRKunLp;
        private static Size uLBIcCDeQ7v = new Size(0, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.aPVIcRKunLp = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            if ((  == null) || ( .Instance == null))
            {
                return  ;
            }
            DataTreeView control = new DataTreeView {
                BorderStyle = BorderStyle.None,
                ShowColumns = false,
                ShowEnabledOnly = true,
                ShowNone = true
            };
            control.CreateNodes((( .Instance is Base) ? ((Dictionary) ( .Instance as Base)) : ((Dictionary) (((object[])  .Instance)[0] as Base))).Report.Dictionary);
            control.SelectedItem = (  == null) ? "" : (  as DataSourceBase).xtKhMU1j9b();
            control.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.KA9Icth4rwr);
            if (uLBIcCDeQ7v.Width > 0)
            {
                control.Size = uLBIcCDeQ7v;
            }
            this.aPVIcRKunLp.DropDownControl(control);
            uLBIcCDeQ7v = control.Size;
            return (control.SelectedNode.Tag as DataSourceBase);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KA9Icth4rwr(object  , TreeNodeMouseClickEventArgs  )
        {
            if (( .Node.Tag is DataSourceBase) || ( .Node.Tag == null))
            {
                this.aPVIcRKunLp.CloseDropDown();
            }
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

