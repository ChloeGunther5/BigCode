namespace lpIIMxJ7blKU5gW64Xv
{
    using FastReport.Controls;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class M6knF8JTJPWrOiK2dZC : ToolStripSplitButton
    {
        private Bitmap GfnI7PLsMUn;
        private ColorDropDown OEWI7H2sjK1;
        private System.Drawing.Color u5vI7xjrBMC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public M6knF8JTJPWrOiK2dZC()
        {
            this.OEWI7H2sjK1 = new ColorDropDown();
            this.OEWI7H2sjK1.ColorSelected += new EventHandler(this.vaLI7h14p0E);
            base.DropDown = this.OEWI7H2sjK1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public M6knF8JTJPWrOiK2dZC(int  , System.Drawing.Color  ) : this()
        {
            this.ImageIndex =  ;
            this.MSGI7aAgjYX =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vaLI7h14p0E(object  , EventArgs  )
        {
            this.Color = this.OEWI7H2sjK1.Color;
            this.MSGI7aAgjYX = this.Color;
            this.OnButtonClick(EventArgs.Empty);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OEWI7H2sjK1.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OEWI7H2sjK1.Color = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Drawing.Color MSGI7aAgjYX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u5vI7xjrBMC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.u5vI7xjrBMC = value;
                Graphics graphics = Graphics.FromImage(this.GfnI7PLsMUn);
                Brush brush = new SolidBrush((value == System.Drawing.Color.Transparent) ? System.Drawing.Color.White : value);
                graphics.FillRectangle(brush, 1, 13, 15, 3);
                brush.Dispose();
                graphics.Dispose();
                base.Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ImageIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                -1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.GfnI7PLsMUn = Res.GetImage(value);
                this.Image = this.GfnI7PLsMUn;
            }
        }
    }
}

