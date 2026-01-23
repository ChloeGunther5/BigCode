namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class CircularProgressItem : BaseItem
    {
        private int _SpokeCount;
        private int _EndlessProgressValue;
        internal static readonly int TextContentSpacing = 3;
        private Size _TextSize;
        private Rectangle _ProgressBarBounds;
        private double[] _SpokeAngles;
        private eCircularProgressType _ProgressBarType;
        private int _Maximum;
        private int _Minimum;
        private Color _ProgressTextColor;
        private bool _ProgressTextVisible;
        private string _ProgressText;
        private int _Value;
        private EventHandler ValueChanged;
        private bool _IsEndlessProgressBar;
        private BackgroundWorker _LoopWorker;
        private bool _IsRunning;
        private static readonly Color DefaultProgressColor = Color.DarkSlateGray;
        private Color _ProgressColor;
        private int _Diameter;
        private eTextPosition _TextPosition;
        private bool _TextVisible;
        private int _TextWidth;
        private FastReport.DevComponents.DotNetBar.Padding _TextPadding;
        private Color _TextColor;
        private static readonly Color DefaultPieBorderDarkColor = Color.FromArgb(50, Color.Black);
        private Color _PieBorderDark;
        private static readonly Color DefaultPieBorderLightColor = Color.FromArgb(0xff, Color.White);
        private Color _PieBorderLight;
        private static readonly Color DefaultSpokeBorderDarkColor = Color.FromArgb(0x30, Color.Black);
        private Color _SpokeBorderDark;
        private static readonly Color DefaultSpokeBorderLightColor = Color.FromArgb(0xff, Color.White);
        private Color _SpokeBorderLight;
        private string _ProgressTextFormat;
        private int _AnimationSpeed;

        public event EventHandler ValueChanged
        {
            add
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand + value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand - value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public CircularProgressItem() : this("", "")
        {
        }

        public CircularProgressItem(string sItemName) : this(sItemName, "")
        {
        }

        public CircularProgressItem(string sItemName, string ItemText) : base(sItemName, ItemText)
        {
            this._SpokeCount = 12;
            this._TextSize = Size.Empty;
            this._ProgressBarBounds = Rectangle.Empty;
            this._Maximum = 100;
            this._ProgressTextColor = Color.Empty;
            this._ProgressText = "";
            this._ProgressColor = DefaultProgressColor;
            this._Diameter = 0x18;
            this._TextVisible = true;
            this._TextPadding = new FastReport.DevComponents.DotNetBar.Padding(0, 0, 0, 0);
            this._TextColor = Color.Empty;
            this._PieBorderDark = DefaultPieBorderDarkColor;
            this._PieBorderLight = DefaultPieBorderLightColor;
            this._SpokeBorderDark = DefaultSpokeBorderDarkColor;
            this._SpokeBorderLight = DefaultSpokeBorderLightColor;
            this._ProgressTextFormat = "{0}%";
            this._AnimationSpeed = 100;
            this._SpokeAngles = this.GetSpokeAngles(this._SpokeCount);
        }

        private void CoerceValue()
        {
            int num = this._Value;
            if (this._Value < this._Minimum)
            {
                num = this._Minimum;
            }
            else if (this._Value > this._Maximum)
            {
                num = this._Maximum;
            }
            this.Value = num;
        }

        private Color ColorFromSpokeIndex(int spokeIndex) => 
            this.ColorFromSpokeIndex(spokeIndex, this._SpokeCount);

        private Color ColorFromSpokeIndex(int spokeIndex, int spokeCount) => 
            Color.FromArgb(((int) ((210.0 * spokeIndex) / ((double) spokeCount))) + 0x2d, this._ProgressColor);

        public override BaseItem Copy()
        {
            CircularProgressItem objCopy = new CircularProgressItem(base.m_Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            CircularProgressItem objCopy = copy as CircularProgressItem;
            base.CopyToItem(objCopy);
        }

        protected override void Dispose(bool disposing)
        {
            this.Stop();
            base.Dispose(disposing);
        }

        private PointF GetCoordinate(PointF centerPoint, int radius, double angle)
        {
            double d = (3.1415926535897931 * angle) / 180.0;
            return new PointF(centerPoint.X + (radius * ((float) Math.Cos(d))), centerPoint.Y + (radius * ((float) Math.Sin(d))));
        }

        private Rectangle GetProgressBarBounds() => 
            (string.IsNullOrEmpty(this.Text) || !this._TextVisible) ? new Rectangle(base.m_Rect.X + ((base.m_Rect.Width - this._Diameter) / 2), base.m_Rect.Y + ((base.m_Rect.Height - this._Diameter) / 2), this._Diameter, this._Diameter) : ((this._TextPosition != eTextPosition.Top) ? ((this._TextPosition != eTextPosition.Right) ? ((this._TextPosition != eTextPosition.Left) ? ((this._TextPosition != eTextPosition.Bottom) ? new Rectangle(base.m_Rect.X, base.m_Rect.Y, this._Diameter, this._Diameter) : new Rectangle(base.m_Rect.X + ((base.m_Rect.Width - this._Diameter) / 2), base.m_Rect.Y, this._Diameter, this._Diameter)) : new Rectangle(base.m_Rect.Right - this._Diameter, base.m_Rect.Y + ((base.m_Rect.Height - this._Diameter) / 2), this._Diameter, this._Diameter)) : new Rectangle(base.m_Rect.X, base.m_Rect.Y + ((base.m_Rect.Height - this._Diameter) / 2), this._Diameter, this._Diameter)) : new Rectangle(base.m_Rect.X + ((base.m_Rect.Width - this._Diameter) / 2), base.m_Rect.Y + (base.m_Rect.Height - this._Diameter), this._Diameter, this._Diameter));

        private string GetProgressValueText()
        {
            try
            {
                return (string.IsNullOrEmpty(this._ProgressText) ? string.Format(this._ProgressTextFormat, this._Value) : this._ProgressText);
            }
            catch
            {
                return "Format Error";
            }
        }

        private double[] GetSpokeAngles(int numberOfSpokes)
        {
            double[] numArray = new double[numberOfSpokes];
            double num = 360.0 / ((double) numberOfSpokes);
            for (int i = 0; i < numberOfSpokes; i++)
            {
                numArray[i] = (i == 0) ? (270.0 + num) : (numArray[i - 1] + num);
            }
            return numArray;
        }

        private Color GetTextColor(ItemPaintArgs e) => 
            this._TextColor.IsEmpty ? LabelItem.GetTextColor(e, this.EffectiveStyle, base.GetEnabled(), this._TextColor) : this._TextColor;

        private int GetValue()
        {
            int num = Math.Min(this._Maximum, Math.Max(this._Minimum, this._Value));
            if (this.DesignMode && (num == this._Minimum))
            {
                num = (int) (this._Maximum * 0.75);
            }
            return num;
        }

        internal void InternalCopyToItem(ProgressBarItem copy)
        {
            this.CopyToItem(copy);
        }

        private void LoopWorkerDoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = (BackgroundWorker) sender;
            while (!worker.CancellationPending)
            {
                this.MoveEndlessProgressBar();
                try
                {
                    new ManualResetEvent(false).WaitOne(this._AnimationSpeed);
                }
                catch
                {
                }
            }
        }

        private void MoveEndlessProgressBar()
        {
            MethodInvoker method = null;
            if (this.IsRunning)
            {
                if (base.InvokeRequired)
                {
                    if (method == null)
                    {
                        method = () => this.MoveEndlessProgressBar();
                    }
                    this.Invoke(method);
                }
                else
                {
                    int num;
                    this._EndlessProgressValue = num = this._EndlessProgressValue + 1;
                    this._EndlessProgressValue = num % this._SpokeCount;
                    this.Refresh();
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        containerControl.Update();
                    }
                }
            }
        }

        private void OnDiameterChanged(int oldValue, int newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Diameter"));
            this.NeedRecalcSize = true;
            this.Refresh();
        }

        private void OnMaximumChanged(int oldValue, int newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Maximum"));
            this.CoerceValue();
        }

        private void OnMinimumChanged(int oldValue, int newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("Minimum"));
            this.CoerceValue();
        }

        private void OnProgressBarTypeChanged(eCircularProgressType oldValue, eCircularProgressType newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ProgressBarType"));
            this.Refresh();
        }

        private void OnProgressTextChanged(string oldValue, string newValue)
        {
            this.Refresh();
        }

        protected virtual void OnProgressTextFormatChanged(string oldValue, string newValue)
        {
            this.Refresh();
            this.OnPropertyChanged(new PropertyChangedEventArgs("ProgressTextFormat"));
        }

        private void OnProgressTextVisibleChanged(bool oldValue, bool newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ProgressTextVisible"));
            this.Refresh();
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
        }

        private void OnTextPositionChanged(eTextPosition oldValue, eTextPosition newValue)
        {
            this.NeedRecalcSize = true;
            this.Refresh();
            this.OnPropertyChanged(new PropertyChangedEventArgs("TextPosition"));
        }

        private void OnTextVisibleChanged(bool oldValue, bool newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("TextVisible"));
            this.NeedRecalcSize = true;
            this.Refresh();
        }

        private void OnTextWidthChanged(int oldValue, int newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("TextWidth"));
            this.NeedRecalcSize = true;
            this.Refresh();
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler valueChanged = this.ValueChanged;
            if (valueChanged != null)
            {
                valueChanged(this, e);
            }
        }

        private void OnValueChanged(int oldValue, int newValue)
        {
            if (!this._IsEndlessProgressBar)
            {
                this.Refresh();
            }
            this.OnValueChanged(EventArgs.Empty);
            this.OnPropertyChanged(new PropertyChangedEventArgs("Value"));
        }

        public override void Paint(ItemPaintArgs e)
        {
            if (this._ProgressBarType == eCircularProgressType.Line)
            {
                this.PaintLineProgressBar(e);
            }
            else if (this._ProgressBarType == eCircularProgressType.Dot)
            {
                this.PaintDotProgressBar(e);
            }
            else if (this._ProgressBarType == eCircularProgressType.Donut)
            {
                this.PaintDonutProgressBar(e);
            }
            else if (this._ProgressBarType == eCircularProgressType.Spoke)
            {
                this.PaintSpokeProgressBar(e);
            }
            else if (this._ProgressBarType == eCircularProgressType.Pie)
            {
                this.PaintPieProgressBar(e);
            }
            this.PaintLabel(e);
            if (this.Focused && this.DesignMode)
            {
                Rectangle displayRectangle = this.DisplayRectangle;
                displayRectangle.Inflate(-1, -1);
                DesignTime.DrawDesignTimeSelection(e.Graphics, displayRectangle, e.Colors.ItemDesignTimeBorder);
            }
            base.DrawInsertMarker(e.Graphics);
        }

        private unsafe void PaintDonutProgressBar(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            RectangleF progressBarBounds = this.GetProgressBarBounds();
            PointF tf1 = new PointF(progressBarBounds.X + (progressBarBounds.Width / 2f), progressBarBounds.Y + (progressBarBounds.Height / 2f));
            float width = (float) Math.Max((double) 1.5, (double) (progressBarBounds.Height * 0.2));
            progressBarBounds.Inflate(-Math.Max((float) 1f, (float) (width / 2f)), -Math.Max((float) 1f, (float) (width / 2f)));
            RectangleF* efPtr1 = &progressBarBounds;
            efPtr1.Width--;
            RectangleF* efPtr2 = &progressBarBounds;
            efPtr2.Height--;
            if (!this._IsEndlessProgressBar)
            {
                int num3 = (int) (360.0 * (((double) this.GetValue()) / ((double) Math.Max(1, this._Maximum - this._Minimum))));
                using (Pen pen = new Pen(this._ProgressColor, width))
                {
                    g.DrawArc(pen, progressBarBounds, 270f, (float) num3);
                }
            }
            else
            {
                int num4 = (int) (((double) (360 * this._EndlessProgressValue)) / ((double) this._SpokeCount));
                int num5 = 140;
                using (Pen pen2 = new Pen(this._ProgressColor, width))
                {
                    pen2.EndCap = LineCap.Round;
                    pen2.StartCap = LineCap.Round;
                    g.DrawArc(pen2, progressBarBounds, (float) num4, (float) num5);
                }
            }
            if (this.RenderesProgressText)
            {
                this.PaintProgressText(g, progressBarBounds, (int) (progressBarBounds.Height * 0.4f), e.Font);
            }
        }

        private void PaintDotProgressBar(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle progressBarBounds = this.GetProgressBarBounds();
            PointF centerPoint = new PointF((float) (progressBarBounds.X + (progressBarBounds.Width / 2)), (float) (progressBarBounds.Y + (progressBarBounds.Height / 2)));
            int radius = 14;
            int num2 = 2;
            radius = (int) Math.Round((double) (progressBarBounds.Width * 0.4));
            num2 = Math.Max(1, (int) Math.Round((double) (radius * 0.25)));
            int num3 = this.GetValue();
            if (!this._IsEndlessProgressBar)
            {
                int num4 = (int) Math.Round((double) (this._SpokeCount * (((double) num3) / ((double) Math.Max(1, this._Maximum - this._Minimum)))));
                for (int i = 0; i < num4; i++)
                {
                    PointF location = this.GetCoordinate(centerPoint, radius, this._SpokeAngles[i]);
                    RectangleF rect = new RectangleF(location, (SizeF) Size.Empty);
                    rect.Inflate((float) num2, (float) num2);
                    using (SolidBrush brush = new SolidBrush(this.ColorFromSpokeIndex(i)))
                    {
                        g.FillEllipse(brush, rect);
                    }
                }
            }
            else if (this._IsRunning)
            {
                int index = this._EndlessProgressValue;
                for (int i = 0; i < this._SpokeCount; i++)
                {
                    index = index % this._SpokeCount;
                    PointF location = this.GetCoordinate(centerPoint, radius, this._SpokeAngles[index]);
                    RectangleF rect = new RectangleF(location, (SizeF) Size.Empty);
                    rect.Inflate((float) num2, (float) num2);
                    using (SolidBrush brush2 = new SolidBrush(this.ColorFromSpokeIndex(i)))
                    {
                        g.FillEllipse(brush2, rect);
                    }
                    index++;
                }
            }
            if (this.RenderesProgressText)
            {
                this.PaintProgressText(g, progressBarBounds, (int) (progressBarBounds.Height * 0.35f), e.Font);
            }
        }

        private void PaintLabel(ItemPaintArgs e)
        {
            if (this._TextVisible && !string.IsNullOrEmpty(this.Text))
            {
                Font font = e.Font;
                Graphics g = e.Graphics;
                Color textColor = this.GetTextColor(e);
                Rectangle empty = Rectangle.Empty;
                Rectangle rect = base.m_Rect;
                Rectangle progressBarBounds = this.GetProgressBarBounds();
                eTextFormat noClipping = eTextFormat.NoClipping;
                if (this._TextPosition == eTextPosition.Left)
                {
                    empty = new Rectangle(rect.X + this._TextPadding.Left, rect.Y + this._TextPadding.Top, ((base.m_Rect.Width - this._TextPadding.Horizontal) - TextContentSpacing) - progressBarBounds.Width, base.m_Rect.Height - this._TextPadding.Vertical);
                    noClipping |= eTextFormat.VerticalCenter;
                }
                else if (this._TextPosition == eTextPosition.Right)
                {
                    empty = new Rectangle(((rect.X + this._TextPadding.Left) + TextContentSpacing) + progressBarBounds.Width, rect.Y + this._TextPadding.Top, ((base.m_Rect.Width - this._TextPadding.Horizontal) - TextContentSpacing) - progressBarBounds.Width, base.m_Rect.Height - this._TextPadding.Vertical);
                    noClipping |= eTextFormat.VerticalCenter;
                }
                else if (this._TextPosition == eTextPosition.Top)
                {
                    empty = new Rectangle(rect.X + this._TextPadding.Left, rect.Y + this._TextPadding.Top, base.m_Rect.Width - this._TextPadding.Horizontal, ((base.m_Rect.Height - this._TextPadding.Vertical) - progressBarBounds.Height) - TextContentSpacing);
                    noClipping |= eTextFormat.HorizontalCenter;
                }
                else if (this._TextPosition == eTextPosition.Bottom)
                {
                    empty = new Rectangle(rect.X + this._TextPadding.Left, ((rect.Y + this._TextPadding.Top) + TextContentSpacing) + progressBarBounds.Height, base.m_Rect.Width - this._TextPadding.Horizontal, ((base.m_Rect.Height - this._TextPadding.Vertical) - progressBarBounds.Height) - TextContentSpacing);
                    noClipping |= eTextFormat.HorizontalCenter;
                }
                if (this._TextWidth > 0)
                {
                    empty.Width = this._TextWidth;
                    noClipping |= eTextFormat.WordBreak;
                }
                TextDrawing.DrawString(g, this.Text, font, textColor, empty, noClipping);
            }
        }

        private void PaintLineProgressBar(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle progressBarBounds = this.GetProgressBarBounds();
            PointF centerPoint = new PointF((float) (progressBarBounds.X + (progressBarBounds.Width / 2)), (float) (progressBarBounds.Y + (progressBarBounds.Height / 2)));
            int radius = 6;
            int num2 = 14;
            int num3 = 2;
            num2 = (int) Math.Round((double) (progressBarBounds.Width * 0.45));
            radius = (int) Math.Round((double) (num2 * 0.45));
            num3 = Math.Max(2, (int) Math.Round((double) (num2 * 0.15)));
            int num4 = this.GetValue();
            if (!this._IsEndlessProgressBar)
            {
                int num5 = (int) Math.Round((double) (this._SpokeCount * (((double) num4) / ((double) Math.Max(1, this._Maximum - this._Minimum)))));
                for (int i = 0; i < num5; i++)
                {
                    PointF tf2 = this.GetCoordinate(centerPoint, radius, this._SpokeAngles[i]);
                    PointF tf3 = this.GetCoordinate(centerPoint, num2, this._SpokeAngles[i]);
                    using (Pen pen = new Pen(this.ColorFromSpokeIndex(i), (float) num3))
                    {
                        pen.EndCap = LineCap.Round;
                        pen.StartCap = LineCap.Round;
                        g.DrawLine(pen, tf2, tf3);
                    }
                }
            }
            else if (this._IsRunning)
            {
                int index = this._EndlessProgressValue;
                for (int i = 0; i < this._SpokeCount; i++)
                {
                    index = index % this._SpokeCount;
                    PointF tf4 = this.GetCoordinate(centerPoint, radius, this._SpokeAngles[index]);
                    PointF tf5 = this.GetCoordinate(centerPoint, num2, this._SpokeAngles[index]);
                    using (Pen pen2 = new Pen(this.ColorFromSpokeIndex(i), (float) num3))
                    {
                        pen2.EndCap = LineCap.Round;
                        pen2.StartCap = LineCap.Round;
                        g.DrawLine(pen2, tf4, tf5);
                    }
                    index++;
                }
            }
            if (this.RenderesProgressText)
            {
                this.PaintProgressText(g, progressBarBounds, radius, e.Font);
            }
        }

        private unsafe void PaintPieProgressBar(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle progressBarBounds = this.GetProgressBarBounds();
            PointF tf1 = new PointF((float) (progressBarBounds.X + (progressBarBounds.Width / 2)), (float) (progressBarBounds.Y + (progressBarBounds.Height / 2)));
            Math.Max((double) 1.5, (double) (progressBarBounds.Height * 0.2));
            progressBarBounds.Inflate(-1, -1);
            Rectangle* rectanglePtr1 = &progressBarBounds;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &progressBarBounds;
            rectanglePtr2.Height--;
            float width = 1f;
            if (progressBarBounds.Height > 0x1f)
            {
                width = progressBarBounds.Height * 0.05f;
            }
            if (!this._IsEndlessProgressBar)
            {
                int num2 = this.GetValue();
                Rectangle rectangle2 = progressBarBounds;
                rectangle2.Inflate(-((int) width), -((int) width));
                int num3 = (int) (360.0 * (((double) num2) / ((double) Math.Max(1, this._Maximum - this._Minimum))));
                using (SolidBrush brush = new SolidBrush(this._ProgressColor))
                {
                    g.FillPie(brush, rectangle2, 270f, (float) num3);
                }
            }
            else
            {
                Rectangle rectangle3 = progressBarBounds;
                rectangle3.Inflate(-((int) width), -((int) width));
                int num4 = (int) (((double) (360 * this._EndlessProgressValue)) / ((double) this._SpokeCount));
                int num5 = 90;
                using (SolidBrush brush2 = new SolidBrush(this._ProgressColor))
                {
                    g.FillPie(brush2, rectangle3, (float) num4, (float) num5);
                }
            }
            Rectangle rect = progressBarBounds;
            Rectangle* rectanglePtr3 = &rect;
            rectanglePtr3.Width--;
            Rectangle* rectanglePtr4 = &rect;
            rectanglePtr4.Height--;
            rect.Offset(1, 1);
            using (Pen pen = new Pen(this._PieBorderDark, width))
            {
                pen.Alignment = PenAlignment.Inset;
                g.DrawEllipse(pen, rect);
            }
            rect.Offset(-1, -1);
            using (Pen pen2 = new Pen(this._PieBorderLight, width + 0.5f))
            {
                pen2.Alignment = PenAlignment.Inset;
                g.DrawEllipse(pen2, rect);
                g.DrawEllipse(pen2, rect);
            }
            if (this.RenderesProgressText)
            {
                progressBarBounds.Offset(1, 0);
                this.PaintProgressText(g, progressBarBounds, (int) (progressBarBounds.Height * 0.4f), e.Font);
            }
        }

        private void PaintProgressText(Graphics g, RectangleF bounds, int innerRadius, Font baseFont)
        {
            eTextFormat format = eTextFormat.NoPadding | eTextFormat.NoClipping | eTextFormat.SingleLine | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter;
            float emSize = Math.Max((float) 1f, (float) (((float) innerRadius) / 1.8f));
            Color color = this._ProgressTextColor.IsEmpty ? this._ProgressColor : this._ProgressTextColor;
            using (Font font = new Font(baseFont.FontFamily, emSize, FontStyle.Regular))
            {
                TextDrawing.DrawString(g, this.GetProgressValueText(), font, color, Rectangle.Round(bounds), format);
            }
        }

        private unsafe void PaintSpokeProgressBar(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle progressBarBounds = this.GetProgressBarBounds();
            Rectangle* rectanglePtr1 = &progressBarBounds;
            rectanglePtr1.Width -= 2;
            Rectangle* rectanglePtr2 = &progressBarBounds;
            rectanglePtr2.Height -= 2;
            PointF centerPoint = new PointF((float) (progressBarBounds.X + (progressBarBounds.Width / 2)), (float) (progressBarBounds.Y + (progressBarBounds.Height / 2)));
            Math.Max((double) 1.5, (double) (progressBarBounds.Height * 0.2));
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = progressBarBounds;
            rect.Inflate(-((int) (((float) progressBarBounds.Height) / 3f)), -((int) (((float) progressBarBounds.Height) / 3f)));
            path.AddEllipse(rect);
            Region clip = g.Clip;
            g.SetClip(path, CombineMode.Exclude);
            if (!this._IsEndlessProgressBar)
            {
                int num2 = (int) (360.0 * (((double) this.GetValue()) / ((double) Math.Max(1, this._Maximum - this._Minimum))));
                using (SolidBrush brush = new SolidBrush(this._ProgressColor))
                {
                    g.FillPie(brush, progressBarBounds, 270f, (float) num2);
                }
            }
            else
            {
                int num3 = (int) (((double) (360 * this._EndlessProgressValue)) / ((double) this._SpokeCount));
                int num4 = 90;
                using (SolidBrush brush2 = new SolidBrush(this._ProgressColor))
                {
                    g.FillPie(brush2, progressBarBounds, (float) num3, (float) num4);
                }
            }
            PointF tf2 = centerPoint;
            float width = 1f;
            float num7 = 1f;
            float num8 = 1f;
            int radius = (progressBarBounds.Width / 2) - 1;
            using (Pen pen = new Pen(this._SpokeBorderDark, width))
            {
                pen.Alignment = PenAlignment.Right;
                PointF tf3 = this.GetCoordinate(centerPoint, radius, 315.0);
                PointF* tfPtr1 = &tf3;
                tfPtr1.X++;
                PointF tf4 = this.GetCoordinate(tf2, radius, 135.0);
                PointF* tfPtr2 = &tf4;
                tfPtr2.X++;
                g.DrawLine(pen, tf3, tf4);
                g.DrawLine(pen, tf3, tf4);
                tf3 = this.GetCoordinate(centerPoint, radius, 270.0);
                PointF* tfPtr3 = &tf3;
                tfPtr3.X++;
                tf4 = this.GetCoordinate(tf2, radius, 90.0);
                PointF* tfPtr4 = &tf4;
                tfPtr4.X++;
                g.DrawLine(pen, tf3, tf4);
                tf3 = this.GetCoordinate(centerPoint, radius, 225.0);
                PointF* tfPtr5 = &tf3;
                tfPtr5.Y++;
                tf4 = this.GetCoordinate(tf2, radius, 45.0);
                PointF* tfPtr6 = &tf4;
                tfPtr6.Y++;
                g.DrawLine(pen, tf3, tf4);
                tf3 = this.GetCoordinate(centerPoint, radius, 180.0);
                PointF* tfPtr7 = &tf3;
                tfPtr7.Y++;
                tf4 = this.GetCoordinate(tf2, radius, 0.0);
                PointF* tfPtr8 = &tf4;
                tfPtr8.Y++;
                g.DrawLine(pen, tf3, tf4);
            }
            using (Pen pen2 = new Pen(this._SpokeBorderDark, num8))
            {
                pen2.Alignment = PenAlignment.Inset;
                Rectangle rectangle3 = progressBarBounds;
                rectangle3.Offset(1, 1);
                g.DrawEllipse(pen2, rectangle3);
            }
            using (Pen pen3 = new Pen(this._SpokeBorderLight, width))
            {
                g.DrawLine(pen3, this.GetCoordinate(centerPoint, radius, 315.0), this.GetCoordinate(centerPoint, radius, 135.0));
                g.DrawLine(pen3, this.GetCoordinate(centerPoint, radius, 270.0), this.GetCoordinate(centerPoint, radius, 90.0));
                g.DrawLine(pen3, this.GetCoordinate(centerPoint, radius, 225.0), this.GetCoordinate(centerPoint, radius, 45.0));
                g.DrawLine(pen3, this.GetCoordinate(centerPoint, radius, 180.0), this.GetCoordinate(centerPoint, radius, 0.0));
            }
            using (Pen pen4 = new Pen(this._SpokeBorderLight, num7))
            {
                pen4.Alignment = PenAlignment.Inset;
                g.DrawEllipse(pen4, progressBarBounds);
                g.DrawEllipse(pen4, progressBarBounds);
            }
            g.Clip = clip;
            clip.Dispose();
            float num9 = 1f;
            using (Pen pen5 = new Pen(Color.White, num9))
            {
                pen5.Alignment = PenAlignment.Inset;
                g.DrawEllipse(pen5, rect);
                g.DrawEllipse(pen5, rect);
            }
            if (this.RenderesProgressText)
            {
                this.PaintProgressText(g, progressBarBounds, (int) (progressBarBounds.Height * 0.35f), e.Font);
            }
        }

        public override unsafe void RecalcSize()
        {
            Rectangle rectangle = new Rectangle(base.m_Rect.X, base.m_Rect.Y, this._Diameter, this._Diameter);
            if (this._TextVisible && !string.IsNullOrEmpty(this.Text))
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    Font font = containerControl.Font;
                    using (Graphics graphics = containerControl.CreateGraphics())
                    {
                        Size size = ButtonItemLayout.MeasureItemText(this, graphics, this._TextWidth, font, (this._TextWidth > 0) ? eTextFormat.WordBreak : eTextFormat.SingleLine, containerControl.RightToLeft == RightToLeft.Yes);
                        this._TextSize = size;
                        Size* sizePtr1 = &size;
                        sizePtr1.Width += this._TextPadding.Horizontal;
                        Size* sizePtr2 = &size;
                        sizePtr2.Height += this._TextPadding.Vertical;
                        if ((this._TextPosition != eTextPosition.Left) && (this._TextPosition != eTextPosition.Right))
                        {
                            Size* sizePtr4 = &size;
                            sizePtr4.Height += TextContentSpacing;
                            Rectangle* rectanglePtr2 = &rectangle;
                            rectanglePtr2.Height += size.Height;
                            rectangle.Width = Math.Max(rectangle.Width, size.Width);
                        }
                        else
                        {
                            Size* sizePtr3 = &size;
                            sizePtr3.Width += TextContentSpacing;
                            Rectangle* rectanglePtr1 = &rectangle;
                            rectanglePtr1.Width += size.Width;
                            rectangle.Height = Math.Max(rectangle.Height, size.Height);
                        }
                    }
                }
            }
            base.m_Rect = rectangle;
            base.RecalcSize();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPieBorderDark()
        {
            this.PieBorderDark = DefaultPieBorderDarkColor;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPieBorderLight()
        {
            this.PieBorderLight = DefaultPieBorderLightColor;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetProgressColor()
        {
            this.ProgressColor = DefaultProgressColor;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetProgressTextColor()
        {
            this.ProgressTextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSpokeBorderDark()
        {
            this.SpokeBorderDark = DefaultSpokeBorderDarkColor;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSpokeBorderLight()
        {
            this.SpokeBorderLight = DefaultSpokeBorderLightColor;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextPadding()
        {
            this._TextPadding = new FastReport.DevComponents.DotNetBar.Padding(0, 0, 0, 0);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePieBorderDark() => 
            this._PieBorderDark != DefaultPieBorderDarkColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePieBorderLight() => 
            this._PieBorderLight != DefaultPieBorderLightColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeProgressColor() => 
            this._ProgressColor != DefaultProgressColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeProgressTextColor() => 
            !this._ProgressTextColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSpokeBorderDark() => 
            this._SpokeBorderDark != DefaultSpokeBorderDarkColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSpokeBorderLight() => 
            this._SpokeBorderLight != DefaultSpokeBorderLightColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this._TextColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextPadding() => 
            (this._TextPadding.Bottom != 0) || ((this._TextPadding.Top != 0) || ((this._TextPadding.Left != 0) || (this._TextPadding.Right != 0)));

        public void Start()
        {
            if (!this._IsRunning)
            {
                this._IsEndlessProgressBar = true;
                this._IsRunning = true;
                this._LoopWorker = new BackgroundWorker();
                this._LoopWorker.WorkerSupportsCancellation = true;
                this._LoopWorker.DoWork += new DoWorkEventHandler(this.LoopWorkerDoWork);
                this._LoopWorker.RunWorkerAsync();
            }
        }

        public void Stop()
        {
            if (this._IsRunning)
            {
                this._IsEndlessProgressBar = false;
                this._IsRunning = false;
                BackgroundWorker worker = this._LoopWorker;
                this._LoopWorker = null;
                worker.CancelAsync();
                worker.DoWork -= new DoWorkEventHandler(this.LoopWorkerDoWork);
                worker.Dispose();
                this.Refresh();
            }
        }

        private void TextPaddingPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.NeedRecalcSize = true;
            this.Refresh();
        }

        private bool RenderesProgressText =>
            this._ProgressTextVisible && (!this._IsEndlessProgressBar || !string.IsNullOrEmpty(this._ProgressText));

        [DefaultValue(0), Category("Appearance"), Description("Indicates circular progress bar type.")]
        public eCircularProgressType ProgressBarType
        {
            get => 
                this._ProgressBarType;
            set
            {
                if (value != this._ProgressBarType)
                {
                    eCircularProgressType oldValue = this._ProgressBarType;
                    this._ProgressBarType = value;
                    this.OnProgressBarTypeChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates maximum value of the progress bar."), DefaultValue(100), Category("Behavior")]
        public int Maximum
        {
            get => 
                this._Maximum;
            set
            {
                if (value != this._Maximum)
                {
                    int oldValue = this._Maximum;
                    this._Maximum = value;
                    this.OnMaximumChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates minimum value of the progress bar."), Category("Behavior"), DefaultValue(0)]
        public int Minimum
        {
            get => 
                this._Minimum;
            set
            {
                if (value != this._Minimum)
                {
                    int oldValue = this._Minimum;
                    this._Minimum = value;
                    this.OnMinimumChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates color of progress percentage text"), Category("Appearance")]
        public Color ProgressTextColor
        {
            get => 
                this._ProgressTextColor;
            set
            {
                this._ProgressTextColor = value;
                this.Refresh();
            }
        }

        [Category("Appearance"), DefaultValue(false), Description("Indicates whether text that displays the progress bar completion percentage text is visible")]
        public bool ProgressTextVisible
        {
            get => 
                this._ProgressTextVisible;
            set
            {
                if (value != this._ProgressTextVisible)
                {
                    bool oldValue = this._ProgressTextVisible;
                    this._ProgressTextVisible = value;
                    this.OnProgressTextVisibleChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates text displayed on top of the circular progress bar."), DefaultValue("")]
        public string ProgressText
        {
            get => 
                this._ProgressText;
            set
            {
                if (value != this._ProgressText)
                {
                    string oldValue = this._ProgressText;
                    this._ProgressText = value;
                    this.OnProgressTextChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates current value of the progress bar."), Category("Behavior"), DefaultValue(0)]
        public int Value
        {
            get => 
                this._Value;
            set
            {
                value = Math.Min(this._Maximum, Math.Max(value, this._Minimum));
                if (value != this._Value)
                {
                    int oldValue = this._Value;
                    this._Value = value;
                    this.OnValueChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(false), Browsable(false)]
        public bool IsRunning
        {
            get => 
                this._IsRunning;
            set
            {
                if (this._IsRunning != value)
                {
                    if (value)
                    {
                        this.Start();
                    }
                    else
                    {
                        this.Stop();
                    }
                }
            }
        }

        [Category("Columns"), Description("Indicates color of progress indicator.")]
        public Color ProgressColor
        {
            get => 
                this._ProgressColor;
            set
            {
                this._ProgressColor = value;
                this.Refresh();
            }
        }

        [Category("Appearance"), DefaultValue(0x18), Description("Indicates circular progress indicator diameter in pixels.")]
        public int Diameter
        {
            get => 
                this._Diameter;
            set
            {
                if (value != this._Diameter)
                {
                    int oldValue = this._Diameter;
                    this._Diameter = value;
                    this.OnDiameterChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), DefaultValue(0), Description("Indicatesd text position in relation to the circular progress indicator.")]
        public eTextPosition TextPosition
        {
            get => 
                this._TextPosition;
            set
            {
                if (value != this._TextPosition)
                {
                    eTextPosition oldValue = this._TextPosition;
                    this._TextPosition = value;
                    this.OnTextPositionChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates whether caption/label set using Text property is visible."), Category("Appearance"), DefaultValue(true)]
        public bool TextVisible
        {
            get => 
                this._TextVisible;
            set
            {
                if (value != this._TextVisible)
                {
                    bool oldValue = this._TextVisible;
                    this._TextVisible = value;
                    this.OnTextVisibleChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates suggested text-width. If you want to make sure that text you set wraps over multiple lines you can set suggested text-width so word break is performed."), DefaultValue(0), Category("Appearance")]
        public int TextWidth
        {
            get => 
                this._TextWidth;
            set
            {
                if (value != this._TextWidth)
                {
                    int oldValue = this._TextWidth;
                    this._TextWidth = value;
                    this.OnTextWidthChanged(oldValue, value);
                }
            }
        }

        [Description("Gets or sets text padding."), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance")]
        public FastReport.DevComponents.DotNetBar.Padding TextPadding =>
            this._TextPadding;

        [Description("Indicates color of text label."), Category("Columns")]
        public Color TextColor
        {
            get => 
                this._TextColor;
            set
            {
                this._TextColor = value;
                this.Refresh();
            }
        }

        [Category("Pie"), Description("Indicates color of pie progress bar dark border.")]
        public Color PieBorderDark
        {
            get => 
                this._PieBorderDark;
            set
            {
                this._PieBorderDark = value;
                this.Refresh();
            }
        }

        [Description("Indicates color of pie progress bar light border. "), Category("Pie")]
        public Color PieBorderLight
        {
            get => 
                this._PieBorderLight;
            set
            {
                this._PieBorderLight = value;
                this.Refresh();
            }
        }

        [Category("Spoke"), Description("Indicates color of spoke progress bar dark border.")]
        public Color SpokeBorderDark
        {
            get => 
                this._SpokeBorderDark;
            set
            {
                this._SpokeBorderDark = value;
                this.Refresh();
            }
        }

        [Description("Indicates color of spoke progress bar light border.."), Category("Spoke")]
        public Color SpokeBorderLight
        {
            get => 
                this._SpokeBorderLight;
            set
            {
                this._SpokeBorderLight = value;
                this.Refresh();
            }
        }

        [Description("Indicates format string for progress value."), DefaultValue("{0}%"), Category("Appearance")]
        public string ProgressTextFormat
        {
            get => 
                this._ProgressTextFormat;
            set
            {
                if (value != this._ProgressTextFormat)
                {
                    string oldValue = this._ProgressTextFormat;
                    this._ProgressTextFormat = value;
                    this.OnProgressTextFormatChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates the animation speed for endless running progress. Lower number means faster running."), Category("Behavior"), DefaultValue(100)]
        public int AnimationSpeed
        {
            get => 
                this._AnimationSpeed;
            set
            {
                if (value < 1)
                {
                    value = 1;
                }
                this._AnimationSpeed = value;
            }
        }
    }
}

