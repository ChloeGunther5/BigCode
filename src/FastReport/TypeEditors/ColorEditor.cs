namespace FastReport.TypeEditors
{
    using sHZgydFFpcVFwmPoG43;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    public class ColorEditor : UITypeEditor
    {
        private IWindowsFormsEditorService UsoIlgT5lrT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object Value)
        {
            this.UsoIlgT5lrT = (IWindowsFormsEditorService) provider.GetService(typeof(IWindowsFormsEditorService));
            kDR2yCFaKftNAOhLExh control = new kDR2yCFaKftNAOhLExh {
                Color = (Value == null) ? Color.Transparent : ((Color) Value)
            };
            control.pEAIAFmZBBY(new EventHandler(this.geKIlIY13pv));
            this.UsoIlgT5lrT.DropDownControl(control);
            return control.Color;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void geKIlIY13pv(object  , EventArgs  )
        {
            this.UsoIlgT5lrT.CloseDropDown();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetPaintValueSupported(ITypeDescriptorContext context) => 
            true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void PaintValue(PaintValueEventArgs e)
        {
            if (e.Value != null)
            {
                using (Brush brush = new SolidBrush((Color) e.Value))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
            }
        }
    }
}

