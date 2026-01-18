namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class Sort : IFRSerializable
    {
        private string s3GIcj3jjfk;
        private bool CYVIcEEPMaY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Sort() : this("")
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Sort(string expression) : this(expression, false)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Sort(string expression, bool descending)
        {
            this.s3GIcj3jjfk = expression;
            this.CYVIcEEPMaY = descending;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            reader.ReadProperties(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = "Sort";
            writer.WriteStr("Expression", this.Expression);
            if (this.Descending)
            {
                writer.WriteBool("Descending", this.Descending);
            }
        }

        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.s3GIcj3jjfk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.s3GIcj3jjfk = value;
        }

        public bool Descending
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CYVIcEEPMaY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CYVIcEEPMaY = value;
        }
    }
}

