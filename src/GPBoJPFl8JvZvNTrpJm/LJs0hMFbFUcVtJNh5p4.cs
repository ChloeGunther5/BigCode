namespace GPBoJPFl8JvZvNTrpJm
{
    using FastReport.Map;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class LJs0hMFbFUcVtJNh5p4 : UITypeEditor
    {
        private IWindowsFormsEditorService DxPInYCBAwO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BX1InpKgXDp(object  , EventArgs  )
        {
            this.DxPInYCBAwO.CloseDropDown();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.DxPInYCBAwO = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            MapLayer instance = null;
            if ((  != null) && ( .Instance is MapLayer))
            {
                instance =  .Instance as MapLayer;
            }
            if (instance != null)
            {
                string[] items = instance.n952TmOMMB9().ToArray();
                ListBox control = new ListBox();
                control.Items.AddRange(items);
                control.SelectedItem =  ;
                control.BorderStyle = BorderStyle.None;
                control.Height = control.ItemHeight * control.Items.Count;
                control.Click += new EventHandler(this.BX1InpKgXDp);
                this.DxPInYCBAwO.DropDownControl(control);
                if ((control.SelectedIndex >= 0) && (control.SelectedIndex < items.Length))
                {
                    return items[control.SelectedIndex];
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;
    }
}

