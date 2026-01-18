namespace xjD4BZ7Ds7rQo4lPj1
{
    using aWoxVIy6gay3mT4ghC;
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using t2vxSIWhARZMqjrjPk;

    internal class II3v5KT9RSZ6PW6pfg : Control
    {
        private FastReport.Border mtFVTfc875;
        private KXOLJLGD7uh04H1f84 fIgVs1shmZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public II3v5KT9RSZ6PW6pfg()
        {
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = SystemColors.Window;
            base.Size = new Size(160, 0x5e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void e4gVN47u5O(KXOLJLGD7uh04H1f84  )
        {
            KXOLJLGD7uh04H1f84 objA = this.fIgVs1shmZ;
            while (true)
            {
                KXOLJLGD7uh04H1f84 comparand = objA;
                KXOLJLGD7uh04H1f84 kxoljlgduhhf3 = comparand -  ;
                objA = Interlocked.CompareExchange<KXOLJLGD7uh04H1f84>(ref this.fIgVs1shmZ, kxoljlgduhhf3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            BorderLines none = BorderLines.None;
            if (( .X > 12) && (( .X < (base.Width - 12)) && (( .Y > 5) && ( .Y < 0x12))))
            {
                none = BorderLines.Top;
            }
            else if (( .X > 12) && (( .X < (base.Width - 12)) && (( .Y > (base.Height - 0x12)) && ( .Y < (base.Height - 5)))))
            {
                none = BorderLines.Bottom;
            }
            else if (( .X > 5) && (( .X < 0x12) && (( .Y > 12) && ( .Y < (base.Height - 12)))))
            {
                none = BorderLines.Left;
            }
            else if (( .X > (base.Width - 0x12)) && (( .X < (base.Width - 5)) && (( .Y > 12) && ( .Y < (base.Height - 12)))))
            {
                none = BorderLines.Right;
            }
            if ((this.Border != null) && (this.fIgVs1shmZ != null))
            {
                this.fIgVs1shmZ(this, new KOMQMsREOgHxBYr90X(this.Border, none, (this.Border.Lines & none) == BorderLines.None));
                this.Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            Graphics g =  .Graphics;
            Pen controlDark = new Pen(Color.FromArgb(0x7f, 0x9d, 0xb9));
            g.DrawRectangle(controlDark, 0, 0, base.Width - 1, base.Height - 1);
            controlDark.Dispose();
            controlDark = SystemPens.ControlDark;
            g.DrawLine(controlDark, 10, 10, 10, 5);
            g.DrawLine(controlDark, 10, 10, 5, 10);
            g.DrawLine(controlDark, 10, base.Height - 11, 10, base.Height - 6);
            g.DrawLine(controlDark, 10, base.Height - 11, 5, base.Height - 11);
            g.DrawLine(controlDark, base.Width - 11, 10, base.Width - 11, 5);
            g.DrawLine(controlDark, base.Width - 11, 10, base.Width - 6, 10);
            g.DrawLine(controlDark, (int) (base.Width - 11), (int) (base.Height - 11), (int) (base.Width - 11), (int) (base.Height - 6));
            g.DrawLine(controlDark, (int) (base.Width - 11), (int) (base.Height - 11), (int) (base.Width - 6), (int) (base.Height - 11));
            StringFormat format = new StringFormat {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(Res.Get("Misc,Sample"), this.Font, SystemBrushes.WindowText, this.DisplayRectangle, format);
            format.Dispose();
            if (this.Border != null)
            {
                using (GraphicCache cache = new GraphicCache())
                {
                    this.Border.Draw(new FRPaintEventArgs(g, 1f, 1f, cache), new RectangleF(10f, 10f, (float) (base.Width - 0x15), (float) (base.Height - 0x15)));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rHMVvSVwbT(KXOLJLGD7uh04H1f84  )
        {
            KXOLJLGD7uh04H1f84 objA = this.fIgVs1shmZ;
            while (true)
            {
                KXOLJLGD7uh04H1f84 comparand = objA;
                KXOLJLGD7uh04H1f84 kxoljlgduhhf3 = comparand +  ;
                objA = Interlocked.CompareExchange<KXOLJLGD7uh04H1f84>(ref this.fIgVs1shmZ, kxoljlgduhhf3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mtFVTfc875;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mtFVTfc875 = value;
        }
    }
}

