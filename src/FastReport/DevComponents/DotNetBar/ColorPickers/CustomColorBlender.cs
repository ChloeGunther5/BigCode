namespace FastReport.DevComponents.DotNetBar.ColorPickers
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(CustomColorBlender), "ColorPickerItem.CustomColorBlender.ico"), ToolboxItem(true), DefaultProperty("SelectedColor"), DefaultEvent("SelectedColorChanged")]
    public class CustomColorBlender : Control
    {
        private EventHandler SelectedColorChanged;
        private Bitmap m_ColorBlendBitmap;
        private Point m_SelectedPoint = new Point(-1, -1);

        public event EventHandler SelectedColorChanged
        {
            add
            {
                EventHandler selectedColorChanged = this.SelectedColorChanged;
                while (true)
                {
                    EventHandler comparand = selectedColorChanged;
                    EventHandler handler3 = comparand + value;
                    selectedColorChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedColorChanged, handler3, comparand);
                    if (ReferenceEquals(selectedColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectedColorChanged = this.SelectedColorChanged;
                while (true)
                {
                    EventHandler comparand = selectedColorChanged;
                    EventHandler handler3 = comparand - value;
                    selectedColorChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedColorChanged, handler3, comparand);
                    if (ReferenceEquals(selectedColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public CustomColorBlender()
        {
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        private void CreateBlendBitmap()
        {
            int num = 6;
            Rectangle clientRectangle = base.ClientRectangle;
            int num2 = clientRectangle.Width / num;
            int num3 = 0x7f;
            int x = clientRectangle.X;
            Bitmap image = new Bitmap(clientRectangle.Width, clientRectangle.Height, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.FillRectangle(SystemBrushes.Control, clientRectangle);
                int num5 = 0;
                while (true)
                {
                    int num6;
                    int num7;
                    if (num5 >= num)
                    {
                        break;
                    }
                    if ((0xff / (num2 / 4)) < 1)
                    {
                        num6 = num2 / 0xff;
                        num7 = 1;
                    }
                    int height = 4;
                    if ((num3 / (clientRectangle.Height / height)) < 1)
                    {
                        height = clientRectangle.Height / num3;
                    }
                    int num10 = x;
                    int y = clientRectangle.Y;
                    int num12 = 0;
                    int num13 = 0;
                    int num14 = 0;
                    int num15 = 0;
                    int num16 = 0;
                    int num17 = 0;
                    int num18 = 0;
                    int num19 = 0;
                    int num20 = 0;
                    if (num5 == 0)
                    {
                        num12 = 0xff;
                        num13 = 0;
                        num14 = 0;
                        num16 = num7;
                    }
                    else if (num5 == 1)
                    {
                        num12 = 0xff;
                        num13 = 0xff;
                        num14 = 0;
                        num15 = -num7;
                    }
                    else if (num5 == 2)
                    {
                        num12 = 0;
                        num13 = 0xff;
                        num14 = 0;
                        num17 = num7;
                    }
                    else if (num5 == 3)
                    {
                        num12 = 0;
                        num13 = 0xff;
                        num14 = 0xff;
                        num16 = -num7;
                    }
                    else if (num5 == 4)
                    {
                        num12 = 0;
                        num13 = 0;
                        num14 = 0xff;
                        num15 = num7;
                    }
                    else if (num5 == 5)
                    {
                        num12 = 0xff;
                        num13 = 0;
                        num14 = 0xff;
                        num17 = -num7;
                    }
                    int num21 = 0;
                    while (true)
                    {
                        if (num21 < num2)
                        {
                            int red = num12;
                            int green = num13;
                            int blue = num14;
                            num18 = 0x7f - num12;
                            num19 = 0x7f - num13;
                            num20 = 0x7f - num14;
                            int num25 = clientRectangle.Y;
                            while (true)
                            {
                                if (num25 >= clientRectangle.Height)
                                {
                                    num10 += num6;
                                    y = clientRectangle.Y;
                                    num12 += num15;
                                    num13 += num16;
                                    num14 += num17;
                                    num21 += num6;
                                    break;
                                }
                                using (SolidBrush brush = new SolidBrush(Color.FromArgb(red, green, blue)))
                                {
                                    graphics.FillRectangle(brush, new Rectangle(num10, y, num6, height));
                                }
                                y += height;
                                red = num12 + ((int) (num18 * (((float) num25) / ((float) clientRectangle.Height))));
                                green = num13 + ((int) (num19 * (((float) num25) / ((float) clientRectangle.Height))));
                                blue = num14 + ((int) (num20 * (((float) num25) / ((float) clientRectangle.Height))));
                                num25 += height;
                            }
                            continue;
                        }
                        x = num10;
                        if (num5 == 5)
                        {
                            goto TR_0005;
                        }
                        else
                        {
                            num5++;
                        }
                        break;
                    }
                }
            }
        TR_0005:
            if (this.m_ColorBlendBitmap != null)
            {
                this.m_ColorBlendBitmap.Dispose();
            }
            this.m_ColorBlendBitmap = image;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.m_ColorBlendBitmap != null))
            {
                this.m_ColorBlendBitmap.Dispose();
                this.m_ColorBlendBitmap = null;
            }
            base.Dispose(disposing);
        }

        private Point FindColorPoint(Color value)
        {
            if ((this.m_ColorBlendBitmap != null) && (!value.IsEmpty && (value != Color.Transparent)))
            {
                int x = 0;
                while (x < this.m_ColorBlendBitmap.Width)
                {
                    int y = 0;
                    while (true)
                    {
                        if (y >= this.m_ColorBlendBitmap.Height)
                        {
                            x++;
                            break;
                        }
                        Color pixel = this.m_ColorBlendBitmap.GetPixel(x, y);
                        if ((Math.Abs((int) (pixel.R - value.R)) <= 30) && ((Math.Abs((int) (pixel.G - value.G)) <= 30) && (Math.Abs((int) (pixel.B - value.B)) <= 30)))
                        {
                            return new Point(x, y);
                        }
                        y++;
                    }
                }
            }
            return new Point(-1, -1);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            this.SetSelectedPoint(new Point(e.X, e.Y));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
            {
                int x = e.X;
                int y = e.Y;
                if (x < 0)
                {
                    x = 0;
                }
                if (x >= base.ClientRectangle.Width)
                {
                    x = base.ClientRectangle.Width - 1;
                }
                if (y < 0)
                {
                    y = 0;
                }
                if (y >= base.ClientRectangle.Height)
                {
                    y = base.ClientRectangle.Height - 1;
                }
                this.SetSelectedPoint(new Point(x, y));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if (!this.BackColor.IsEmpty && (this.BackColor != Color.Transparent))
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    graphics.FillRectangle(brush, -1, -1, base.Width + 1, base.Height + 1);
                }
            }
            if ((this.BackColor == Color.Transparent) || (this.BackgroundImage != null))
            {
                base.OnPaintBackground(e);
            }
            if (this.m_ColorBlendBitmap != null)
            {
                graphics.DrawImageUnscaled(this.m_ColorBlendBitmap, 0, 0);
                if ((this.m_SelectedPoint.X >= 0) && (this.m_SelectedPoint.Y >= 0))
                {
                    using (SolidBrush brush2 = new SolidBrush(Color.White))
                    {
                        Rectangle rect = new Rectangle(this.m_SelectedPoint.X - 2, this.m_SelectedPoint.Y - 9, 3, 5);
                        graphics.FillRectangle(brush2, rect);
                        rect.Offset(0, 10);
                        graphics.FillRectangle(brush2, rect);
                        rect = new Rectangle(this.m_SelectedPoint.X - 8, this.m_SelectedPoint.Y - 3, 5, 3);
                        graphics.FillRectangle(brush2, rect);
                        rect.Offset(10, 0);
                        graphics.FillRectangle(brush2, rect);
                    }
                }
                base.OnPaint(e);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            this.CreateBlendBitmap();
            base.OnResize(e);
        }

        protected virtual void OnSelectedColorChanged(EventArgs e)
        {
            EventHandler selectedColorChanged = this.SelectedColorChanged;
            if (selectedColorChanged != null)
            {
                selectedColorChanged(this, e);
            }
        }

        private void SetSelectedPoint(Point p)
        {
            Rectangle clientRectangle = base.ClientRectangle;
            if (this.m_ColorBlendBitmap != null)
            {
                clientRectangle.Width = this.m_ColorBlendBitmap.Width;
                clientRectangle.Height = this.m_ColorBlendBitmap.Height;
            }
            if (p.X < 0)
            {
                p.X = 0;
            }
            if (p.Y < 0)
            {
                p.Y = 0;
            }
            if (p.X > clientRectangle.Right)
            {
                p.X = clientRectangle.Right - 1;
            }
            if (p.Y > clientRectangle.Bottom)
            {
                p.Y = clientRectangle.Bottom - 1;
            }
            if (p != this.m_SelectedPoint)
            {
                if ((this.m_SelectedPoint.X >= 0) && (this.m_SelectedPoint.Y >= 0))
                {
                    Rectangle rc = new Rectangle(this.m_SelectedPoint, Size.Empty);
                    rc.Inflate(10, 10);
                    base.Invalidate(rc);
                }
                this.m_SelectedPoint = p;
                if ((this.m_SelectedPoint.X >= 0) && (this.m_SelectedPoint.Y >= 0))
                {
                    Rectangle rc = new Rectangle(this.m_SelectedPoint, Size.Empty);
                    rc.Inflate(10, 10);
                    base.Invalidate(rc);
                }
                this.OnSelectedColorChanged(EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Color SelectedColor
        {
            get => 
                ((this.m_SelectedPoint.X < 0) || ((this.m_SelectedPoint.Y < 0) || (this.m_ColorBlendBitmap == null))) ? Color.Empty : this.m_ColorBlendBitmap.GetPixel(this.m_SelectedPoint.X, this.m_SelectedPoint.Y);
            set
            {
                if (!value.Equals(Color.Transparent) && !value.IsEmpty)
                {
                    Point point = this.FindColorPoint(value);
                    if (this.m_SelectedPoint != point)
                    {
                        this.m_SelectedPoint = point;
                        base.Invalidate();
                        this.OnSelectedColorChanged(EventArgs.Empty);
                    }
                }
                else if (!this.m_SelectedPoint.IsEmpty)
                {
                    this.m_SelectedPoint = new Point(-1, -1);
                    base.Invalidate();
                    this.OnSelectedColorChanged(EventArgs.Empty);
                }
            }
        }
    }
}

