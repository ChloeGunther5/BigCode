namespace hM6PtXaSmsGh1ECPeox
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class tZG0y9aVEsxC0kaMa35 : Control
    {
        private FastReport.Report M4eIVnJW4sG;
        private float VZaIVXkL83F = 1f;
        private bool tLmIVMaecw6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public tZG0y9aVEsxC0kaMa35()
        {
            this.BackColor = SystemColors.AppWorkspace;
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            Graphics g =  .Graphics;
            if ((this.M4eIVnJW4sG != null) && ((this.M4eIVnJW4sG.Pages.Count > 0) && (this.M4eIVnJW4sG.Pages[0] is ReportPage)))
            {
                ReportPage page = this.M4eIVnJW4sG.Pages[0] as ReportPage;
                float scaleX = this.VZaIVXkL83F;
                if (this.oARIV5pc5MC)
                {
                    float num2 = page.PaperWidth * Units.Millimeters;
                    float num3 = page.PaperHeight * Units.Millimeters;
                    scaleX = Math.Min((float) (((float) (base.Width - 20)) / num2), (float) (((float) (base.Height - 20)) / num3));
                }
                g.TranslateTransform(10f, 10f);
                page.Draw(new FRPaintEventArgs(g, scaleX, scaleX, this.M4eIVnJW4sG.GraphicCache));
                g.TranslateTransform(-10f, -10f);
            }
            using (Pen pen = new Pen(Color.FromArgb(0x7f, 0x9d, 0xb9)))
            {
                g.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.M4eIVnJW4sG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.M4eIVnJW4sG = value;
                this.Refresh();
            }
        }

        [DefaultValue((float) 1f)]
        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VZaIVXkL83F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.VZaIVXkL83F = value;
                this.Refresh();
            }
        }

        [DefaultValue(false)]
        public bool oARIV5pc5MC
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tLmIVMaecw6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.tLmIVMaecw6 = value;
                this.Refresh();
            }
        }
    }
}

