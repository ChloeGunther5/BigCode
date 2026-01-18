namespace AXuToOW7MG1Ey9IsDRT
{
    using FastReport;
    using PNck4IdKcFFvWZGDgxE;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class LPMVbGWTGHvNwLS64eQ : UITypeEditor
    {
        private IWindowsFormsEditorService AfHIfcLxHfR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            if ((  == null) || ( .Instance == null))
            {
                return  ;
            }
            this.AfHIfcLxHfR = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            hyU53LdE13XCkjob3hf control = new hyU53LdE13XCkjob3hf {
                BorderStyle = BorderStyle.None,
                Styles = (( .Instance is Base) ? ((StyleCollection) ( .Instance as Base)) : ((StyleCollection) (((object[])  .Instance)[0] as Base))).Report.Styles,
                Style = (string)  
            };
            control.PL2FpXLI7P(new EventHandler(this.tcJIfrd0Ip6));
            control.Height = ((control.Items.Count < 8) ? control.Items.Count : 8) * control.ItemHeight;
            this.AfHIfcLxHfR.DropDownControl(control);
            return control.Style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tcJIfrd0Ip6(object  , EventArgs  )
        {
            this.AfHIfcLxHfR.CloseDropDown();
        }
    }
}

