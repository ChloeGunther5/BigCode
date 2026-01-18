namespace ErTmBFqUaSCO3JysQX0
{
    using e0WvVRGGPtMAV0yb3CW;
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class e27iKAqMuhXD4iZGoWq : UITypeEditor
    {
        private IWindowsFormsEditorService LmE2mk7gS6L;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.LmE2mk7gS6L = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            Report report = ( .Instance is Base) ? ( .Instance as Base).Report : (((object[])  .Instance)[0] as Base).Report;
            SelectedTextObjects objects = new SelectedTextObjects(report.Designer);
            objects.wEr2JgjSEe5();
            using (T5tNsOGWfUPWTEXBBG8 fupwtexbbg = new T5tNsOGWfUPWTEXBBG8(report))
            {
                fupwtexbbg.Conditions = objects.First.Highlight;
                if (fupwtexbbg.ShowDialog() == DialogResult.OK)
                {
                    objects.SetConditions(fupwtexbbg.Conditions);
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.Modal;
    }
}

