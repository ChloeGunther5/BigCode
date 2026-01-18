namespace BXOGfgFjve9LrSu4rkC
{
    using FastReport;
    using FastReport.Utils;
    using GoBmUcGK5kIE8Q33lTJ;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class y7Cd1DF3gYZIe91WiHD : UserControl
    {
        private TextBox NWvI5rXIeFg = new TextBox();
        private Button ExyI5cc8DTN;
        private int MWWI5JMWH7a;
        private FastReport.Report Wf0I5zsoXhr;
        private pe5N7AGE82OkZGmQ2N5 EV5InZsYGZ6;
        private Timer DIkIn2wfRsY;
        private int LOxInIQMD5s;
        private EventHandler EZaIngvDbF3;
        private EventHandler UBjInV6GTi4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public y7Cd1DF3gYZIe91WiHD()
        {
            this.NWvI5rXIeFg.BorderStyle = BorderStyle.None;
            this.MWWI5JMWH7a = this.NWvI5rXIeFg.Height;
            this.NWvI5rXIeFg.TextChanged += new EventHandler(this.Km6I5KOU0cS);
            base.Controls.Add(this.NWvI5rXIeFg);
            this.ExyI5cc8DTN = new Button();
            this.ExyI5cc8DTN.FlatStyle = FlatStyle.Flat;
            this.ExyI5cc8DTN.FlatAppearance.BorderSize = 0;
            this.ExyI5cc8DTN.Image = Res.GetImage(0xb6);
            this.ExyI5cc8DTN.Click += new EventHandler(this.slII50VioFS);
            base.Controls.Add(this.ExyI5cc8DTN);
            this.EV5InZsYGZ6 = new pe5N7AGE82OkZGmQ2N5();
            this.EV5InZsYGZ6.vuOgZAM1m3T().ShowColumns = false;
            this.EV5InZsYGZ6.vuOgZAM1m3T().ShowDataSources = false;
            this.EV5InZsYGZ6.vuOgZAM1m3T().ShowRelations = false;
            this.EV5InZsYGZ6.vuOgZAM1m3T().ShowParameters = true;
            this.EV5InZsYGZ6.tcEgZXnbDSR(new EventHandler(this.MkQI5aQxMGN));
            this.EV5InZsYGZ6.Closed += new ToolStripDropDownClosedEventHandler(this.Wk1I5mtZyKm);
            this.DIkIn2wfRsY = new Timer();
            this.DIkIn2wfRsY.Interval = 50;
            this.DIkIn2wfRsY.Tick += new EventHandler(this.aa9I5P4HByy);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            this.OnResize(EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aa9I5P4HByy(object  , EventArgs  )
        {
            base.FindForm().BringToFront();
            this.NWvI5rXIeFg.Focus();
            this.NWvI5rXIeFg.Select(this.Text.Length, 0);
            this.DIkIn2wfRsY.Stop();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void B5AI5dHVDep(EventHandler  )
        {
            EventHandler objA = this.EZaIngvDbF3;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.EZaIngvDbF3, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void csuI5H9HQvL()
        {
            if (this.NWvI5rXIeFg != null)
            {
                this.NWvI5rXIeFg.Location = new Point(3, 3);
                this.NWvI5rXIeFg.Width = (base.Width - base.Height) - 3;
            }
            if (this.ExyI5cc8DTN != null)
            {
                this.ExyI5cc8DTN.Location = new Point((base.Width - base.Height) + 1, 1);
                this.ExyI5cc8DTN.Size = new Size(base.Height - 2, base.Height - 2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if ( )
            {
                if (this.DIkIn2wfRsY != null)
                {
                    this.DIkIn2wfRsY.Dispose();
                }
                this.DIkIn2wfRsY = null;
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FYOI5BIbf1s(EventHandler  )
        {
            EventHandler objA = this.UBjInV6GTi4;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.UBjInV6GTi4, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Km6I5KOU0cS(object  , EventArgs  )
        {
            if (this.EZaIngvDbF3 != null)
            {
                this.EZaIngvDbF3(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Ly4I5yHP28A(EventHandler  )
        {
            EventHandler objA = this.UBjInV6GTi4;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.UBjInV6GTi4, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MkQI5aQxMGN(object  , EventArgs  )
        {
            this.Text = string.IsNullOrEmpty(this.EV5InZsYGZ6.Column) ? "" : this.EV5InZsYGZ6.Column;
            this.DIkIn2wfRsY.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nEAI5QwvZyr(EventHandler  )
        {
            EventHandler objA = this.EZaIngvDbF3;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.EZaIngvDbF3, handler3, comparand);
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
            this.csuI5H9HQvL();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            graphics.FillRectangle(base.Enabled ? SystemBrushes.Window : SystemBrushes.Control, this.DisplayRectangle);
            if (base.Enabled)
            {
                ControlPaint.DrawVisualStyleBorder(graphics, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
            }
            else
            {
                graphics.DrawRectangle(SystemPens.InactiveBorder, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetBoundsCore(int  , int  , int  , int  , BoundsSpecified  )
        {
              = this.MWWI5JMWH7a + 1;
            base.SetBoundsCore( ,  ,  ,  ,  );
            this.csuI5H9HQvL();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void slII50VioFS(object  , EventArgs  )
        {
            if (Math.Abs((int) (Environment.TickCount - this.LOxInIQMD5s)) >= 100)
            {
                if (this.UBjInV6GTi4 != null)
                {
                    this.UBjInV6GTi4(this, EventArgs.Empty);
                }
                this.EV5InZsYGZ6.Column = this.Text;
                this.EV5InZsYGZ6.ydZgZYHM7s4(base.Width, 250);
                this.EV5InZsYGZ6.Show(this, new Point(0, base.Height));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wk1I5mtZyKm(object  , ToolStripDropDownClosedEventArgs  )
        {
            this.LOxInIQMD5s = Environment.TickCount;
        }

        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NWvI5rXIeFg.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NWvI5rXIeFg.Text = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Wf0I5zsoXhr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Wf0I5zsoXhr = value;
                this.EV5InZsYGZ6.hAAgZpOkx6p(value);
            }
        }
    }
}

