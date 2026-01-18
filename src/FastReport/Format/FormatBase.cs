namespace FastReport.Format
{
    using cw3pBFaoCehxRMpKYZV;
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(VgpLLmaDCl8QJjobKhi))]
    public abstract class FormatBase : IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected FormatBase()
        {
        }

        internal abstract string AACjmAi3jcE();
        public abstract FormatBase Clone();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            reader.ReadProperties(this);
        }

        public abstract string FormatValue(object value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = base.GetType().Name;
            this.Serialize(writer, "", writer.DiffObject as FormatBase);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void Serialize(FRWriter writer, string prefix, FormatBase format)
        {
            if (format.GetType() != base.GetType())
            {
                writer.WriteStr("Format", this.Name);
            }
        }

        [Browsable(false)]
        public string Name =>
            base.GetType().Name.Replace("Format", "");
    }
}

