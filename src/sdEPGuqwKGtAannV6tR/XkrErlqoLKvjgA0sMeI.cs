namespace sdEPGuqwKGtAannV6tR
{
    using FastReport;
    using FastReport.Utils;
    using FXb4LJqQER8VOA94ptR;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class XkrErlqoLKvjgA0sMeI : rtRwu2qBO9eHBh3XGy3
    {
        private PointF qbD2qeYtDK0;
        private bool vSu2qbf7LuL;
        private bool CsP2qw00atv;
        private int cIe2qhKsi8X;
        private BandBase zkk2qFgSKqn;
        private bool hNK2qDBAg1e;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XkrErlqoLKvjgA0sMeI(k90lmsFeeEX6VpLmpu7  ) : base( )
        {
            this.cIe2qhKsi8X = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F5u2qWbBMsI(bool  )
        {
            float num = this.zkk2qFgSKqn.Guides[this.cIe2qhKsi8X];
            if (  || ((num < 0f) || (num > this.zkk2qFgSKqn.Height)))
            {
                this.zkk2qFgSKqn.Guides.RemoveAt(this.cIe2qhKsi8X);
            }
            this.cIe2qhKsi8X = -1;
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h0A2qGDhCHj(float  )
        {
            base.jjF2qMGVvwU().Guides.h5y2JvFBRcM(this.zkk2qFgSKqn, this.cIe2qhKsi8X,  );
            float num = this.zkk2qFgSKqn.Guides[this.cIe2qhKsi8X] +  ;
            this.zkk2qFgSKqn.Guides[this.cIe2qhKsi8X] = Converter.DecreasePrecision(num, 2);
            base.jjF2qMGVvwU().Refresh();
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lWP2qETyQFv(Graphics  , BandBase  )
        {
            FloatCollection guides =  .Guides;
            if (guides != null)
            {
                for (int i = 0; i < guides.Count; i++)
                {
                    Bitmap image = Res.GetImage((!ReferenceEquals( , this.zkk2qFgSKqn) || (i != this.cIe2qhKsi8X)) ? 0x49 : 0xad);
                     .DrawImage(image, 0x10, (int) Math.Round((double) ((base.Offset + (( .Top + guides[i]) * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx)) - 4f)));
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
                this.qbD2qeYtDK0 = new PointF(((float)  .X) / num, ((float)  .Y) / num);
                this.vSu2qbf7LuL = true;
                this.CsP2qw00atv = false;
                if ((this.zkk2qFgSKqn != null) && (this.cIe2qhKsi8X != -1))
                {
                    base.jjF2qMGVvwU().Guides.o642JO14x53(this.zkk2qFgSKqn, this.cIe2qhKsi8X);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseLeave(EventArgs  )
        {
            base.OnMouseLeave( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu() && (!this.vSu2qbf7LuL && (this.cIe2qhKsi8X != -1)))
            {
                this.cIe2qhKsi8X = -1;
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
                    if ( .Button == MouseButtons.Left)
                    {
                        float num4 = (((float)  .X) / num) - this.qbD2qeYtDK0.X;
                        float num5 = (((float)  .Y) / num) - this.qbD2qeYtDK0.Y;
                        if (base.NN42q5F6rPB(ref num4, ref num5))
                        {
                            if (this.zkk2qFgSKqn != null)
                            {
                                if (this.hNK2qDBAg1e)
                                {
                                    this.CsP2qw00atv = true;
                                    this.oTv2q3NsXi8(num5);
                                }
                                else if (this.cIe2qhKsi8X != -1)
                                {
                                    this.CsP2qw00atv = true;
                                    this.h0A2qGDhCHj(num5);
                                }
                            }
                            PointF* tfPtr1 = &this.qbD2qeYtDK0;
                            tfPtr1.X += num4;
                            PointF* tfPtr2 = &this.qbD2qeYtDK0;
                            tfPtr2.Y += num5;
                        }
                    }
                }
                else
                {
                    float num2 = ( .Y - base.Offset) / num;
                    this.Cursor = Cursors.Default;
                    this.hNK2qDBAg1e = false;
                    this.cIe2qhKsi8X = -1;
                    this.zkk2qFgSKqn = this.ORp2q9U7Ps3(num2);
                    if (this.zkk2qFgSKqn != null)
                    {
                        if ((num2 > (this.zkk2qFgSKqn.Bottom - 1f)) && (num2 < (this.zkk2qFgSKqn.Bottom + (gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM ? ((float) BandBase.Pyp2pDaJI5O) : ((float) 4)))))
                        {
                            this.hNK2qDBAg1e = true;
                            this.Cursor = Cursors.HSplit;
                        }
                        else
                        {
                            FloatCollection guides = this.zkk2qFgSKqn.Guides;
                            if (guides != null)
                            {
                                for (int i = 0; i < guides.Count; i++)
                                {
                                    if ((num2 > ((this.zkk2qFgSKqn.Top + guides[i]) - 5f)) && (num2 < ((this.zkk2qFgSKqn.Top + guides[i]) + 5f)))
                                    {
                                        this.cIe2qhKsi8X = i;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    this.Refresh();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            base.OnMouseUp( );
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu())
            {
                this.vSu2qbf7LuL = false;
                if (this.CsP2qw00atv)
                {
                    if (this.hNK2qDBAg1e)
                    {
                        this.zkk2qFgSKqn.xes2o6Plna4();
                    }
                    else
                    {
                        this.F5u2qWbBMsI(( .X < -5) || ( .X > (base.Width + 5)));
                    }
                    base.jjF2qMGVvwU().Designer.SetModified(null, this.hNK2qDBAg1e ? "ResizeBand" : "MoveGuide");
                }
                else if (( .X > 5) && ( .X < 20))
                {
                    float num = ( .Y - base.Offset) / gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                    BandBase base2 = this.ORp2q9U7Ps3(num);
                    if (base2 != null)
                    {
                        num -= base2.Top;
                        if (gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm)
                        {
                            num = ((int) (num / gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize)) * gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize;
                        }
                        base2.Guides ??= new FloatCollection();
                        base2.Guides.Add(num);
                        base.jjF2qMGVvwU().Designer.SetModified(null, "AddGuide");
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override unsafe void OnPaint(PaintEventArgs  )
        {
            if (!base.jjF2qMGVvwU().WYQ2KiXKFTu())
            {
                Graphics graphics =  .Graphics;
                float num = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                foreach (BandBase base2 in this.xj82qUNvVtG())
                {
                    graphics.FillRectangle(SystemBrushes.Window, new RectangleF(5f, base.Offset + (base2.Top * num), (float) (base.Width - 10), (base2.Height * num) + 1f));
                    this.oW12qjNkorr(graphics, base2.Top * num, base2.Height * num);
                    this.lWP2qETyQFv(graphics, base2);
                    if (gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM)
                    {
                        RectangleF ef = new RectangleF(5f, base.Offset + ((base2.Top - (BandBase.Pyp2pDaJI5O - 1)) * num), (float) (base.Width - 10), (BandBase.Pyp2pDaJI5O - 1) * num);
                        if (base2.Top == BandBase.Pyp2pDaJI5O)
                        {
                            ef.Y = 0f;
                            RectangleF* efPtr1 = &ef;
                            efPtr1.Height += num;
                        }
                        base2.kZs2oBhBTVW(graphics, ef, true);
                        if (base2.Top > BandBase.Pyp2pDaJI5O)
                        {
                            float num2 = (ef.Top + (ef.Height / 2f)) - 2f;
                            for (int i = 0; i < 6; i += 2)
                            {
                                graphics.DrawLine(SystemPens.ControlDarkDark, 9f, num2 + i, (float) (base.Width - 10), num2 + i);
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BandBase ORp2q9U7Ps3(float  )
        {
            BandBase base3;
            using (IEnumerator enumerator = this.xj82qUNvVtG().GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BandBase current = (BandBase) enumerator.Current;
                        if ((  < current.Top) || (  > (current.Bottom + (gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM ? ((float) BandBase.Pyp2pDaJI5O) : ((float) 4)))))
                        {
                            continue;
                        }
                        base3 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oTv2q3NsXi8(float  )
        {
            this.zkk2qFgSKqn.Height +=  ;
            this.zkk2qFgSKqn.xes2o6Plna4();
            base.jjF2qMGVvwU().y3L2KgnHOGV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oW12qjNkorr(Graphics  , float  , float  )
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
                if ((num8 == 0) || ((i % num8) != 0))
                {
                    if (num7 != 0)
                    {
                         .DrawLine(pen, (float) (6 + ((13 - num7) / 2)), base.Offset + num5, (float) (((6 + ((13 - num7) / 2)) + num7) - 1), base.Offset + num5);
                    }
                }
                else
                {
                    text = (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() != PageUnits.Millimeters) ? ((gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() != PageUnits.HundrethsOfInch) ? (i / 10).ToString() : (i * 10).ToString()) : i.ToString();
                    SizeF ef =  .MeasureString(text, font);
                    PointF point = new PointF((base.Width - ef.Height) - 7f, (base.Offset + num5) + (ef.Width / 2f));
                    GraphicsState gstate =  .Save();
                     .TranslateTransform(point.X + (ef.Height / 2f), point.Y + (ef.Width / 2f));
                     .RotateTransform(-90f);
                    point.X = ef.Width / 2f;
                    point.Y = -ef.Height / 2f;
                     .DrawString(text, font, windowText, point);
                     .Restore(gstate);
                }
                num5 += num3;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BandCollection xj82qUNvVtG()
        {
            BandCollection bands = new BandCollection();
            foreach (Base base2 in base.IGl2qSL4Q2s().Page.AllObjects)
            {
                if (base2 is BandBase)
                {
                    bands.Add(base2 as BandBase);
                }
            }
            return bands;
        }
    }
}

