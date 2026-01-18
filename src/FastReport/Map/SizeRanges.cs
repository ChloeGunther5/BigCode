namespace FastReport.Map
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Text;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class SizeRanges
    {
        private List<SizeRange> RWWI6smQdfJ = new List<SizeRange>();
        private float z6xI6tCfJ6b = 4f;
        private float eaTI6RNDYal = 20f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(SizeRanges src)
        {
            this.StartSize = src.StartSize;
            this.EndSize = src.EndSize;
            this.RangeCount = src.RangeCount;
            for (int i = 0; i < this.RangeCount; i++)
            {
                this.Ranges[i].Assign(src.Ranges[i]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void cv9I6TaaChS(FRWriter  , string  )
        {
             .WriteFloat(  + ".StartSize", this.StartSize);
             .WriteFloat(  + ".EndSize", this.EndSize);
             .WriteStr(  + ".RangesAsString", this.RangesAsString);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float GetSize(double value)
        {
            float size;
            using (List<SizeRange>.Enumerator enumerator = this.Ranges.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        SizeRange current = enumerator.Current;
                        if ((value < current.StartValue) || (value >= current.EndValue))
                        {
                            continue;
                        }
                        size = current.Size;
                    }
                    else
                    {
                        return 0f;
                    }
                    break;
                }
            }
            return size;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kNZI6LAV0HU()
        {
            foreach (SizeRange range in this.Ranges)
            {
                range.pdNI6j492dJ();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mhyI6OVr2PR(string  )
        {
            this.Ranges.Clear();
            if (!string.IsNullOrEmpty( ))
            {
                string[] separator = new string[] { "\r\n" };
                foreach (string str in  .Split(separator, StringSplitOptions.None))
                {
                    SizeRange item = new SizeRange();
                    item.rATI6Ua0VHg(str);
                    this.Ranges.Add(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void PsaI6vaXO3B(double  , double  )
        {
            double num = (  -  ) / ((double) this.RangeCount);
            float num2 = (this.EndSize - this.StartSize) / ((float) this.RangeCount);
            for (int i = 0; i < this.RangeCount; i++)
            {
                SizeRange range = this.Ranges[i];
                if (range.BTLI6GJJ4wp())
                {
                    range.Size = this.StartSize + (num2 * i);
                }
                if (range.FM1I6WIg62j())
                {
                    range.StartValue =   + (num * i);
                }
                if (range.RF7I6bFofC5())
                {
                    range.EndValue = (  + (num * (i + 1))) + ((i == (this.RangeCount - 1)) ? 0.1 : 0.0);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string s8WI61I22yw()
        {
            StringBuilder builder = new StringBuilder();
            foreach (SizeRange range in this.Ranges)
            {
                builder.Append(range.HE2I6E4Tu1d()).Append("\r\n");
            }
            if (builder.Length > 2)
            {
                builder.Remove(builder.Length - 2, 2);
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void x8NI6NiRiSF()
        {
            foreach (SizeRange range in this.Ranges)
            {
                range.DUPI6C3i5Vd();
            }
        }

        public List<SizeRange> Ranges =>
            this.RWWI6smQdfJ;

        public int RangeCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ranges.Count;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.Ranges.Count < value)
                {
                    while (this.Ranges.Count < value)
                    {
                        this.Ranges.Add(new SizeRange());
                    }
                }
                else if (this.Ranges.Count > value)
                {
                    while (this.Ranges.Count > value)
                    {
                        this.Ranges.RemoveAt(this.Ranges.Count - 1);
                    }
                }
            }
        }

        public float StartSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.z6xI6tCfJ6b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.z6xI6tCfJ6b = value;
        }

        public float EndSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eaTI6RNDYal;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eaTI6RNDYal = value;
        }

        [Browsable(false)]
        public string RangesAsString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.s8WI61I22yw();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mhyI6OVr2PR(value);
        }
    }
}

