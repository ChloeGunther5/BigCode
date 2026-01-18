namespace FastReport.Map
{
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class ColorScale : ScaleBase
    {
        private ColorRanges G2PIsA5wvSt;
        private string awYIsl42tme = "0";
        private bool M8DIsk727hb = true;
        private string xGnIs85FkQf = Res.Get("Forms,MapEditor,MapEditorControl,ColorScale,NoData");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color aoxIsoH1A2L(Color  , Color  , float  ) => 
            Color.FromArgb((byte) (( .R * (1f -  )) + ( .R *  )), (byte) (( .G * (1f -  )) + ( .G *  )), (byte) (( .B * (1f -  )) + ( .B *  )));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(ScaleBase src)
        {
            base.Assign(src);
            ColorScale scale = src as ColorScale;
            this.Format = scale.Format;
            this.HideIfNoData = scale.HideIfNoData;
            this.NoDataText = scale.NoDataText;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override unsafe SizeF CalcSize()
        {
            SizeF ef = base.CalcSize();
            float num = this.i7HIsYJKkLr(true);
            if (ef.Width < num)
            {
                ef.Width = num;
            }
            SizeF* efPtr1 = &ef;
            efPtr1.Height += 60f;
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e, MapObject parent)
        {
            bool flag = ((this.Data == null) || (this.Data.RangeCount == 0)) || this.Data.Ranges[0].Ocr91lsxud();
            if (!flag || !this.HideIfNoData)
            {
                base.Draw(e, parent);
                Pen pen = e.Cache.GetPen(base.BorderColor, e.ScaleX, DashStyle.Solid);
                Brush brush = e.Cache.GetBrush(base.TextColor);
                Font font = e.Cache.GetFont(base.Font.Name, parent.IsPrinting ? base.Font.Size : (((base.Font.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), base.Font.Style);
                StringFormat format = e.Cache.GetStringFormat(StringAlignment.Center, StringAlignment.Near, StringTrimming.EllipsisCharacter, StringFormatFlags.NoWrap, 0f, 0f);
                RectangleF layoutRectangle = base.EXiykdcebU(parent);
                if (flag)
                {
                    layoutRectangle.Offset(0f, layoutRectangle.Height - 36f);
                    e.Graphics.DrawString(this.NoDataText, font, brush, layoutRectangle, format);
                }
                else
                {
                    float num = this.i7HIsYJKkLr(false);
                    float num2 = (layoutRectangle.Width - num) / 2f;
                    float num3 = layoutRectangle.Height - 36f;
                    float num4 = this.YkPIspNw9LJ();
                    float num5 = 16f;
                    bool flag2 = false;
                    double[] numArray = new double[this.Data.RangeCount + 1];
                    Color[] colorArray = new Color[this.Data.RangeCount];
                    for (int i = 0; i < this.Data.RangeCount; i++)
                    {
                        ColorRange range = this.Data.Ranges[i];
                        numArray[i] = range.StartValue;
                        colorArray[i] = range.Color;
                        if (i == (this.Data.RangeCount - 1))
                        {
                            numArray[i + 1] = range.EndValue;
                        }
                    }
                    for (int j = 0; j < numArray.Length; j++)
                    {
                        RectangleF rect = new RectangleF((layoutRectangle.Left + num2) * e.ScaleX, (layoutRectangle.Top + num3) * e.ScaleY, num4 * e.ScaleX, num5 * e.ScaleY);
                        if (j < (numArray.Length - 1))
                        {
                            using (LinearGradientBrush brush2 = new LinearGradientBrush(rect, colorArray[j], this.aoxIsoH1A2L(colorArray[j], Color.White, 0.5f), 270f))
                            {
                                e.Graphics.FillRectangle(brush2, rect);
                            }
                            e.Graphics.DrawRectangle(pen, rect.Left, rect.Top, rect.Width, rect.Height);
                        }
                        e.Graphics.DrawLine(pen, rect.Left, flag2 ? rect.Top : rect.Bottom, rect.Left, flag2 ? (rect.Top - 3f) : (rect.Bottom + 3f));
                        string text = numArray[j].ToString(this.Format);
                        SizeF ef3 = e.Graphics.MeasureString(text, font);
                        e.Graphics.DrawString(text, font, brush, rect.Left - (ef3.Width / 2f), flag2 ? ((rect.Top - ef3.Height) - 2f) : (rect.Bottom + 3f));
                        flag2 = !flag2;
                        num2 += num4;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float i7HIsYJKkLr(bool  ) => 
            (this.Data == null) ? 0f : ((this.Data.RangeCount + (  ? 2 : 0)) * this.YkPIspNw9LJ());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, ScaleBase diff)
        {
            ColorScale scale = diff as ColorScale;
            base.Serialize(writer, prefix, diff);
            if (this.Format != scale.Format)
            {
                writer.WriteStr(prefix + ".Format", this.Format);
            }
            if (this.HideIfNoData != scale.HideIfNoData)
            {
                writer.WriteBool(prefix + ".HideIfNoData", this.HideIfNoData);
            }
            if (this.NoDataText != scale.NoDataText)
            {
                writer.WriteStr(prefix + ".NoDataText", this.NoDataText);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float YkPIspNw9LJ()
        {
            if ((this.Data == null) || (this.Data.RangeCount <= 0))
            {
                return 0f;
            }
            double endValue = this.Data.Ranges[this.Data.RangeCount - 1].EndValue;
            if (this.Data.Ranges[this.Data.RangeCount - 1].i3H9vOGXUb())
            {
                endValue = 100000.0;
            }
            float num2 = FNF0rwJJ4ldsuMELpeu.dOFISsYl01Y(endValue.ToString(this.Format), base.Font).Width + 16f;
            if (num2 < 50f)
            {
                num2 = 50f;
            }
            return (num2 / 2f);
        }

        [Browsable(false)]
        public ColorRanges Data
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G2PIsA5wvSt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G2PIsA5wvSt = value;
        }

        public string Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.awYIsl42tme;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.awYIsl42tme = value;
        }

        [DefaultValue(true)]
        public bool HideIfNoData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.M8DIsk727hb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.M8DIsk727hb = value;
        }

        public string NoDataText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xGnIs85FkQf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xGnIs85FkQf = value;
        }
    }
}

