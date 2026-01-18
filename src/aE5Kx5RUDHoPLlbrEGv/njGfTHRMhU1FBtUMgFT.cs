namespace aE5Kx5RUDHoPLlbrEGv
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using jf7GuK6GR9tLqi1NynU;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class njGfTHRMhU1FBtUMgFT : ca39RU6WnSyho1hjOSV
    {
        private SelectedObjectCollection y3yImOpC3xe;
        public ButtonItem clbImvoFtb7;
        public ButtonItem L9UImNLw5vl;
        public ButtonItem gn5ImL0g6qZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public njGfTHRMhU1FBtUMgFT(Designer  ) : base( )
        {
            this.y3yImOpC3xe = base.Designer.SelectedObjects;
            this.clbImvoFtb7 = base.CreateMenuItem(Res.Get("ComponentMenu,DataBand,AddDetailDataBand"), new EventHandler(this.TcPImifpVsZ));
            this.L9UImNLw5vl = base.CreateMenuItem(Res.Get("ComponentMenu,DataBand,KeepTogether"), new EventHandler(this.PshImSwX8Jq));
            this.L9UImNLw5vl.set_BeginGroup(true);
            this.L9UImNLw5vl.set_AutoCheckOnClick(true);
            this.gn5ImL0g6qZ = base.CreateMenuItem(Res.Get("ComponentMenu,DataBand,KeepDetail"), new EventHandler(this.pQCIm71b8pI));
            this.gn5ImL0g6qZ.set_AutoCheckOnClick(true);
            base.slv2nX6dsnV.set_BeginGroup(false);
            int index = base.Items.IndexOf(base.Unc2nnq6Mx6);
            base.Items.Insert(index + 1, this.clbImvoFtb7);
            index = base.Items.IndexOf(base.slv2nX6dsnV);
            base.Items.Insert(index, this.L9UImNLw5vl);
            base.Items.Insert(index + 1, this.gn5ImL0g6qZ);
            DataBand band = this.y3yImOpC3xe[0] as DataBand;
            bool flag = !band.HasRestriction(Restrictions.DontModify);
            this.clbImvoFtb7.set_Enabled(flag && (band.Bands.Count == 0));
            this.L9UImNLw5vl.set_Enabled(flag);
            this.gn5ImL0g6qZ.set_Enabled(flag);
            this.L9UImNLw5vl.set_Checked(band.KeepTogether);
            this.gn5ImL0g6qZ.set_Checked(band.KeepDetail);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<DataBand> kcYIm4mWZUU()
        {
            List<DataBand> list = new List<DataBand>();
            foreach (Base base2 in this.y3yImOpC3xe)
            {
                if ((base2 is DataBand) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    list.Add(base2 as DataBand);
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pQCIm71b8pI(object  , EventArgs  )
        {
            foreach (DataBand band in this.kcYIm4mWZUU())
            {
                band.KeepDetail = this.gn5ImL0g6qZ.get_Checked();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PshImSwX8Jq(object  , EventArgs  )
        {
            foreach (DataBand band in this.kcYIm4mWZUU())
            {
                band.KeepTogether = this.L9UImNLw5vl.get_Checked();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TcPImifpVsZ(object  , EventArgs  )
        {
            DataBand band2 = new DataBand {
                Parent = this.y3yImOpC3xe[0] as DataBand
            };
            band2.CreateUniqueName();
            band2.Height = band2.GetPreferredSize().Height;
            base.Change();
        }
    }
}

