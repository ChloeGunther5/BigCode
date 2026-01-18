namespace h4NBuMAoIlRPhQNAZK4
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class WuDVwaADHqG5bZTYY9i : BreakableComponentMenu
    {
        public ButtonItem vEQ23xdcVLp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WuDVwaADHqG5bZTYY9i(Designer  ) : base( )
        {
            this.vEQ23xdcVLp = base.CreateMenuItem(Res.Get("ComponentMenu,TableObject,RepeatHeaders"), new EventHandler(this.pM023HskFto));
            this.vEQ23xdcVLp.set_BeginGroup(true);
            this.vEQ23xdcVLp.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.miCanBreak);
            base.Items.Insert(index, this.vEQ23xdcVLp);
            TableBase base2 = base.Designer.SelectedObjects[0] as TableBase;
            bool flag = !base2.HasRestriction(Restrictions.DontModify);
            this.vEQ23xdcVLp.set_Enabled(flag);
            this.vEQ23xdcVLp.set_Checked(base2.RepeatHeaders);
            base.miHyperlink.set_Visible(false);
            base.miCanGrow.set_Visible(false);
            base.miCanShrink.set_Visible(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pM023HskFto(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is TableBase) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as TableBase).RepeatHeaders = this.vEQ23xdcVLp.get_Checked();
                }
            }
            base.Change();
        }
    }
}

