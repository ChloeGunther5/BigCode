namespace FastReport.TypeEditors
{
    using nsrMUNap7vT4KGFhpf8;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    public class FlagsEditor : UITypeEditor
    {
        private IWindowsFormsEditorService k8fIIwOtiSD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            this.k8fIIwOtiSD = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            a56A5ka9aoqNyxeloeK control = new a56A5ka9aoqNyxeloeK();
            control.JILIgZB3OpZ(Value as Enum);
            this.k8fIIwOtiSD.DropDownControl(control);
            return control.LZHIIz4Rmtt();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;
    }
}

