namespace dkAAmCHQ18nHVAf6hEo
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class OcOmyFHBuvVZYwQYKp8 : ReportComponentBaseMenu
    {
        public ButtonItem DGk22mL1s9I;
        public ButtonItem Csk220q8IQK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public OcOmyFHBuvVZYwQYKp8(Designer  ) : base( )
        {
            this.DGk22mL1s9I = base.CreateMenuItem(Res.Get("ComponentMenu,ZipCodeObject,ShowMarkers"), new EventHandler(this.sJE22KIYU6p));
            this.DGk22mL1s9I.set_BeginGroup(true);
            this.DGk22mL1s9I.set_AutoCheckOnClick(true);
            this.Csk220q8IQK = base.CreateMenuItem(Res.Get("ComponentMenu,ZipCodeObject,ShowGrid"), new EventHandler(this.nsV22aJDh48));
            this.Csk220q8IQK.set_AutoCheckOnClick(true);
            base.miCanGrow.set_Visible(false);
            base.miCanShrink.set_Visible(false);
            base.miGrowToBottom.set_Visible(false);
            int index = base.Items.IndexOf(base.miGrowToBottom);
            base.Items.Insert(index, this.DGk22mL1s9I);
            base.Items.Insert(index + 1, this.Csk220q8IQK);
            ZipCodeObject obj2 = base.Designer.SelectedObjects[0] as ZipCodeObject;
            this.DGk22mL1s9I.set_Enabled(!obj2.HasRestriction(Restrictions.DontModify));
            this.Csk220q8IQK.set_Enabled(this.DGk22mL1s9I.get_Enabled());
            this.DGk22mL1s9I.set_Checked(obj2.ShowMarkers);
            this.Csk220q8IQK.set_Checked(obj2.ShowGrid);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nsV22aJDh48(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is ZipCodeObject) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as ZipCodeObject).ShowGrid = this.Csk220q8IQK.get_Checked();
                }
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sJE22KIYU6p(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is ZipCodeObject) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as ZipCodeObject).ShowMarkers = this.DGk22mL1s9I.get_Checked();
                }
            }
            base.Change();
        }
    }
}

