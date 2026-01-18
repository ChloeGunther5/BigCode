namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class DataComponentBase : Base
    {
        private string XigtahRd9S;
        private bool LDLtmjs9L7;
        private string nYyt0BK9hj;
        private object CYStPeFX4T;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataComponentBase()
        {
            this.Alias = "";
            this.ReferenceName = "";
            this.Enabled = true;
            base.SetFlags(Flags.CanCopy | Flags.CanEdit, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            this.Enabled = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void InitializeComponent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            if (this.IsAliased)
            {
                writer.WriteStr("Alias", this.Alias);
            }
            if (!this.Enabled)
            {
                writer.WriteBool("Enabled", this.Enabled);
            }
            if (!string.IsNullOrEmpty(this.ReferenceName))
            {
                writer.WriteStr("ReferenceName", this.ReferenceName);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetName(string value)
        {
            bool flag = string.IsNullOrEmpty(this.Alias) || (string.Compare(this.Alias, this.Name, true) == 0);
            base.SetName(value);
            if (flag)
            {
                this.Alias = this.Name;
            }
        }

        [Category("Design")]
        public string Alias
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XigtahRd9S;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XigtahRd9S = value;
        }

        [Browsable(false)]
        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LDLtmjs9L7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LDLtmjs9L7 = value;
        }

        [Browsable(false)]
        public string ReferenceName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nYyt0BK9hj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nYyt0BK9hj = value;
        }

        [Browsable(false)]
        public object Reference
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CYStPeFX4T;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CYStPeFX4T = value;
        }

        [Browsable(false)]
        public bool IsAliased =>
            this.Name != this.Alias;
    }
}

