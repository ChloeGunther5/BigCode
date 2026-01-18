namespace XsaVgWABBwBs3gb2YXd
{
    using FastReport.Barcode;
    using jk9JCEWEYuQTqAPlfXM;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class adGE8kAeS62nH77VUTv : UITypeEditor
    {
        private IWindowsFormsEditorService ot123Pfni38;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.ot123Pfni38 = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            string name = (  as BarcodeBase).Name;
            ListBox control = new ListBox();
            control.Items.AddRange(fX3jFhWZvaZoFmgpUtb.xV6I6MDbacf());
            control.SelectedItem = name;
            control.BorderStyle = BorderStyle.None;
            control.Height = control.ItemHeight * control.Items.Count;
            control.Click += new EventHandler(this.zm1230q2gd8);
            this.ot123Pfni38.DropDownControl(control);
            string str2 = fX3jFhWZvaZoFmgpUtb.yHxI6ikul9Z()[control.SelectedIndex];
            return ((str2 == name) ?   : Activator.CreateInstance(fX3jFhWZvaZoFmgpUtb.LZJI6XLOV22(str2)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zm1230q2gd8(object  , EventArgs  )
        {
            this.ot123Pfni38.CloseDropDown();
        }
    }
}

