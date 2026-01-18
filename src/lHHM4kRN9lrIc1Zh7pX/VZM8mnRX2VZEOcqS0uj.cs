namespace lHHM4kRN9lrIc1Zh7pX
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class VZM8mnRX2VZEOcqS0uj : ReportComponentBaseMenu
    {
        public ButtonItem RjZImsGwEMT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public VZM8mnRX2VZEOcqS0uj(Designer  ) : base( )
        {
            this.RjZImsGwEMT = base.CreateMenuItem(Res.Get("ComponentMenu,SubreportObject,PrintOnParent"), new EventHandler(this.JikImTOKHSH));
            this.RjZImsGwEMT.set_BeginGroup(true);
            this.RjZImsGwEMT.set_AutoCheckOnClick(true);
            base.miHyperlink.set_Visible(false);
            base.miCanGrow.set_Visible(false);
            base.miCanShrink.set_Visible(false);
            base.miGrowToBottom.set_Visible(false);
            int index = base.Items.IndexOf(base.miGrowToBottom);
            base.Items.Insert(index, this.RjZImsGwEMT);
            SubreportObject obj2 = base.Designer.SelectedObjects[0] as SubreportObject;
            this.RjZImsGwEMT.set_Enabled(!obj2.HasRestriction(Restrictions.DontModify));
            this.RjZImsGwEMT.set_Checked(obj2.PrintOnParent);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JikImTOKHSH(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is SubreportObject) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as SubreportObject).PrintOnParent = this.RjZImsGwEMT.get_Checked();
                }
            }
            base.Change();
        }
    }
}

