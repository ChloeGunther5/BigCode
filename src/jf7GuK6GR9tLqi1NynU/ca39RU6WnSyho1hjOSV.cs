namespace jf7GuK6GR9tLqi1NynU
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class ca39RU6WnSyho1hjOSV : BreakableComponentMenu
    {
        private SelectedObjectCollection BRp2n5taxE8;
        public ButtonItem Unc2nnq6Mx6;
        public ButtonItem slv2nX6dsnV;
        public ButtonItem RDK2nMGUkFc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ca39RU6WnSyho1hjOSV(Designer  ) : base( )
        {
            this.BRp2n5taxE8 = base.Designer.SelectedObjects;
            this.Unc2nnq6Mx6 = base.CreateMenuItem(Res.Get("ComponentMenu,Band,AddChildBand"), new EventHandler(this.W6E2nlIxg2W));
            this.slv2nX6dsnV = base.CreateMenuItem(Res.Get("ComponentMenu,Band,StartNewPage"), new EventHandler(this.qVL2nkjyrVV));
            this.slv2nX6dsnV.set_BeginGroup(true);
            this.slv2nX6dsnV.set_AutoCheckOnClick(true);
            this.RDK2nMGUkFc = base.CreateMenuItem(Res.Get("ComponentMenu,Band,PrintOnBottom"), new EventHandler(this.n6K2n8aomyu));
            this.RDK2nMGUkFc.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.miHyperlink);
            base.Items.Insert(index, this.Unc2nnq6Mx6);
            index = base.Items.IndexOf(base.miGrowToBottom);
            base.Items.Insert(index, this.slv2nX6dsnV);
            base.Items.Insert(index + 1, this.RDK2nMGUkFc);
            BandBase base2 = this.BRp2n5taxE8[0] as BandBase;
            this.Unc2nnq6Mx6.set_Enabled(!base2.HasRestriction(Restrictions.DontModify) && object.ReferenceEquals(base2.Child, null));
            bool flag = !base2.HasRestriction(Restrictions.DontModify) && base2.GqX2pVGtSkl();
            this.slv2nX6dsnV.set_Enabled(flag);
            this.RDK2nMGUkFc.set_Enabled(flag);
            this.slv2nX6dsnV.set_Checked(base2.StartNewPage);
            this.RDK2nMGUkFc.set_Checked(base2.PrintOnBottom);
            base.miGrowToBottom.set_Visible(false);
            base.miCut.set_Visible(false);
            base.miCopy.set_Visible(false);
            base.miPaste.set_BeginGroup(true);
            base.miBringToFront.set_Visible(false);
            base.miSendToBack.set_Visible(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n6K2n8aomyu(object  , EventArgs  )
        {
            foreach (Base base2 in this.BRp2n5taxE8)
            {
                if ((base2 is BandBase) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as BandBase).PrintOnBottom = this.RDK2nMGUkFc.get_Checked();
                }
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qVL2nkjyrVV(object  , EventArgs  )
        {
            foreach (Base base2 in this.BRp2n5taxE8)
            {
                if ((base2 is BandBase) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as BandBase).StartNewPage = this.slv2nX6dsnV.get_Checked();
                }
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W6E2nlIxg2W(object  , EventArgs  )
        {
            ChildBand band = new ChildBand();
            (this.BRp2n5taxE8[0] as BandBase).Child = band;
            band.CreateUniqueName();
            band.Height = band.GetPreferredSize().Height;
            base.Change();
        }
    }
}

