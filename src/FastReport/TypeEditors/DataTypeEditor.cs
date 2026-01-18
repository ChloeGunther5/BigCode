namespace FastReport.TypeEditors
{
    using o7u1ni0rYFQIhPAyPAf;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    public class DataTypeEditor : UITypeEditor
    {
        private IWindowsFormsEditorService kii2mVudLsV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            this.kii2mVudLsV = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            ListBox control = new aMkKKt0i9opF6M9K4YL {
                BorderStyle = BorderStyle.None,
                SelectedItem = Value as Type
            };
            control.SelectedIndexChanged += new EventHandler(this.IrW2mgfD6JF);
            this.kii2mVudLsV.DropDownControl(control);
            return control.SelectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IrW2mgfD6JF(object  , EventArgs  )
        {
            this.kii2mVudLsV.CloseDropDown();
        }
    }
}

