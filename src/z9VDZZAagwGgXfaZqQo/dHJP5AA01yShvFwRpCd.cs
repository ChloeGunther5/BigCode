namespace z9VDZZAagwGgXfaZqQo
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class dHJP5AA01yShvFwRpCd : Control
    {
        private LineStyle[] MZ02GXtNPoY;
        private LineStyle I5C2GMN2N3Y;
        private float IdH2GielXJI;
        private Color ku42GSrBxZY;
        private bool Rec2G7m58Tx;
        private EventHandler S1F2G4wL5JO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public dHJP5AA01yShvFwRpCd()
        {
            LineStyle[] styleArray = new LineStyle[6];
            styleArray[1] = LineStyle.Dash;
            styleArray[2] = LineStyle.Dot;
            styleArray[3] = LineStyle.DashDot;
            styleArray[4] = LineStyle.DashDotDot;
            styleArray[5] = LineStyle.Double;
            this.MZ02GXtNPoY = styleArray;
            this.ku42GSrBxZY = Color.Black;
            this.IdH2GielXJI = 1f;
            this.Rec2G7m58Tx = true;
            this.BackColor = SystemColors.Window;
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            base.Size = new Size(70, 100);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void lZo2G8YMt5B(EventHandler  )
        {
            EventHandler objA = this.S1F2G4wL5JO;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.S1F2G4wL5JO, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void N622G5BbphX(EventHandler  )
        {
            EventHandler objA = this.S1F2G4wL5JO;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.S1F2G4wL5JO, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            int index = ( .Y - 4) / 15;
            if (index < 0)
            {
                index = 0;
            }
            if (index > (this.MZ02GXtNPoY.Length - 1))
            {
                index = this.MZ02GXtNPoY.Length - 1;
            }
            this.Style = this.MZ02GXtNPoY[index];
            if (this.S1F2G4wL5JO != null)
            {
                this.S1F2G4wL5JO(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen = null;
            if (this.Rec2G7m58Tx)
            {
                pen = new Pen(Color.FromArgb(0x7f, 0x9d, 0xb9));
                graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
                pen.Dispose();
            }
            for (int i = 0; i < this.MZ02GXtNPoY.Length; i++)
            {
                if (this.MZ02GXtNPoY[i] == this.I5C2GMN2N3Y)
                {
                    this.OOQ2G2cJCpV(graphics, new Rectangle(4, (i * 15) + 4, base.Width - 9, 15));
                }
                pen = new Pen(this.ku42GSrBxZY, (this.IdH2GielXJI < 1.5f) ? 1.5f : this.IdH2GielXJI);
                DashStyle[] styleArray2 = new DashStyle[6];
                styleArray2[1] = DashStyle.Dash;
                styleArray2[2] = DashStyle.Dot;
                styleArray2[3] = DashStyle.DashDot;
                styleArray2[4] = DashStyle.DashDotDot;
                pen.DashStyle = styleArray2[(int) this.MZ02GXtNPoY[i]];
                if (this.MZ02GXtNPoY[i] == LineStyle.Double)
                {
                    pen.Width *= 2.5f;
                    pen.CompoundArray = new float[] { 0f, 0.4f, 0.6f, 1f };
                }
                graphics.DrawLine(pen, 8, (i * 15) + 12, base.Width - 8, (i * 15) + 12);
                pen.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OOQ2G2cJCpV(Graphics  , Rectangle  )
        {
            Brush brush = new SolidBrush(Color.FromArgb(0xc1, 210, 0xee));
             .FillRectangle(brush,  );
            Pen pen = new Pen(Color.FromArgb(0x31, 0x6a, 0xc5));
             .DrawRectangle(pen,  );
            brush.Dispose();
            pen.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void tJh2GlNR1Q6(bool  )
        {
            this.Rec2G7m58Tx =  ;
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Ubs2GAoHHM8() => 
            this.Rec2G7m58Tx;

        public LineStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.I5C2GMN2N3Y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.I5C2GMN2N3Y = value;
                this.Refresh();
            }
        }

        public float LineWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IdH2GielXJI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.IdH2GielXJI = value;
                this.Refresh();
            }
        }

        public Color LineColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ku42GSrBxZY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ku42GSrBxZY = value;
                this.Refresh();
            }
        }
    }
}

