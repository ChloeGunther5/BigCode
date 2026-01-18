namespace amPQL8FG89MhVYVIOAN
{
    using OPY2nPJf5U9Ht5vxIXu;
    using RJHyiNFfb0dd8Ekivgx;
    using sHZgydFFpcVFwmPoG43;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class Dsxd6qFWnVe0NstynT5 : KV3uo5FJFJ1kg7E7nl1
    {
        protected kDR2yCFaKftNAOhLExh nOhIAzh80ry;
        protected ListBox fR7IlZdiMiX;
        protected Color[] FyPIl2URAnd;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Dsxd6qFWnVe0NstynT5(kDR2yCFaKftNAOhLExh  )
        {
            this.nOhIAzh80ry =  ;
            base.Padding = new Padding(1);
            this.BackColor = SystemColors.Window;
            this.fR7IlZdiMiX = new ListBox();
            this.fR7IlZdiMiX.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i();
            this.fR7IlZdiMiX.IntegralHeight = false;
            this.fR7IlZdiMiX.Dock = DockStyle.Fill;
            this.fR7IlZdiMiX.BorderStyle = BorderStyle.None;
            this.fR7IlZdiMiX.DrawMode = DrawMode.OwnerDrawFixed;
            this.fR7IlZdiMiX.DrawItem += new DrawItemEventHandler(this.w4XIArfFMYM);
            this.fR7IlZdiMiX.Click += new EventHandler(this.xMJIAcgdAAo);
            base.Controls.Add(this.fR7IlZdiMiX);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SelectColor(Color  )
        {
            for (int i = 0; i < this.FyPIl2URAnd.Length; i++)
            {
                Color color = this.FyPIl2URAnd[i];
                if ((color ==  ) || ((color.A != 0) && ((color.R ==  .R) && ((color.G ==  .G) && (color.B ==  .B)))))
                {
                    this.fR7IlZdiMiX.SelectedIndex = i;
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void VQ4IAJ0LSND()
        {
            for (int i = 0; i < this.FyPIl2URAnd.Length; i++)
            {
                this.fR7IlZdiMiX.Items.Add(i);
                if (this.FyPIl2URAnd[i] == this.nOhIAzh80ry.Color)
                {
                    this.fR7IlZdiMiX.SelectedIndex = i;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w4XIArfFMYM(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            Graphics dc =  .Graphics;
            if ( .Index >= 0)
            {
                Color color = this.FyPIl2URAnd[ .Index];
                Brush brush = new SolidBrush(color);
                Rectangle rect = new Rectangle( .Bounds.X + 2,  .Bounds.Y + 2, 0x15,  .Bounds.Height - 4);
                dc.FillRectangle(brush, rect);
                dc.DrawRectangle(SystemPens.ControlDark, rect);
                brush.Dispose();
                TextRenderer.DrawText(dc, color.Name,  .Font, new Point( .Bounds.X + 0x1a,  .Bounds.Y),  .ForeColor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xMJIAcgdAAo(object  , EventArgs  )
        {
            this.nOhIAzh80ry.zrxIAWKXYOl(this.FyPIl2URAnd[this.fR7IlZdiMiX.SelectedIndex]);
        }
    }
}

