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

    public class PageComponentRefEditor : UITypeEditor
    {
        private IWindowsFormsEditorService hKq2oKJhMOn;
        private static Size FVG2oabdePv = new Size();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            if ((context == null) || (context.Instance == null))
            {
                return Value;
            }
            this.hKq2oKJhMOn = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            LE8sJCy4oETbS1xhfnf control = new LE8sJCy4oETbS1xhfnf();
            control.JHlgSSrOOwu((context.Instance as ComponentBase).Page, context.PropertyDescriptor.PropertyType, null);
            if (Value != null)
            {
                control.SelectedIndex = control.Items.IndexOf(Value);
            }
            control.Click += new EventHandler(this.fSu2oq6OKPp);
            if (FVG2oabdePv.Width > 0)
            {
                control.Size = FVG2oabdePv;
            }
            this.hKq2oKJhMOn.DropDownControl(control);
            FVG2oabdePv = control.Size;
            return control.YPugS7aGjkr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fSu2oq6OKPp(object  , EventArgs  )
        {
            this.hKq2oKJhMOn.CloseDropDown();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;

        public override bool IsDropDownResizable =>
            true;
    }
}

