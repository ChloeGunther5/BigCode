namespace FastReport.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class LabelLine : Control
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public LabelLine()
        {
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics dc = e.Graphics;
            int num = 0;
            if (!string.IsNullOrEmpty(this.Text))
            {
                TextRenderer.DrawText(dc, this.Text, this.Font, new Point(0, 0), this.ForeColor);
                num += TextRenderer.MeasureText(this.Text, this.Font).Width + 4;
            }
            dc.DrawLine(Pens.Silver, num, base.Height / 2, base.Width, base.Height / 2);
        }
    }
}

