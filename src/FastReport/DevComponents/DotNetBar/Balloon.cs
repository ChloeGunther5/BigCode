namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(false)]
    public class Balloon : Form
    {
        private const int IMAGETEXT_SPACING = 4;
        private const int TEXTCLOSE_SPACING = 4;
        private const int CAPTIONTEXT_VSPACING = 1;
        private const int CAPTIONALERT_VSPACING = 1;
        private const int WM_MOUSEACTIVATE = 0x21;
        private const int MA_NOACTIVATE = 3;
        private IContainer components;
        private CustomPaintEventHandler PaintBackground;
        private CustomPaintEventHandler PaintCaptionImage;
        private CustomPaintEventHandler PaintCaptionText;
        private CustomPaintEventHandler PaintText;
        private EventHandler CloseButtonClick;
        private EventHandler TipPositionChanged;
        private int m_TipLength = 0x10;
        private int m_CornerSize = 8;
        private int m_TipOffset = 0x20;
        private eTipPosition m_TipPosition;
        private Color m_BackColor2 = Color.Empty;
        private int m_BackColorGradientAngle = 90;
        private eBackgroundImagePosition m_BackgroundImagePosition;
        private int m_BackgroundImageAlpha = 0xff;
        private Color m_BorderColor = SystemColors.InfoText;
        private bool m_ShowCloseButton = true;
        private ImageButton m_CloseButton;
        private eBallonStyle m_Style;
        private Image m_CloseButtonNormal;
        private Image m_CloseButtonHot;
        private Image m_CloseButtonPressed;
        private Image m_CaptionImage;
        private Icon m_CaptionIcon;
        private Font m_CaptionFont;
        private string m_CaptionText = "";
        private StringAlignment m_CaptionAlignment;
        private Color m_CaptionColor = SystemColors.InfoText;
        private StringAlignment m_TextAlignment;
        private StringAlignment m_TextLineAlignment = StringAlignment.Center;
        private Rectangle m_CaptionImageRectangle = Rectangle.Empty;
        private Rectangle m_CaptionRectangle = Rectangle.Empty;
        private Rectangle m_TextRectangle = Rectangle.Empty;
        private bool m_AutoClose = true;
        private int m_AutoCloseTimeOut;
        private System.Windows.Forms.Timer m_Timer;
        private Color m_BorderColor1 = Color.FromArgb(0xf1, 0xef, 0xe2);
        private Color m_BorderColor2 = Color.White;
        private Color m_BorderColor3 = Color.FromArgb(0xec, 0xe9, 0xd8);
        private Color m_BorderColor4 = Color.FromArgb(0xac, 0xa8, 0x99);
        private Color m_BorderColor5 = Color.FromArgb(0x71, 0x6f, 100);
        private eAlertAnimation m_AlertAnimation = eAlertAnimation.BottomToTop;
        private int m_AlertAnimationDuration = 200;
        private bool m_AnimationInProgress;
        private bool m_AntiAlias = true;
        private int _MinimumBalloonWidth = 180;

        public event EventHandler CloseButtonClick
        {
            add
            {
                EventHandler closeButtonClick = this.CloseButtonClick;
                while (true)
                {
                    EventHandler comparand = closeButtonClick;
                    EventHandler handler3 = comparand + value;
                    closeButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.CloseButtonClick, handler3, comparand);
                    if (ReferenceEquals(closeButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler closeButtonClick = this.CloseButtonClick;
                while (true)
                {
                    EventHandler comparand = closeButtonClick;
                    EventHandler handler3 = comparand - value;
                    closeButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.CloseButtonClick, handler3, comparand);
                    if (ReferenceEquals(closeButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CustomPaintEventHandler PaintBackground
        {
            add
            {
                CustomPaintEventHandler paintBackground = this.PaintBackground;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintBackground;
                    CustomPaintEventHandler handler3 = comparand + value;
                    paintBackground = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintBackground, handler3, comparand);
                    if (ReferenceEquals(paintBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CustomPaintEventHandler paintBackground = this.PaintBackground;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintBackground;
                    CustomPaintEventHandler handler3 = comparand - value;
                    paintBackground = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintBackground, handler3, comparand);
                    if (ReferenceEquals(paintBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CustomPaintEventHandler PaintCaptionImage
        {
            add
            {
                CustomPaintEventHandler paintCaptionImage = this.PaintCaptionImage;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintCaptionImage;
                    CustomPaintEventHandler handler3 = comparand + value;
                    paintCaptionImage = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintCaptionImage, handler3, comparand);
                    if (ReferenceEquals(paintCaptionImage, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CustomPaintEventHandler paintCaptionImage = this.PaintCaptionImage;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintCaptionImage;
                    CustomPaintEventHandler handler3 = comparand - value;
                    paintCaptionImage = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintCaptionImage, handler3, comparand);
                    if (ReferenceEquals(paintCaptionImage, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CustomPaintEventHandler PaintCaptionText
        {
            add
            {
                CustomPaintEventHandler paintCaptionText = this.PaintCaptionText;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintCaptionText;
                    CustomPaintEventHandler handler3 = comparand + value;
                    paintCaptionText = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintCaptionText, handler3, comparand);
                    if (ReferenceEquals(paintCaptionText, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CustomPaintEventHandler paintCaptionText = this.PaintCaptionText;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintCaptionText;
                    CustomPaintEventHandler handler3 = comparand - value;
                    paintCaptionText = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintCaptionText, handler3, comparand);
                    if (ReferenceEquals(paintCaptionText, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CustomPaintEventHandler PaintText
        {
            add
            {
                CustomPaintEventHandler paintText = this.PaintText;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintText;
                    CustomPaintEventHandler handler3 = comparand + value;
                    paintText = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintText, handler3, comparand);
                    if (ReferenceEquals(paintText, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CustomPaintEventHandler paintText = this.PaintText;
                while (true)
                {
                    CustomPaintEventHandler comparand = paintText;
                    CustomPaintEventHandler handler3 = comparand - value;
                    paintText = Interlocked.CompareExchange<CustomPaintEventHandler>(ref this.PaintText, handler3, comparand);
                    if (ReferenceEquals(paintText, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler TipPositionChanged
        {
            add
            {
                EventHandler tipPositionChanged = this.TipPositionChanged;
                while (true)
                {
                    EventHandler comparand = tipPositionChanged;
                    EventHandler handler3 = comparand + value;
                    tipPositionChanged = Interlocked.CompareExchange<EventHandler>(ref this.TipPositionChanged, handler3, comparand);
                    if (ReferenceEquals(tipPositionChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler tipPositionChanged = this.TipPositionChanged;
                while (true)
                {
                    EventHandler comparand = tipPositionChanged;
                    EventHandler handler3 = comparand - value;
                    tipPositionChanged = Interlocked.CompareExchange<EventHandler>(ref this.TipPositionChanged, handler3, comparand);
                    if (ReferenceEquals(tipPositionChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public Balloon()
        {
            this.CreateCloseButton();
            this.InitializeComponent();
            this.components ??= new Container();
            this.m_CaptionFont = new Font(this.Font, FontStyle.Bold);
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.ContainerControl, true);
        }

        protected virtual void AutoCloseTimeOutEllapsed(object sender, EventArgs e)
        {
            if (!base.IsDisposed)
            {
                this.DestroyAutoCloseTimer();
                this.Hide();
                base.Close();
            }
        }

        public unsafe void AutoResize()
        {
            Size size = new Size(this._MinimumBalloonWidth, 0);
            Size empty = Size.Empty;
            Font captionFont = this.m_CaptionFont;
            captionFont ??= this.Font;
            using (Graphics graphics = base.CreateGraphics())
            {
                empty = TextDrawing.MeasureString(graphics, (this.m_CaptionText != "") ? this.m_CaptionText : " ", captionFont);
                size.Width = Math.Max(size.Width, empty.Width);
                if (this.m_CloseButton != null)
                {
                    Size* sizePtr1 = &size;
                    sizePtr1.Width += this.m_CloseButton.Size.Width;
                }
                else
                {
                    Size* sizePtr2 = &size;
                    sizePtr2.Width += 0x12;
                }
                Size* sizePtr3 = &size;
                sizePtr3.Width += 4;
                int height = 0;
                if (this.m_CaptionIcon != null)
                {
                    Size* sizePtr4 = &size;
                    sizePtr4.Width += this.m_CaptionIcon.Width + 4;
                    height = this.m_CaptionIcon.Height;
                }
                else if (this.m_CaptionImage != null)
                {
                    Size* sizePtr5 = &size;
                    sizePtr5.Width += this.m_CaptionImage.Width + 4;
                    height = this.m_CaptionImage.Height;
                }
                Size* sizePtr6 = &size;
                sizePtr6.Height += Math.Max(height, empty.Height);
                Size* sizePtr7 = &size;
                sizePtr7.Height += 8;
                empty = TextDrawing.MeasureString(graphics, (this.Text != "") ? this.Text : " ", this.Font, size.Width, eTextFormat.WordBreak);
                Size* sizePtr8 = &size;
                sizePtr8.Height += empty.Height;
                Size* sizePtr9 = &size;
                sizePtr9.Width += this.m_CornerSize * 2;
                Size* sizePtr10 = &size;
                sizePtr10.Height += this.m_CornerSize * 2;
                if (this.m_Style != eBallonStyle.Balloon)
                {
                    Size* sizePtr13 = &size;
                    sizePtr13.Height += (int) (size.Height * 0.3);
                }
                else if ((this.m_TipPosition != eTipPosition.Left) && (this.m_TipPosition != eTipPosition.Right))
                {
                    Size* sizePtr12 = &size;
                    sizePtr12.Height += this.m_TipLength;
                }
                else
                {
                    Size* sizePtr11 = &size;
                    sizePtr11.Width += this.m_TipLength;
                }
            }
            base.Size = size;
        }

        private void CloseButtonClickInternal(object sender, EventArgs e)
        {
            if (this.CloseButtonClick != null)
            {
                this.CloseButtonClick(this, new EventArgs());
            }
            if (this.m_AutoClose)
            {
                this.Hide();
                base.Close();
            }
        }

        private void CreateCloseButton()
        {
            if (this.m_CloseButtonNormal == null)
            {
                if (this.m_Style == eBallonStyle.Balloon)
                {
                    this.m_CloseButton = new ImageButton(this, new Rectangle(0, 0, 0x12, 0x12));
                    this.m_CloseButton.Normal = BarFunctions.LoadBitmap("BalloonImages.BalloonNormal.png");
                    this.m_CloseButton.Hover = BarFunctions.LoadBitmap("BalloonImages.BalloonHot.png");
                    this.m_CloseButton.Pressed = BarFunctions.LoadBitmap("BalloonImages.BalloonPress.png");
                }
                else
                {
                    this.m_CloseButton = new ImageButton(this, new Rectangle(0, 0, 13, 13));
                    this.m_CloseButton.Normal = BarFunctions.LoadBitmap("BalloonImages.AlertNormal.png");
                    this.m_CloseButton.Hover = BarFunctions.LoadBitmap("BalloonImages.AlertHot.png");
                    this.m_CloseButton.Pressed = BarFunctions.LoadBitmap("BalloonImages.AlertPress.png");
                }
            }
            else
            {
                this.m_CloseButton = new ImageButton(this, new Rectangle(0, 0, this.m_CloseButtonNormal.Width, this.m_CloseButtonNormal.Height));
                if (this.m_CloseButton.Normal != null)
                {
                    this.m_CloseButton.Normal.Dispose();
                    this.m_CloseButton.Normal = null;
                }
                this.m_CloseButton.Normal = this.m_CloseButtonNormal;
                if (this.m_CloseButton.Hover != null)
                {
                    this.m_CloseButton.Hover.Dispose();
                    this.m_CloseButton.Hover = null;
                }
                this.m_CloseButton.Hover = this.m_CloseButtonHot;
                if (this.m_CloseButton.Pressed != null)
                {
                    this.m_CloseButton.Pressed.Dispose();
                    this.m_CloseButton.Pressed = null;
                }
                this.m_CloseButton.Pressed = this.m_CloseButtonPressed;
            }
            this.m_CloseButton.Click += new EventHandler(this.CloseButtonClickInternal);
        }

        private void DestroyAutoCloseTimer()
        {
            if (this.m_Timer != null)
            {
                this.m_Timer.Enabled = false;
                this.m_Timer.Tick -= new EventHandler(this.AutoCloseTimeOutEllapsed);
                this.components.Remove(this.m_Timer);
                this.m_Timer.Dispose();
                this.m_Timer = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            this.DestroyAutoCloseTimer();
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            if (BarUtilities.DisposeItemImages && !base.DesignMode)
            {
                BarUtilities.DisposeImage(ref this.m_CaptionIcon);
                BarUtilities.DisposeImage(ref this.m_CaptionImage);
                BarUtilities.DisposeImage(ref this.m_CloseButtonHot);
                BarUtilities.DisposeImage(ref this.m_CloseButtonNormal);
                BarUtilities.DisposeImage(ref this.m_CloseButtonPressed);
            }
            base.Dispose(disposing);
        }

        private Rectangle GetAlertClientRect()
        {
            Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
            rectangle.Inflate(-4, -4);
            return rectangle;
        }

        private Rectangle GetAnimationRectangle()
        {
            Rectangle rectangle = new Rectangle(base.Location, base.Size);
            if (this.m_AlertAnimation == eAlertAnimation.BottomToTop)
            {
                rectangle.Y = rectangle.Bottom - 1;
                rectangle.Height = 1;
            }
            else if (this.m_AlertAnimation == eAlertAnimation.TopToBottom)
            {
                rectangle.Height = 1;
            }
            else if (this.m_AlertAnimation == eAlertAnimation.LeftToRight)
            {
                rectangle.Width = 2;
            }
            else if (this.m_AlertAnimation == eAlertAnimation.RightToLeft)
            {
                rectangle.X = rectangle.Right - 1;
                rectangle.Width = 1;
            }
            return rectangle;
        }

        private GraphicsPath GetBalloonPath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            Rectangle rectangle2 = rect;
            int width = this.m_CornerSize * 2;
            Matrix matrix = new Matrix();
            Point[] pointArray = new Point[3];
            int tipOffset = this.m_TipOffset;
            rectangle2.Size = new Size(rectangle2.Width - 1, rectangle2.Height - 1);
            bool flag = false;
            if (this.m_TipPosition == eTipPosition.Bottom)
            {
                flag = true;
                matrix.Translate((float) rectangle2.Width, (float) rectangle2.Height);
                matrix.Rotate(180f);
            }
            else if (((this.m_TipPosition == eTipPosition.Left) && (this.RightToLeft == RightToLeft.No)) || ((this.m_TipPosition == eTipPosition.Right) && (this.RightToLeft == RightToLeft.Yes)))
            {
                flag = true;
                rectangle2.Size = new Size(rectangle2.Height, rectangle2.Width);
                matrix.Translate(0f, (float) rectangle2.Width);
                matrix.Rotate(-90f);
            }
            else if (((this.m_TipPosition == eTipPosition.Right) && (this.RightToLeft == RightToLeft.No)) || ((this.m_TipPosition == eTipPosition.Left) && (this.RightToLeft == RightToLeft.Yes)))
            {
                rectangle2.Size = new Size(rectangle2.Height, rectangle2.Width);
                matrix.Translate((float) rectangle2.Height, 0f);
                matrix.Rotate(90f);
            }
            int num3 = ((rectangle2.Width - (this.m_CornerSize * 2)) / 2) + 1;
            int cornerSize = this.m_CornerSize;
            if (flag)
            {
                tipOffset = ((rectangle2.Width - (cornerSize * 2)) - this.m_TipOffset) + 1;
            }
            if (tipOffset < num3)
            {
                pointArray[0] = new Point(tipOffset + cornerSize, rectangle2.Y + this.m_TipLength);
                pointArray[1] = new Point(tipOffset + cornerSize, rectangle2.Y);
                pointArray[2] = new Point((tipOffset + this.m_TipLength) + cornerSize, rectangle2.Y + this.m_TipLength);
            }
            else if (tipOffset > num3)
            {
                pointArray[0] = new Point((tipOffset - this.m_TipLength) + cornerSize, rectangle2.Y + this.m_TipLength);
                pointArray[1] = new Point(tipOffset + cornerSize, rectangle2.Y);
                pointArray[2] = new Point(tipOffset + cornerSize, rectangle2.Y + this.m_TipLength);
            }
            else
            {
                pointArray[0] = new Point((tipOffset - this.m_TipLength) + cornerSize, rectangle2.Y + this.m_TipLength);
                pointArray[1] = new Point(tipOffset + cornerSize, rectangle2.Y);
                pointArray[2] = new Point((tipOffset + this.m_TipLength) + cornerSize, rectangle2.Y + this.m_TipLength);
            }
            path.AddArc(rectangle2.Left, rectangle2.Top + this.m_TipLength, width, width, 180f, 90f);
            path.AddLine(pointArray[0], pointArray[1]);
            path.AddLine(pointArray[1], pointArray[2]);
            path.AddArc(rectangle2.Width - width, rectangle2.Top + this.m_TipLength, width, width, -90f, 90f);
            path.AddArc(rectangle2.Width - width, rectangle2.Bottom - width, width, width, 0f, 90f);
            path.AddArc(rectangle2.Left, rectangle2.Bottom - width, width, width, 90f, 90f);
            path.CloseFigure();
            path.Transform(matrix);
            return path;
        }

        private Office2007ColorTable GetOffice2007ColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer == null) ? new Office2007ColorTable() : renderer.ColorTable);
        }

        public void Hide()
        {
            this.HideBalloon();
        }

        protected virtual void HideBalloon()
        {
            this.DestroyAutoCloseTimer();
            if (!this.ShouldAnimate())
            {
                base.Hide();
            }
            else
            {
                Rectangle rectStart = new Rectangle(base.Location, base.Size);
                Rectangle animationRectangle = this.GetAnimationRectangle();
                try
                {
                    this.m_AnimationInProgress = true;
                    BarFunctions.AnimateControl(this, false, this.m_AlertAnimationDuration, rectStart, animationRectangle);
                }
                finally
                {
                    this.m_AnimationInProgress = false;
                }
            }
        }

        private void InitializeComponent()
        {
            base.AccessibleRole = AccessibleRole.HelpBalloon;
            this.AutoScaleBaseSize = new Size(5, 13);
            base.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = SystemColors.Info;
            base.ClientSize = new Size(0xc0, 80);
            base.ControlBox = false;
            this.ForeColor = SystemColors.InfoText;
            base.FormBorderStyle = FormBorderStyle.None;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Balloon";
            base.ShowInTaskbar = false;
            base.SizeGripStyle = SizeGripStyle.Hide;
        }

        private void InternalTipPositionChanged(eTipPosition newValue)
        {
            if ((base.Controls.Count != 0) && (this.Style == eBallonStyle.Balloon))
            {
                if ((newValue == eTipPosition.Top) && (this.m_TipPosition == eTipPosition.Bottom))
                {
                    foreach (Control control in base.Controls)
                    {
                        control.Top += this.m_TipLength;
                    }
                }
                else if ((newValue == eTipPosition.Bottom) && (this.m_TipPosition == eTipPosition.Top))
                {
                    foreach (Control control2 in base.Controls)
                    {
                        control2.Top -= this.m_TipLength;
                    }
                }
            }
        }

        protected void OnAutoCloseTimeOutChanged()
        {
            if ((this.m_AutoCloseTimeOut <= 0) || base.DesignMode)
            {
                this.DestroyAutoCloseTimer();
            }
            else
            {
                this.m_Timer ??= new System.Windows.Forms.Timer(this.components);
                this.m_Timer.Enabled = false;
                this.m_Timer.Interval = this.m_AutoCloseTimeOut * 0x3e8;
                this.m_Timer.Tick += new EventHandler(this.AutoCloseTimeOutEllapsed);
                if (this.Visible)
                {
                    this.m_Timer.Enabled = true;
                    this.m_Timer.Start();
                }
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (!this.m_ShowCloseButton || !this.m_CloseButton.Bounds.Contains(base.PointToClient(Control.MousePosition)))
            {
                base.OnClick(e);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.OnMouseDown(e);
            }
            if (this.Focused)
            {
                base.Focus();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.OnMouseLeave(e);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.OnMouseMove(e);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.OnMouseUp(e);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
            TextRenderingHint textRenderingHint = e.Graphics.TextRenderingHint;
            if (this.m_AntiAlias)
            {
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                e.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
            if (this.m_Style == eBallonStyle.Balloon)
            {
                this.PaintBalloon(e.Graphics);
            }
            else
            {
                this.PaintAlert(e.Graphics);
            }
            e.Graphics.SmoothingMode = smoothingMode;
            e.Graphics.TextRenderingHint = textRenderingHint;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (!this.m_AnimationInProgress)
            {
                this.RecalcLayout();
            }
        }

        private void OnShowCloseButtonChanged()
        {
            if (!this.m_ShowCloseButton)
            {
                this.m_CloseButton = null;
            }
            else
            {
                this.CreateCloseButton();
                this.RecalcLayout();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!this.Visible)
            {
                if ((this.m_Timer != null) && this.m_Timer.Enabled)
                {
                    this.m_Timer.Stop();
                    this.m_Timer.Enabled = false;
                }
            }
            else if ((this.m_Timer != null) && !this.m_Timer.Enabled)
            {
                this.m_Timer.Enabled = true;
                this.m_Timer.Start();
            }
        }

        private unsafe void PaintAlert(Graphics g)
        {
            Rectangle alertClientRect = this.GetAlertClientRect();
            if (this.PaintBackground != null)
            {
                this.PaintBackground(this, new CustomPaintEventArgs(g, alertClientRect));
            }
            else
            {
                this.PaintBackgroundInternal(g);
                if (this.m_Style == eBallonStyle.Alert)
                {
                    Rectangle r = alertClientRect;
                    r.Height = Math.Max(this.m_CaptionImageRectangle.Bottom, this.m_CaptionRectangle.Bottom) - r.Top;
                    Rectangle* rectanglePtr1 = &r;
                    rectanglePtr1.Height++;
                    if ((r.Width > 0) && (r.Height > 0))
                    {
                        using (LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, this.BackColor, this.m_BackColor2, (float) this.m_BackColorGradientAngle))
                        {
                            Blend blend = new Blend(4);
                            blend.Positions = new float[] { 0f, 0.5f, 0.5f, 1f };
                            float[] numArray = new float[4];
                            numArray[1] = 1f;
                            numArray[2] = 1f;
                            blend.Factors = numArray;
                            brush.Blend = blend;
                            g.FillRectangle(brush, r);
                        }
                    }
                }
            }
            Rectangle displayRectangle = this.DisplayRectangle;
            if (this.m_Style == eBallonStyle.Office2007Alert)
            {
                DisplayHelp.DrawRectangle(g, this.m_BorderColor, displayRectangle);
            }
            else
            {
                Rectangle* rectanglePtr2 = &displayRectangle;
                rectanglePtr2.Width--;
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.Height--;
                using (Pen pen = new Pen(this.m_BorderColor1, 1f))
                {
                    g.DrawLine(pen, displayRectangle.X, displayRectangle.Y, displayRectangle.Right, displayRectangle.Y);
                    g.DrawLine(pen, displayRectangle.X, displayRectangle.Y, displayRectangle.X, displayRectangle.Bottom);
                    g.DrawLine(pen, (int) (displayRectangle.X + 4), (int) (displayRectangle.Bottom - 4), (int) (displayRectangle.Right - 4), (int) (displayRectangle.Bottom - 4));
                    g.DrawLine(pen, (int) (displayRectangle.Right - 4), (int) (displayRectangle.Y + 4), (int) (displayRectangle.Right - 4), (int) (displayRectangle.Bottom - 4));
                }
                using (Pen pen2 = new Pen(this.m_BorderColor2, 1f))
                {
                    g.DrawLine(pen2, (int) (displayRectangle.X + 1), (int) (displayRectangle.Y + 1), (int) (displayRectangle.Right - 1), (int) (displayRectangle.Y + 1));
                    g.DrawLine(pen2, (int) (displayRectangle.X + 1), (int) (displayRectangle.Y + 1), (int) (displayRectangle.X + 1), (int) (displayRectangle.Bottom - 1));
                    g.DrawLine(pen2, (int) (displayRectangle.X + 3), (int) (displayRectangle.Bottom - 3), (int) (displayRectangle.Right - 3), (int) (displayRectangle.Bottom - 3));
                    g.DrawLine(pen2, (int) (displayRectangle.Right - 3), (int) (displayRectangle.Y + 3), (int) (displayRectangle.Right - 3), (int) (displayRectangle.Bottom - 3));
                }
                using (Pen pen3 = new Pen(this.m_BorderColor3, 1f))
                {
                    g.DrawLine(pen3, (int) (displayRectangle.X + 2), (int) (displayRectangle.Y + 2), (int) (displayRectangle.Right - 2), (int) (displayRectangle.Y + 2));
                    g.DrawLine(pen3, (int) (displayRectangle.X + 2), (int) (displayRectangle.Y + 2), (int) (displayRectangle.X + 2), (int) (displayRectangle.Bottom - 2));
                    g.DrawLine(pen3, (int) (displayRectangle.X + 2), (int) (displayRectangle.Bottom - 2), (int) (displayRectangle.Right - 2), (int) (displayRectangle.Bottom - 2));
                    g.DrawLine(pen3, (int) (displayRectangle.Right - 2), (int) (displayRectangle.Y + 2), (int) (displayRectangle.Right - 2), (int) (displayRectangle.Bottom - 2));
                }
                using (Pen pen4 = new Pen(this.m_BorderColor4, 1f))
                {
                    g.DrawLine(pen4, (int) (displayRectangle.X + 3), (int) (displayRectangle.Y + 3), (int) (displayRectangle.Right - 3), (int) (displayRectangle.Y + 3));
                    g.DrawLine(pen4, (int) (displayRectangle.X + 3), (int) (displayRectangle.Y + 3), (int) (displayRectangle.X + 3), (int) (displayRectangle.Bottom - 3));
                    g.DrawLine(pen4, (int) (displayRectangle.X + 1), (int) (displayRectangle.Bottom - 1), (int) (displayRectangle.Right - 1), (int) (displayRectangle.Bottom - 1));
                    g.DrawLine(pen4, (int) (displayRectangle.Right - 1), (int) (displayRectangle.Y + 1), (int) (displayRectangle.Right - 1), (int) (displayRectangle.Bottom - 1));
                }
                using (Pen pen5 = new Pen(this.m_BorderColor5, 1f))
                {
                    g.DrawLine(pen5, (int) (displayRectangle.X + 4), (int) (displayRectangle.Y + 4), (int) (displayRectangle.Right - 4), (int) (displayRectangle.Y + 4));
                    g.DrawLine(pen5, (int) (displayRectangle.X + 4), (int) (displayRectangle.Y + 4), (int) (displayRectangle.X + 4), (int) (displayRectangle.Bottom - 4));
                    g.DrawLine(pen5, displayRectangle.X, displayRectangle.Bottom, displayRectangle.Right, displayRectangle.Bottom);
                    g.DrawLine(pen5, displayRectangle.Right, displayRectangle.Y, displayRectangle.Right, displayRectangle.Bottom);
                }
            }
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.Paint(g);
            }
            if (this.PaintCaptionImage != null)
            {
                this.PaintCaptionImage(this, new CustomPaintEventArgs(g, this.m_CaptionImageRectangle));
            }
            else
            {
                CompositeImage imageInternal = this.ImageInternal;
                if ((imageInternal != null) && !this.m_CaptionImageRectangle.IsEmpty)
                {
                    imageInternal.DrawImage(g, this.m_CaptionImageRectangle);
                }
            }
            if (this.PaintCaptionText != null)
            {
                this.PaintCaptionText(this, new CustomPaintEventArgs(g, this.m_CaptionRectangle));
            }
            else if ((this.m_CaptionText != "") && !this.m_CaptionRectangle.IsEmpty)
            {
                eTextFormat wordBreak = eTextFormat.WordBreak;
                if (this.m_CaptionAlignment == StringAlignment.Center)
                {
                    wordBreak |= eTextFormat.HorizontalCenter;
                }
                else if (this.m_CaptionAlignment == StringAlignment.Far)
                {
                    wordBreak |= eTextFormat.Right;
                }
                Font captionFont = this.m_CaptionFont;
                captionFont ??= this.Font;
                TextDrawing.DrawString(g, this.m_CaptionText, captionFont, this.m_CaptionColor, this.m_CaptionRectangle, wordBreak);
            }
            if (this.PaintText != null)
            {
                this.PaintText(this, new CustomPaintEventArgs(g, this.m_TextRectangle));
            }
            else if (this.Text != "")
            {
                eTextFormat wordBreak = eTextFormat.WordBreak;
                if (this.m_TextAlignment == StringAlignment.Center)
                {
                    wordBreak |= eTextFormat.HorizontalCenter;
                }
                else if (this.m_TextAlignment == StringAlignment.Far)
                {
                    wordBreak |= eTextFormat.Right;
                }
                if (this.m_TextLineAlignment == StringAlignment.Center)
                {
                    wordBreak |= eTextFormat.VerticalCenter;
                }
                else if (this.m_TextLineAlignment == StringAlignment.Far)
                {
                    wordBreak |= eTextFormat.Bottom;
                }
                TextDrawing.DrawString(g, this.Text, this.Font, this.ForeColor, this.m_TextRectangle, wordBreak);
            }
        }

        private void PaintBackgroundInternal(Graphics g)
        {
            Rectangle clientRectangle = base.ClientRectangle;
            if ((clientRectangle.Width != 0) && (clientRectangle.Height != 0))
            {
                if (this.m_BackColor2.IsEmpty)
                {
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillRectangle(brush, clientRectangle);
                    }
                }
                else
                {
                    using (LinearGradientBrush brush2 = BarFunctions.CreateLinearGradientBrush(clientRectangle, this.BackColor, this.m_BackColor2, (float) this.m_BackColorGradientAngle))
                    {
                        if (this.m_Style == eBallonStyle.Alert)
                        {
                            Blend blend = new Blend(4);
                            blend.Positions = new float[] { 0f, 0.25f, 0.4f, 0.5f, 0.5f, 0.85f, 0.85f, 1f };
                            blend.Factors = new float[] { 0f, 1f, 1f, 0f, 0f, 0f, 0f, 1f };
                            brush2.Blend = blend;
                        }
                        g.FillRectangle(brush2, clientRectangle);
                    }
                }
                if (this.BackgroundImage != null)
                {
                    BarFunctions.PaintBackgroundImage(g, clientRectangle, this.BackgroundImage, this.m_BackgroundImagePosition, this.m_BackgroundImageAlpha);
                }
            }
        }

        private void PaintBalloon(Graphics g)
        {
            Rectangle rect = new Rectangle(0, 0, base.Width, base.Height);
            GraphicsPath balloonPath = this.GetBalloonPath(rect);
            if (this.PaintBackground != null)
            {
                this.PaintBackground(this, new CustomPaintEventArgs(g, rect));
            }
            else
            {
                this.PaintBackgroundInternal(g);
            }
            using (Pen pen = new Pen(this.m_BorderColor, 1f))
            {
                pen.Alignment = PenAlignment.Inset;
                g.DrawPath(pen, balloonPath);
            }
            if (this.m_CloseButton != null)
            {
                this.m_CloseButton.Paint(g);
            }
            if (this.PaintCaptionImage != null)
            {
                this.PaintCaptionImage(this, new CustomPaintEventArgs(g, this.m_CaptionImageRectangle));
            }
            else
            {
                CompositeImage imageInternal = this.ImageInternal;
                if ((imageInternal != null) && !this.m_CaptionImageRectangle.IsEmpty)
                {
                    imageInternal.DrawImage(g, this.m_CaptionImageRectangle);
                }
            }
            if (this.PaintCaptionText != null)
            {
                this.PaintCaptionText(this, new CustomPaintEventArgs(g, this.m_CaptionRectangle));
            }
            else if ((this.m_CaptionText != "") && !this.m_CaptionRectangle.IsEmpty)
            {
                eTextFormat format = TextDrawing.TranslateHorizontal(this.m_CaptionAlignment) | eTextFormat.WordBreak;
                Font captionFont = this.m_CaptionFont;
                captionFont ??= this.Font;
                TextDrawing.DrawString(g, this.m_CaptionText, captionFont, this.m_CaptionColor, this.m_CaptionRectangle, format);
            }
            if (this.PaintText != null)
            {
                this.PaintText(this, new CustomPaintEventArgs(g, this.m_TextRectangle));
            }
            else if (this.Text != "")
            {
                eTextFormat format = (TextDrawing.TranslateHorizontal(this.m_TextAlignment) | TextDrawing.TranslateVertical(this.m_TextLineAlignment)) | eTextFormat.WordBreak;
                TextDrawing.DrawString(g, this.Text, this.Font, this.ForeColor, this.m_TextRectangle, format);
            }
        }

        public unsafe void RecalcLayout()
        {
            if ((this.DisplayRectangle.Width != 0) && (this.DisplayRectangle.Height != 0))
            {
                if (this.m_Style != eBallonStyle.Balloon)
                {
                    Rectangle alertClientRect = this.GetAlertClientRect();
                    Size empty = Size.Empty;
                    if (this.m_CaptionIcon != null)
                    {
                        empty = this.m_CaptionIcon.Size;
                    }
                    else if (this.m_CaptionImage != null)
                    {
                        empty = this.m_CaptionImage.Size;
                    }
                    this.m_CaptionRectangle = alertClientRect;
                    if (!empty.IsEmpty)
                    {
                        Rectangle* rectanglePtr13 = &this.m_CaptionRectangle;
                        rectanglePtr13.X += empty.Width + 8;
                        Rectangle* rectanglePtr14 = &this.m_CaptionRectangle;
                        rectanglePtr14.Width -= empty.Width + 8;
                    }
                    if (this.m_CloseButton != null)
                    {
                        this.m_CloseButton.Location = new Point((alertClientRect.Right - this.m_CloseButton.Bounds.Width) - 1, alertClientRect.Top);
                        Rectangle* rectanglePtr15 = &this.m_CaptionRectangle;
                        rectanglePtr15.Width -= (this.m_CloseButton.Size.Width + 4) + 1;
                    }
                    Font captionFont = this.m_CaptionFont;
                    captionFont ??= this.Font;
                    using (Graphics graphics2 = base.CreateGraphics())
                    {
                        eTextFormat wordBreak = eTextFormat.WordBreak;
                        if (this.m_CaptionAlignment == StringAlignment.Center)
                        {
                            wordBreak = eTextFormat.HorizontalCenter;
                        }
                        else if (this.m_CaptionAlignment == StringAlignment.Far)
                        {
                            wordBreak = eTextFormat.Right;
                        }
                        Size size4 = TextDrawing.MeasureString(graphics2, (this.m_CaptionText != "") ? this.m_CaptionText : " ", captionFont, this.m_CaptionRectangle.Width, wordBreak);
                        this.m_CaptionRectangle.Height = size4.Height;
                    }
                    if (empty.IsEmpty)
                    {
                        if ((this.m_CloseButton != null) && (this.m_CloseButton.Size.Height > this.m_CaptionRectangle.Height))
                        {
                            Rectangle* rectanglePtr18 = &this.m_CaptionRectangle;
                            rectanglePtr18.Y += (this.m_CloseButton.Size.Height - this.m_CaptionRectangle.Height) / 2;
                        }
                    }
                    else
                    {
                        this.m_CaptionImageRectangle = new Rectangle(alertClientRect.X + 4, alertClientRect.Y, empty.Width, empty.Height);
                        if (this.m_CaptionRectangle.Height > empty.Height)
                        {
                            Rectangle* rectanglePtr16 = &this.m_CaptionImageRectangle;
                            rectanglePtr16.Y += (this.m_CaptionRectangle.Height - empty.Height) / 2;
                        }
                        else if (empty.Height > this.m_CaptionRectangle.Height)
                        {
                            Rectangle* rectanglePtr17 = &this.m_CaptionRectangle;
                            rectanglePtr17.Y += (empty.Height + -this.m_CaptionRectangle.Height) / 2;
                        }
                    }
                    this.m_CaptionRectangle.Offset(0, 1);
                    this.m_CaptionImageRectangle.Offset(0, 1);
                    if (this.m_CloseButton != null)
                    {
                        this.m_CloseButton.Location = new Point(this.m_CloseButton.Location.X, this.m_CaptionRectangle.Y + ((this.m_CaptionRectangle.Height - this.m_CloseButton.Size.Height) / 2));
                    }
                    this.m_TextRectangle = (this.m_CaptionRectangle.Bottom <= this.m_CaptionImageRectangle.Bottom) ? new Rectangle(alertClientRect.X, this.m_CaptionImageRectangle.Bottom + 4, alertClientRect.Width, alertClientRect.Bottom - (this.m_CaptionImageRectangle.Bottom + 4)) : new Rectangle(alertClientRect.X, this.m_CaptionRectangle.Bottom + 4, alertClientRect.Width, alertClientRect.Bottom - (this.m_CaptionRectangle.Bottom + 4));
                    base.Region = new Region(this.DisplayRectangle);
                }
                else
                {
                    Rectangle rectangle = new Rectangle(this.m_CornerSize / 2, this.m_CornerSize / 2, base.Width - this.m_CornerSize, base.Height - this.m_CornerSize);
                    if (this.m_TipPosition == eTipPosition.Bottom)
                    {
                        Rectangle* rectanglePtr1 = &rectangle;
                        rectanglePtr1.Height -= this.m_TipLength;
                    }
                    else if (this.m_TipPosition == eTipPosition.Left)
                    {
                        Rectangle* rectanglePtr2 = &rectangle;
                        rectanglePtr2.X += this.m_TipLength;
                        Rectangle* rectanglePtr3 = &rectangle;
                        rectanglePtr3.Width -= this.m_TipLength;
                    }
                    else if (this.m_TipPosition == eTipPosition.Right)
                    {
                        Rectangle* rectanglePtr4 = &rectangle;
                        rectanglePtr4.Width -= this.m_TipLength;
                    }
                    else
                    {
                        Rectangle* rectanglePtr5 = &rectangle;
                        rectanglePtr5.Y += this.m_TipLength;
                        Rectangle* rectanglePtr6 = &rectangle;
                        rectanglePtr6.Height -= this.m_TipLength;
                    }
                    Size empty = Size.Empty;
                    if (this.m_CaptionIcon != null)
                    {
                        empty = this.m_CaptionIcon.Size;
                    }
                    else if (this.m_CaptionImage != null)
                    {
                        empty = this.m_CaptionImage.Size;
                    }
                    this.m_CaptionRectangle = rectangle;
                    if (!empty.IsEmpty)
                    {
                        Rectangle* rectanglePtr7 = &this.m_CaptionRectangle;
                        rectanglePtr7.X += empty.Width + 4;
                        Rectangle* rectanglePtr8 = &this.m_CaptionRectangle;
                        rectanglePtr8.Width -= empty.Width + 4;
                    }
                    if (this.m_CloseButton != null)
                    {
                        this.m_CloseButton.Location = new Point(rectangle.Right - this.m_CloseButton.Bounds.Width, rectangle.Top);
                        Rectangle* rectanglePtr9 = &this.m_CaptionRectangle;
                        rectanglePtr9.Width -= this.m_CloseButton.Size.Width + 4;
                    }
                    Font captionFont = this.m_CaptionFont;
                    captionFont ??= this.Font;
                    using (Graphics graphics = base.CreateGraphics())
                    {
                        eTextFormat wordBreak = eTextFormat.WordBreak;
                        if (this.m_CaptionAlignment == StringAlignment.Center)
                        {
                            wordBreak = eTextFormat.HorizontalCenter;
                        }
                        else if (this.m_CaptionAlignment == StringAlignment.Far)
                        {
                            wordBreak = eTextFormat.Right;
                        }
                        Size size2 = TextDrawing.MeasureString(graphics, (this.m_CaptionText != "") ? this.m_CaptionText : " ", captionFont, this.m_CaptionRectangle.Width, wordBreak);
                        this.m_CaptionRectangle.Height = size2.Height;
                    }
                    if (empty.IsEmpty)
                    {
                        if ((this.m_CloseButton != null) && (this.m_CloseButton.Size.Height > this.m_CaptionRectangle.Height))
                        {
                            Rectangle* rectanglePtr12 = &this.m_CaptionRectangle;
                            rectanglePtr12.Y += (this.m_CloseButton.Size.Height - this.m_CaptionRectangle.Height) / 2;
                        }
                    }
                    else
                    {
                        this.m_CaptionImageRectangle = new Rectangle(rectangle.X, rectangle.Y, empty.Width, empty.Height);
                        if (this.m_CaptionRectangle.Height > empty.Height)
                        {
                            Rectangle* rectanglePtr10 = &this.m_CaptionImageRectangle;
                            rectanglePtr10.Y += (this.m_CaptionRectangle.Height - empty.Height) / 2;
                        }
                        else if (empty.Height > this.m_CaptionRectangle.Height)
                        {
                            Rectangle* rectanglePtr11 = &this.m_CaptionRectangle;
                            rectanglePtr11.Y += (empty.Height - this.m_CaptionRectangle.Height) / 2;
                        }
                    }
                    this.m_TextRectangle = (this.m_CaptionRectangle.Bottom <= this.m_CaptionImageRectangle.Bottom) ? new Rectangle(rectangle.X, this.m_CaptionImageRectangle.Bottom + 1, rectangle.Width, rectangle.Bottom - (this.m_CaptionImageRectangle.Bottom + 1)) : new Rectangle(rectangle.X, this.m_CaptionRectangle.Bottom + 1, rectangle.Width, rectangle.Bottom - (this.m_CaptionRectangle.Bottom + 1));
                    GraphicsPath balloonPath = this.GetBalloonPath(this.DisplayRectangle);
                    GraphicsPath path = (GraphicsPath) balloonPath.Clone();
                    path.Widen(Pens.Black);
                    Region region = new Region(path);
                    region.Union(balloonPath);
                    base.Region = region;
                    balloonPath.Dispose();
                    path.Dispose();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackColor2()
        {
            this.m_BackColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBorderColor()
        {
            this.m_BorderColor = SystemColors.InfoText;
        }

        private bool ShouldAnimate() => 
            (this.m_Style != eBallonStyle.Balloon) && ((this.m_AlertAnimation != eAlertAnimation.None) && !base.DesignMode);

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2() => 
            !this.m_BackColor2.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBorderColor() => 
            this.m_BorderColor != SystemColors.InfoText;

        public void Show()
        {
            this.Show(true);
        }

        public void Show(bool balloonFocus)
        {
            Rectangle rectEnd = new Rectangle(base.Location, base.Size);
            Rectangle animationRectangle = this.GetAnimationRectangle();
            if (!balloonFocus)
            {
                if (!base.TopMost)
                {
                    NativeFunctions.SetWindowPos(base.Handle, new IntPtr(0), 0, 0, 0, 0, 0x53);
                }
                else
                {
                    base.TopMost = false;
                    NativeFunctions.SetWindowPos(base.Handle, new IntPtr(0), 0, 0, 0, 0, 0x53);
                    base.TopMost = true;
                }
            }
            if (!this.ShouldAnimate())
            {
                base.Show();
            }
            else
            {
                try
                {
                    this.m_AnimationInProgress = true;
                    BarFunctions.AnimateControl(this, true, this.m_AlertAnimationDuration, animationRectangle, rectEnd);
                }
                finally
                {
                    this.m_AnimationInProgress = false;
                }
            }
        }

        public void Show(Control referenceControl)
        {
            this.Show(referenceControl, true);
        }

        public void Show(BaseItem item, bool balloonFocus)
        {
            if ((item == null) || (item.ContainerControl == null))
            {
                this.Show();
            }
            else
            {
                Point location = ((Control) item.ContainerControl).PointToScreen(item.DisplayRectangle.Location);
                this.Show(new Rectangle(location, item.DisplayRectangle.Size), balloonFocus);
            }
        }

        public void Show(Rectangle referenceScreenRect, bool balloonFocus)
        {
            if (referenceScreenRect.IsEmpty)
            {
                this.Show();
            }
            else
            {
                int num = this.m_TipLength + (this.m_CornerSize * 3);
                int num2 = (this.m_TipLength / 2) + (this.m_CornerSize * 3);
                Point empty = Point.Empty;
                ScreenInformation information = BarFunctions.ScreenFromPoint(referenceScreenRect.Location);
                if (((referenceScreenRect.X + (referenceScreenRect.Width / 2)) + base.Width) <= information.WorkingArea.Right)
                {
                    empty.X = (referenceScreenRect.X + (referenceScreenRect.Width / 2)) - num;
                }
                else
                {
                    empty.X = ((referenceScreenRect.X + (referenceScreenRect.Width / 2)) - base.Width) + num;
                    num2 = base.Width - num;
                }
                if (((referenceScreenRect.Y + referenceScreenRect.Height) + base.Height) > information.WorkingArea.Bottom)
                {
                    empty.Y = referenceScreenRect.Y - base.Height;
                    this.InternalTipPositionChanged(eTipPosition.Bottom);
                    this.TipPosition = eTipPosition.Bottom;
                }
                else
                {
                    empty.Y = referenceScreenRect.Y + referenceScreenRect.Height;
                    this.InternalTipPositionChanged(eTipPosition.Top);
                    this.TipPosition = eTipPosition.Top;
                }
                this.TipOffset = num2;
                base.Location = empty;
                this.Show(balloonFocus);
            }
        }

        public void Show(Control referenceControl, bool balloonFocus)
        {
            if (referenceControl == null)
            {
                this.Show();
            }
            else
            {
                Point empty = Point.Empty;
                empty = (referenceControl.Parent == null) ? referenceControl.Location : referenceControl.Parent.PointToScreen(referenceControl.Location);
                this.Show(new Rectangle(empty, referenceControl.Size), balloonFocus);
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x21)
            {
                m.Result = new IntPtr(3);
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        [DefaultValue(true), Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(true), Category("Appearance")]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                this.m_AntiAlias = value;
                base.Invalidate();
            }
        }

        [DefaultValue(180), Category("Appearance"), Description("Indicates minimum balloon width when auto sizing balloon.")]
        public int MinimumBalloonWidth
        {
            get => 
                this._MinimumBalloonWidth;
            set => 
                this._MinimumBalloonWidth = value;
        }

        [Category("Style"), Description("Indicates the target gradient background color."), Browsable(true)]
        public Color BackColor2
        {
            get => 
                this.m_BackColor2;
            set
            {
                this.m_BackColor2 = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [Browsable(true), Description("Indicates gradient fill angle."), Category("Style"), DefaultValue(90)]
        public int BackColorGradientAngle
        {
            get => 
                this.m_BackColorGradientAngle;
            set
            {
                if (value != this.m_BackColorGradientAngle)
                {
                    this.m_BackColorGradientAngle = value;
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Browsable(true), DefaultValue(0xff), DevCoBrowsable(true), Category("Appearance"), Description("Specifies the transparency of background image.")]
        public int BackgroundImageAlpha
        {
            get => 
                this.m_BackgroundImageAlpha;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                else if (value > 0xff)
                {
                    value = 0xff;
                }
                if (this.m_BackgroundImageAlpha != value)
                {
                    this.m_BackgroundImageAlpha = value;
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [DefaultValue(0), Description("Specifies background image position when container is larger than image."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public eBackgroundImagePosition BackgroundImagePosition
        {
            get => 
                this.m_BackgroundImagePosition;
            set
            {
                if (this.m_BackgroundImagePosition != value)
                {
                    this.m_BackgroundImagePosition = value;
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Browsable(true), Description("Indicates border color."), Category("Style")]
        public Color BorderColor
        {
            get => 
                this.m_BorderColor;
            set
            {
                this.m_BorderColor = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [Description("Specifies balloon style."), DevCoBrowsable(true), Category("Style"), Browsable(true), DefaultValue(0)]
        public eBallonStyle Style
        {
            get => 
                this.m_Style;
            set
            {
                this.m_Style = value;
                if (this.m_Style == eBallonStyle.Alert)
                {
                    this.BackColor = Color.FromArgb(0xcf, 0xdd, 0xf4);
                    this.BackColor2 = Color.White;
                    this.ForeColor = Color.FromArgb(0x66, 0x72, 0xc4);
                    this.m_TextAlignment = StringAlignment.Center;
                }
                else if (this.m_Style != eBallonStyle.Office2007Alert)
                {
                    this.m_TextAlignment = StringAlignment.Near;
                    this.m_BorderColor = SystemColors.InfoText;
                }
                else
                {
                    Office2007ColorTable table = this.GetOffice2007ColorTable();
                    ColorScheme legacyColors = table.LegacyColors;
                    if (table.SuperTooltip.BackgroundColors.IsEmpty)
                    {
                        this.BackColor = legacyColors.PanelBackground;
                        this.BackColor2 = legacyColors.PanelBackground2;
                        this.ForeColor = legacyColors.PanelText;
                    }
                    else
                    {
                        this.BackColor = table.SuperTooltip.BackgroundColors.Start;
                        this.BackColor2 = table.SuperTooltip.BackgroundColors.End;
                        this.ForeColor = table.SuperTooltip.TextColor;
                    }
                    this.m_BorderColor = legacyColors.PanelBorder;
                    this.m_TextAlignment = StringAlignment.Near;
                }
                if (this.m_ShowCloseButton)
                {
                    this.CreateCloseButton();
                }
                this.RecalcLayout();
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [Category("Behavior"), Browsable(true), DefaultValue(true), Description("Indicates whether the Close button is displayed.")]
        public bool ShowCloseButton
        {
            get => 
                this.m_ShowCloseButton;
            set
            {
                if (value != this.m_ShowCloseButton)
                {
                    this.m_ShowCloseButton = value;
                    this.OnShowCloseButtonChanged();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Browsable(true), DefaultValue(1), Description("Gets or sets the animation type used to display Alert type balloon."), Category("Behavior")]
        public eAlertAnimation AlertAnimation
        {
            get => 
                this.m_AlertAnimation;
            set => 
                this.m_AlertAnimation = value;
        }

        [DefaultValue(200), Browsable(true), Category("Behavior"), Description("Gets or sets the total time in milliseconds alert animation takes.")]
        public int AlertAnimationDuration
        {
            get => 
                this.m_AlertAnimationDuration;
            set => 
                this.m_AlertAnimationDuration = value;
        }

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Indicates whether balloon will close automatically when user click the close button.")]
        public bool AutoClose
        {
            get => 
                this.m_AutoClose;
            set => 
                this.m_AutoClose = value;
        }

        [Browsable(true), Category("Behavior"), DefaultValue(0), Description("Indicates time period in seconds after balloon closes automatically.")]
        public int AutoCloseTimeOut
        {
            get => 
                this.m_AutoCloseTimeOut;
            set
            {
                this.m_AutoCloseTimeOut = value;
                this.OnAutoCloseTimeOutChanged();
            }
        }

        [Browsable(true), Description("Indicates custom image for Close Button."), Category("Appearance")]
        public Image CloseButtonNormal
        {
            get => 
                this.m_CloseButtonNormal;
            set
            {
                if (!ReferenceEquals(this.m_CloseButtonNormal, value))
                {
                    this.m_CloseButtonNormal = value;
                    this.OnShowCloseButtonChanged();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [DefaultValue((string) null), Browsable(true), Description("Indicates custom image for Close Button when mouse is over the button."), Category("Appearance")]
        public Image CloseButtonHot
        {
            get => 
                this.m_CloseButtonHot;
            set
            {
                if (!ReferenceEquals(this.m_CloseButtonHot, value))
                {
                    this.m_CloseButtonHot = value;
                    this.OnShowCloseButtonChanged();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Category("Appearance"), Browsable(true), DefaultValue((string) null), Description("Indicates custom image for Close Button when button is pressed.")]
        public Image CloseButtonPressed
        {
            get => 
                this.m_CloseButtonPressed;
            set
            {
                if (!ReferenceEquals(this.m_CloseButtonPressed, value))
                {
                    this.m_CloseButtonPressed = value;
                    this.OnShowCloseButtonChanged();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [DefaultValue((string) null), Description("Indicates Caption image."), Category("Appearance"), Browsable(true)]
        public Image CaptionImage
        {
            get => 
                this.m_CaptionImage;
            set
            {
                if (!ReferenceEquals(this.m_CaptionImage, value))
                {
                    this.m_CaptionImage = value;
                    this.RecalcLayout();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Description("Indicates Caption icon. Icon is used to provide support for alpha-blended images in caption."), DefaultValue((string) null), Browsable(true), Category("Appearance")]
        public Icon CaptionIcon
        {
            get => 
                this.m_CaptionIcon;
            set
            {
                if (!ReferenceEquals(this.m_CaptionIcon, value))
                {
                    this.m_CaptionIcon = value;
                    this.RecalcLayout();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        private CompositeImage ImageInternal =>
            (this.m_CaptionIcon == null) ? ((this.m_CaptionImage == null) ? null : new CompositeImage(this.m_CaptionImage, false)) : new CompositeImage(this.m_CaptionIcon, false);

        [Browsable(true), Description("Indicates Caption font."), Category("Appearance")]
        public Font CaptionFont
        {
            get => 
                this.m_CaptionFont;
            set
            {
                if (!ReferenceEquals(this.m_CaptionFont, value))
                {
                    this.m_CaptionFont = value;
                    this.RecalcLayout();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Description("Indicates text displayed in caption."), Category("Appearance"), DefaultValue(""), Browsable(true), Localizable(true)]
        public string CaptionText
        {
            get => 
                this.m_CaptionText;
            set
            {
                if (this.m_CaptionText != value)
                {
                    this.m_CaptionText = value;
                    this.RecalcLayout();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Category("Appearance"), Browsable(true), Description("Indicates color of caption text")]
        public Color CaptionColor
        {
            get => 
                this.m_CaptionColor;
            set
            {
                if (this.m_CaptionColor != value)
                {
                    this.m_CaptionColor = value;
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Description("Indicates position of the balloon tip."), DefaultValue(0), Category("Appearance"), Browsable(true)]
        public eTipPosition TipPosition
        {
            get => 
                this.m_TipPosition;
            set
            {
                if (this.m_TipPosition != value)
                {
                    this.m_TipPosition = value;
                    this.RecalcLayout();
                    if (this.TipPositionChanged != null)
                    {
                        this.TipPositionChanged(this, new EventArgs());
                    }
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [DefaultValue(0x20), Category("Appearance"), Browsable(true), Description("Indicates tip distance from the edge of the balloon.")]
        public int TipOffset
        {
            get => 
                this.m_TipOffset;
            set
            {
                if (this.m_TipOffset != value)
                {
                    if (value < this.m_CornerSize)
                    {
                        value = this.m_CornerSize + 1;
                    }
                    else if (((this.m_TipPosition == eTipPosition.Top) || (this.m_TipPosition == eTipPosition.Bottom)) && (value > ((base.Width - this.m_CornerSize) - this.m_TipLength)))
                    {
                        value = (base.Width - this.m_CornerSize) - this.m_TipLength;
                    }
                    else if (((this.m_TipPosition == eTipPosition.Left) || (this.m_TipPosition == eTipPosition.Right)) && (value > ((base.Height - this.m_CornerSize) - this.m_TipLength)))
                    {
                        value = (base.Height - this.m_CornerSize) - this.m_TipLength;
                    }
                    this.m_TipOffset = value;
                    this.RecalcLayout();
                    if (base.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Category("Appearance"), Description("Returns tip length"), Browsable(false)]
        public int TipLength =>
            this.m_TipLength;

        [DevCoBrowsable(true)]
        public bool Visible
        {
            get => 
                base.Visible;
            set
            {
                if (value)
                {
                    this.Show();
                }
                else
                {
                    this.Hide();
                }
            }
        }

        private class ImageButton
        {
            private Rectangle m_Bounds = Rectangle.Empty;
            private Control m_Parent;
            private bool m_MouseOver;
            private bool m_MouseDown;
            public Image Normal;
            public Image Hover;
            public Image Pressed;
            private EventHandler Click;

            public event EventHandler Click
            {
                add
                {
                    EventHandler click = this.Click;
                    while (true)
                    {
                        EventHandler comparand = click;
                        EventHandler handler3 = comparand + value;
                        click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                        if (ReferenceEquals(click, comparand))
                        {
                            return;
                        }
                    }
                }
                remove
                {
                    EventHandler click = this.Click;
                    while (true)
                    {
                        EventHandler comparand = click;
                        EventHandler handler3 = comparand - value;
                        click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                        if (ReferenceEquals(click, comparand))
                        {
                            return;
                        }
                    }
                }
            }

            public ImageButton(Control parent, Rectangle bounds)
            {
                this.m_Parent = parent;
                this.m_Bounds = bounds;
            }

            public virtual void OnMouseDown(MouseEventArgs e)
            {
                if (this.m_Bounds.Contains(e.X, e.Y) && !this.m_MouseDown)
                {
                    this.m_MouseDown = true;
                    if (this.m_Parent != null)
                    {
                        this.m_Parent.Invalidate(this.m_Bounds);
                    }
                }
            }

            public virtual void OnMouseLeave(EventArgs e)
            {
                if (this.m_MouseOver && !this.m_MouseDown)
                {
                    this.m_MouseOver = false;
                    if (this.m_Parent != null)
                    {
                        this.m_Parent.Invalidate(this.m_Bounds);
                    }
                }
            }

            public virtual void OnMouseMove(MouseEventArgs e)
            {
                if (!this.m_MouseDown)
                {
                    if (!this.m_Bounds.Contains(e.X, e.Y))
                    {
                        if (this.m_MouseOver)
                        {
                            this.m_MouseOver = false;
                            if (this.m_Parent != null)
                            {
                                this.m_Parent.Invalidate(this.m_Bounds);
                            }
                        }
                    }
                    else if (!this.m_MouseOver)
                    {
                        this.m_MouseOver = true;
                        if (this.m_Parent != null)
                        {
                            this.m_Parent.Invalidate(this.m_Bounds);
                        }
                    }
                }
            }

            public virtual void OnMouseUp(MouseEventArgs e)
            {
                if (!this.m_Bounds.Contains(e.X, e.Y) || !this.m_MouseDown)
                {
                    if (this.m_MouseOver || this.m_MouseDown)
                    {
                        this.m_MouseDown = false;
                        this.m_MouseOver = false;
                        if (this.m_Parent != null)
                        {
                            this.m_Parent.Invalidate(this.m_Bounds);
                        }
                    }
                }
                else
                {
                    this.m_MouseDown = false;
                    if (this.m_Parent != null)
                    {
                        this.m_Parent.Invalidate(this.m_Bounds);
                    }
                    if (this.Click != null)
                    {
                        this.Click(this, new EventArgs());
                    }
                }
            }

            public virtual void Paint(Graphics g)
            {
                if (this.m_MouseDown)
                {
                    if (this.Pressed != null)
                    {
                        g.DrawImage(this.Pressed, this.m_Bounds);
                    }
                }
                else if (!this.m_MouseOver)
                {
                    if (this.Normal != null)
                    {
                        g.DrawImage(this.Normal, this.m_Bounds);
                    }
                }
                else if (this.Hover != null)
                {
                    g.DrawImage(this.Hover, this.m_Bounds);
                }
            }

            public bool MouseDown =>
                this.m_MouseDown;

            public bool MouseOver =>
                this.m_MouseOver;

            public Rectangle Bounds
            {
                get => 
                    this.m_Bounds;
                set => 
                    this.m_Bounds = value;
            }

            public Point Location
            {
                get => 
                    this.m_Bounds.Location;
                set => 
                    this.m_Bounds.Location = value;
            }

            public System.Drawing.Size Size
            {
                get => 
                    this.m_Bounds.Size;
                set => 
                    this.m_Bounds.Size = value;
            }
        }
    }
}

