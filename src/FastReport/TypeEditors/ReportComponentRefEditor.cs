namespace FastReport.TypeEditors
{
    using FastReport;
    using KA3HbXykSNmW3hfLLLx;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    public class ReportComponentRefEditor : UITypeEditor
    {
        private IWindowsFormsEditorService VF1IEVv8XXS;
        private static Size OsqIEo0Uv04 = new Size();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            if ((context == null) || (context.Instance == null))
            {
                return Value;
            }
            this.VF1IEVv8XXS = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            LE8sJCy4oETbS1xhfnf control = new LE8sJCy4oETbS1xhfnf();
            control.JHlgSSrOOwu((context.Instance as ComponentBase).Report, context.PropertyDescriptor.PropertyType, null);
            if (Value != null)
            {
                control.SelectedIndex = control.Items.IndexOf(Value);
            }
            control.Click += new EventHandler(this.tdHIEgucVNn);
            if (OsqIEo0Uv04.Width > 0)
            {
                control.Size = OsqIEo0Uv04;
            }
            this.VF1IEVv8XXS.DropDownControl(control);
            OsqIEo0Uv04 = control.Size;
            return control.YPugS7aGjkr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tdHIEgucVNn(object  , EventArgs  )
        {
            this.VF1IEVv8XXS.CloseDropDown();
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

