namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class GradientFill : Fill
    {
        private Color _Color1;
        private Color _Color2;
        private ColorBlendCollection _InterpolationColors;
        private float _Angle;

        public GradientFill()
        {
            this._Color1 = Color.Empty;
            this._Color2 = Color.Empty;
            this._InterpolationColors = new ColorBlendCollection();
            this._Angle = 90f;
        }

        public GradientFill(ColorStop[] interpolationColors)
        {
            this._Color1 = Color.Empty;
            this._Color2 = Color.Empty;
            this._InterpolationColors = new ColorBlendCollection();
            this._Angle = 90f;
            this._InterpolationColors.AddRange(interpolationColors);
        }

        public GradientFill(Color color1, Color color2)
        {
            this._Color1 = Color.Empty;
            this._Color2 = Color.Empty;
            this._InterpolationColors = new ColorBlendCollection();
            this._Angle = 90f;
            this._Color1 = color1;
            this._Color2 = color2;
        }

        public GradientFill(ColorStop[] interpolationColors, int angle)
        {
            this._Color1 = Color.Empty;
            this._Color2 = Color.Empty;
            this._InterpolationColors = new ColorBlendCollection();
            this._Angle = 90f;
            this._InterpolationColors.AddRange(interpolationColors);
            this._Angle = angle;
        }

        public GradientFill(Color color1, Color color2, float angle)
        {
            this._Color1 = Color.Empty;
            this._Color2 = Color.Empty;
            this._InterpolationColors = new ColorBlendCollection();
            this._Angle = 90f;
            this._Color1 = color1;
            this._Color2 = color2;
            this._Angle = angle;
        }

        public override Brush CreateBrush(Rectangle bounds)
        {
            if (((this._Color1.IsEmpty && (this._Color2.IsEmpty && (this._InterpolationColors.Count == 0))) || (bounds.Width < 1)) || (bounds.Height < 1))
            {
                return null;
            }
            LinearGradientBrush brush = new LinearGradientBrush(bounds, this._Color1, this._Color2, this._Angle);
            if (this._InterpolationColors.Count != 0)
            {
                brush.InterpolationColors = this._InterpolationColors.GetColorBlend();
            }
            return brush;
        }

        public override Pen CreatePen(int width) => 
            this._Color1.IsEmpty ? (this._Color2.IsEmpty ? null : new Pen(this._Color2, (float) width)) : new Pen(this._Color1, (float) width);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetColor1()
        {
            this.Color1 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetColor2()
        {
            this.Color2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColor1() => 
            !this._Color1.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColor2() => 
            !this._Color2.IsEmpty;

        [Description("Indicates the fill color.")]
        public Color Color1
        {
            get => 
                this._Color1;
            set => 
                this._Color1 = value;
        }

        [Description("Indicates the fill color.")]
        public Color Color2
        {
            get => 
                this._Color2;
            set => 
                this._Color2 = value;
        }

        [Browsable(true), Description("Collection that defines the multicolor gradient background."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ColorBlendCollection InterpolationColors =>
            this._InterpolationColors;

        [Description("Indicates gradient fill angle."), DefaultValue(90)]
        public float Angle
        {
            get => 
                this._Angle;
            set => 
                this._Angle = value;
        }
    }
}

