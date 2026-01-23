namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class PanelX : UserControl
    {
        private VScrollBarAdv _VScrollBar = new VScrollBarAdv();
        private HScrollBarAdv _HScrollBar;
        private Control _Thumb;
        private bool _VScrollBarVisible;
        private bool _HScrollBarVisible;
        private bool _ThumbVisible;
        private Point _AutoScrollPosition = Point.Empty;
        private bool _AutoScroll;
        private Size _AutoScrollMinSize = Size.Empty;
        private eDotNetBarStyle m_ColorSchemeStyle = eDotNetBarStyle.Office2003;
        private eOffice2007ColorScheme FOffice2007ColorTable;
        private Bitmap m_ThemeCachedBitmap;
        protected Color FColor1;
        protected Color FColor2;
        protected Color FColor3;
        protected Color FColor4;
        private bool FFastScrolling;
        private bool FDefaultPaint;

        public PanelX()
        {
            this._VScrollBar.Width = SystemInformation.VerticalScrollBarWidth;
            this._VScrollBar.Cursor = Cursors.Default;
            base.Controls.Add(this._VScrollBar);
            this._VScrollBar.Scroll += new ScrollEventHandler(this.VScrollBarScroll);
            this._VScrollBar.CreateControl();
            this._HScrollBar = new HScrollBarAdv();
            this._HScrollBar.Height = SystemInformation.HorizontalScrollBarHeight;
            this._HScrollBar.Cursor = Cursors.Default;
            base.Controls.Add(this._HScrollBar);
            this._HScrollBar.Scroll += new ScrollEventHandler(this.HScrollBarScroll);
            this._HScrollBar.CreateControl();
            this._Thumb = new Control();
            base.Controls.Add(this._Thumb);
            this._Thumb.CreateControl();
            this.ColorSchemeStyle = eDotNetBarStyle.Office2003;
            this.Office2007ColorTable = eOffice2007ColorScheme.Blue;
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        }

        private Bitmap CloneBitmap(Image source)
        {
            Bitmap image = new Bitmap(source.Width, source.Height);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.DrawImageUnscaled(source, 0, 0);
            }
            return image;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.DisposeThemeCachedBitmap();
            }
            base.Dispose(disposing);
        }

        private void DisposeThemeCachedBitmap()
        {
            if (this.m_ThemeCachedBitmap != null)
            {
                this.m_ThemeCachedBitmap.Dispose();
                this.m_ThemeCachedBitmap = null;
            }
        }

        public void DoMouseWheel(MouseEventArgs e)
        {
            if (this.VScrollBarVisible)
            {
                int newValue = this._VScrollBar.Value + (this._VScrollBar.SmallChange * ((e.Delta < 0) ? 1 : -1));
                if (newValue < this._VScrollBar.Minimum)
                {
                    newValue = this._VScrollBar.Minimum;
                }
                if (newValue > ((this._VScrollBar.Maximum - this._VScrollBar.LargeChange) + 1))
                {
                    newValue = (this._VScrollBar.Maximum - this._VScrollBar.LargeChange) + 1;
                }
                this._VScrollBar.DoScroll(newValue, (e.Delta < 0) ? ScrollEventType.SmallIncrement : ScrollEventType.SmallDecrement);
            }
        }

        private Bitmap GetBitmap(string resource)
        {
            Bitmap bitmap3;
            using (Stream stream = typeof(PanelX).Assembly.GetManifestResourceStream("FastReport.DevComponents.DotNetBar." + resource))
            {
                using (Bitmap bitmap = new Bitmap(stream))
                {
                    bitmap3 = this.CloneBitmap(bitmap);
                }
            }
            return bitmap3;
        }

        private void HScrollBarScroll(object sender, ScrollEventArgs e)
        {
            if (this._AutoScrollPosition.X != -e.NewValue)
            {
                int xAmount = -e.NewValue - this._AutoScrollPosition.X;
                this._AutoScrollPosition.X = -e.NewValue;
                this.OnScroll(e);
                if (this.FastScrolling)
                {
                    this.ScrollWindow(xAmount, 0);
                }
                else
                {
                    base.Invalidate();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((base.ClientRectangle.Width != 0) && (base.ClientRectangle.Height != 0))
            {
                if (this.DefaultPaint)
                {
                    base.OnPaint(e);
                }
                else if (!this.FastScrolling)
                {
                    this.PaintThemed(e);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(this.FColor1))
                    {
                        e.Graphics.FillRectangle(brush, base.ClientRectangle);
                    }
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.UpdateScrollBars();
            this.AutoScrollPosition = this.AutoScrollPosition;
        }

        private void PaintThemed(PaintEventArgs e)
        {
            if ((this.m_ThemeCachedBitmap == null) || (this.m_ThemeCachedBitmap.Size != base.ClientRectangle.Size))
            {
                this.DisposeThemeCachedBitmap();
                this.m_ThemeCachedBitmap = new Bitmap(base.ClientRectangle.Width, base.ClientRectangle.Height, e.Graphics);
                using (Graphics graphics = Graphics.FromImage(this.m_ThemeCachedBitmap))
                {
                    if ((this.ColorSchemeStyle != eDotNetBarStyle.Office2007) && (this.ColorSchemeStyle != eDotNetBarStyle.Office2010))
                    {
                        using (SolidBrush brush3 = new SolidBrush(this.FColor1))
                        {
                            graphics.FillRectangle(brush3, base.ClientRectangle);
                        }
                    }
                    else
                    {
                        Rectangle rect = new Rectangle(0, 0x9d, base.ClientRectangle.Width, base.ClientRectangle.Height - 0x9d);
                        if ((rect.Width > 0) && (rect.Height > 0))
                        {
                            using (LinearGradientBrush brush = new LinearGradientBrush(rect, this.FColor3, this.FColor4, 90f))
                            {
                                graphics.FillRectangle(brush, rect);
                            }
                        }
                        rect = new Rectangle(0, 0, base.ClientRectangle.Width, 0x9e);
                        if ((rect.Width > 0) && (rect.Height > 0))
                        {
                            using (LinearGradientBrush brush2 = new LinearGradientBrush(rect, this.FColor1, this.FColor2, 90f))
                            {
                                graphics.FillRectangle(brush2, rect);
                            }
                        }
                        string resource = "";
                        switch (this.Office2007ColorTable)
                        {
                            case eOffice2007ColorScheme.Blue:
                                resource = "blue_background.png";
                                break;

                            case eOffice2007ColorScheme.Black:
                                resource = "black_background.png";
                                break;

                            default:
                                break;
                        }
                        if (resource != "")
                        {
                            using (Bitmap bitmap = this.GetBitmap(resource))
                            {
                                graphics.DrawImageUnscaled(bitmap, 0, 0);
                            }
                        }
                    }
                }
            }
            e.Graphics.DrawImage(this.m_ThemeCachedBitmap, 0, 0, this.m_ThemeCachedBitmap.Width, this.m_ThemeCachedBitmap.Height);
        }

        private void RepositionScrollBars()
        {
            Rectangle clientRectangle = base.ClientRectangle;
            if (this.HScrollBarVisible)
            {
                int width = clientRectangle.Width;
                if (this.VScrollBarVisible)
                {
                    width -= this._VScrollBar.Width - 1;
                }
                this._HScrollBar.Bounds = new Rectangle(clientRectangle.X, (clientRectangle.Bottom - this._HScrollBar.Height) + 1, width, this._HScrollBar.Height);
            }
            if (this.VScrollBarVisible)
            {
                int height = clientRectangle.Height;
                if (this.HScrollBarVisible)
                {
                    height -= this._HScrollBar.Height - 1;
                }
                this._VScrollBar.Bounds = new Rectangle((clientRectangle.Right - this._VScrollBar.Width) + 1, clientRectangle.Y, this._VScrollBar.Width, height);
            }
            if (!this.VScrollBarVisible || !this.HScrollBarVisible)
            {
                this.ThumbVisible = false;
            }
            else
            {
                this.ThumbVisible = true;
                this._Thumb.Bounds = new Rectangle(this._HScrollBar.Bounds.Right, this._VScrollBar.Bounds.Bottom, this._VScrollBar.Width, this._HScrollBar.Height);
            }
        }

        private void ScrollWindow(int xAmount, int yAmount)
        {
            Rectangle clientRectangle = base.ClientRectangle;
            RECT rectClip = RECT.FromXYWH(clientRectangle.X, clientRectangle.Y, clientRectangle.Width, clientRectangle.Height);
            RECT prcUpdate = RECT.FromXYWH(clientRectangle.X, clientRectangle.Y, clientRectangle.Width, clientRectangle.Height);
            ScrollWindowEx(base.Handle, xAmount, yAmount, IntPtr.Zero, ref rectClip, IntPtr.Zero, ref prcUpdate, 6);
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto)]
        private static extern int ScrollWindowEx(IntPtr hWnd, int nXAmount, int nYAmount, IntPtr rectScrollRegion, ref RECT rectClip, IntPtr hrgnUpdate, ref RECT prcUpdate, int flags);
        private void UpdateColors()
        {
            this.DisposeThemeCachedBitmap();
            this.FColor1 = SystemColors.AppWorkspace;
            this.FColor2 = this.FColor1;
            switch (this.ColorSchemeStyle)
            {
                case eDotNetBarStyle.Office2003:
                    this.FColor1 = Color.FromArgb(0x90, 0x9a, 0xae);
                    this.FColor2 = this.FColor1;
                    break;

                case eDotNetBarStyle.Office2007:
                case eDotNetBarStyle.Office2010:
                    switch (this.Office2007ColorTable)
                    {
                        case eOffice2007ColorScheme.Blue:
                            this.FColor1 = Color.FromArgb(0xa4, 0xc2, 0xea);
                            this.FColor2 = Color.FromArgb(0x88, 170, 0xd6);
                            this.FColor3 = this.FColor2;
                            this.FColor4 = Color.FromArgb(0x57, 0x7f, 0xb1);
                            break;

                        case eOffice2007ColorScheme.Black:
                        case eOffice2007ColorScheme.VistaGlass:
                            this.FColor1 = Color.FromArgb(80, 80, 80);
                            this.FColor2 = Color.FromArgb(0x48, 0x48, 0x48);
                            this.FColor3 = this.FColor2;
                            this.FColor4 = Color.FromArgb(10, 10, 10);
                            break;

                        case eOffice2007ColorScheme.Silver:
                            this.FColor1 = Color.FromArgb(200, 0xc9, 0xca);
                            this.FColor2 = this.FColor1;
                            this.FColor3 = this.FColor2;
                            this.FColor4 = Color.FromArgb(0x9c, 160, 0xa7);
                            break;

                        default:
                            break;
                    }
                    break;

                default:
                    break;
            }
            this.Refresh();
            this.UpdateScrollStyle();
        }

        private void UpdateScrollBars()
        {
            if (!this._AutoScroll)
            {
                this.VScrollBarVisible = false;
                this.HScrollBarVisible = false;
                this.ThumbVisible = false;
            }
            else
            {
                Rectangle clientRectangle = base.ClientRectangle;
                Size size = this._AutoScrollMinSize;
                if (size.Height <= clientRectangle.Height)
                {
                    this.VScrollBarVisible = false;
                }
                else
                {
                    this.VScrollBarVisible = true;
                    if (this._VScrollBar.Minimum != 0)
                    {
                        this._VScrollBar.Minimum = 0;
                    }
                    if ((this._VScrollBar.LargeChange != clientRectangle.Height) && (clientRectangle.Height > 0))
                    {
                        this._VScrollBar.LargeChange = clientRectangle.Height;
                    }
                    this._VScrollBar.SmallChange = 100;
                    if (this._VScrollBar.Maximum != this._AutoScrollMinSize.Height)
                    {
                        this._VScrollBar.Maximum = this._AutoScrollMinSize.Height;
                    }
                    if (this._VScrollBar.Value != -this._AutoScrollPosition.Y)
                    {
                        this._VScrollBar.Value = Math.Min(this._VScrollBar.Maximum, Math.Abs(this._AutoScrollPosition.Y));
                    }
                }
                if (size.Width <= clientRectangle.Width)
                {
                    this.HScrollBarVisible = false;
                }
                else
                {
                    this.HScrollBarVisible = true;
                    if (this._HScrollBar.Minimum != 0)
                    {
                        this._HScrollBar.Minimum = 0;
                    }
                    if ((this._HScrollBar.LargeChange != clientRectangle.Width) && (clientRectangle.Width > 0))
                    {
                        this._HScrollBar.LargeChange = clientRectangle.Width;
                    }
                    if (this._HScrollBar.Maximum != this._AutoScrollMinSize.Width)
                    {
                        this._HScrollBar.Maximum = this._AutoScrollMinSize.Width;
                    }
                    if (this._HScrollBar.Value != -this._AutoScrollPosition.X)
                    {
                        this._HScrollBar.Value = Math.Min(this._HScrollBar.Maximum, Math.Abs(this._AutoScrollPosition.X));
                    }
                    this._HScrollBar.SmallChange = 100;
                }
                this.UpdateScrollStyle();
                this.RepositionScrollBars();
            }
        }

        private void UpdateScrollStyle()
        {
            eScrollBarAppearance applicationScroll = eScrollBarAppearance.Default;
            if (this.ColorSchemeStyle == eDotNetBarStyle.Office2007)
            {
                applicationScroll = eScrollBarAppearance.ApplicationScroll;
            }
            this._HScrollBar.Appearance = applicationScroll;
            this._VScrollBar.Appearance = applicationScroll;
            this._Thumb.BackColor = this.FColor1;
        }

        private void VScrollBarScroll(object sender, ScrollEventArgs e)
        {
            if (this._AutoScrollPosition.Y != -e.NewValue)
            {
                int yAmount = -e.NewValue - this._AutoScrollPosition.Y;
                this._AutoScrollPosition.Y = -e.NewValue;
                this.OnScroll(e);
                if (this.FastScrolling)
                {
                    this.ScrollWindow(0, yAmount);
                }
                else
                {
                    base.Invalidate();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VScrollBarAdv VScrollBar =>
            this._VScrollBar;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HScrollBarAdv HScrollBar =>
            this._HScrollBar;

        [DefaultValue(false), Browsable(true)]
        public bool AutoScroll
        {
            get => 
                this._AutoScroll;
            set
            {
                if (this._AutoScroll != value)
                {
                    this._AutoScroll = value;
                    this.UpdateScrollBars();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Size AutoScrollMinSize
        {
            get => 
                this._AutoScrollMinSize;
            set
            {
                this._AutoScrollMinSize = value;
                this.UpdateScrollBars();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point AutoScrollPosition
        {
            get => 
                this._AutoScrollPosition;
            set
            {
                value.X = this.HScrollBarVisible ? -Math.Max(Math.Min(-value.X, this._HScrollBar.Maximum - this._HScrollBar.LargeChange), this._HScrollBar.Minimum) : 0;
                value.Y = this.VScrollBarVisible ? -Math.Max(Math.Min(-value.Y, this._VScrollBar.Maximum - this._VScrollBar.LargeChange), this._VScrollBar.Minimum) : 0;
                if (this._AutoScrollPosition != value)
                {
                    this._AutoScrollPosition = value;
                    if (this._AutoScroll)
                    {
                        int xAmount = 0;
                        int yAmount = 0;
                        if (this.VScrollBarVisible && (this._VScrollBar.Value != -this._AutoScrollPosition.Y))
                        {
                            yAmount = this._VScrollBar.Value - -this._AutoScrollPosition.Y;
                            this._VScrollBar.Value = -this._AutoScrollPosition.Y;
                        }
                        if (this.HScrollBarVisible && (this._HScrollBar.Value != -this._AutoScrollPosition.X))
                        {
                            xAmount = this._HScrollBar.Value - -this._AutoScrollPosition.X;
                            this._HScrollBar.Value = -this._AutoScrollPosition.X;
                        }
                        if (this.FastScrolling)
                        {
                            this.ScrollWindow(xAmount, yAmount);
                        }
                        else
                        {
                            base.Invalidate();
                        }
                    }
                }
            }
        }

        [Description("Indicates the Office 2007 Renderer global Color Table."), Browsable(true), Category("Appearance"), DefaultValue(0)]
        public eOffice2007ColorScheme Office2007ColorTable
        {
            get => 
                this.FOffice2007ColorTable;
            set
            {
                this.FOffice2007ColorTable = value;
                this.UpdateColors();
            }
        }

        [DefaultValue(2), Browsable(true), Category("Appearance"), Description("Gets or sets color scheme style.")]
        public eDotNetBarStyle ColorSchemeStyle
        {
            get => 
                this.m_ColorSchemeStyle;
            set
            {
                this.m_ColorSchemeStyle = value;
                this.UpdateColors();
            }
        }

        [Browsable(true), Category("Behavior"), DefaultValue(false)]
        public bool FastScrolling
        {
            get => 
                this.FFastScrolling;
            set => 
                this.FFastScrolling = value;
        }

        [DefaultValue(false), Browsable(true), Category("Behavior")]
        public bool DefaultPaint
        {
            get => 
                this.FDefaultPaint;
            set => 
                this.FDefaultPaint = value;
        }

        private bool HScrollBarVisible
        {
            get => 
                this._HScrollBarVisible;
            set
            {
                this._HScrollBarVisible = value;
                this._HScrollBar.Visible = value;
            }
        }

        private bool VScrollBarVisible
        {
            get => 
                this._VScrollBarVisible;
            set
            {
                this._VScrollBarVisible = value;
                this._VScrollBar.Visible = value;
            }
        }

        private bool ThumbVisible
        {
            get => 
                this._ThumbVisible;
            set
            {
                this._ThumbVisible = value;
                this._Thumb.Visible = value;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
            public RECT(int left, int top, int right, int bottom)
            {
                this.left = left;
                this.top = top;
                this.right = right;
                this.bottom = bottom;
            }

            public RECT(Rectangle r)
            {
                this.left = r.Left;
                this.top = r.Top;
                this.right = r.Right;
                this.bottom = r.Bottom;
            }

            public static PanelX.RECT FromXYWH(int x, int y, int width, int height) => 
                new PanelX.RECT(x, y, x + width, y + height);
        }
    }
}

