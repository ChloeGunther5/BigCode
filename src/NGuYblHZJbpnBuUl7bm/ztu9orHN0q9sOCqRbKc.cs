namespace NGuYblHZJbpnBuUl7bm
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;
    using YJNWm0HiYlPGhEVslCN;

    internal class ztu9orHN0q9sOCqRbKc : alFxqCHUQ4ypEDOoy0W
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ztu9orHN0q9sOCqRbKc(Designer  , ButtonItem  ) : base( ,  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DoUndoRedo(int  )
        {
            base.LG72gCq7It7.cmdRedo.Redo( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void PopulateItems()
        {
            base.QCq2gEDNZT1.Items.Clear();
            if (base.LG72gCq7It7.ActiveReport != null)
            {
                foreach (string str in base.LG72gCq7It7.hAp27oTompN().LPp2oXogxpG().aVH2qhLXi1())
                {
                    base.QCq2gEDNZT1.Items.Add(str);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void UpdateLabel()
        {
            base.njF2gUkxv5k.Text = string.Format(Res.Get("Designer,UndoRedo,RedoN"), base.QCq2gEDNZT1.SelectedItems.Count);
        }
    }
}

