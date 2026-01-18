namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public abstract class PageBase : ComponentBase
    {
        private string wmk2IXZkCxI;
        private bool ou82IMOeQ8U;
        private bool yCi2IiBf7Ap;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageBase()
        {
            base.SetFlags(Flags.CanCopy | Flags.CanChangeParent | Flags.CanChangeOrder | Flags.CanDelete | Flags.CanResize | Flags.CanMove, false);
        }

        public abstract Type GetPageDesignerType();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool iJ52I8DQJtD() => 
            this.yCi2IiBf7Ap;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Modify()
        {
            this.yCi2IiBf7Ap = true;
            this.ou82IMOeQ8U = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Refresh()
        {
            this.ou82IMOeQ8U = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void RSb2I5Vrxmd(bool value)
        {
            this.yCi2IiBf7Ap = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool SDG2IAUGQsB() => 
            this.ou82IMOeQ8U;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetDefaults()
        {
            Config.DesignerSettings.EpfmFtAfO0(this, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vJ12IlJWBRU(bool value)
        {
            this.ou82IMOeQ8U = value;
        }

        internal string PageName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                string.IsNullOrEmpty(this.wmk2IXZkCxI) ? this.Name : this.wmk2IXZkCxI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wmk2IXZkCxI = value;
        }

        [Browsable(false)]
        public FastReport.Restrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Restrictions;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Restrictions = value;
        }

        [Browsable(false)]
        public override AnchorStyles Anchor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Anchor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Anchor = value;
        }

        [Browsable(false)]
        public override DockStyle Dock
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Dock;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Dock = value;
        }

        [Browsable(false)]
        public virtual SizeF SnapSize =>
            new SizeF(0f, 0f);
    }
}

