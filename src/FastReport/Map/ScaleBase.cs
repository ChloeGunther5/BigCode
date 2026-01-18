namespace FastReport.Map
{
    using FastReport;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class ScaleBase
    {
        private FastReport.Border aWhy8cLGij = new FastReport.Border();
        private FillBase RMQy5bpSpe;
        private System.Drawing.Font MU2ynFUsbC;
        private Color TAZyXB1yXL;
        private string s85yMXa3CR;
        private System.Drawing.Font yduyicSDs1;
        private Color ArsySPk4r1;
        private Color ylBy7qMnES;
        private ScaleDock RkKy4XaiCr;
        private bool UEmy1fCoZH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ScaleBase()
        {
            this.aWhy8cLGij.Color = Color.Silver;
            this.aWhy8cLGij.Lines = BorderLines.All;
            this.RMQy5bpSpe = new SolidFill();
            (this.RMQy5bpSpe as SolidFill).Color = Color.White;
            this.ylBy7qMnES = Color.DarkGray;
            this.MU2ynFUsbC = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.TAZyXB1yXL = Color.Black;
            this.s85yMXa3CR = "";
            this.yduyicSDs1 = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.ArsySPk4r1 = Color.Black;
            this.UEmy1fCoZH = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(ScaleBase src)
        {
            this.Border = src.Border.Clone();
            this.Fill = src.Fill.Clone();
            this.TitleFont = src.TitleFont;
            this.TitleColor = src.TitleColor;
            this.TitleText = src.TitleText;
            this.Font = src.Font;
            this.TextColor = src.TextColor;
            this.BorderColor = src.BorderColor;
            this.Dock = src.Dock;
            this.Visible = src.Visible;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual unsafe SizeF CalcSize()
        {
            SizeF ef = new SizeF(100f, 0f);
            if (!string.IsNullOrEmpty(this.TitleText))
            {
                SizeF* efPtr1 = &ef;
                efPtr1.Height += FNF0rwJJ4ldsuMELpeu.dOFISsYl01Y(this.TitleText, this.TitleFont).Height + 4f;
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e, MapObject parent)
        {
            RectangleF rect = this.EXiykdcebU(parent);
            this.Fill.Draw(e, rect);
            this.Border.Draw(e, rect);
            if (!string.IsNullOrEmpty(this.TitleText))
            {
                Brush brush = e.Cache.GetBrush(this.TitleColor);
                System.Drawing.Font font = e.Cache.GetFont(this.TitleFont.Name, parent.IsPrinting ? this.TitleFont.Size : (((this.TitleFont.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), this.TitleFont.Style);
                RectangleF layoutRectangle = new RectangleF(rect.Left * e.ScaleX, (rect.Top + 3f) * e.ScaleY, rect.Width * e.ScaleX, rect.Height * e.ScaleY);
                e.Graphics.DrawString(this.TitleText, font, brush, layoutRectangle, e.Cache.GetStringFormat(StringAlignment.Center, StringAlignment.Near, StringTrimming.EllipsisCharacter, StringFormatFlags.NoWrap, 0f, 0f));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RectangleF EXiykdcebU(MapObject  )
        {
            float num =  .Width -  .Padding.Horizontal;
            float num2 =  .Height -  .Padding.Vertical;
            RectangleF ef = new RectangleF(new PointF( .AbsLeft +  .Padding.Left,  .AbsTop +  .Padding.Top), this.CalcSize());
            switch (this.Dock)
            {
                case ScaleDock.TopCenter:
                    ef.Offset((num - ef.Width) / 2f, 0f);
                    break;

                case ScaleDock.TopRight:
                    ef.Offset(num - ef.Width, 0f);
                    break;

                case ScaleDock.MiddleLeft:
                    ef.Offset(0f, (num2 - ef.Height) / 2f);
                    break;

                case ScaleDock.MiddleRight:
                    ef.Offset(num - ef.Width, (num2 - ef.Height) / 2f);
                    break;

                case ScaleDock.BottomLeft:
                    ef.Offset(0f, num2 - ef.Height);
                    break;

                case ScaleDock.BottomCenter:
                    ef.Offset((num - ef.Width) / 2f, num2 - ef.Height);
                    break;

                case ScaleDock.BottomRight:
                    ef.Offset(num - ef.Width, num2 - ef.Height);
                    break;

                default:
                    break;
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, ScaleBase diff)
        {
            this.Border.Serialize(writer, prefix + ".Border", diff.Border);
            this.Fill.Serialize(writer, prefix + ".Fill", diff.Fill);
            if (!this.TitleFont.Equals(diff.TitleFont))
            {
                writer.WriteValue(prefix + ".TitleFont", this.TitleFont);
            }
            if (this.TitleColor != diff.TitleColor)
            {
                writer.WriteValue(prefix + ".TitleColor", this.TitleColor);
            }
            if (this.TitleText != diff.TitleText)
            {
                writer.WriteStr(prefix + ".TitleText", this.TitleText);
            }
            if (!this.Font.Equals(diff.Font))
            {
                writer.WriteValue(prefix + ".Font", this.Font);
            }
            if (this.TextColor != diff.TextColor)
            {
                writer.WriteValue(prefix + ".TextColor", this.TextColor);
            }
            if (this.BorderColor != diff.BorderColor)
            {
                writer.WriteValue(prefix + ".BorderColor", this.BorderColor);
            }
            if (this.Dock != diff.Dock)
            {
                writer.WriteValue(prefix + ".Dock", this.Dock);
            }
            if (this.Visible != diff.Visible)
            {
                writer.WriteBool(prefix + ".Visible", this.Visible);
            }
        }

        public FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aWhy8cLGij;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Border");
                }
                this.aWhy8cLGij = value;
            }
        }

        [Editor(typeof(FillEditor), typeof(UITypeEditor))]
        public FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RMQy5bpSpe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Fill");
                }
                this.RMQy5bpSpe = value;
            }
        }

        [Category("Appearance")]
        public System.Drawing.Font TitleFont
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MU2ynFUsbC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("TitleFont");
                }
                this.MU2ynFUsbC = value;
            }
        }

        public Color TitleColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TAZyXB1yXL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TAZyXB1yXL = value;
        }

        public string TitleText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.s85yMXa3CR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.s85yMXa3CR = value;
        }

        [Category("Appearance")]
        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yduyicSDs1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Font");
                }
                this.yduyicSDs1 = value;
            }
        }

        public Color TextColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ArsySPk4r1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ArsySPk4r1 = value;
        }

        public Color BorderColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ylBy7qMnES;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ylBy7qMnES = value;
        }

        public ScaleDock Dock
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RkKy4XaiCr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RkKy4XaiCr = value;
        }

        [DefaultValue(true)]
        public bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UEmy1fCoZH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UEmy1fCoZH = value;
        }
    }
}

