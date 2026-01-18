namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class BreakableComponent : ReportComponentBase
    {
        private bool X0yRAIOHYn;
        private BreakableComponent fF2RlDkOLR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BreakableComponent()
        {
            this.CanBreak = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            BreakableComponent component = source as BreakableComponent;
            this.CanBreak = component.CanBreak;
            this.BreakTo = component.BreakTo;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool Break(BreakableComponent breakTo) => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I6pRYe8ceG(object  , EventArgs  )
        {
            this.fF2RlDkOLR = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            BreakableComponent diffObject = writer.DiffObject as BreakableComponent;
            base.Serialize(writer);
            if (this.CanBreak != diffObject.CanBreak)
            {
                writer.WriteBool("CanBreak", this.CanBreak);
            }
            if ((writer.SerializeTo != SerializeTo.Preview) && ((writer.SerializeTo != SerializeTo.SourcePages) && !ReferenceEquals(this.BreakTo, diffObject.BreakTo)))
            {
                writer.WriteRef("BreakTo", this.BreakTo);
            }
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool CanBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.X0yRAIOHYn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.X0yRAIOHYn = value;
        }

        [Category("Behavior"), Editor(typeof(BandComponentRefEditor), typeof(UITypeEditor)), TypeConverter(typeof(ComponentRefConverter))]
        public BreakableComponent BreakTo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fF2RlDkOLR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.fF2RlDkOLR, value))
                {
                    if (this.fF2RlDkOLR != null)
                    {
                        this.fF2RlDkOLR.Disposed -= new EventHandler(this.I6pRYe8ceG);
                    }
                    if (value != null)
                    {
                        value.Disposed += new EventHandler(this.I6pRYe8ceG);
                    }
                }
                this.fF2RlDkOLR = value;
            }
        }
    }
}

