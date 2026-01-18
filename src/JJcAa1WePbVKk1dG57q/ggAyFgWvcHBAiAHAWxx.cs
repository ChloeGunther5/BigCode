namespace JJcAa1WePbVKk1dG57q
{
    using aWoxVIy6gay3mT4ghC;
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;
    using t2vxSIWhARZMqjrjPk;
    using xjD4BZ7Ds7rQo4lPj1;

    internal class ggAyFgWvcHBAiAHAWxx : UITypeEditor
    {
        private IWindowsFormsEditorService xOPIfzSG2nu;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.xOPIfzSG2nu = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            Border instance = null;
            if (  != null)
            {
                if ( .Instance is Border)
                {
                    instance =  .Instance as Border;
                }
                else if ( .Instance is object[])
                {
                    instance = ((object[])  .Instance)[0] as Border;
                }
            }
            if (instance == null)
            {
                return  ;
            }
            II3v5KT9RSZ6PW6pfg control = new II3v5KT9RSZ6PW6pfg {
                Border = instance
            };
            control.rHMVvSVwbT(new KXOLJLGD7uh04H1f84(this.lk4IfJv0KmG));
            this.xOPIfzSG2nu.DropDownControl(control);
            return instance.Lines;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lk4IfJv0KmG(object  , KOMQMsREOgHxBYr90X  )
        {
            if ( .qq6V4bY2mO)
            {
                 .Xp5VSDMQp8.Lines |=  .WBIV7GpQAB;
            }
            else
            {
                 .Xp5VSDMQp8.Lines &= ~ .WBIV7GpQAB;
            }
        }
    }
}

