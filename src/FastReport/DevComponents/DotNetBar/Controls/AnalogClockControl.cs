namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Schedule;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(AnalogClockControl), "AnalogClock.AnalogClockControl.bmp"), DefaultProperty("Value"), Description("Analog Clock Control"), DefaultEvent("ValueChanged")]
    public class AnalogClockControl : Control
    {
        private const float _BaseSize = 100f;
        private Point _EditLoc;
        private eClockEditStates _EditState;
        private Size _LastSize;
        private System.Windows.Forms.Timer _Timer;
        private bool _AntiAlias;
        private bool _AutomaticMode;
        private eClockStyles _ClockStyle;
        private FastReport.DevComponents.DotNetBar.Controls.ClockStyleData _ClockStyleData;
        private eClockIndicatorStyles _IndicatorStyle;
        private bool _IsEditable;
        private bool _ShowGlassOverlay;
        private bool _ShowSecondHand;
        private TimeValueChangingEventHandler ValueChanging;
        private EventHandler ValueChanged;
        private DateTime _Value;
        private int _LastMouseMoveHour = -1;
        private int _NewMouseMoveHour = -1;
        private FastReport.DevComponents.Schedule.TimeZoneInfo _TimeZoneInfo;
        private string _TimeZone = string.Empty;

        [Description("Occurs when Value i.e. time clock is displaying has changed.")]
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

        [Description("Occurs while user is dragging the mouse in order to change time.")]
        public event TimeValueChangingEventHandler ValueChanging
        {
            add
            {
                TimeValueChangingEventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    TimeValueChangingEventHandler comparand = valueChanging;
                    TimeValueChangingEventHandler handler3 = comparand + value;
                    valueChanging = Interlocked.CompareExchange<TimeValueChangingEventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                TimeValueChangingEventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    TimeValueChangingEventHandler comparand = valueChanging;
                    TimeValueChangingEventHandler handler3 = comparand - value;
                    valueChanging = Interlocked.CompareExchange<TimeValueChangingEventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public AnalogClockControl()
        {
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            this._AntiAlias = true;
            this._AutomaticMode = false;
            this._ClockStyle = eClockStyles.Style1;
            this._ClockStyleData = new FastReport.DevComponents.DotNetBar.Controls.ClockStyleData();
            this._ClockStyleData.Parent = this;
            this._EditState = eClockEditStates.None;
            this._IndicatorStyle = eClockIndicatorStyles.Ticks;
            this._IsEditable = false;
            this._ShowGlassOverlay = true;
            this._ShowSecondHand = true;
            this._Value = DateTime.Now;
            this.MinimumSize = new Size(100, 100);
            base.Size = this.MinimumSize;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                if (this._ClockStyleData != null)
                {
                    this._ClockStyleData.Parent = null;
                    this._ClockStyleData.Dispose();
                }
                if (this._Timer != null)
                {
                    this._Timer.Dispose();
                    this._Timer = null;
                }
            }
        }

        protected virtual void DrawCap(Graphics gfx, RectangleF rect)
        {
            float scaleFactor = Math.Min(rect.Width, rect.Height);
            float width = this._ClockStyleData.CapSize * scaleFactor;
            RectangleF ef = new RectangleF(-width / 2f, -width / 2f, width, width);
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(ef);
            Brush brush = this._ClockStyleData.CapColor.GetBrush(path);
            gfx.FillPath(brush, path);
            if (this._ClockStyleData.CapColor.BorderWidth > 0f)
            {
                Pen borderPen = this._ClockStyleData.CapColor.GetBorderPen(scaleFactor, PenAlignment.Outset);
                gfx.DrawPath(borderPen, path);
                borderPen.Dispose();
            }
            brush.Dispose();
            path.Dispose();
        }

        protected virtual unsafe void DrawGlassOverlay(Graphics gfx, RectangleF rect)
        {
            GraphicsState gstate = gfx.Save();
            RectangleF* efPtr1 = &rect;
            efPtr1.Width *= 0.95f;
            RectangleF* efPtr2 = &rect;
            efPtr2.Height *= 0.95f;
            rect.X = -rect.Width / 2f;
            rect.Y = -rect.Height / 2f;
            float num = Math.Min(rect.Width, rect.Height) / 2f;
            GraphicsPath path2 = new GraphicsPath();
            path2.AddEllipse(rect);
            PathGradientBrush brush = new PathGradientBrush(path2) {
                CenterPoint = new PointF(0f, 0f),
                CenterColor = Color.FromArgb(0xc0, Color.White)
            };
            brush.SurroundColors = new Color[] { Color.FromArgb(0x40, Color.White) };
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect, 180f, 180f);
            PointF[] points = new PointF[5];
            points[0].X = -num;
            points[0].Y = 0f;
            points[1].X = -num * 0.5f;
            points[1].Y = -num * 0.175f;
            points[2].X = 0f;
            points[2].Y = -num * 0.25f;
            points[3].X = num * 0.5f;
            points[3].Y = -num * 0.175f;
            points[4].X = num;
            points[4].Y = 0f;
            path.AddCurve(points);
            path.CloseAllFigures();
            gfx.RotateTransform((float) this._ClockStyleData.GlassAngle);
            gfx.FillPath(brush, path);
            gfx.Restore(gstate);
            brush.Dispose();
            path2.Dispose();
            path.Dispose();
        }

        protected virtual void DrawHands(Graphics gfx, RectangleF rect, bool overCap)
        {
            GraphicsPath path;
            Pen borderPen;
            Brush brush;
            float num2;
            float scaleFactor = Math.Min(rect.Width, rect.Height);
            GraphicsState gstate = gfx.Save();
            gfx.ResetTransform();
            if (this._ClockStyleData.HourHandStyle.DrawOverCap == overCap)
            {
                num2 = (this._EditState != eClockEditStates.Hour) ? (((this._Value.TimeOfDay.TotalHours > 12.0) ? ((float) (this._Value.TimeOfDay.TotalHours - 12.0)) : ((float) this._Value.TimeOfDay.TotalHours)) * 30f) : (((float) MathHelper.GetDegrees((double) this.GetAngleFromPoint((PointF) this._EditLoc))) + 90f);
                if (this._IsEditable && !this._AutomaticMode)
                {
                    num2 = RoundToExactHour(num2);
                }
                path = this._ClockStyleData.HourHandStyle.GenerateHandPath(rect, num2);
                brush = this._ClockStyleData.HourHandStyle.HandColor.GetBrush(path, (float) (this._ClockStyleData.HourHandStyle.HandColor.BrushAngle + num2));
                gfx.FillPath(brush, path);
                if (this._ClockStyleData.HourHandStyle.HandColor.BorderWidth > 0f)
                {
                    borderPen = this._ClockStyleData.HourHandStyle.HandColor.GetBorderPen(scaleFactor, PenAlignment.Outset);
                    gfx.DrawPath(borderPen, path);
                    borderPen.Dispose();
                }
                brush.Dispose();
                path.Dispose();
            }
            if (this._ClockStyleData.MinuteHandStyle.DrawOverCap == overCap)
            {
                num2 = (this._EditState != eClockEditStates.Minute) ? (((float) this._Value.TimeOfDay.TotalMinutes) * 6f) : (((float) MathHelper.GetDegrees((double) this.GetAngleFromPoint((PointF) this._EditLoc))) + 90f);
                path = this._ClockStyleData.MinuteHandStyle.GenerateHandPath(rect, num2);
                brush = this._ClockStyleData.MinuteHandStyle.HandColor.GetBrush(path, (float) (this._ClockStyleData.MinuteHandStyle.HandColor.BrushAngle + num2));
                gfx.FillPath(brush, path);
                if (this._ClockStyleData.MinuteHandStyle.HandColor.BorderWidth > 0f)
                {
                    borderPen = this._ClockStyleData.MinuteHandStyle.HandColor.GetBorderPen(scaleFactor, PenAlignment.Outset);
                    gfx.DrawPath(borderPen, path);
                    borderPen.Dispose();
                }
                brush.Dispose();
                path.Dispose();
            }
            if (this._ShowSecondHand && (this._ClockStyleData.SecondHandStyle.DrawOverCap == overCap))
            {
                num2 = (this._EditState != eClockEditStates.Second) ? (this._Value.TimeOfDay.Seconds * 6f) : (((float) MathHelper.GetDegrees((double) this.GetAngleFromPoint((PointF) this._EditLoc))) + 90f);
                path = this._ClockStyleData.SecondHandStyle.GenerateHandPath(rect, num2);
                brush = this._ClockStyleData.SecondHandStyle.HandColor.GetBrush(path, (float) (this._ClockStyleData.SecondHandStyle.HandColor.BrushAngle + num2));
                gfx.FillPath(brush, path);
                if (this._ClockStyleData.SecondHandStyle.HandColor.BorderWidth > 0f)
                {
                    borderPen = this._ClockStyleData.SecondHandStyle.HandColor.GetBorderPen(scaleFactor, PenAlignment.Outset);
                    gfx.DrawPath(borderPen, path);
                    borderPen.Dispose();
                }
                brush.Dispose();
                path.Dispose();
            }
            gfx.Restore(gstate);
        }

        protected virtual void DrawNumbers(Graphics gfx, RectangleF rect)
        {
            StringFormat format = new StringFormat {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            float num = Math.Min(rect.Width, rect.Height) / 100f;
            Font font = new Font(this._ClockStyleData.NumberFont.FontFamily, this._ClockStyleData.NumberFont.Size * num, this._ClockStyleData.NumberFont.Style, GraphicsUnit.Pixel);
            PointF tf1 = new PointF(rect.X + (rect.Width / 2f), rect.Y + (rect.Height / 2f));
            float num2 = (rect.Width / 2f) - (gfx.MeasureString("12", font).Height / 1.25f);
            float radians = (float) MathHelper.GetRadians(30.0);
            float num4 = (float) MathHelper.GetRadians(-60.0);
            Brush brush = new SolidBrush(this._ClockStyleData.NumberColor);
            PointF point = new PointF();
            for (int i = 1; i <= 12; i++)
            {
                point.X = (float) (num2 * Math.Cos((double) num4));
                point.Y = (float) (num2 * Math.Sin((double) num4));
                gfx.DrawString(i.ToString(), font, brush, point, format);
                num4 += radians;
            }
            brush.Dispose();
            font.Dispose();
        }

        protected virtual void DrawTicks(Graphics gfx, RectangleF rect)
        {
            Pen borderPen = null;
            Pen borderPen = null;
            float scaleFactor = Math.Min(rect.Width, rect.Height);
            PointF[] points = new PointF[4];
            points[0].X = (-this._ClockStyleData.LargeTickWidth * 0.5f) * scaleFactor;
            points[0].Y = -0.45f * scaleFactor;
            points[1].X = (-this._ClockStyleData.LargeTickWidth * 0.5f) * scaleFactor;
            points[1].Y = (-0.45f + this._ClockStyleData.LargeTickLength) * scaleFactor;
            points[2].X = (this._ClockStyleData.LargeTickWidth * 0.5f) * scaleFactor;
            points[2].Y = (-0.45f + this._ClockStyleData.LargeTickLength) * scaleFactor;
            points[3].X = (this._ClockStyleData.LargeTickWidth * 0.5f) * scaleFactor;
            points[3].Y = -0.45f * scaleFactor;
            PointF[] tfArray2 = new PointF[4];
            tfArray2[0].X = (-this._ClockStyleData.SmallTickWidth * -0.5f) * scaleFactor;
            tfArray2[0].Y = -0.45f * scaleFactor;
            tfArray2[1].X = (-this._ClockStyleData.SmallTickWidth * -0.5f) * scaleFactor;
            tfArray2[1].Y = (-0.45f + this._ClockStyleData.SmallTickLength) * scaleFactor;
            tfArray2[2].X = (this._ClockStyleData.SmallTickWidth * -0.5f) * scaleFactor;
            tfArray2[2].Y = (-0.45f + this._ClockStyleData.SmallTickLength) * scaleFactor;
            tfArray2[3].X = (this._ClockStyleData.SmallTickWidth * -0.5f) * scaleFactor;
            tfArray2[3].Y = -0.45f * scaleFactor;
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            GraphicsPath path2 = new GraphicsPath();
            path2.AddPolygon(tfArray2);
            Brush brush = this._ClockStyleData.LargeTickColor.GetBrush(path);
            if (this._ClockStyleData.LargeTickColor.BorderWidth > 0f)
            {
                borderPen = this._ClockStyleData.LargeTickColor.GetBorderPen(scaleFactor, PenAlignment.Center);
            }
            Brush brush2 = this._ClockStyleData.LargeTickColor.GetBrush(path);
            if (this._ClockStyleData.SmallTickColor.BorderWidth > 0f)
            {
                borderPen = this._ClockStyleData.SmallTickColor.GetBorderPen(scaleFactor, PenAlignment.Center);
            }
            GraphicsState gstate = gfx.Save();
            int num2 = 0;
            while (num2 < 12)
            {
                gfx.FillPolygon(brush, points);
                if (borderPen != null)
                {
                    gfx.DrawPolygon(borderPen, points);
                }
                int num3 = 0;
                while (true)
                {
                    if (num3 >= 4)
                    {
                        gfx.RotateTransform(6f);
                        num2++;
                        break;
                    }
                    gfx.RotateTransform(6f);
                    gfx.FillPolygon(brush2, tfArray2);
                    if (borderPen != null)
                    {
                        gfx.DrawPolygon(borderPen, tfArray2);
                    }
                    num3++;
                }
            }
            gfx.Restore(gstate);
            path.Dispose();
            path2.Dispose();
            brush.Dispose();
            brush2.Dispose();
            if (borderPen != null)
            {
                borderPen.Dispose();
            }
            if (borderPen != null)
            {
                borderPen.Dispose();
            }
        }

        private unsafe float GetAngleFromPoint(PointF pt)
        {
            PointF tf = new PointF(base.ClientRectangle.X + (((float) base.ClientRectangle.Width) / 2f), base.ClientRectangle.Y + (((float) base.ClientRectangle.Height) / 2f));
            PointF* tfPtr1 = &pt;
            tfPtr1.X -= tf.X;
            PointF* tfPtr2 = &pt;
            tfPtr2.Y -= tf.Y;
            return (float) Math.Atan2((double) pt.Y, (double) pt.X);
        }

        private float GetClockAngleFromPoint(Point p)
        {
            float num = ((float) MathHelper.GetDegrees((double) this.GetAngleFromPoint((PointF) p))) + 90f;
            while (num < 0f)
            {
                num += 360f;
            }
            while (num >= 360f)
            {
                num -= 360f;
            }
            return num;
        }

        private DateTime GetCurrentMouseTime()
        {
            DateTime time = this._Value;
            switch (this._EditState)
            {
                case eClockEditStates.Hour:
                    time = new DateTime(this._Value.Year, this._Value.Month, this._Value.Day, this._NewMouseMoveHour, this._Value.Minute, this._Value.Second);
                    break;

                case eClockEditStates.Minute:
                    time = new DateTime(this._Value.Year, this._Value.Month, this._Value.Day, this._Value.Hour, this.GetMinuteFromPoint(this._EditLoc), this._Value.Second);
                    break;

                case eClockEditStates.Second:
                    time = new DateTime(this._Value.Year, this._Value.Month, this._Value.Day, this._Value.Hour, this._Value.Minute, this.GetSecondFromPoint(this._EditLoc));
                    break;

                default:
                    break;
            }
            return time;
        }

        private int GetHourFromPoint(Point p)
        {
            int num2 = (int) Math.Round((double) (((double) RoundToExactHour(this.GetClockAngleFromPoint(p))) / 30.0), 0);
            return 12;
        }

        private int GetMinuteFromPoint(Point p)
        {
            int num2 = (int) Math.Round((double) (((double) this.GetClockAngleFromPoint(p)) / 6.0), 0);
            if (num2 == 60)
            {
                num2 = 0;
            }
            return num2;
        }

        private int GetSecondFromPoint(Point p)
        {
            int num2 = (int) Math.Round((double) (((double) this.GetClockAngleFromPoint(p)) / 6.0), 0);
            if (num2 == 60)
            {
                num2 = 0;
            }
            return num2;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if ((e.Button == MouseButtons.Left) && this._IsEditable)
            {
                float num = this._ClockStyleData.BezelWidth * (base.ClientRectangle.Width - 1);
                RectangleF boundingRect = new RectangleF(base.ClientRectangle.X + num, base.ClientRectangle.Y + num, (base.ClientRectangle.Width - 1) - (num * 2f), (base.ClientRectangle.Height - 1) - (num * 2f));
                if (this._ClockStyleData.HourHandStyle.ContainsPoint(boundingRect, RoundToExactHour(((float) this._Value.TimeOfDay.TotalHours) * 30f), e.Location))
                {
                    this._LastMouseMoveHour = this._Value.Hour;
                    this._NewMouseMoveHour = this._Value.Hour;
                    if (this._Value.Hour > 12)
                    {
                        this._LastMouseMoveHour -= 12;
                    }
                    this._EditState = eClockEditStates.Hour;
                }
                else if (this._ClockStyleData.MinuteHandStyle.ContainsPoint(boundingRect, ((float) this._Value.TimeOfDay.TotalMinutes) * 6f, e.Location))
                {
                    this._EditState = eClockEditStates.Minute;
                }
                else
                {
                    float angle = this._Value.TimeOfDay.Seconds * 6f;
                    if (this._ShowSecondHand && this._ClockStyleData.SecondHandStyle.ContainsPoint(boundingRect, angle, e.Location))
                    {
                        this._EditState = eClockEditStates.Second;
                    }
                }
                if (this._EditState != eClockEditStates.None)
                {
                    this._EditLoc = e.Location;
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (this._IsEditable)
            {
                if (this._EditState == eClockEditStates.None)
                {
                    float num = this._ClockStyleData.BezelWidth * (base.ClientRectangle.Width - 1);
                    RectangleF boundingRect = new RectangleF(base.ClientRectangle.X + num, base.ClientRectangle.Y + num, (base.ClientRectangle.Width - 1) - (num * 2f), (base.ClientRectangle.Height - 1) - (num * 2f));
                    if (this._ClockStyleData.HourHandStyle.ContainsPoint(boundingRect, RoundToExactHour(((float) this._Value.TimeOfDay.TotalHours) * 30f), e.Location))
                    {
                        this.Cursor = Cursors.Hand;
                    }
                    else if (this._ClockStyleData.MinuteHandStyle.ContainsPoint(boundingRect, ((float) this._Value.TimeOfDay.TotalMinutes) * 6f, e.Location))
                    {
                        this.Cursor = Cursors.Hand;
                    }
                    else
                    {
                        float angle = this._Value.TimeOfDay.Seconds * 6f;
                        if (this._ShowSecondHand && this._ClockStyleData.SecondHandStyle.ContainsPoint(boundingRect, angle, e.Location))
                        {
                            this.Cursor = Cursors.Hand;
                        }
                        else if (this.Cursor != Cursors.Default)
                        {
                            this.Cursor = Cursors.Default;
                        }
                    }
                }
                else
                {
                    this._EditLoc = e.Location;
                    if (this._EditState == eClockEditStates.Hour)
                    {
                        int hourFromPoint = this.GetHourFromPoint(this._EditLoc);
                        if ((hourFromPoint == 1) && (this._LastMouseMoveHour == 12))
                        {
                            this._LastMouseMoveHour = 0;
                        }
                        else if ((hourFromPoint == 12) && (this._LastMouseMoveHour == 1))
                        {
                            this._LastMouseMoveHour = 13;
                        }
                        this._NewMouseMoveHour += hourFromPoint - this._LastMouseMoveHour;
                        if (this._NewMouseMoveHour < 0)
                        {
                            this._NewMouseMoveHour = 0x17;
                        }
                        else if (this._NewMouseMoveHour > 0x17)
                        {
                            this._NewMouseMoveHour = 0;
                        }
                        this._LastMouseMoveHour = hourFromPoint;
                    }
                    this.OnValueChanging(new TimeValueChangingEventArgs(this.GetCurrentMouseTime()));
                    base.Invalidate();
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this._EditState != eClockEditStates.None)
            {
                this._EditLoc = e.Location;
                this.Value = this.GetCurrentMouseTime();
                this._EditLoc = Point.Empty;
                this._EditState = eClockEditStates.None;
                this.Cursor = Cursors.Default;
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics gfx = e.Graphics;
            TextRenderingHint textRenderingHint = gfx.TextRenderingHint;
            SmoothingMode smoothingMode = gfx.SmoothingMode;
            if (this._AntiAlias)
            {
                gfx.TextRenderingHint = BarUtilities.AntiAliasTextRenderingHint;
                gfx.SmoothingMode = SmoothingMode.AntiAlias;
            }
            float num = this._ClockStyleData.BezelWidth * (base.ClientRectangle.Width - 1);
            RectangleF rect = new RectangleF(base.ClientRectangle.X + num, base.ClientRectangle.Y + num, (base.ClientRectangle.Width - 1) - (num * 2f), (base.ClientRectangle.Height - 1) - (num * 2f));
            e.Graphics.TranslateTransform(rect.X + (rect.Width * 0.5f), rect.Y + (rect.Height * 0.5f));
            switch (this._IndicatorStyle)
            {
                case eClockIndicatorStyles.Ticks:
                    this.DrawTicks(gfx, rect);
                    break;

                case eClockIndicatorStyles.Numbers:
                    this.DrawNumbers(gfx, rect);
                    break;

                default:
                    break;
            }
            this.DrawHands(gfx, rect, false);
            this.DrawCap(gfx, rect);
            this.DrawHands(gfx, rect, true);
            if (this._ShowGlassOverlay)
            {
                this.DrawGlassOverlay(gfx, rect);
            }
            gfx.TextRenderingHint = textRenderingHint;
            gfx.SmoothingMode = smoothingMode;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            Pen borderPen;
            base.OnPaintBackground(pevent);
            RectangleF rect = new RectangleF();
            Graphics graphics = pevent.Graphics;
            graphics.SmoothingMode = this._AntiAlias ? SmoothingMode.AntiAlias : SmoothingMode.Default;
            Rectangle clientRectangle = base.ClientRectangle;
            if (this._ClockStyleData.BezelColor.BorderWidth > 0f)
            {
                int num4 = (int) ((this._ClockStyleData.BezelColor.BorderWidth * Math.Min(clientRectangle.Width, clientRectangle.Height)) / 2f);
                clientRectangle.Inflate(-num4, -num4);
            }
            float scaleFactor = Math.Min(clientRectangle.Width, clientRectangle.Height);
            float num2 = this._ClockStyleData.BezelWidth * (scaleFactor - 1f);
            RectangleF ef = new RectangleF(clientRectangle.X + num2, clientRectangle.Y + num2, (clientRectangle.Width - 1) - (num2 * 2f), (clientRectangle.Height - 1) - (num2 * 2f));
            RectangleF ef2 = new RectangleF((float) clientRectangle.X, (float) clientRectangle.Y, (float) (clientRectangle.Width - 1), (float) (clientRectangle.Height - 1));
            GraphicsPath path = new GraphicsPath();
            GraphicsPath path2 = new GraphicsPath();
            if (this._ClockStyleData.ClockShape != eClockShapes.Round)
            {
                path.AddRectangle(ef2);
                path2.AddRectangle(ef);
            }
            else
            {
                path.AddEllipse(ef2);
                path.CloseAllFigures();
                path2.AddEllipse(ef);
                path2.CloseAllFigures();
            }
            if (this._ClockStyleData.FaceBackgroundImage != null)
            {
                graphics.SetClip(path);
                float num = (this._ClockStyleData.FaceBackgroundImage.Width >= this._ClockStyleData.FaceBackgroundImage.Height) ? (ef.Height / ((float) this._ClockStyleData.FaceBackgroundImage.Height)) : (ef.Width / ((float) this._ClockStyleData.FaceBackgroundImage.Width));
                rect.X = ef.X + ((ef.Width / 2f) - ((num * this._ClockStyleData.FaceBackgroundImage.Width) / 2f));
                rect.Y = ef.Y + ((ef.Height / 2f) - ((num * this._ClockStyleData.FaceBackgroundImage.Height) / 2f));
                rect.Width = num * this._ClockStyleData.FaceBackgroundImage.Width;
                rect.Height = num * this._ClockStyleData.FaceBackgroundImage.Height;
                graphics.DrawImage(this._ClockStyleData.FaceBackgroundImage, rect);
            }
            graphics.ResetClip();
            graphics.SetClip(path2, CombineMode.Exclude);
            Brush brush = this._ClockStyleData.BezelColor.GetBrush(path);
            graphics.FillPath(brush, path);
            brush.Dispose();
            if (this._ClockStyleData.BezelColor.BorderWidth > 0f)
            {
                borderPen = this._ClockStyleData.BezelColor.GetBorderPen(scaleFactor, PenAlignment.Center);
                graphics.DrawPath(borderPen, path);
                borderPen.Dispose();
            }
            graphics.ResetClip();
            if (this._ClockStyleData.FaceBackgroundImage == null)
            {
                brush = this._ClockStyleData.FaceColor.GetBrush(path2, new PointF(0.5f, 0.5f));
                graphics.FillPath(brush, path2);
                brush.Dispose();
            }
            if (this._ClockStyleData.FaceColor.BorderWidth > 0f)
            {
                borderPen = this._ClockStyleData.FaceColor.GetBorderPen(scaleFactor, PenAlignment.Center);
                graphics.DrawPath(borderPen, path2);
                borderPen.Dispose();
            }
            path2.Dispose();
            path.Dispose();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this._LastSize.Width != base.Width)
            {
                base.Height = base.Width;
            }
            else
            {
                base.Width = base.Height;
            }
            this._LastSize = base.Size;
        }

        protected virtual void OnTimeZoneChanged(string oldValue, string newValue)
        {
            if (this._AutomaticMode)
            {
                this.UpdateAutomaticTime();
            }
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler valueChanged = this.ValueChanged;
            if (valueChanged != null)
            {
                valueChanged(this, e);
            }
        }

        protected virtual void OnValueChanging(TimeValueChangingEventArgs e)
        {
            TimeValueChangingEventHandler valueChanging = this.ValueChanging;
            if (valueChanging != null)
            {
                valueChanging(this, e);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetClockStyleData()
        {
            this.ClockStyle = eClockStyles.Style1;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetValue()
        {
            this.Value = DateTime.Now;
        }

        private static float RoundToExactHour(float angle) => 
            ((float) Math.Floor((double) (angle / 30f))) * 30f;

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.UpdateAutomaticTime();
        }

        private void UpdateAutomaticTime()
        {
            if (this._TimeZoneInfo != null)
            {
                this.Value = FastReport.DevComponents.Schedule.TimeZoneInfo.ConvertTime(DateTime.Now, this._TimeZoneInfo);
            }
            else
            {
                this.Value = DateTime.Now;
            }
        }

        protected override Size DefaultMinimumSize =>
            new Size(100, 100);

        [Description("Indicates whether Anti-aliasing is used when rendering the control."), Category("Appearance"), DefaultValue(true)]
        public bool AntiAlias
        {
            get => 
                this._AntiAlias;
            set
            {
                this._AntiAlias = value;
                base.Invalidate();
            }
        }

        [Category("Behavior"), Description("Toggles the state for automatic mode.  When true the clock will auto redraw once a second and display the current date/time."), DefaultValue(false)]
        public bool AutomaticMode
        {
            get => 
                this._AutomaticMode;
            set
            {
                this._AutomaticMode = value;
                if (!this._AutomaticMode)
                {
                    if (this._Timer != null)
                    {
                        this._Timer.Enabled = false;
                        this._Timer.Dispose();
                        this._Timer = null;
                    }
                }
                else
                {
                    this._Value = DateTime.Now;
                    this._IsEditable = false;
                    if (!base.DesignMode)
                    {
                        if (this._Timer != null)
                        {
                            this._Timer.Dispose();
                        }
                        this._Timer = new System.Windows.Forms.Timer();
                        this._Timer.Interval = 0x3e8;
                        this._Timer.Tick += new EventHandler(this.Timer_Tick);
                        this._Timer.Enabled = true;
                    }
                }
                base.Invalidate();
            }
        }

        [Description("The clock style for the control."), RefreshProperties(RefreshProperties.All), Category("Appearance"), DefaultValue(0)]
        public eClockStyles ClockStyle
        {
            get => 
                this._ClockStyle;
            set
            {
                this._ClockStyle = value;
                if (this._ClockStyle != eClockStyles.Custom)
                {
                    if (this._ClockStyleData != null)
                    {
                        this._ClockStyleData.Parent = null;
                        this._ClockStyleData.Dispose();
                    }
                    this._ClockStyleData = new FastReport.DevComponents.DotNetBar.Controls.ClockStyleData(this._ClockStyle, this);
                }
                base.Invalidate();
            }
        }

        [RefreshProperties(RefreshProperties.All), Description("The clock style data for the control."), Category("Appearance")]
        public FastReport.DevComponents.DotNetBar.Controls.ClockStyleData ClockStyleData
        {
            get => 
                this._ClockStyleData;
            set
            {
                if (this._ClockStyleData != null)
                {
                    this._ClockStyleData.Parent = null;
                }
                this._ClockStyleData = value;
                this._ClockStyleData.Parent = this;
                this._ClockStyleData.Style = eClockStyles.Custom;
                this.ClockStyle = eClockStyles.Custom;
                base.Invalidate();
            }
        }

        [Description("Indicates which indicator style the clock will use."), DefaultValue(0), Category("Appearance")]
        public eClockIndicatorStyles IndicatorStyle
        {
            get => 
                this._IndicatorStyle;
            set
            {
                this._IndicatorStyle = value;
                base.Invalidate();
            }
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether the time can be changed by moving the clock hands. If AutomaticMode is enabled, this setting is ignored.")]
        public bool IsEditable
        {
            get => 
                this._IsEditable;
            set
            {
                if (!this.AutomaticMode)
                {
                    this._IsEditable = value;
                }
                base.Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether the glass overlay on the clock control will be displayed or not.")]
        public bool ShowGlassOverlay
        {
            get => 
                this._ShowGlassOverlay;
            set
            {
                this._ShowGlassOverlay = value;
                base.Invalidate();
            }
        }

        [Category("Appearance"), Description("Indicates whether the second hand on the clock control will be displayed or not."), DefaultValue(true)]
        public bool ShowSecondHand
        {
            get => 
                this._ShowSecondHand;
            set
            {
                this._ShowSecondHand = value;
                base.Invalidate();
            }
        }

        [Description("The current date/time value for this control. If AutomaticMode is enabled, assigned values are ignored."), Category("Behavior")]
        public DateTime Value
        {
            get => 
                this._Value;
            set
            {
                this._Value = value;
                this.OnValueChanged(EventArgs.Empty);
                base.Invalidate();
            }
        }

        [Description("Indicates time-zone string identifier that is used to display the time when AutomaticMode=true and clock is displaying current time."), Category("Behavior"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TimeZoneSelectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string TimeZone
        {
            get => 
                this._TimeZone;
            set
            {
                if (value != this._TimeZone)
                {
                    FastReport.DevComponents.Schedule.TimeZoneInfo info = null;
                    if (!string.IsNullOrEmpty(value))
                    {
                        info = FastReport.DevComponents.Schedule.TimeZoneInfo.FindSystemTimeZoneById(value);
                    }
                    if ((info != null) || string.IsNullOrEmpty(value))
                    {
                        string oldValue = this._TimeZone;
                        this._TimeZone = value;
                        this._TimeZoneInfo = info;
                        this.OnTimeZoneChanged(oldValue, value);
                    }
                }
            }
        }
    }
}

