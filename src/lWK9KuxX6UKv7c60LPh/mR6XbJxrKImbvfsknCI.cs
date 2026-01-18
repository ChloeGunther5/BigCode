namespace lWK9KuxX6UKv7c60LPh
{
    using FastReport.Utils;
    using sJiuhZJIGNcRoooFEuP;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class mR6XbJxrKImbvfsknCI : Control
    {
        private int aZgOCRlQIY;
        private bool Ps7Oj7VVXM;
        private NumericUpDown DlrOEsikFk = new NumericUpDown();
        private bool OkCOU1kVo2;
        private bool W2oO9XQM8J;
        private EventHandler yqnOGHe1E0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public mR6XbJxrKImbvfsknCI()
        {
            this.DlrOEsikFk.Maximum = 360M;
            this.DlrOEsikFk.Increment = 15M;
            this.DlrOEsikFk.ValueChanged += new EventHandler(this.jdpOiyTCQK);
            base.Controls.Add(this.DlrOEsikFk);
            this.Ps7Oj7VVXM = true;
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            base.Size = new Size(100, 130);
            this.BackColor = SystemColors.Window;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FyDOSwe6FJ()
        {
            this.OkCOU1kVo2 = true;
            if (this.yqnOGHe1E0 != null)
            {
                this.yqnOGHe1E0(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i1VOM2EbQM(int  , int  )
        {
            int num2 = Math.Min(base.Width, base.Height - 30) / 2;
            int num3 = num2;
            int num4 = ((  - num2) == 0) ? ((  > num3) ? 90 : 270) : ((int) ((Math.Atan2((double) (  - num3), (double) (  - num2)) * 180.0) / 3.1415926535897931));
            this.Angle = ((int) Math.Round((double) (((float) num4) / 15f))) * 15;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jdpOiyTCQK(object  , EventArgs  )
        {
            if (!this.W2oO9XQM8J)
            {
                this.Angle = (int) this.DlrOEsikFk.Value;
                this.FyDOSwe6FJ();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool K7IO1FuDgw() => 
            this.Ps7Oj7VVXM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool LEZONxtD4d() => 
            this.OkCOU1kVo2;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void lqpOsLoT6b(EventHandler  )
        {
            EventHandler objA = this.yqnOGHe1E0;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.yqnOGHe1E0, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnLayout(LayoutEventArgs  )
        {
            base.OnLayout( );
            this.DlrOEsikFk.Location = new Point(10, base.Height - 30);
            this.DlrOEsikFk.Size = new Size(base.Width - 20, 20);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            this.i1VOM2EbQM( .X,  .Y);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseMove(MouseEventArgs  )
        {
            if ( .Button == MouseButtons.Left)
            {
                this.i1VOM2EbQM( .X,  .Y);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            this.FyDOSwe6FJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen = null;
            if (this.Ps7Oj7VVXM)
            {
                using (pen = new Pen(Color.FromArgb(0x7f, 0x9d, 0xb9)))
                {
                    graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
                }
            }
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int num = Math.Min(base.Width, base.Height - 30);
            int num2 = num / 2;
            int num3 = num2;
            int num4 = (num / 2) - 10;
            pen = new Pen(Color.Silver) {
                DashStyle = DashStyle.Dot
            };
            graphics.DrawEllipse(pen, 10, 10, num - 20, num - 20);
            pen.Dispose();
            for (int i = 0; i < 360; i += 0x2d)
            {
                Rectangle rect = new Rectangle((num2 + ((int) (Math.Cos(0.017453292519943295 * i) * num4))) - 2, (num3 + ((int) (Math.Sin(0.017453292519943295 * i) * num4))) - 2, 4, 4);
                graphics.FillEllipse((i == this.aZgOCRlQIY) ? Brushes.DarkOrange : SystemBrushes.Window, rect);
                graphics.DrawEllipse((i == this.aZgOCRlQIY) ? Pens.DarkOrange : Pens.Black, rect);
            }
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                ypNZjjJKZqZf4VDCoqG.y4oINuaG7wB(Res.Get("Misc,Sample"), graphics, this.Font, SystemBrushes.WindowText, SystemPens.WindowText, new RectangleF((float) ((num2 - num4) + 1), (float) ((num3 - num4) + 1), (float) (num4 * 2), (float) (num4 * 2)), format, this.aZgOCRlQIY, 1f);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pKKOOlt47O(bool  )
        {
            this.Ps7Oj7VVXM =  ;
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void YOoOLr4yvL(bool  )
        {
            this.OkCOU1kVo2 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zdUOt6Tmnx(EventHandler  )
        {
            EventHandler objA = this.yqnOGHe1E0;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.yqnOGHe1E0, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aZgOCRlQIY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.W2oO9XQM8J = true;
                if (value < 0)
                {
                    value += 360;
                }
                this.aZgOCRlQIY = value % 360;
                this.DlrOEsikFk.Value = this.aZgOCRlQIY;
                this.Refresh();
                this.W2oO9XQM8J = false;
            }
        }
    }
}

