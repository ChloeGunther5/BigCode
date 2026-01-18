namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using OlETQJANDBkjq96VA9N;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class ChildBand : BandBase
    {
        private bool lqD2mZL7K7s;
        private int nJs2m2Cufti;
        private bool kWG2mIXkOdv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ChildBand band = source as ChildBand;
            this.FillUnusedSpace = band.FillUnusedSpace;
            this.CompleteToNRows = band.CompleteToNRows;
            this.PrintIfDatabandEmpty = band.PrintIfDatabandEmpty;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (base.OH82pZS4yKk())
            {
                if (base.Parent is BandBase)
                {
                    (base.Parent as BandBase).Child = base.Child;
                }
                base.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new w42YjNAXdZnwQIFs7sm(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal BandBase hwY2aJpIxQj()
        {
            BandBase parent = this;
            while (parent is ChildBand)
            {
                parent = parent.Parent as BandBase;
            }
            return parent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ChildBand diffObject = writer.DiffObject as ChildBand;
            base.Serialize(writer);
            if (this.FillUnusedSpace != diffObject.FillUnusedSpace)
            {
                writer.WriteBool("FillUnusedSpace", this.FillUnusedSpace);
            }
            if (this.CompleteToNRows != diffObject.CompleteToNRows)
            {
                writer.WriteInt("CompleteToNRows", this.CompleteToNRows);
            }
            if (this.PrintIfDatabandEmpty != diffObject.PrintIfDatabandEmpty)
            {
                writer.WriteBool("PrintIfDatabandEmpty", this.PrintIfDatabandEmpty);
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool FillUnusedSpace
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lqD2mZL7K7s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lqD2mZL7K7s = value;
        }

        [Category("Behavior"), DefaultValue(0)]
        public int CompleteToNRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nJs2m2Cufti;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nJs2m2Cufti = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool PrintIfDatabandEmpty
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kWG2mIXkOdv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kWG2mIXkOdv = value;
        }
    }
}

