namespace oQktTEAvJcQ7EYRBGMR
{
    using FastReport.Data;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    internal class aJYdDmA7qHbS7G9qljq : UITypeEditor
    {
        private IWindowsFormsEditorService mHH23mypyet;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BqU23abYBWt(object  , EventArgs  )
        {
            this.mHH23mypyet.CloseDropDown();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            this.mHH23mypyet = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            if ((  != null) && ( .Instance is CommandParameter))
            {
                Type enumType = ( .Instance as CommandParameter).TmwgVH9JoAW();
                if (enumType != null)
                {
                    string[] names = Enum.GetNames(enumType);
                    ArrayList list = new ArrayList();
                    list.AddRange(Enum.GetValues(enumType));
                    ListBox control = new ListBox {
                        Height = 200,
                        BorderStyle = BorderStyle.None
                    };
                    control.Items.AddRange(names);
                    int num = 0;
                    while (true)
                    {
                        if (num < list.Count)
                        {
                            if (((int) list[num]) != ((int)  ))
                            {
                                num++;
                                continue;
                            }
                            control.SelectedIndex = num;
                        }
                        control.SelectedIndexChanged += new EventHandler(this.BqU23abYBWt);
                        this.mHH23mypyet.DropDownControl(control);
                        if (control.SelectedIndex == -1)
                        {
                            break;
                        }
                        return list[control.SelectedIndex];
                    }
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;
    }
}

