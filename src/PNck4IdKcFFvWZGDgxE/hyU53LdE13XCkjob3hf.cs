namespace PNck4IdKcFFvWZGDgxE
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class hyU53LdE13XCkjob3hf : ListBox
    {
        private bool WPUFl3G5qv;
        private StyleCollection g4oFkTBVu6;
        private EventHandler gqeF82UuQy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public hyU53LdE13XCkjob3hf()
        {
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.ItemHeight = 0x20;
            base.IntegralHeight = false;
            base.Size = new Size(150, 300);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void NwVFYJ0L6C(EventHandler  )
        {
            EventHandler objA = this.gqeF82UuQy;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.gqeF82UuQy, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDrawItem(DrawItemEventArgs  )
        {
             .DrawBackground();
            Graphics g =  .Graphics;
            if ( .Index >= 0)
            {
                string str = (string) base.Items[ .Index];
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Bounds = new RectangleF((float) ( .Bounds.Left + 2), (float) ( .Bounds.Top + 2), (float) ( .Bounds.Width - 4), (float) ( .Bounds.Height - 4));
                    obj2.Text = str;
                    obj2.HorzAlign = HorzAlign.Center;
                    obj2.VertAlign = VertAlign.Center;
                    if (this.g4oFkTBVu6 != null)
                    {
                        int index = this.g4oFkTBVu6.IndexOf(str);
                        if (index != -1)
                        {
                            obj2.ApplyStyle(this.g4oFkTBVu6[index]);
                        }
                    }
                    using (GraphicCache cache = new GraphicCache())
                    {
                        obj2.Draw(new FRPaintEventArgs(g, 1f, 1f, cache));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSelectedIndexChanged(EventArgs  )
        {
            base.OnSelectedIndexChanged( );
            if (!this.WPUFl3G5qv && (this.gqeF82UuQy != null))
            {
                this.gqeF82UuQy(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PL2FpXLI7P(EventHandler  )
        {
            EventHandler objA = this.gqeF82UuQy;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.gqeF82UuQy, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qxAF2dhYPP()
        {
            base.Items.Clear();
            base.Items.Add(Res.Get("Designer,Toolbar,Style,NoStyle"));
            foreach (FastReport.Style style in this.g4oFkTBVu6)
            {
                base.Items.Add(style.Name);
            }
        }

        public string Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.SelectedIndex >= 1) ? ((string) base.Items[this.SelectedIndex]) : "";
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.WPUFl3G5qv = true;
                int index = base.Items.IndexOf(value);
                this.SelectedIndex = (index != -1) ? index : 0;
                this.WPUFl3G5qv = false;
            }
        }

        public StyleCollection Styles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.g4oFkTBVu6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.g4oFkTBVu6 = value;
                if (value != null)
                {
                    this.qxAF2dhYPP();
                }
            }
        }
    }
}

