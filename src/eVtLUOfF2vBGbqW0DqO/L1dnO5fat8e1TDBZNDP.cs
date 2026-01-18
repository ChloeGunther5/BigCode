namespace eVtLUOfF2vBGbqW0DqO
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;
    using z9VDZZAagwGgXfaZqQo;

    internal class L1dnO5fat8e1TDBZNDP : UITypeEditor
    {
        private IWindowsFormsEditorService jk9ItANYX59;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.jk9ItANYX59 = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            dHJP5AA01yShvFwRpCd control = new dHJP5AA01yShvFwRpCd {
                Style = (LineStyle)  ,
                LineWidth = 2f
            };
            control.lZo2G8YMt5B(new EventHandler(this.PnkItY831e2));
            this.jk9ItANYX59.DropDownControl(control);
            return control.Style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PnkItY831e2(object  , EventArgs  )
        {
            this.jk9ItANYX59.CloseDropDown();
        }
    }
}

