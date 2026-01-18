namespace sv58f7HXYjYm1alKvme
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;
    using YJNWm0HiYlPGhEVslCN;

    internal class rDA1KPHr15VynuOkPRe : alFxqCHUQ4ypEDOoy0W
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public rDA1KPHr15VynuOkPRe(Designer  , ButtonItem  ) : base( ,  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DoUndoRedo(int  )
        {
            base.LG72gCq7It7.cmdUndo.Undo( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void PopulateItems()
        {
            base.QCq2gEDNZT1.Items.Clear();
            if (base.LG72gCq7It7.ActiveReport != null)
            {
                foreach (string str in base.LG72gCq7It7.hAp27oTompN().LPp2oXogxpG().QYq2FfxXSH())
                {
                    base.QCq2gEDNZT1.Items.Add(str);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void UpdateLabel()
        {
            base.njF2gUkxv5k.Text = string.Format(Res.Get("Designer,UndoRedo,UndoN"), base.QCq2gEDNZT1.SelectedItems.Count);
        }
    }
}

