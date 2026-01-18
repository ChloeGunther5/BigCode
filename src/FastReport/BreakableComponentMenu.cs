namespace FastReport
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class BreakableComponentMenu : ReportComponentBaseMenu
    {
        private SelectedObjectCollection V9H4mTIB3I;
        public ButtonItem miCanBreak;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BreakableComponentMenu(Designer designer) : base(designer)
        {
            this.V9H4mTIB3I = base.Designer.SelectedObjects;
            this.miCanBreak = base.CreateMenuItem(Res.Get("ComponentMenu,BreakableComponent,CanBreak"), new EventHandler(this.dtg4aswnTV));
            this.miCanBreak.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.miCanShrink);
            base.Items.Insert(index + 1, this.miCanBreak);
            BreakableComponent component = this.V9H4mTIB3I[0] as BreakableComponent;
            this.miCanBreak.set_Enabled(!component.HasRestriction(Restrictions.DontModify));
            this.miCanBreak.set_Checked(component.CanBreak);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dtg4aswnTV(object  , EventArgs  )
        {
            foreach (Base base2 in this.V9H4mTIB3I)
            {
                if ((base2 is BreakableComponent) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as BreakableComponent).CanBreak = this.miCanBreak.get_Checked();
                }
            }
            base.Change();
        }
    }
}

