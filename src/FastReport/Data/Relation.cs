namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using OmJtnqGvyp1D2URyIrF;
    using rVKhklPWxHka5j1hN2U;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [TypeConverter(typeof(fPv4smG7FwpOGR47hUA))]
    public class Relation : DataComponentBase, IHasEditor
    {
        private DataSourceBase dVv2zJIrNuf;
        private DataSourceBase ncf2zziR9i6;
        private string[] um9IZZI10nL;
        private string[] lIwIZ2hgfbF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Relation()
        {
            base.SetFlags(Flags.CanEdit, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Equals(Relation rel) => 
            ReferenceEquals(this.ParentDataSource, rel.ParentDataSource) && (ReferenceEquals(this.ChildDataSource, rel.ChildDataSource) && ((Converter.ToString(this.ParentColumns) == Converter.ToString(rel.ParentColumns)) && (Converter.ToString(this.ChildColumns) == Converter.ToString(rel.ChildColumns))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (fbj4UWPRFKv4Ok3gsrb okgsrb = new fbj4UWPRFKv4Ok3gsrb(this))
            {
                return (okgsrb.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteRef("ParentDataSource", this.ParentDataSource);
            writer.WriteRef("ChildDataSource", this.ChildDataSource);
            writer.WriteValue("ParentColumns", this.ParentColumns);
            writer.WriteValue("ChildColumns", this.ChildColumns);
            writer.WriteBool("Enabled", base.Enabled);
        }

        [Category("Data")]
        public DataSourceBase ParentDataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dVv2zJIrNuf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dVv2zJIrNuf = value;
        }

        [Category("Data")]
        public DataSourceBase ChildDataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ncf2zziR9i6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ncf2zziR9i6 = value;
        }

        [Category("Data")]
        public string[] ParentColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.um9IZZI10nL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.um9IZZI10nL = value;
        }

        [Category("Data")]
        public string[] ChildColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lIwIZ2hgfbF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lIwIZ2hgfbF = value;
        }
    }
}

