namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential), TypeConverter(typeof(CornerRadiusConverter))]
    public struct CornerRadius : IEquatable<CornerRadius>
    {
        private int _TopLeft;
        private int _topRight;
        private int _bottomLeft;
        private int _bottomRight;
        public CornerRadius(int uniformRadius)
        {
            int num;
            int num2;
            this._bottomRight = num = uniformRadius;
            this._bottomLeft = num2 = num;
            this._TopLeft = this._topRight = num2;
        }

        public CornerRadius(int topLeft, int topRight, int bottomRight, int bottomLeft)
        {
            this._TopLeft = topLeft;
            this._topRight = topRight;
            this._bottomRight = bottomRight;
            this._bottomLeft = bottomLeft;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is CornerRadius))
            {
                return false;
            }
            CornerRadius radius = (CornerRadius) obj;
            return (this == radius);
        }

        public bool Equals(CornerRadius cornerRadius) => 
            this == cornerRadius;

        public override int GetHashCode() => 
            ((this._TopLeft.GetHashCode() ^ this._topRight.GetHashCode()) ^ this._bottomLeft.GetHashCode()) ^ this._bottomRight.GetHashCode();

        public override string ToString() => 
            CornerRadiusConverter.ToString(this, CultureInfo.InvariantCulture);

        public static bool operator ==(CornerRadius cr1, CornerRadius cr2) => 
            (cr1._TopLeft == cr2._TopLeft) && ((cr1._topRight == cr2._topRight) && ((cr1._bottomRight == cr2._bottomRight) && (cr1._bottomLeft == cr2._bottomLeft)));

        public static bool operator !=(CornerRadius cr1, CornerRadius cr2) => 
            !(cr1 == cr2);

        public int TopLeft
        {
            get => 
                this._TopLeft;
            set => 
                this._TopLeft = value;
        }
        public int TopRight
        {
            get => 
                this._topRight;
            set => 
                this._topRight = value;
        }
        public int BottomRight
        {
            get => 
                this._bottomRight;
            set => 
                this._bottomRight = value;
        }
        public int BottomLeft
        {
            get => 
                this._bottomLeft;
            set => 
                this._bottomLeft = value;
        }
        internal bool IsValid(bool allowNegative) => 
            allowNegative || ((this._TopLeft >= 0.0) && ((this._topRight >= 0.0) && ((this._bottomLeft >= 0.0) && (this._bottomRight >= 0.0))));

        internal bool IsZero =>
            (this._TopLeft == 0) && ((this._topRight == 0) && ((this._bottomRight == 0) && (this._bottomLeft == 0)));
    }
}

