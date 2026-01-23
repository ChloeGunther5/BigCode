namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Reflection;
    using System.Windows.Forms;

    [ToolboxItem(false), EditorBrowsable(EditorBrowsableState.Never)]
    public class ToastDisplay : Control
    {
        private const int GlowSize = 4;
        private readonly Size TextPadding = new Size(4, 4);
        private int _Alpha = 0xff;
        private System.Drawing.Image _BackgroundImage;
        private BodyElement _TextMarkup;
        private Color _ToastBackColor = Color.FromArgb(7, 7, 7);
        private eToastGlowColor _GlowColor = eToastGlowColor.Blue;
        private System.Drawing.Image _Image;

        public ToastDisplay()
        {
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true);
            this.ForeColor = Color.White;
        }

        internal unsafe Size DesiredSize(FastReport.DevComponents.DotNetBar.Padding margin, Rectangle parentBounds)
        {
            Rectangle* rectanglePtr1 = &parentBounds;
            rectanglePtr1.Width -= margin.Horizontal;
            Rectangle* rectanglePtr2 = &parentBounds;
            rectanglePtr2.Height -= margin.Vertical;
            Rectangle* rectanglePtr3 = &parentBounds;
            rectanglePtr3.Width -= 4 + (this.TextPadding.Width * 2);
            Rectangle* rectanglePtr4 = &parentBounds;
            rectanglePtr4.Height -= 4 + (this.TextPadding.Height * 2);
            Size size = new Size(8 + (this.TextPadding.Width * 2), 8 + (this.TextPadding.Height * 2));
            using (Graphics graphics = base.CreateGraphics())
            {
                if (this._TextMarkup == null)
                {
                    Size size3 = TextRenderer.MeasureText(this.Text, this.Font, parentBounds.Size, TextFormatFlags.WordBreak);
                    if (this._Image != null)
                    {
                        Size* sizePtr4 = &size3;
                        sizePtr4.Width += this._Image.Width + this.TextPadding.Width;
                        size3.Height = Math.Max(this._Image.Height, size3.Height);
                    }
                    Size* sizePtr5 = &size;
                    sizePtr5.Width += size3.Width;
                    Size* sizePtr6 = &size;
                    sizePtr6.Height += size3.Height;
                }
                else
                {
                    MarkupDrawContext d = new MarkupDrawContext(graphics, this.Font, Color.Black, this.RightToLeft == RightToLeft.Yes);
                    this._TextMarkup.Measure(new Size(parentBounds.Width, 1), d);
                    Size size2 = this._TextMarkup.Bounds.Size;
                    this._TextMarkup.Arrange(new Rectangle(Point.Empty, new Size(parentBounds.Width, 1)), d);
                    size2 = this._TextMarkup.Bounds.Size;
                    if (this._Image != null)
                    {
                        Size* sizePtr1 = &size2;
                        sizePtr1.Width += this._Image.Width + this.TextPadding.Width;
                        size2.Height = Math.Max(this._Image.Height, size2.Height);
                    }
                    Size* sizePtr2 = &size;
                    sizePtr2.Width += size2.Width;
                    Size* sizePtr3 = &size;
                    sizePtr3.Height += size2.Height;
                }
            }
            return size;
        }

        protected override void Dispose(bool disposing)
        {
            if (this._BackgroundImage != null)
            {
                this._BackgroundImage.Dispose();
                this._BackgroundImage = null;
            }
            base.Dispose(disposing);
        }

        private Color GetGlowColor(eToastGlowColor glowColor) => 
            (glowColor != eToastGlowColor.Blue) ? ((glowColor != eToastGlowColor.Green) ? ((glowColor != eToastGlowColor.Orange) ? ((glowColor != eToastGlowColor.Red) ? ((glowColor != eToastGlowColor.None) ? ((glowColor != eToastGlowColor.Custom) ? Color.FromArgb(50, Color.Red) : ToastNotification.CustomGlowColor) : Color.Empty) : Color.FromArgb(0x20, Color.Red)) : Color.FromArgb(0x20, Color.Orange)) : Color.FromArgb(0x20, Color.Green)) : ColorScheme.GetColor(0x20, 0x70c0);

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            BufferedGraphicsContext context1 = new BufferedGraphicsContext();
            using (Bitmap bitmap = new Bitmap(base.Width, base.Height, e.Graphics))
            {
                Graphics g = Graphics.FromImage(bitmap);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color glowColor = this.GetGlowColor(this._GlowColor);
                Rectangle clientRectangle = base.ClientRectangle;
                clientRectangle.Inflate(-3, -3);
                if (!glowColor.IsEmpty)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        using (Pen pen = new Pen(glowColor, 5f))
                        {
                            pen.LineJoin = LineJoin.Round;
                            g.DrawRectangle(pen, clientRectangle);
                        }
                        clientRectangle.Inflate(-1, -1);
                    }
                }
                clientRectangle = base.ClientRectangle;
                clientRectangle.Inflate(-4, -4);
                using (Pen pen2 = new Pen(this._ToastBackColor, 5f))
                {
                    pen2.LineJoin = LineJoin.Round;
                    clientRectangle.Inflate(-3, -3);
                    g.DrawRectangle(pen2, clientRectangle);
                }
                DisplayHelp.FillRectangle(g, clientRectangle, this._ToastBackColor);
                clientRectangle = base.ClientRectangle;
                clientRectangle.Inflate(-(this.TextPadding.Width + 4), -(this.TextPadding.Height + 4));
                if (this._Image != null)
                {
                    g.DrawImage(this._Image, clientRectangle.Location);
                    Rectangle* rectanglePtr1 = &clientRectangle;
                    rectanglePtr1.X += this._Image.Width + this.TextPadding.Width;
                    Rectangle* rectanglePtr2 = &clientRectangle;
                    rectanglePtr2.Width -= this._Image.Width + this.TextPadding.Width;
                }
                if (clientRectangle.Width > 1)
                {
                    if (this._TextMarkup != null)
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, this.Font, this.ForeColor, this.RightToLeft == RightToLeft.Yes, clientRectangle, true);
                        this._TextMarkup.Arrange(clientRectangle, d);
                        this._TextMarkup.Render(d);
                    }
                    else
                    {
                        eTextFormat textFormat = this.TextFormat;
                        if (this.RightToLeft == RightToLeft.Yes)
                        {
                            textFormat |= eTextFormat.RightToLeft;
                        }
                        TextRenderer.DrawText(g, this.Text, this.Font, clientRectangle, this.ForeColor, this._ToastBackColor);
                    }
                }
                g.Dispose();
                if (this._Alpha == 0xff)
                {
                    e.Graphics.DrawImage(bitmap, 0, 0);
                }
                else
                {
                    ColorMatrix newColorMatrix = new ColorMatrix {
                        Matrix33 = ((float) this._Alpha) / 255f
                    };
                    using (ImageAttributes attributes = new ImageAttributes())
                    {
                        attributes.SetColorMatrix(newColorMatrix);
                        e.Graphics.DrawImage(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, attributes);
                    }
                }
            }
            base.OnPaint(e);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (this._BackgroundImage != null)
            {
                pevent.Graphics.DrawImage(this._BackgroundImage, Point.Empty);
                if (this._Alpha == 0xff)
                {
                    this._BackgroundImage.Dispose();
                    this._BackgroundImage = null;
                }
            }
            else if ((this._Alpha == 0xff) || ((this._BackgroundImage != null) || ((base.Width <= 0) || (base.Height <= 0))))
            {
                base.OnPaintBackground(pevent);
                this.PaintParentControlOnBackground(pevent.Graphics);
            }
            else
            {
                this._BackgroundImage = new Bitmap(base.Width, base.Height, pevent.Graphics);
                using (Graphics graphics = Graphics.FromImage(this._BackgroundImage))
                {
                    PaintEventArgs args = new PaintEventArgs(graphics, pevent.ClipRectangle);
                    base.OnPaintBackground(args);
                    this.PaintParentControlOnBackground(graphics);
                }
                pevent.Graphics.DrawImage(this._BackgroundImage, Point.Empty);
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            string text = this.Text;
            this._TextMarkup = !MarkupParser.IsMarkup(ref text) ? null : MarkupParser.Parse(text);
            base.Invalidate();
            base.OnTextChanged(e);
        }

        private void PaintParentControlOnBackground(Graphics g)
        {
            if (base.Parent != null)
            {
                for (int i = base.Parent.Controls.Count - 1; i >= 0; i--)
                {
                    Control control = base.Parent.Controls[i];
                    if ((!(control is ToastDisplay) && control.Visible) && (control.Bounds.IntersectsWith(base.Bounds) && ((control.Bounds.Width > 0) && (control.Bounds.Height > 0))))
                    {
                        using (Bitmap bitmap = new Bitmap(control.Width, control.Height, g))
                        {
                            control.DrawToBitmap(bitmap, control.ClientRectangle);
                            g.TranslateTransform((float) (control.Left - base.Left), (float) (control.Top - base.Top));
                            g.DrawImage(bitmap, Point.Empty);
                            g.TranslateTransform((float) (base.Left - control.Left), (float) (base.Top - control.Top));
                        }
                    }
                }
            }
        }

        private eTextFormat TextFormat =>
            eTextFormat.WordBreak | eTextFormat.VerticalCenter;

        [Obfuscation(Exclude=true, ApplyToMembers=false)]
        public int Alpha
        {
            get => 
                this._Alpha;
            set
            {
                if (value != this._Alpha)
                {
                    if (value < 0)
                    {
                        value = 0;
                    }
                    else if (value > 0xff)
                    {
                        value = 0xff;
                    }
                    this._Alpha = value;
                    if ((this._Alpha == 0) && (this._BackgroundImage != null))
                    {
                        this._BackgroundImage.Dispose();
                        this._BackgroundImage = null;
                    }
                    if (base.IsHandleCreated)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        public Color ToastBackColor
        {
            get => 
                this._ToastBackColor;
            set => 
                this._ToastBackColor = value;
        }

        public eToastGlowColor GlowColor
        {
            get => 
                this._GlowColor;
            set => 
                this._GlowColor = value;
        }

        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                this._Image = value;
                base.Invalidate();
            }
        }
    }
}

