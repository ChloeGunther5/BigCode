namespace yMFovyJjiFL2ynEsNfy
{
    using FastReport;
    using KA3HbXykSNmW3hfLLLx;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    internal class ljSjeaJ3VRDhm3bRy7q : UITypeEditor
    {
        private IWindowsFormsEditorService fZxINcphXRd;
        private static Size WJ5INJvVOLa = new Size();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            if ((  == null) || ( .Instance == null))
            {
                return  ;
            }
            this.fZxINcphXRd = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            SubreportObject instance =  .Instance as SubreportObject;
            LE8sJCy4oETbS1xhfnf control = new LE8sJCy4oETbS1xhfnf();
            control.JHlgSSrOOwu(instance.Report,  .PropertyDescriptor.PropertyType, null);
            control.Items.RemoveAt(0);
            for (SubreportObject obj3 = instance; obj3 != null; obj3 = (obj3.Page as ReportPage).Subreport)
            {
                if (control.Items.Contains(obj3.Page))
                {
                    control.Items.Remove(obj3.Page);
                }
            }
            if (  != null)
            {
                control.SelectedIndex = control.Items.IndexOf( );
            }
            control.Click += new EventHandler(this.tqVINr6eOPi);
            if (WJ5INJvVOLa.Width > 0)
            {
                control.Size = WJ5INJvVOLa;
            }
            this.fZxINcphXRd.DropDownControl(control);
            WJ5INJvVOLa = control.Size;
            ReportPage page = control.YPugS7aGjkr() as ReportPage;
            return instance.ReportPage;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tqVINr6eOPi(object  , EventArgs  )
        {
            this.fZxINcphXRd.CloseDropDown();
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

