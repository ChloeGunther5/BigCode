namespace zBgKAC6TLr8LigVhrn0
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using jf7GuK6GR9tLqi1NynU;
    using System;
    using System.Runtime.CompilerServices;

    internal class vFnH5a6yt1L1WBmuy6d : ca39RU6WnSyho1hjOSV
    {
        public ButtonItem x7K2n7u5Dls;
        public ButtonItem fGi2n4sUGWN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public vFnH5a6yt1L1WBmuy6d(Designer  ) : base( )
        {
            this.x7K2n7u5Dls = base.CreateMenuItem(Res.Get("ComponentMenu,HeaderBand,KeepWithData"), new EventHandler(this.Dhv2nislh2M));
            this.x7K2n7u5Dls.set_BeginGroup(true);
            this.x7K2n7u5Dls.set_AutoCheckOnClick(true);
            this.fGi2n4sUGWN = base.CreateMenuItem(Res.Get("ComponentMenu,HeaderBand,RepeatOnEveryPage"), new EventHandler(this.PjD2nSTwwyP));
            this.fGi2n4sUGWN.set_AutoCheckOnClick(true);
            base.slv2nX6dsnV.set_BeginGroup(false);
            int index = base.Items.IndexOf(base.slv2nX6dsnV);
            base.Items.Insert(index, this.x7K2n7u5Dls);
            base.Items.Insert(index + 1, this.fGi2n4sUGWN);
            HeaderFooterBandBase base2 = base.Designer.SelectedObjects[0] as HeaderFooterBandBase;
            bool flag = !base2.HasRestriction(Restrictions.DontModify);
            this.x7K2n7u5Dls.set_Enabled(flag);
            this.fGi2n4sUGWN.set_Enabled(flag);
            this.x7K2n7u5Dls.set_Checked(base2.KeepWithData);
            this.fGi2n4sUGWN.set_Checked(base2.RepeatOnEveryPage);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dhv2nislh2M(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is HeaderFooterBandBase) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as HeaderFooterBandBase).KeepWithData = this.x7K2n7u5Dls.get_Checked();
                }
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PjD2nSTwwyP(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is HeaderFooterBandBase) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as HeaderFooterBandBase).RepeatOnEveryPage = this.fGi2n4sUGWN.get_Checked();
                }
            }
            base.Change();
        }
    }
}

