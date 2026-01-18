namespace FastReport
{
    using cVav1IAJS7XYMySkjmU;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [Editor(typeof(tu7lnGAFhDFZ4wMy4qr), typeof(UITypeEditor)), TypeConverter(typeof(FRExpandableObjectConverter))]
    public class Watermark : IDisposable
    {
        private bool edK22u8JLAf;
        private PictureObject Mh222rSWDax = new PictureObject();
        private TextObject dQW22c3Ke9j = new TextObject();
        private WatermarkTextRotation GMi22JchJFe;
        private WatermarkImageSize edF22z61JNx;
        private bool p672IZl7B0o;
        private bool Gj92I20rR8j;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Watermark()
        {
            this.Mh222rSWDax.ShowErrorImage = false;
            this.dQW22c3Ke9j.HorzAlign = HorzAlign.Center;
            this.dQW22c3Ke9j.VertAlign = VertAlign.Center;
            this.ImageSize = WatermarkImageSize.Zoom;
            this.Font = new System.Drawing.Font(FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI().Name, 60f);
            this.TextFill = new SolidFill(Color.FromArgb(40, Color.Gray));
            this.TextRotation = WatermarkTextRotation.ForwardDiagonal;
            this.ShowTextOnTop = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(Watermark source)
        {
            this.Enabled = source.Enabled;
            this.Image = (source.Image == null) ? null : (source.Image.Clone() as System.Drawing.Image);
            this.ImageSize = source.ImageSize;
            this.ImageTransparency = source.ImageTransparency;
            this.Text = source.Text;
            this.Font = source.Font;
            this.TextFill = source.TextFill.Clone();
            this.TextRotation = source.TextRotation;
            this.ShowTextOnTop = source.ShowTextOnTop;
            this.ShowImageOnTop = source.ShowImageOnTop;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Watermark Clone()
        {
            Watermark watermark = new Watermark();
            watermark.Assign(this);
            return watermark;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.Mh222rSWDax.Dispose();
            this.dQW22c3Ke9j.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void dOR22QY6Opw(FRPaintEventArgs  , RectangleF  , Report  , bool  )
        {
            this.dQW22c3Ke9j.SetReport( );
            this.dQW22c3Ke9j.Bounds =  ;
            int num = 0;
            switch (this.TextRotation)
            {
                case WatermarkTextRotation.Horizontal:
                    num = 0;
                    break;

                case WatermarkTextRotation.Vertical:
                    num = 270;
                    break;

                case WatermarkTextRotation.ForwardDiagonal:
                    num = 360 - ((int) (Math.Atan((double) ( .Height /  .Width)) * 57.295779513082323));
                    break;

                case WatermarkTextRotation.BackwardDiagonal:
                    num = (int) (Math.Atan((double) ( .Height /  .Width)) * 57.295779513082323);
                    break;

                default:
                    break;
            }
            this.dQW22c3Ke9j.Angle = num;
            this.dQW22c3Ke9j.Iv3XF2xKH( );
            this.dQW22c3Ke9j.DrawText( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PictureObject ktP22BmNOxF() => 
            this.Mh222rSWDax;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool NHc22PHhIeo() => 
            (this.Font.Name != FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI().Name) || ((this.Font.Size != 60f) || (this.Font.Style != FontStyle.Regular));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TextObject PPA22dql5xh() => 
            this.dQW22c3Ke9j;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qwX22fd3AV9(FRPaintEventArgs  , RectangleF  , Report  , bool  )
        {
            this.Mh222rSWDax.SetReport( );
            this.Mh222rSWDax.Bounds =  ;
            PictureBoxSizeMode normal = PictureBoxSizeMode.Normal;
            if (this.ImageSize == WatermarkImageSize.Stretch)
            {
                normal = PictureBoxSizeMode.StretchImage;
            }
            else if (this.ImageSize == WatermarkImageSize.Zoom)
            {
                normal = PictureBoxSizeMode.Zoom;
            }
            else if (this.ImageSize == WatermarkImageSize.Center)
            {
                normal = PictureBoxSizeMode.CenterImage;
            }
            this.Mh222rSWDax.SizeMode = normal;
            this.Mh222rSWDax.Tile = this.ImageSize == WatermarkImageSize.Tile;
            this.Mh222rSWDax.Iv3XF2xKH( );
            this.Mh222rSWDax.DrawImage( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer, string prefix, Watermark c)
        {
            if (this.Enabled != c.Enabled)
            {
                writer.WriteBool(prefix + ".Enabled", this.Enabled);
            }
            if (!writer.AreEqual(this.Image, c.Image))
            {
                writer.WriteValue(prefix + ".Image", this.Image);
            }
            if (this.ImageSize != c.ImageSize)
            {
                writer.WriteValue(prefix + ".ImageSize", this.ImageSize);
            }
            if (this.ImageTransparency != c.ImageTransparency)
            {
                writer.WriteFloat(prefix + ".ImageTransparency", this.ImageTransparency);
            }
            if (this.Text != c.Text)
            {
                writer.WriteStr(prefix + ".Text", this.Text);
            }
            if (!writer.AreEqual(this.Font, c.Font))
            {
                writer.WriteValue(prefix + ".Font", this.Font);
            }
            this.TextFill.Serialize(writer, prefix + ".TextFill", c.TextFill);
            if (this.TextRotation != c.TextRotation)
            {
                writer.WriteValue(prefix + ".TextRotation", this.TextRotation);
            }
            if (this.ShowTextOnTop != c.ShowTextOnTop)
            {
                writer.WriteBool(prefix + ".ShowTextOnTop", this.ShowTextOnTop);
            }
            if (this.ShowImageOnTop != c.ShowImageOnTop)
            {
                writer.WriteBool(prefix + ".ShowImageOnTop", this.ShowImageOnTop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool uqH22xpeJg1() => 
            !ReferenceEquals(this.Image, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool XtI22HnkxwQ() => 
            !(this.TextFill is SolidFill) || ((this.TextFill as SolidFill).Color != Color.LightGray);

        [DefaultValue(false)]
        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edK22u8JLAf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.edK22u8JLAf = value;
        }

        public System.Drawing.Image Image
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Mh222rSWDax.Image;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Mh222rSWDax.Image = value;
        }

        [DefaultValue(3)]
        public WatermarkImageSize ImageSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edF22z61JNx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.edF22z61JNx = value;
        }

        [DefaultValue((float) 0f)]
        public float ImageTransparency
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Mh222rSWDax.Transparency;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Mh222rSWDax.Transparency = value;
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dQW22c3Ke9j.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dQW22c3Ke9j.Text = value;
        }

        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dQW22c3Ke9j.Font;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dQW22c3Ke9j.Font = value;
        }

        [Editor(typeof(FillEditor), typeof(UITypeEditor))]
        public FillBase TextFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dQW22c3Ke9j.TextFill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dQW22c3Ke9j.TextFill = value;
        }

        [DefaultValue(2)]
        public WatermarkTextRotation TextRotation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GMi22JchJFe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GMi22JchJFe = value;
        }

        [DefaultValue(true)]
        public bool ShowTextOnTop
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Gj92I20rR8j;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Gj92I20rR8j = value;
        }

        [DefaultValue(false)]
        public bool ShowImageOnTop
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.p672IZl7B0o;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.p672IZl7B0o = value;
        }
    }
}

