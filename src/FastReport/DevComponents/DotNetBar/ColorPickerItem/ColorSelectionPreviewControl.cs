namespace FastReport.DevComponents.DotNetBar.ColorPickerItem
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class ColorSelectionPreviewControl : UserControl
    {
        private Color m_CurrentColor = Color.Black;
        private Color m_NewColor = Color.Empty;

        public ColorSelectionPreviewControl()
        {
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            if (this.BackColor == Color.Transparent)
            {
                base.OnPaintBackground(e);
            }
            Graphics graphics = e.Graphics;
            Rectangle clientRectangle = base.ClientRectangle;
            graphics.FillRectangle(SystemBrushes.Control, clientRectangle);
            if (!this.m_NewColor.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(this.m_NewColor))
                {
                    graphics.FillRectangle(brush, clientRectangle.X, clientRectangle.Y, clientRectangle.Width, clientRectangle.Height / 2);
                }
            }
            if (!this.m_CurrentColor.IsEmpty)
            {
                using (SolidBrush brush2 = new SolidBrush(this.m_CurrentColor))
                {
                    graphics.FillRectangle(brush2, clientRectangle.X, clientRectangle.Y + (clientRectangle.Height / 2), clientRectangle.Width, clientRectangle.Height / 2);
                }
            }
            using (Pen pen = new Pen(Color.Black))
            {
                Rectangle* rectanglePtr1 = &clientRectangle;
                rectanglePtr1.Width--;
                Rectangle* rectanglePtr2 = &clientRectangle;
                rectanglePtr2.Height--;
                graphics.DrawRectangle(pen, clientRectangle);
                graphics.DrawLine(pen, clientRectangle.X, clientRectangle.Y + (clientRectangle.Height / 2), clientRectangle.Right, clientRectangle.Y + (clientRectangle.Height / 2));
            }
        }

        public Color NewColor
        {
            get => 
                this.m_NewColor;
            set
            {
                this.m_NewColor = value;
                base.Invalidate();
            }
        }

        public Color CurrentColor
        {
            get => 
                this.m_CurrentColor;
            set
            {
                this.m_CurrentColor = value;
                base.Invalidate();
            }
        }
    }
}

