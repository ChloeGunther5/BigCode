namespace FastReport
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using hZKjbK601L6aYC7SOP1;
    using S8o6Unx5fnSkGSAba4w;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class TextObjectBaseMenu : BreakableComponentMenu
    {
        public ButtonItem miFormat;
        public ButtonItem miAllowExpressions;
        private r5coR66qRaposbevNCQ YfE4HdFPAE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextObjectBaseMenu(Designer designer) : base(designer)
        {
            this.YfE4HdFPAE = new r5coR66qRaposbevNCQ(designer);
            this.YfE4HdFPAE.Bdi25NliMpH();
            MyRes res = new MyRes("ComponentMenu,TextObject");
            this.miFormat = base.CreateMenuItem(Res.GetImage(0xa8), res.Get("Format"), new EventHandler(this.F7c40B4w3g));
            this.miAllowExpressions = base.CreateMenuItem(res.Get("AllowExpressions"), new EventHandler(this.PGB4PeO9Fi));
            this.miAllowExpressions.set_BeginGroup(true);
            this.miAllowExpressions.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.miEdit) + 1;
            base.Items.Insert(index, this.miFormat);
            index = base.Items.IndexOf(base.miCut);
            base.Items.Insert(index, this.miAllowExpressions);
            TextObjectBase first = this.YfE4HdFPAE.First;
            bool flag = !first.HasRestriction(Restrictions.DontModify);
            this.miAllowExpressions.set_Enabled(flag);
            this.miAllowExpressions.set_Checked(first.AllowExpressions && flag);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F7c40B4w3g(object  , EventArgs  )
        {
            using (wGEqpPxmAghDutr63FL dutrfl = new wGEqpPxmAghDutr63FL())
            {
                dutrfl.QV7Nr0mmWZ(this.YfE4HdFPAE.First);
                if (dutrfl.ShowDialog() == DialogResult.OK)
                {
                    this.YfE4HdFPAE.RYl25v5IXxj(dutrfl.Formats);
                    base.Change();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PGB4PeO9Fi(object  , EventArgs  )
        {
            this.YfE4HdFPAE.yXF25OpMYBr(this.miAllowExpressions.get_Checked());
            base.Change();
        }
    }
}

