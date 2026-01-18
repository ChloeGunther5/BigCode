namespace FastReport.Map
{
    using System;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class SizeRange
    {
        private float F9oI6hh61cq;
        private double FCEI6F8phJY;
        private double kn8I6D7AcD5;
        private SizeRange RYlI6qQF3nx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SizeRange()
        {
            this.R1vI69k0cV0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SizeRange(float size, double startValue, double endValue)
        {
            this.F9oI6hh61cq = size;
            this.FCEI6F8phJY = startValue;
            this.kn8I6D7AcD5 = endValue;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(SizeRange src)
        {
            this.Size = src.Size;
            this.StartValue = src.StartValue;
            this.EndValue = src.EndValue;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool BTLI6GJJ4wp() => 
            float.IsNaN(this.Size);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void DUPI6C3i5Vd()
        {
            this.RYlI6qQF3nx ??= new SizeRange();
            this.RYlI6qQF3nx.Assign(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool FM1I6WIg62j() => 
            double.IsNaN(this.StartValue);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string HE2I6E4Tu1d()
        {
            string[] strArray = new string[] { this.Size.ToString(CultureInfo.InvariantCulture.NumberFormat), ";", this.StartValue.ToString(CultureInfo.InvariantCulture.NumberFormat), ";", this.EndValue.ToString(CultureInfo.InvariantCulture.NumberFormat) };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void pdNI6j492dJ()
        {
            if (this.RYlI6qQF3nx != null)
            {
                this.Assign(this.RYlI6qQF3nx);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void R1vI69k0cV0()
        {
            this.F9oI6hh61cq = float.NaN;
            this.FCEI6F8phJY = double.NaN;
            this.kn8I6D7AcD5 = double.NaN;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rATI6Ua0VHg(string  )
        {
            this.R1vI69k0cV0();
            if (!string.IsNullOrEmpty( ))
            {
                string[] strArray =  .Split(new char[] { ';' });
                if (strArray.Length == 3)
                {
                    this.Size = float.Parse(strArray[0], CultureInfo.InvariantCulture.NumberFormat);
                    this.StartValue = double.Parse(strArray[1], CultureInfo.InvariantCulture.NumberFormat);
                    this.EndValue = double.Parse(strArray[2], CultureInfo.InvariantCulture.NumberFormat);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool RF7I6bFofC5() => 
            double.IsNaN(this.EndValue);

        public float Size
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.F9oI6hh61cq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.F9oI6hh61cq = value;
        }

        public double StartValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FCEI6F8phJY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FCEI6F8phJY = value;
        }

        public double EndValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kn8I6D7AcD5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kn8I6D7AcD5 = value;
        }
    }
}

