namespace seYGkXdVlWSj5FSbTry
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aDXsI9d5xUBhwRiu2SZ : ToolStripButton
    {
        private int av8q05MSuO;
        private bool sxtqPD0oxt = true;
        private Color zFYqHXCrKC = Color.FromArgb(150, 200, 230);
        private Color IIwqxv7Cxi = Color.FromArgb(150, 200, 230);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aDXsI9d5xUBhwRiu2SZ()
        {
            base.CheckOnClick = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DCGqWs411p(bool  )
        {
            this.sxtqPD0oxt = false;
            base.Checked =  ;
            this.sxtqPD0oxt = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnCheckedChanged(EventArgs  )
        {
            if ((base.Parent != null) && this.sxtqPD0oxt)
            {
                foreach (ToolStripItem item in base.Parent.Items)
                {
                    aDXsI9d5xUBhwRiu2SZ objA = item as aDXsI9d5xUBhwRiu2SZ;
                    if ((objA != null) && (!ReferenceEquals(objA, this) && (objA.yN1qh60VG8 == this.yN1qh60VG8)))
                    {
                        objA.DCGqWs411p(false);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnClick(EventArgs  )
        {
            base.OnClick( );
            base.Checked = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            if (base.Checked)
            {
                LinearGradientBrush brush = new LinearGradientBrush(new Point(0, 0), new Point(0, base.Height), this.yQSqqqLN1Z, this.doiqmrjsS8);
                 .Graphics.FillRectangle(brush, new Rectangle(new Point(0, 0), this.Size));
            }
            base.OnPaint( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VH7qeIsAjQ()
        {
            if (base.Parent != null)
            {
                int num = 0;
                foreach (ToolStripItem item in base.Parent.Items)
                {
                    aDXsI9d5xUBhwRiu2SZ riusz = item as aDXsI9d5xUBhwRiu2SZ;
                    if ((riusz != null) && ((riusz.yN1qh60VG8 == this.yN1qh60VG8) && riusz.Checked))
                    {
                        num++;
                    }
                }
                if (num > 1)
                {
                    base.Checked = false;
                }
            }
        }

        [Category("Behavior")]
        public int yN1qh60VG8
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.av8q05MSuO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.av8q05MSuO = value;
                this.VH7qeIsAjQ();
            }
        }

        [Category("Appearance")]
        public Color yQSqqqLN1Z
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zFYqHXCrKC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zFYqHXCrKC = value;
        }

        [Category("Appearance")]
        public Color doiqmrjsS8
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IIwqxv7Cxi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IIwqxv7Cxi = value;
        }
    }
}

