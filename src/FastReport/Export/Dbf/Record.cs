namespace FastReport.Export.Dbf
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;

    public class Record
    {
        private List<StringBuilder> SPdIyhPbNsa = new List<StringBuilder>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Add(StringBuilder item)
        {
            if (this.Count < 0xff)
            {
                if (item.Length > 0xfe)
                {
                    item.Remove(0xfe, item.Length - 0xfe);
                }
                if ((this.Size + item.Length) > 0xfa0)
                {
                    item.Remove(0xfa0 - this.Size, item.Length - (0xfa0 - this.Size));
                }
                this.SPdIyhPbNsa.Add(item);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int BAVIywCsWeH()
        {
            int num = 0;
            foreach (StringBuilder builder in this.SPdIyhPbNsa)
            {
                num += builder.Length;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.SPdIyhPbNsa.Clear();
        }

        public StringBuilder this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SPdIyhPbNsa[index];
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SPdIyhPbNsa[index] = value;
        }

        public int Count =>
            this.SPdIyhPbNsa.Count;

        public int Size =>
            this.BAVIywCsWeH();
    }
}

