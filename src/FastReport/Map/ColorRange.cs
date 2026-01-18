namespace FastReport.Map
{
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class ColorRange
    {
        private System.Drawing.Color L919LkLWtU;
        private double fiH9Tcvb9j;
        private double ubR9spWc5E;
        private ColorRange RIt9tP5AsU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColorRange()
        {
            this.etW9SRGsrP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColorRange(System.Drawing.Color color, double startValue, double endValue)
        {
            this.L919LkLWtU = color;
            this.fiH9Tcvb9j = startValue;
            this.ubR9spWc5E = endValue;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ColorRange src)
        {
            this.Color = src.Color;
            this.StartValue = src.StartValue;
            this.EndValue = src.EndValue;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void etW9SRGsrP()
        {
            this.L919LkLWtU = System.Drawing.Color.Transparent;
            this.fiH9Tcvb9j = double.NaN;
            this.ubR9spWc5E = double.NaN;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool i3H9vOGXUb() => 
            double.IsNaN(this.EndValue);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void iNS9i5Rotf(string  )
        {
            this.etW9SRGsrP();
            if (!string.IsNullOrEmpty( ))
            {
                string[] strArray =  .Split(new char[] { ';' });
                if (strArray.Length == 3)
                {
                    this.Color = (System.Drawing.Color) Converter.FromString(typeof(System.Drawing.Color), strArray[0]);
                    this.StartValue = double.Parse(strArray[1], CultureInfo.InvariantCulture.NumberFormat);
                    this.EndValue = double.Parse(strArray[2], CultureInfo.InvariantCulture.NumberFormat);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void JKe9nY9yBR()
        {
            this.RIt9tP5AsU ??= new ColorRange();
            this.RIt9tP5AsU.Assign(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool Mjw97Wmi7v() => 
            this.Color == System.Drawing.Color.Transparent;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string n349MQZx7M()
        {
            string[] strArray = new string[] { Converter.ToString(this.Color), ";", this.StartValue.ToString(CultureInfo.InvariantCulture.NumberFormat), ";", this.EndValue.ToString(CultureInfo.InvariantCulture.NumberFormat) };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool Ocr91lsxud() => 
            double.IsNaN(this.StartValue);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Xhg9XTDQah()
        {
            if (this.RIt9tP5AsU != null)
            {
                this.Assign(this.RIt9tP5AsU);
            }
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.L919LkLWtU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.L919LkLWtU = value;
        }

        public double StartValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fiH9Tcvb9j;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fiH9Tcvb9j = value;
        }

        public double EndValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ubR9spWc5E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ubR9spWc5E = value;
        }
    }
}

