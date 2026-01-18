namespace FastReport
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class ReportComponentBaseMenu : ComponentMenuBase
    {
        public ButtonItem miCanGrow;
        public ButtonItem miCanShrink;
        public ButtonItem miGrowToBottom;
        public ButtonItem miHyperlink;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentBaseMenu(Designer designer) : base(designer)
        {
            this.miCanGrow = base.CreateMenuItem(Res.Get("ComponentMenu,ReportComponent,CanGrow"), new EventHandler(this.JQ24FNid29));
            this.miCanGrow.set_AutoCheckOnClick(true);
            this.miCanGrow.set_BeginGroup(true);
            this.miCanShrink = base.CreateMenuItem(Res.Get("ComponentMenu,ReportComponent,CanShrink"), new EventHandler(this.nDh4DsSEqZ));
            this.miCanShrink.set_AutoCheckOnClick(true);
            this.miGrowToBottom = base.CreateMenuItem(Res.Get("ComponentMenu,ReportComponent,GrowToBottom"), new EventHandler(this.zdo4qU3RYG));
            this.miGrowToBottom.set_AutoCheckOnClick(true);
            this.miHyperlink = base.CreateMenuItem(Res.GetImage(0xa7), Res.Get("ComponentMenu,ReportComponent,Hyperlink"), new EventHandler(this.Jxs4KIKCC8));
            int index = base.Items.IndexOf(base.miEdit) + 1;
            base.Items.Insert(index, this.miHyperlink);
            index = base.Items.IndexOf(base.miCut);
            base.Items.Insert(index, this.miCanGrow);
            base.Items.Insert(index + 1, this.miCanShrink);
            base.Items.Insert(index + 2, this.miGrowToBottom);
            if (!base.miEdit.get_Visible())
            {
                this.miHyperlink.set_BeginGroup(true);
            }
            bool enabled = base.Designer.SelectedReportComponents.Enabled;
            this.miCanGrow.set_Enabled(enabled);
            this.miCanShrink.set_Enabled(enabled);
            this.miGrowToBottom.set_Enabled(enabled);
            if (enabled)
            {
                ReportComponentBase first = base.Designer.SelectedReportComponents.First;
                this.miCanGrow.set_Checked(first.CanGrow);
                this.miCanShrink.set_Checked(first.CanShrink);
                this.miGrowToBottom.set_Checked(first.GrowToBottom);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JQ24FNid29(object  , EventArgs  )
        {
            base.Designer.SelectedReportComponents.SetCanGrow(this.miCanGrow.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jxs4KIKCC8(object  , EventArgs  )
        {
            base.Designer.SelectedReportComponents.InvokeHyperlinkEditor();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nDh4DsSEqZ(object  , EventArgs  )
        {
            base.Designer.SelectedReportComponents.SetCanShrink(this.miCanShrink.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zdo4qU3RYG(object  , EventArgs  )
        {
            base.Designer.SelectedReportComponents.SetGrowToBottom(this.miGrowToBottom.get_Checked());
        }
    }
}

