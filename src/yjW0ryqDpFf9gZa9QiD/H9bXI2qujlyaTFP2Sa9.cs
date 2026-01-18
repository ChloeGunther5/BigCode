namespace yjW0ryqDpFf9gZa9QiD
{
    using FastReport.Utils;
    using FXb4LJqQER8VOA94ptR;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class H9bXI2qujlyaTFP2Sa9 : rtRwu2qBO9eHBh3XGy3
    {
        private PointF RXE2qs6u8M9;
        private bool QRK2qtwNe4Q;
        private bool k9k2qRZny2b;
        private int sMd2qChhDDB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public H9bXI2qujlyaTFP2Sa9(k90lmsFeeEX6VpLmpu7  ) : base( )
        {
            this.sMd2qChhDDB = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gDI2qLVAPOU(float  )
        {
            base.jjF2qMGVvwU().Guides.egd2JLXtH55(this.sMd2qChhDDB,  );
            float num = base.jjF2qMGVvwU().Page.Guides[this.sMd2qChhDDB] +  ;
            base.jjF2qMGVvwU().Page.Guides[this.sMd2qChhDDB] = Converter.DecreasePrecision(num, 2);
            base.jjF2qMGVvwU().Refresh();
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KXv2qNKkDd4(Graphics  )
        {
            FloatCollection guides = base.jjF2qMGVvwU().Page.Guides;
            if (guides != null)
            {
                for (int i = 0; i < guides.Count; i++)
                {
                    Bitmap image = Res.GetImage((i == this.sMd2qChhDDB) ? 0xae : 0x4a);
                     .DrawImage(image, (int) Math.Round((double) ((base.Offset + (guides[i] * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx)) - 4f)), 0x10);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            base.OnMouseDown( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu())
            {
                float num = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                this.RXE2qs6u8M9 = new PointF(((float)  .X) / num, ((float)  .Y) / num);
                this.QRK2qtwNe4Q = true;
                this.k9k2qRZny2b = false;
                if (this.sMd2qChhDDB != -1)
                {
                    base.jjF2qMGVvwU().Guides.HWR2JNN28y7(this.sMd2qChhDDB);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseLeave(EventArgs  )
        {
            base.OnMouseLeave( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu() && (!this.QRK2qtwNe4Q && (this.sMd2qChhDDB != -1)))
            {
                this.sMd2qChhDDB = -1;
                this.Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override unsafe void OnMouseMove(MouseEventArgs  )
        {
            base.OnMouseMove( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu())
            {
                float num = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                if ( .Button != MouseButtons.None)
                {
                    if (( .Button == MouseButtons.Left) && (this.sMd2qChhDDB != -1))
                    {
                        float num4 = (((float)  .X) / num) - this.RXE2qs6u8M9.X;
                        float num5 = (((float)  .Y) / num) - this.RXE2qs6u8M9.Y;
                        if (base.NN42q5F6rPB(ref num4, ref num5))
                        {
                            this.k9k2qRZny2b = true;
                            this.gDI2qLVAPOU(num4);
                            PointF* tfPtr1 = &this.RXE2qs6u8M9;
                            tfPtr1.X += num4;
                            PointF* tfPtr2 = &this.RXE2qs6u8M9;
                            tfPtr2.Y += num5;
                        }
                    }
                }
                else
                {
                    FloatCollection guides = base.jjF2qMGVvwU().Page.Guides;
                    if (guides != null)
                    {
                        float num2 = ( .X - base.Offset) / num;
                        this.sMd2qChhDDB = -1;
                        int num3 = 0;
                        while (true)
                        {
                            if (num3 < guides.Count)
                            {
                                if ((num2 <= (guides[num3] - 5f)) || (num2 >= (guides[num3] + 5f)))
                                {
                                    num3++;
                                    continue;
                                }
                                this.sMd2qChhDDB = num3;
                            }
                            this.Refresh();
                            return;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            base.OnMouseUp( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu() && this.QRK2qtwNe4Q)
            {
                this.QRK2qtwNe4Q = false;
                if (this.k9k2qRZny2b)
                {
                    this.yHU2qT4CpVF(( .Y < -5) || ( .Y > (base.Height + 5)));
                    base.jjF2qMGVvwU().Designer.SetModified(null, "MoveGuide");
                }
                else
                {
                    float num = ( .X - base.Offset) / gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                    if ((num < base.jjF2qMGVvwU().Width) && (( .Y > 5) && ( .Y < 20)))
                    {
                        if (gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm)
                        {
                            num = ((int) (num / gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize)) * gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize;
                        }
                        base.jjF2qMGVvwU().Page.Guides ??= new FloatCollection();
                        base.jjF2qMGVvwU().Page.Guides.Add(num);
                        base.jjF2qMGVvwU().Designer.SetModified(null, "AddGuide");
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu())
            {
                Graphics graphics =  .Graphics;
                graphics.SetClip(new RectangleF((float) base.Height, 0f, (float) (base.Width - base.Height), (float) base.Height));
                graphics.FillRectangle(SystemBrushes.Window, new RectangleF(base.Offset, 5f, (float) base.jjF2qMGVvwU().Width, (float) (base.Height - 10)));
                this.SuI2qvAUVf0(graphics, 0f, (float) base.jjF2qMGVvwU().Width);
                this.KXv2qNKkDd4(graphics);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SuI2qvAUVf0(Graphics  , float  , float  )
        {
            Font font = new Font("Tahoma", 576f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()));
            Brush windowText = SystemBrushes.WindowText;
            Pen pen = SystemPens.WindowText;
            int num = 5;
            int num2 = 10;
            float num3 = ((gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Millimeters) || (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Centimeters)) ? (Units.Millimeters * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx) : (Units.TenthsOfInch * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx);
            string text = (((int) Math.Round((double) (  / num3))) / 10).ToString();
            float width =  .MeasureString(text, font).Width;
            float num5 =  ;
            for (int i = 0; num5 < (  +  ); i++)
            {
                int num7 = 0;
                num7 = (i != 0) ? (((i % num2) != 0) ? (((i % num) != 0) ? 2 : 4) : 6) : 0;
                if ((num7 == 2) && ((num3 * num2) < 41f))
                {
                    num7 = 0;
                }
                if ((num7 == 4) && ((num3 * num2) < 21f))
                {
                    num7 = 0;
                }
                int num8 = 0;
                if (num7 == 6)
                {
                    num8 = (width <= ((num3 * num2) * 1.5f)) ? ((width <= ((num3 * num2) * 0.7f)) ? num2 : (num2 * 2)) : (num2 * 4);
                }
                if ((num8 != 0) && ((i % num8) == 0))
                {
                    text = (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() != PageUnits.Millimeters) ? ((gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() != PageUnits.HundrethsOfInch) ? (i / 10).ToString() : (i * 10).ToString()) : i.ToString();
                    SizeF ef =  .MeasureString(text, font);
                     .DrawString(text, font, windowText, new PointF(((base.Offset + num5) - (ef.Width / 2f)) + 1f, 7f));
                }
                else if (num7 != 0)
                {
                     .DrawLine(pen, base.Offset + num5, (float) (6 + ((13 - num7) / 2)), base.Offset + num5, (float) (((6 + ((13 - num7) / 2)) + num7) - 1));
                }
                num5 += num3;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yHU2qT4CpVF(bool  )
        {
            float num = base.jjF2qMGVvwU().Page.Guides[this.sMd2qChhDDB];
            if (  || ((num < 0f) || (num > (((float) base.jjF2qMGVvwU().Width) / gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))))
            {
                base.jjF2qMGVvwU().Page.Guides.RemoveAt(this.sMd2qChhDDB);
            }
            this.sMd2qChhDDB = -1;
            this.Refresh();
        }
    }
}

