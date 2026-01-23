namespace FastReport.DevComponents.DotNetBar.Metro
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential), TypeConverter(typeof(BorderColorsConverter))]
    public struct BorderColors : IEquatable<BorderColors>
    {
        private const string StringValueSeparator = ",";
        private Color _Left;
        private Color _Top;
        private Color _Right;
        private Color _Bottom;
        public BorderColors(Color uniformBorderColors)
        {
            Color color;
            Color color2;
            this._Bottom = color = uniformBorderColors;
            this._Right = color2 = color;
            this._Left = this._Top = color2;
        }

        public BorderColors(Color left, Color top, Color right, Color bottom)
        {
            this._Left = left;
            this._Top = top;
            this._Right = right;
            this._Bottom = bottom;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is BorderColors))
            {
                return false;
            }
            BorderColors colors = (BorderColors) obj;
            return (this == colors);
        }

        public bool Equals(BorderColors BorderColors) => 
            this == BorderColors;

        public override int GetHashCode() => 
            ((this._Left.GetHashCode() ^ this._Top.GetHashCode()) ^ this._Right.GetHashCode()) ^ this._Bottom.GetHashCode();

        public override string ToString()
        {
            string[] strArray = new string[] { Convert.ToString(this._Left), ",", Convert.ToString(this._Top), ",", Convert.ToString(this._Right), ",", Convert.ToString(this._Bottom) };
            return string.Concat(strArray);
        }

        internal string ToString(CultureInfo cultureInfo)
        {
            string[] strArray = new string[] { Convert.ToString(this._Left, cultureInfo), ",", Convert.ToString(this._Top, cultureInfo), ",", Convert.ToString(this._Right, cultureInfo), ",", Convert.ToString(this._Bottom, cultureInfo) };
            return string.Concat(strArray);
        }

        [Browsable(false)]
        public bool IsEmpty =>
            this.Left.IsEmpty && (this.Top.IsEmpty && (this.Right.IsEmpty && this.Bottom.IsEmpty));
        [Browsable(false)]
        public bool IsUniform =>
            (this.Left == this.Top) && ((this.Top == this.Right) && (this.Right == this.Bottom));
        public static bool operator ==(BorderColors t1, BorderColors t2) => 
            (t1._Left == t2._Left) && ((t1._Top == t2._Top) && ((t1._Right == t2._Right) && (t1._Bottom == t2._Bottom)));

        public static bool operator !=(BorderColors t1, BorderColors t2) => 
            !(t1 == t2);

        public Color Left
        {
            get => 
                this._Left;
            set => 
                this._Left = value;
        }
        public Color Top
        {
            get => 
                this._Top;
            set => 
                this._Top = value;
        }
        public Color Right
        {
            get => 
                this._Right;
            set => 
                this._Right = value;
        }
        public Color Bottom
        {
            get => 
                this._Bottom;
            set => 
                this._Bottom = value;
        }
    }
}

