namespace Sta3xbAWpQLTIVfAGDl
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using zBgKAC6TLr8LigVhrn0;

    internal class HDE9kVARGQUdIhTZoF1 : vFnH5a6yt1L1WBmuy6d
    {
        private SelectedObjectCollection zJ823X3PSqH;
        public ButtonItem M8C23MR6cJc;
        public ButtonItem S6n23i5LwQx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HDE9kVARGQUdIhTZoF1(Designer  ) : base( )
        {
            this.zJ823X3PSqH = base.Designer.SelectedObjects;
            this.M8C23MR6cJc = base.CreateMenuItem(Res.Get("ComponentMenu,DataBand,KeepTogether"), new EventHandler(this.aBN23kjYPcj));
            this.M8C23MR6cJc.set_AutoCheckOnClick(true);
            this.S6n23i5LwQx = base.CreateMenuItem(Res.Get("ComponentMenu,GroupHeaderBand,ResetPageNumber"), new EventHandler(this.KhE238aVlF1));
            this.S6n23i5LwQx.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.slv2nX6dsnV);
            base.Items.Insert(index, this.M8C23MR6cJc);
            base.Items.Insert(index + 1, this.S6n23i5LwQx);
            GroupHeaderBand band = this.zJ823X3PSqH[0] as GroupHeaderBand;
            bool flag = !band.HasRestriction(Restrictions.DontModify);
            this.M8C23MR6cJc.set_Enabled(flag);
            this.S6n23i5LwQx.set_Enabled(flag);
            this.M8C23MR6cJc.set_Checked(band.KeepTogether);
            this.S6n23i5LwQx.set_Checked(band.ResetPageNumber);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aBN23kjYPcj(object  , EventArgs  )
        {
            foreach (GroupHeaderBand band in this.my7235yxE1p())
            {
                band.KeepTogether = this.M8C23MR6cJc.get_Checked();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KhE238aVlF1(object  , EventArgs  )
        {
            foreach (GroupHeaderBand band in this.my7235yxE1p())
            {
                band.ResetPageNumber = this.S6n23i5LwQx.get_Checked();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<GroupHeaderBand> my7235yxE1p()
        {
            List<GroupHeaderBand> list = new List<GroupHeaderBand>();
            foreach (Base base2 in this.zJ823X3PSqH)
            {
                if ((base2 is GroupHeaderBand) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    list.Add(base2 as GroupHeaderBand);
                }
            }
            return list;
        }
    }
}

