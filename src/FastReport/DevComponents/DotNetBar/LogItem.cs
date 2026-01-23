namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;

    public class LogItem : BaseItem
    {
        private const int DefaultWidth = 0x60;
        private const int VerticalPadding = 3;
        private const int HorizontalPadding = 7;
        private const int TextLineSpacing = 4;
        private const int MinimumHeight = 0x20;
        private Size _CalloutSize;
        private int _CornerSize;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private Color _TextColor;
        private Color _HeaderTextColor;
        private System.Drawing.Image _Image;
        private Size _ImageSize;
        private eLogItemImagePosition _ImagePosition;
        private string _SourceName;
        private DateTime _Created;
        private Color _BackColor;

        public event MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public LogItem() : this("", "")
        {
        }

        public LogItem(string sItemName) : this(sItemName, "")
        {
        }

        public LogItem(string sItemName, string ItemText) : base(sItemName, ItemText)
        {
            this._CalloutSize = new Size(10, 10);
            this._CornerSize = 5;
            this._TextColor = Color.Empty;
            this._HeaderTextColor = Color.Empty;
            this._ImageSize = new Size(0x30, 0x30);
            this._SourceName = "";
            this._BackColor = Color.White;
            base.SetIsContainer(true);
        }

        public override BaseItem Copy()
        {
            LogItem objCopy = new LogItem(base.m_Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem instanceCopy)
        {
            LogItem item = instanceCopy as LogItem;
            base.CopyToItem(instanceCopy);
            item.BackColor = this.BackColor;
            item.Created = this.Created;
            item.HeaderTextColor = this.HeaderTextColor;
            if (this.Image != null)
            {
                item.Image = (System.Drawing.Image) this.Image.Clone();
            }
            item.ImagePosition = this.ImagePosition;
            item.SourceName = this.SourceName;
            item.TextColor = this.TextColor;
        }

        private unsafe GraphicsPath CreateCalloutPath(Rectangle contentBounds)
        {
            GraphicsPath path = new GraphicsPath();
            if (this._ImagePosition == eLogItemImagePosition.Left)
            {
                if (this._CornerSize == 0)
                {
                    Rectangle rectangle = contentBounds;
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Width--;
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.Height--;
                    int num = this._CalloutSize.Height / 2;
                    path.AddLine(rectangle.X + this._CalloutSize.Width, (rectangle.Y + this._CalloutSize.Height) + num, rectangle.X, rectangle.Y + (num * 2));
                    path.AddLine(rectangle.X, rectangle.Y + (num * 2), rectangle.X + this._CalloutSize.Width, rectangle.Y + num);
                    path.AddLine(rectangle.X + this._CalloutSize.Width, rectangle.Y, rectangle.Right, rectangle.Y);
                    path.AddLine(rectangle.Right, rectangle.Bottom, rectangle.X + this._CalloutSize.Width, rectangle.Bottom);
                    path.CloseAllFigures();
                }
                else
                {
                    Rectangle bounds = contentBounds;
                    Rectangle* rectanglePtr3 = &bounds;
                    rectanglePtr3.Width--;
                    Rectangle* rectanglePtr4 = &bounds;
                    rectanglePtr4.Height--;
                    int num2 = this._CornerSize;
                    int num3 = this._CalloutSize.Height / 2;
                    path.AddLine(bounds.X + this._CalloutSize.Width, ((bounds.Y + num2) + this._CalloutSize.Height) + num3, bounds.X, (bounds.Y + num2) + (num3 * 2));
                    path.AddLine(bounds.X, (bounds.Y + num2) + (num3 * 2), bounds.X + this._CalloutSize.Width, (bounds.Y + num2) + num3);
                    Rectangle* rectanglePtr5 = &bounds;
                    rectanglePtr5.X += this._CalloutSize.Width;
                    Rectangle* rectanglePtr6 = &bounds;
                    rectanglePtr6.Width -= this._CalloutSize.Width;
                    ArcData data = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.TopLeft);
                    path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                    data = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.TopRight);
                    path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                    data = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.BottomRight);
                    path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                    data = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.BottomLeft);
                    path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                    path.CloseAllFigures();
                }
            }
            else if (this._CornerSize == 0)
            {
                Rectangle rectangle3 = contentBounds;
                Rectangle* rectanglePtr7 = &rectangle3;
                rectanglePtr7.Width--;
                Rectangle* rectanglePtr8 = &rectangle3;
                rectanglePtr8.Height--;
                int num4 = this._CalloutSize.Height / 2;
                path.AddLine(rectangle3.Right - this._CalloutSize.Width, (rectangle3.Y + this._CalloutSize.Height) + num4, rectangle3.Right, rectangle3.Y + (num4 * 2));
                path.AddLine(rectangle3.Right, rectangle3.Y + (num4 * 2), rectangle3.Right - this._CalloutSize.Width, rectangle3.Y + num4);
                path.AddLine(rectangle3.Right - this._CalloutSize.Width, rectangle3.Y, rectangle3.X, rectangle3.Y);
                path.AddLine(rectangle3.X, rectangle3.Bottom, rectangle3.Right - this._CalloutSize.Width, rectangle3.Bottom);
                path.CloseAllFigures();
            }
            else
            {
                Rectangle bounds = contentBounds;
                Rectangle* rectanglePtr9 = &bounds;
                rectanglePtr9.Width--;
                Rectangle* rectanglePtr10 = &bounds;
                rectanglePtr10.Height--;
                int num5 = this._CalloutSize.Height / 2;
                Rectangle* rectanglePtr11 = &bounds;
                rectanglePtr11.Width -= this._CalloutSize.Width;
                ArcData data2 = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.TopLeft);
                path.AddArc(data2.X, data2.Y, data2.Width, data2.Height, data2.StartAngle, data2.SweepAngle);
                data2 = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.TopRight);
                path.AddArc(data2.X, data2.Y, data2.Width, data2.Height, data2.StartAngle, data2.SweepAngle);
                Rectangle* rectanglePtr12 = &bounds;
                rectanglePtr12.Width += this._CalloutSize.Width;
                path.AddLine(bounds.Right - this._CalloutSize.Width, bounds.Y + num5, bounds.Right, bounds.Y + (num5 * 2));
                path.AddLine(bounds.Right, bounds.Y + (num5 * 2), bounds.Right - this._CalloutSize.Width, (bounds.Y + this._CalloutSize.Height) + num5);
                Rectangle* rectanglePtr13 = &bounds;
                rectanglePtr13.Width -= this._CalloutSize.Width;
                data2 = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.BottomRight);
                path.AddArc(data2.X, data2.Y, data2.Width, data2.Height, data2.StartAngle, data2.SweepAngle);
                data2 = ElementStyleDisplay.GetCornerArc(bounds, this._CornerSize, eCornerArc.BottomLeft);
                path.AddArc(data2.X, data2.Y, data2.Width, data2.Height, data2.StartAngle, data2.SweepAngle);
                path.CloseAllFigures();
            }
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (BarUtilities.DisposeItemImages && !this.DesignMode)
            {
                BarUtilities.DisposeImage(ref this._Image);
            }
            base.Dispose(disposing);
        }

        private Brush GetCalloutBrush() => 
            new SolidBrush(this._BackColor);

        private Pen GetCalloutPen() => 
            new Pen(ColorScheme.GetColor(0x5d8cc9), 1f);

        private unsafe Rectangle GetContentBounds(Rectangle bounds)
        {
            if (this._Image != null)
            {
                if (this._ImagePosition == eLogItemImagePosition.Left)
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.X += this._ImageSize.Width;
                }
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.Width -= this._ImageSize.Width;
            }
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Height--;
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Width--;
            return bounds;
        }

        private Color GetHeaderColor() => 
            this._HeaderTextColor.IsEmpty ? ColorScheme.GetColor(0x5d8ccb) : this._HeaderTextColor;

        private string GetHumanTimeSpan(TimeSpan span) => 
            (span.TotalMinutes > 1.5) ? ((span.TotalMinutes >= 2.0) ? ((span.TotalMinutes >= 60.0) ? ((span.TotalHours >= 2.0) ? ((span.TotalHours >= 24.0) ? ((span.TotalDays >= 2.0) ? ((span.TotalDays >= 30.0) ? ((span.TotalDays / 30.0).ToString("N0") + " months ago") : (span.TotalDays.ToString("N0") + " days ago")) : (span.TotalDays.ToString("N0") + " day ago")) : (span.TotalHours.ToString("N0") + " hours ago")) : (span.TotalHours.ToString("N0") + " hour ago")) : (span.TotalMinutes.ToString("N0") + " minutes ago")) : "about a minute ago") : "now";

        private Rectangle GetImageRect(Rectangle bounds) => 
            (this._ImagePosition != eLogItemImagePosition.Left) ? new Rectangle(bounds.Right - this._ImageSize.Width, bounds.Y, this._ImageSize.Width, this._ImageSize.Height) : new Rectangle(bounds.X, bounds.Y, this._ImageSize.Width, this._ImageSize.Height);

        protected virtual unsafe Rectangle GetTextBounds(Rectangle bounds)
        {
            Rectangle contentBounds = this.GetContentBounds(bounds);
            if (this._ImagePosition == eLogItemImagePosition.Left)
            {
                Rectangle* rectanglePtr1 = &contentBounds;
                rectanglePtr1.X += this._CalloutSize.Width;
            }
            Rectangle* rectanglePtr2 = &contentBounds;
            rectanglePtr2.Width -= this._CalloutSize.Width;
            contentBounds.Inflate(-7, -3);
            return contentBounds;
        }

        private Color GetTextColor() => 
            this._TextColor.IsEmpty ? Color.Black : this._TextColor;

        protected virtual int GetTextWidth(Rectangle bounds) => 
            Math.Max(0, bounds.Width - ((14 + this._CalloutSize.Width) + ((this._Image != null) ? this._ImageSize.Width : 0)));

        public override BaseItem ItemAtLocation(int x, int y)
        {
            if (this.SubItems.Count > 0)
            {
                BaseItem item = base.ItemAtLocation(x, y);
                if (item != null)
                {
                    return item;
                }
            }
            return (this.Bounds.Contains(x, y) ? this : null);
        }

        private void OnBackColorChanged(Color oldValue, Color newValue)
        {
            this.Refresh();
        }

        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        public override unsafe void Paint(ItemPaintArgs p)
        {
            Graphics g = p.Graphics;
            Rectangle displayRectangle = this.DisplayRectangle;
            if (this._Image != null)
            {
                Rectangle imageRect = this.GetImageRect(displayRectangle);
                g.DrawImage(this._Image, imageRect);
            }
            Rectangle contentBounds = this.GetContentBounds(displayRectangle);
            Rectangle rectangle4 = contentBounds;
            rectangle4.Inflate(1, 0);
            rectangle4.Offset(0, 1);
            using (GraphicsPath path = this.CreateCalloutPath(rectangle4))
            {
                using (Pen pen = new Pen(Color.FromArgb(0x20, Color.Black)))
                {
                    g.DrawPath(pen, path);
                }
            }
            using (GraphicsPath path2 = this.CreateCalloutPath(contentBounds))
            {
                Brush calloutBrush = this.GetCalloutBrush();
                if (calloutBrush != null)
                {
                    g.FillPath(calloutBrush, path2);
                    calloutBrush.Dispose();
                }
                Pen calloutPen = this.GetCalloutPen();
                if (calloutPen != null)
                {
                    g.DrawPath(calloutPen, path2);
                    calloutPen.Dispose();
                }
            }
            Color headerColor = this.GetHeaderColor();
            Rectangle textBounds = this.GetTextBounds(displayRectangle);
            Rectangle bounds = textBounds;
            string sourceName = this.SourceName;
            if (!string.IsNullOrEmpty(sourceName))
            {
                using (Font font = new Font(p.Font, FontStyle.Bold))
                {
                    TextDrawing.DrawString(g, sourceName, font, headerColor, textBounds, eTextFormat.Default);
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Y += font.Height + 4;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Height -= font.Height + 4;
                }
            }
            if ((this._Created != DateTime.MinValue) && (this._Created != DateTime.MaxValue))
            {
                TimeSpan span = DateTime.Now.Subtract(this._Created);
                string humanTimeSpan = this.GetHumanTimeSpan(span);
                using (Font font2 = new Font(p.Font, FontStyle.Italic))
                {
                    TextDrawing.DrawString(g, humanTimeSpan, font2, headerColor, textBounds, eTextFormat.Right);
                    Rectangle* rectanglePtr3 = &textBounds;
                    rectanglePtr3.Y += font2.Height + 4;
                    Rectangle* rectanglePtr4 = &textBounds;
                    rectanglePtr4.Height -= font2.Height + 4;
                }
            }
            string text = this.Text;
            Color textColor = this.GetTextColor();
            if (!string.IsNullOrEmpty(text))
            {
                Font font = p.Font;
                if (base.TextMarkupBody != null)
                {
                    MarkupDrawContext d = new MarkupDrawContext(g, font, textColor, p.RightToLeft) {
                        HotKeyPrefixVisible = true
                    };
                    base.TextMarkupBody.Bounds = bounds;
                    base.TextMarkupBody.Render(d);
                }
                else
                {
                    TextDrawing.DrawString(g, text, font, textColor, bounds, eTextFormat.WordEllipsis | eTextFormat.WordBreak);
                }
            }
        }

        public override unsafe void RecalcSize()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            Size size = this._ImageSize;
            if (displayRectangle.Width <= 0)
            {
                if (this._Image != null)
                {
                    displayRectangle.Width = size.Width;
                }
                Rectangle* rectanglePtr1 = &displayRectangle;
                rectanglePtr1.Width += 0x60;
            }
            if ((this._Image != null) && ((displayRectangle.Width - (size.Width + 0x19)) <= 1))
            {
                displayRectangle.Height = size.Height;
            }
            else
            {
                int num = 6;
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    Font font = containerControl.Font;
                    using (Graphics graphics = containerControl.CreateGraphics())
                    {
                        int textWidth = this.GetTextWidth(displayRectangle);
                        Size size2 = TextDrawing.MeasureString(graphics, string.IsNullOrEmpty(this.SourceName) ? "A" : this.SourceName, font);
                        size2 = ButtonItemLayout.MeasureItemText(this, graphics, textWidth, font, eTextFormat.WordBreak, containerControl.RightToLeft == RightToLeft.Yes);
                        num = (num + (size2.Height + 4)) + (size2.Height + 4);
                    }
                }
                displayRectangle.Height = Math.Max(num, size.Height);
            }
            base.RecalcSize();
            base.m_Rect = displayRectangle;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor()
        {
            this.BackColor = Color.White;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHeaderTextColor()
        {
            this.HeaderTextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        protected void SetBackColor(Color color)
        {
            this._BackColor = color;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor() => 
            this._BackColor != Color.White;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHeaderTextColor() => 
            !this._HeaderTextColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this._TextColor.IsEmpty;

        protected override void TextMarkupLinkClick(object sender, EventArgs e)
        {
            HyperLink link = sender as HyperLink;
            if (link != null)
            {
                this.OnMarkupLinkClick(new MarkupLinkClickEventArgs(link.Name, link.HRef));
            }
            base.TextMarkupLinkClick(sender, e);
        }

        [Category("Columns"), Description("Indicates color of control text body.")]
        public Color TextColor
        {
            get => 
                this._TextColor;
            set => 
                this._TextColor = value;
        }

        [Description("Indicates color of header text."), Category("Columns")]
        public Color HeaderTextColor
        {
            get => 
                this._HeaderTextColor;
            set => 
                this._HeaderTextColor = value;
        }

        [Description("Specifies image displayed on the log item."), Category("Appearance"), DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(this._Image, value))
                {
                    this._Image = value;
                    this._ImageSize = new Size(0x30, 0x30);
                    if (this._Image != null)
                    {
                        try
                        {
                            this._ImageSize = this._Image.Size;
                        }
                        catch
                        {
                        }
                    }
                    this.NeedRecalcSize = true;
                    this.Refresh();
                }
            }
        }

        [Category("Appearance"), Description("Specifies the image position in relation to text."), DefaultValue(0)]
        public eLogItemImagePosition ImagePosition
        {
            get => 
                this._ImagePosition;
            set
            {
                if (this._ImagePosition != value)
                {
                    this._ImagePosition = value;
                    this.NeedRecalcSize = true;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(""), Category("Appearance"), Description("Specifies the log item source name")]
        public string SourceName
        {
            get => 
                this._SourceName;
            set => 
                this._SourceName = value;
        }

        public DateTime Created
        {
            get => 
                this._Created;
            set => 
                this._Created = value;
        }

        [Category("Appearance"), Description("Indicates background color of the item.")]
        public Color BackColor
        {
            get => 
                this._BackColor;
            set
            {
                if (value != this._BackColor)
                {
                    Color oldValue = this._BackColor;
                    this._BackColor = value;
                    this.OnBackColorChanged(oldValue, value);
                }
            }
        }

        protected override bool IsMarkupSupported =>
            true;
    }
}

