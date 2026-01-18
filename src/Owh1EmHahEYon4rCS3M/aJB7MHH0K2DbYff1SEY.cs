namespace Owh1EmHahEYon4rCS3M
{
    using FastReport;
    using FastReport.Utils;
    using GQDOtyyWsOV8guHWdgh;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class aJB7MHH0K2DbYff1SEY : ListBox
    {
        private bool Nml09q4vkb;
        private uW6I93yR9jcX8pBfCVJ lrJ0Gqr6FW;
        private EventHandler Bkt03EiLiy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aJB7MHH0K2DbYff1SEY()
        {
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.ItemHeight = 0x13;
            base.IntegralHeight = false;
            base.Size = new Size(150, 300);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Od20jCDEZF(EventHandler  )
        {
            EventHandler objA = this.Bkt03EiLiy;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Bkt03EiLiy, handler3, comparand);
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
            Graphics graphics =  .Graphics;
            if ( .Index >= 0)
            {
                string str = (string) base.Items[ .Index];
                int index = this.lrJ0Gqr6FW.IndexOf(str);
                if (index != -1)
                {
                    str = Res.Get("ComponentsMisc,Matrix," + str);
                }
                Image image = (index == -1) ? Res.GetImage(0x4c) : this.Styles.LpNgnRRo6Rf(index);
                 .Graphics.DrawImage(image, (int) ( .Bounds.X + 2), (int) ( .Bounds.Y + 1));
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                     .Graphics.DrawString(str,  .Font, brush, (float) ( .Bounds.X + 0x18), (float) ( .Bounds.Y + (( .Bounds.Height - FNF0rwJJ4ldsuMELpeu.QudISKcRn2i()) / 2)));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSelectedIndexChanged(EventArgs  )
        {
            base.OnSelectedIndexChanged( );
            if (!this.Nml09q4vkb && (this.Bkt03EiLiy != null))
            {
                this.Bkt03EiLiy(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Pn50TVMt24()
        {
            base.Items.Clear();
            base.Items.Add(Res.Get("Designer,Toolbar,Style,NoStyle"));
            foreach (StyleCollection styles in this.lrJ0Gqr6FW)
            {
                base.Items.Add(styles.Name);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void uYb0EAofM2(EventHandler  )
        {
            EventHandler objA = this.Bkt03EiLiy;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Bkt03EiLiy, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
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
                this.Nml09q4vkb = true;
                int index = base.Items.IndexOf(value);
                this.SelectedIndex = (index != -1) ? index : 0;
                this.Nml09q4vkb = false;
            }
        }

        public uW6I93yR9jcX8pBfCVJ Styles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lrJ0Gqr6FW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.lrJ0Gqr6FW = value;
                if (value != null)
                {
                    this.Pn50TVMt24();
                }
            }
        }
    }
}

