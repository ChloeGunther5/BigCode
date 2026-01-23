namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class Office2007KeyTipsPainter : KeyTipsPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override void PaintKeyTips(KeyTipsRendererEventArgs e)
        {
            Rectangle bounds = e.Bounds;
            Color keyTipBorder = this.m_ColorTable.KeyTips.KeyTipBorder;
            Color keyTipText = this.m_ColorTable.KeyTips.KeyTipText;
            Color keyTipBackground = this.m_ColorTable.KeyTips.KeyTipBackground;
            if ((e.ReferenceObject is BaseItem) && !((BaseItem) e.ReferenceObject).Enabled)
            {
                int alpha = 0x80;
                keyTipBackground = Color.FromArgb(alpha, keyTipBackground);
                keyTipText = Color.FromArgb(alpha, keyTipText);
                keyTipBorder = Color.FromArgb(alpha, keyTipBorder);
            }
            Graphics g = e.Graphics;
            string keyTip = e.KeyTip;
            Font font = e.Font;
            using (SolidBrush brush = new SolidBrush(keyTipBackground))
            {
                DisplayHelp.FillRoundedRectangle(g, brush, bounds, 2);
            }
            using (Pen pen = new Pen(keyTipText, 1f))
            {
                DisplayHelp.DrawRoundedRectangle(g, pen, bounds, 2);
            }
            TextDrawing.DrawString(g, keyTip, font, keyTipText, bounds, eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }
    }
}

