namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class DockingHint : Form
    {
        private Container components;
        private eDockingHintSide m_DockingHintSide;
        private eMouseOverHintSide m_MouseOverHintSide;
        private bool m_PendingRefresh;
        private GraphicsPath m_LeftHint;
        private GraphicsPath m_RightHint;
        private GraphicsPath m_BottomHint;
        private GraphicsPath m_TopHint;
        private GraphicsPath m_DockTabHint;
        private bool m_MiddleDockHint;
        private static Bitmap s_ImageGuideTop;
        private static Bitmap s_ImageGuideBottom;
        private static Bitmap s_ImageGuideLeft;
        private static Bitmap s_ImageGuideRight;
        private static Bitmap s_ImageGuideTab;
        private static Bitmap s_ImageGuideAllSides;
        private static Bitmap s_ImageGuideTop2010;
        private static Bitmap s_ImageGuideBottom2010;
        private static Bitmap s_ImageGuideLeft2010;
        private static Bitmap s_ImageGuideRight2010;
        private static Bitmap s_ImageGuideTab2010;
        private static Bitmap s_ImageGuideTabTopBottom2010;
        private static Bitmap s_ImageGuideTabLeftRight2010;
        private static Bitmap s_ImageGuideAllSides2010;
        private eDotNetBarStyle _Style;

        public DockingHint(eDockingHintSide hintSide, eDotNetBarStyle style) : this(hintSide, false, style)
        {
        }

        public DockingHint(eDockingHintSide hintSide, bool middleDockingHint, eDotNetBarStyle style)
        {
            this.m_DockingHintSide = eDockingHintSide.All;
            this._Style = eDotNetBarStyle.Office2003;
            this.InitializeComponent();
            this._Style = style;
            this.m_MiddleDockHint = middleDockingHint;
            base.SetStyle(ControlStyles.Selectable, false);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.Opaque, true);
            this.m_DockingHintSide = hintSide;
            this.UpdateControlRegion();
        }

        private SolidBrush CreateOverlayMouseOverBrush() => 
            new SolidBrush(Color.FromArgb(0x30, Color.Navy));

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void DisposeHintPath(ref GraphicsPath path)
        {
            if (path != null)
            {
                path.Dispose();
            }
            path = null;
        }

        private void DisposeHintPaths()
        {
            this.DisposeHintPath(ref this.m_LeftHint);
            this.DisposeHintPath(ref this.m_RightHint);
            this.DisposeHintPath(ref this.m_TopHint);
            this.DisposeHintPath(ref this.m_BottomHint);
        }

        internal eMouseOverHintSide ExMouseMove(int x, int y)
        {
            if (!base.Bounds.Contains(x, y))
            {
                this.MouseOverHintSide = eMouseOverHintSide.None;
            }
            else
            {
                Point point = base.PointToClient(new Point(x, y));
                this.MouseOverHintSide = ((this.m_LeftHint == null) || !this.m_LeftHint.IsVisible(point)) ? (((this.m_RightHint == null) || !this.m_RightHint.IsVisible(point)) ? (((this.m_TopHint == null) || !this.m_TopHint.IsVisible(point)) ? (((this.m_BottomHint == null) || !this.m_BottomHint.IsVisible(point)) ? (((this.m_DockTabHint == null) || (!this.m_DockTabHint.IsVisible(point) || ((this.m_DockingHintSide & eDockingHintSide.DockTab) != eDockingHintSide.DockTab))) ? eMouseOverHintSide.None : eMouseOverHintSide.DockTab) : eMouseOverHintSide.Bottom) : eMouseOverHintSide.Top) : eMouseOverHintSide.Right) : eMouseOverHintSide.Left;
            }
            this.ProcessPendingRefresh();
            return this.MouseOverHintSide;
        }

        public GraphicsPath GetHintPath(eDockingHintSide hintSide)
        {
            GraphicsPath path = new GraphicsPath();
            if (hintSide == eDockingHintSide.DockTab)
            {
                if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                {
                    path.AddRectangle(new Rectangle(0x1d, 0x1d, 0x1d, 0x1d));
                }
                else
                {
                    path.AddRectangle(new Rectangle(40, 40, 0x20, 0x20));
                }
            }
            else
            {
                path.StartFigure();
                if ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style))
                {
                    path.AddLine(0x1b, 0x23, 0x24, 0x1a);
                    path.AddLine(0x24, 0, 0x4c, 0);
                    path.AddLine(0x4c, 0x1a, 0x56, 0x23);
                }
                else
                {
                    path.AddLine(0x17, 0x1c, 0x1c, 0x17);
                    path.AddLine(0x1d, 0x17, 0x1d, 0);
                    path.AddLine(0x39, 0, 0x39, 0x17);
                    path.AddLine(0x3a, 0x17, 0x3f, 0x1c);
                }
            }
            eDockingHintSide side = hintSide;
            switch (side)
            {
                case eDockingHintSide.Left:
                    using (Matrix matrix2 = new Matrix())
                    {
                        matrix2.Rotate(-90f);
                        if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                        {
                            matrix2.Translate(-46f, 0f);
                        }
                        else
                        {
                            matrix2.Translate(-53f, 0f);
                        }
                        path.Transform(matrix2);
                        matrix2.Reset();
                        matrix2.Translate(0f, path.GetBounds().Height);
                        path.Transform(matrix2);
                    }
                    break;

                case eDockingHintSide.Right:
                    using (Matrix matrix3 = new Matrix())
                    {
                        matrix3.Rotate(90f);
                        path.Transform(matrix3);
                        matrix3.Reset();
                        if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                        {
                            matrix3.Translate((path.GetBounds().Width * 2f) + 30f, 0f);
                        }
                        else
                        {
                            matrix3.Translate((path.GetBounds().Width * 2f) + 42f, 0f);
                        }
                        path.Transform(matrix3);
                    }
                    break;

                default:
                    if (side == eDockingHintSide.Bottom)
                    {
                        using (Matrix matrix = new Matrix())
                        {
                            matrix.Rotate(180f);
                            if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                            {
                                matrix.Translate((-path.GetBounds().Width * 2f) - 6f, (-path.GetBounds().Height * 2f) - 30f);
                            }
                            else
                            {
                                matrix.Translate((-path.GetBounds().Width * 2f) + 6f, (-path.GetBounds().Height * 2f) - 42f);
                            }
                            path.Transform(matrix);
                        }
                    }
                    break;
            }
            return path;
        }

        private Rectangle GetHintRect()
        {
            Size empty = Size.Empty;
            if ((this.m_DockingHintSide & eDockingHintSide.Bottom) == eDockingHintSide.Bottom)
            {
                SizeF size = this.m_BottomHint.GetBounds().Size;
                empty = new Size((int) size.Width, (int) size.Height);
            }
            if ((this.m_DockingHintSide & eDockingHintSide.Top) == eDockingHintSide.Top)
            {
                SizeF size = this.m_TopHint.GetBounds().Size;
                empty = new Size((int) size.Width, (int) size.Height);
            }
            if ((this.m_DockingHintSide & eDockingHintSide.Right) == eDockingHintSide.Right)
            {
                SizeF size = this.m_RightHint.GetBounds().Size;
                empty = new Size((int) size.Width, (int) size.Height);
            }
            if ((this.m_DockingHintSide & eDockingHintSide.DockTab) == eDockingHintSide.DockTab)
            {
                SizeF size = this.m_DockTabHint.GetBounds().Size;
                empty = new Size((int) size.Width, (int) size.Height);
            }
            if ((this.m_DockingHintSide & eDockingHintSide.Left) == eDockingHintSide.Left)
            {
                SizeF size = this.m_LeftHint.GetBounds().Size;
                empty = new Size((int) size.Width, (int) size.Height);
            }
            if (this.m_DockingHintSide == eDockingHintSide.Sides)
            {
                empty = new Size(0x58, 0x58);
            }
            return new Rectangle(Point.Empty, empty);
        }

        private Image GetImageGuideAllSides() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ((this.m_DockingHintSide != (eDockingHintSide.Right | eDockingHintSide.Left)) ? ((this.m_DockingHintSide != (eDockingHintSide.Bottom | eDockingHintSide.Top)) ? ImageGuideAllSides2010 : ImageGuideAllTopBottom2010) : ImageGuideAllLeftRight2010) : ImageGuideAllSides;

        private Image GetImageGuideBottom() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ImageGuideBottom2010 : ImageGuideBottom;

        private Image GetImageGuideLeft() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ImageGuideLeft2010 : ImageGuideLeft;

        private Image GetImageGuideRight() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ImageGuideRight2010 : ImageGuideRight;

        private Image GetImageGuideTab() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ImageGuideTab2010 : ImageGuideTab;

        private Image GetImageGuideTop() => 
            ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)) ? ImageGuideTop2010 : ImageGuideTop;

        private void InitializeComponent()
        {
            base.ControlBox = false;
            base.FormBorderStyle = FormBorderStyle.None;
            base.MinimizeBox = false;
            base.MaximizeBox = false;
            base.ControlBox = false;
            base.Name = "DockingHint";
            this.Text = "";
            base.ShowInTaskbar = false;
            base.SizeGripStyle = SizeGripStyle.Hide;
            base.StartPosition = FormStartPosition.Manual;
        }

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            SolidBrush brush = new SolidBrush(Color.FromArgb(0xe4, 0xe4, 0xe4));
            Pen pen = new Pen(Color.FromArgb(0x41, 0x70, 0xca), 1f);
            try
            {
                if (!this.m_MiddleDockHint)
                {
                    if ((this.m_DockingHintSide & eDockingHintSide.Left) == eDockingHintSide.Left)
                    {
                        graphics.DrawImage(this.GetImageGuideLeft(), this.m_LeftHint.GetBounds());
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Right) == eDockingHintSide.Right)
                    {
                        graphics.DrawImage(this.GetImageGuideRight(), this.m_RightHint.GetBounds());
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Top) == eDockingHintSide.Top)
                    {
                        graphics.DrawImage(this.GetImageGuideTop(), this.m_TopHint.GetBounds());
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Bottom) == eDockingHintSide.Bottom)
                    {
                        graphics.DrawImage(this.GetImageGuideBottom(), this.m_BottomHint.GetBounds());
                    }
                    else
                    {
                        graphics.FillRectangle(brush, 0x21, 0x54, 0x17, 0x1a);
                    }
                }
                else
                {
                    graphics.DrawImageUnscaled(this.GetImageGuideAllSides(), 0, 0);
                    if ((this.m_DockingHintSide & eDockingHintSide.DockTab) == eDockingHintSide.DockTab)
                    {
                        Image imageGuideTab = this.GetImageGuideTab();
                        if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                        {
                            graphics.DrawImageUnscaled(imageGuideTab, ((base.Width - imageGuideTab.Width) / 2) + 2, ((base.Height - imageGuideTab.Height) / 2) + 2);
                        }
                        else
                        {
                            graphics.DrawImageUnscaled(imageGuideTab, (base.Width - imageGuideTab.Width) / 2, (base.Height - imageGuideTab.Height) / 2);
                        }
                    }
                    if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        if ((this.m_DockingHintSide & eDockingHintSide.Bottom) != eDockingHintSide.Bottom)
                        {
                            graphics.FillRectangle(brush, 0x21, 60, 0x17, 0x1a);
                        }
                        if ((this.m_DockingHintSide & eDockingHintSide.Top) != eDockingHintSide.Top)
                        {
                            graphics.FillRectangle(brush, 0x21, 4, 0x17, 0x1a);
                        }
                        if ((this.m_DockingHintSide & eDockingHintSide.Left) != eDockingHintSide.Left)
                        {
                            graphics.FillRectangle(brush, 4, 0x21, 0x1a, 0x17);
                        }
                        if ((this.m_DockingHintSide & eDockingHintSide.Right) != eDockingHintSide.Right)
                        {
                            graphics.FillRectangle(brush, 60, 0x21, 0x1a, 0x17);
                        }
                    }
                }
                if (this.m_MouseOverHintSide == eMouseOverHintSide.Left)
                {
                    if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        RectangleF bounds = this.m_LeftHint.GetBounds();
                        if (this.m_MiddleDockHint)
                        {
                            bounds.Inflate(0f, -6f);
                            RectangleF* efPtr1 = &bounds;
                            efPtr1.Width -= 6f;
                        }
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Y);
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.X, bounds.Bottom);
                        graphics.DrawLine(pen, bounds.X, bounds.Bottom - 1f, bounds.Right, bounds.Bottom - 1f);
                    }
                    else
                    {
                        Rectangle rectangle;
                        if (this.m_MiddleDockHint)
                        {
                            rectangle = new Rectangle(4, 40, 0x20, 0x20);
                        }
                        else
                        {
                            rectangle = new Rectangle(4, 4, 0x20, 0x20);
                        }
                        using (GraphicsPath path = DisplayHelp.GetRoundedRectanglePath(rectangle, 1))
                        {
                            using (SolidBrush brush2 = this.CreateOverlayMouseOverBrush())
                            {
                                graphics.FillPath(brush2, path);
                            }
                        }
                    }
                }
                goto TR_004B;
            TR_000F:
                if (((this.m_MouseOverHintSide == eMouseOverHintSide.DockTab) && ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style))) && this.m_MiddleDockHint)
                {
                    Rectangle r = new Rectangle(40, 40, 0x20, 0x20);
                    using (GraphicsPath path5 = DisplayHelp.GetRoundedRectanglePath(r, 1))
                    {
                        using (SolidBrush brush6 = this.CreateOverlayMouseOverBrush())
                        {
                            graphics.FillPath(brush6, path5);
                        }
                    }
                }
                return;
            TR_0023:
                if (this.m_MouseOverHintSide == eMouseOverHintSide.Bottom)
                {
                    if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        RectangleF bounds = this.m_BottomHint.GetBounds();
                        if (this.m_MiddleDockHint)
                        {
                            bounds.Inflate(-6f, 0f);
                            RectangleF* efPtr5 = &bounds;
                            efPtr5.Height -= 6f;
                            RectangleF* efPtr6 = &bounds;
                            efPtr6.Y += 6f;
                        }
                        graphics.DrawLine(pen, bounds.X, bounds.Bottom - 1f, bounds.Right, bounds.Bottom - 1f);
                        graphics.DrawLine(pen, bounds.Right - 1f, bounds.Y, bounds.Right - 1f, bounds.Bottom);
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.X, bounds.Bottom);
                    }
                    else
                    {
                        Rectangle rectangle4;
                        if (this.m_MiddleDockHint)
                        {
                            rectangle4 = new Rectangle(40, 0x4c, 0x20, 0x20);
                        }
                        else
                        {
                            rectangle4 = new Rectangle(4, 4, 0x20, 0x20);
                        }
                        using (GraphicsPath path4 = DisplayHelp.GetRoundedRectanglePath(rectangle4, 1))
                        {
                            using (SolidBrush brush5 = this.CreateOverlayMouseOverBrush())
                            {
                                graphics.FillPath(brush5, path4);
                            }
                        }
                    }
                }
                goto TR_000F;
            TR_0037:
                if (this.m_MouseOverHintSide == eMouseOverHintSide.Top)
                {
                    if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        RectangleF bounds = this.m_TopHint.GetBounds();
                        if (this.m_MiddleDockHint)
                        {
                            bounds.Inflate(-6f, 0f);
                            RectangleF* efPtr4 = &bounds;
                            efPtr4.Height -= 6f;
                        }
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Y);
                        graphics.DrawLine(pen, bounds.Right - 1f, bounds.Y, bounds.Right - 1f, bounds.Bottom);
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.X, bounds.Bottom);
                    }
                    else
                    {
                        Rectangle rectangle3;
                        if (this.m_MiddleDockHint)
                        {
                            rectangle3 = new Rectangle(40, 4, 0x20, 0x20);
                        }
                        else
                        {
                            rectangle3 = new Rectangle(4, 4, 0x20, 0x20);
                        }
                        using (GraphicsPath path3 = DisplayHelp.GetRoundedRectanglePath(rectangle3, 1))
                        {
                            using (SolidBrush brush4 = this.CreateOverlayMouseOverBrush())
                            {
                                graphics.FillPath(brush4, path3);
                            }
                        }
                    }
                }
                goto TR_0023;
            TR_004B:
                if (this.m_MouseOverHintSide == eMouseOverHintSide.Right)
                {
                    if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        RectangleF bounds = this.m_RightHint.GetBounds();
                        if (this.m_MiddleDockHint)
                        {
                            bounds.Inflate(0f, -6f);
                            RectangleF* efPtr2 = &bounds;
                            efPtr2.Width -= 6f;
                            RectangleF* efPtr3 = &bounds;
                            efPtr3.X += 6f;
                        }
                        graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Y);
                        graphics.DrawLine(pen, bounds.Right - 1f, bounds.Y, bounds.Right - 1f, bounds.Bottom);
                        graphics.DrawLine(pen, bounds.X, bounds.Bottom - 1f, bounds.Right, bounds.Bottom - 1f);
                    }
                    else
                    {
                        Rectangle rectangle2;
                        if (this.m_MiddleDockHint)
                        {
                            rectangle2 = new Rectangle(0x4c, 40, 0x20, 0x20);
                        }
                        else
                        {
                            rectangle2 = new Rectangle(4, 4, 0x20, 0x20);
                        }
                        using (GraphicsPath path2 = DisplayHelp.GetRoundedRectanglePath(rectangle2, 1))
                        {
                            using (SolidBrush brush3 = this.CreateOverlayMouseOverBrush())
                            {
                                graphics.FillPath(brush3, path2);
                            }
                        }
                    }
                }
                goto TR_0037;
            }
            finally
            {
                brush.Dispose();
                pen.Dispose();
            }
        }

        private void ProcessPendingRefresh()
        {
            if (this.m_PendingRefresh)
            {
                this.m_PendingRefresh = false;
                this.Refresh();
            }
        }

        public void ShowFocusless()
        {
            Size size = base.Size;
            NativeFunctions.SetWindowPos(base.Handle, new IntPtr(0), 0, 0, size.Width, size.Height, 0x52);
            if (!BarFunctions.ThemedOS)
            {
                this.UpdateControlRegion();
            }
        }

        public void UpdateControlRegion()
        {
            Region region = null;
            Size empty = Size.Empty;
            if (!this.m_MiddleDockHint)
            {
                if ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style))
                {
                    empty = new Size(40, 40);
                }
                else if (((this.m_DockingHintSide & eDockingHintSide.Left) == 0) && ((this.m_DockingHintSide & eDockingHintSide.Right) == 0))
                {
                    empty = new Size(0x1d, 0x1f);
                }
                else
                {
                    empty = new Size(0x1f, 0x1d);
                }
                if ((this.m_DockingHintSide & eDockingHintSide.Left) != 0)
                {
                    this.m_LeftHint = new GraphicsPath();
                    this.m_LeftHint.AddRectangle(new Rectangle(Point.Empty, empty));
                }
                if ((this.m_DockingHintSide & eDockingHintSide.Right) != 0)
                {
                    this.m_RightHint = new GraphicsPath();
                    this.m_RightHint.AddRectangle(new Rectangle(Point.Empty, empty));
                }
                if ((this.m_DockingHintSide & eDockingHintSide.Top) != 0)
                {
                    this.m_TopHint = new GraphicsPath();
                    this.m_TopHint.AddRectangle(new Rectangle(Point.Empty, empty));
                }
                if ((this.m_DockingHintSide & eDockingHintSide.Bottom) != 0)
                {
                    this.m_BottomHint = new GraphicsPath();
                    this.m_BottomHint.AddRectangle(new Rectangle(Point.Empty, empty));
                }
                region = new Region(new Rectangle(Point.Empty, empty));
            }
            else
            {
                GraphicsPath path = new GraphicsPath();
                this.m_DockTabHint = this.GetHintPath(eDockingHintSide.DockTab);
                this.DisposeHintPaths();
                if ((this.m_DockingHintSide == (eDockingHintSide.Right | eDockingHintSide.Left)) && ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)))
                {
                    this.m_LeftHint = this.GetHintPath(eDockingHintSide.Left);
                    this.m_RightHint = this.GetHintPath(eDockingHintSide.Right);
                    path.AddRectangle(new Rectangle(0, 0x24, 0x70, 40));
                }
                else if ((this.m_DockingHintSide == (eDockingHintSide.Bottom | eDockingHintSide.Top)) && ((this._Style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this._Style)))
                {
                    this.m_TopHint = this.GetHintPath(eDockingHintSide.Top);
                    this.m_BottomHint = this.GetHintPath(eDockingHintSide.Bottom);
                    path.AddRectangle(new Rectangle(0x24, 0, 40, 0x70));
                }
                else
                {
                    if ((this.m_DockingHintSide & eDockingHintSide.Left) != 0)
                    {
                        this.m_LeftHint = this.GetHintPath(eDockingHintSide.Left);
                        path.AddPath(this.m_LeftHint, true);
                    }
                    else if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        path.AddLine(0x17, 0x39, 0x17, 0x1d);
                    }
                    else
                    {
                        path.AddLine(0x1a, 0x24, 0x1a, 0x4c);
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Top) != 0)
                    {
                        this.m_TopHint = this.GetHintPath(eDockingHintSide.Top);
                        path.AddPath(this.m_TopHint, true);
                    }
                    else if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        path.AddLine(0x1d, 0x17, 0x39, 0x17);
                    }
                    else
                    {
                        path.AddLine(0x1a, 0x24, 0x58, 0x24);
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Right) != 0)
                    {
                        this.m_RightHint = this.GetHintPath(eDockingHintSide.Right);
                        path.AddPath(this.m_RightHint, true);
                    }
                    else if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        path.AddLine(0x40, 0x1d, 0x40, 0x39);
                    }
                    else
                    {
                        path.AddLine(0x58, 0x24, 0x58, 0x4c);
                    }
                    if ((this.m_DockingHintSide & eDockingHintSide.Bottom) != 0)
                    {
                        this.m_BottomHint = this.GetHintPath(eDockingHintSide.Bottom);
                        path.AddPath(this.m_BottomHint, true);
                    }
                    else if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                    {
                        path.AddLine(0x39, 0x40, 0x1d, 0x40);
                    }
                    else
                    {
                        path.AddLine(0x58, 0x4c, 0x1a, 0x4c);
                    }
                    path.CloseAllFigures();
                }
                if ((this._Style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this._Style))
                {
                    empty = new Size(0x58, 0x58);
                }
                else
                {
                    empty = new Size(0x70, 0x70);
                }
                region = new Region(path);
            }
            base.Size = empty;
            if (region != null)
            {
                base.Region = region;
            }
        }

        public static Bitmap ImageGuideTop
        {
            get
            {
                s_ImageGuideTop ??= BarFunctions.LoadBitmap("SystemImages.DockHintTop.png");
                return s_ImageGuideTop;
            }
        }

        public static Bitmap ImageGuideTop2010
        {
            get
            {
                s_ImageGuideTop2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintTop2010.png");
                return s_ImageGuideTop2010;
            }
        }

        public static Bitmap ImageGuideBottom
        {
            get
            {
                s_ImageGuideBottom ??= BarFunctions.LoadBitmap("SystemImages.DockHintBottom.png");
                return s_ImageGuideBottom;
            }
        }

        public static Bitmap ImageGuideBottom2010
        {
            get
            {
                s_ImageGuideBottom2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintBottom2010.png");
                return s_ImageGuideBottom2010;
            }
        }

        public static Bitmap ImageGuideLeft
        {
            get
            {
                s_ImageGuideLeft ??= BarFunctions.LoadBitmap("SystemImages.DockHintLeft.png");
                return s_ImageGuideLeft;
            }
        }

        public static Bitmap ImageGuideLeft2010
        {
            get
            {
                s_ImageGuideLeft2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintLeft2010.png");
                return s_ImageGuideLeft2010;
            }
        }

        public static Bitmap ImageGuideRight
        {
            get
            {
                s_ImageGuideRight ??= BarFunctions.LoadBitmap("SystemImages.DockHintRight.png");
                return s_ImageGuideRight;
            }
        }

        public static Bitmap ImageGuideRight2010
        {
            get
            {
                s_ImageGuideRight2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintRight2010.png");
                return s_ImageGuideRight2010;
            }
        }

        public static Bitmap ImageGuideTab
        {
            get
            {
                s_ImageGuideTab ??= BarFunctions.LoadBitmap("SystemImages.DockHintTab.png");
                return s_ImageGuideTab;
            }
        }

        public static Bitmap ImageGuideTab2010
        {
            get
            {
                s_ImageGuideTab2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintTab2010.png");
                return s_ImageGuideTab2010;
            }
        }

        public static Bitmap ImageGuideAllTopBottom2010
        {
            get
            {
                s_ImageGuideTabTopBottom2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintTopBottom2010.png");
                return s_ImageGuideTabTopBottom2010;
            }
        }

        public static Bitmap ImageGuideAllLeftRight2010
        {
            get
            {
                s_ImageGuideTabLeftRight2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintLeftRight2010.png");
                return s_ImageGuideTabLeftRight2010;
            }
        }

        public static Bitmap ImageGuideAllSides
        {
            get
            {
                s_ImageGuideAllSides ??= BarFunctions.LoadBitmap("SystemImages.DockHintAllSides.png");
                return s_ImageGuideAllSides;
            }
        }

        public static Bitmap ImageGuideAllSides2010
        {
            get
            {
                s_ImageGuideAllSides2010 ??= BarFunctions.LoadBitmap("SystemImages.DockHintAllSides2010.png");
                return s_ImageGuideAllSides2010;
            }
        }

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                createParams.ExStyle |= 0x18;
                return createParams;
            }
        }

        private eMouseOverHintSide MouseOverHintSide
        {
            get => 
                this.m_MouseOverHintSide;
            set
            {
                if (this.m_MouseOverHintSide != value)
                {
                    this.m_MouseOverHintSide = value;
                    this.m_PendingRefresh = true;
                }
            }
        }

        public eDockingHintSide DockingHintSides
        {
            get => 
                this.m_DockingHintSide;
            set
            {
                if (this.m_DockingHintSide != value)
                {
                    this.m_DockingHintSide = value;
                    this.UpdateControlRegion();
                    if (base.IsHandleCreated)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        public bool MiddleDockHint
        {
            get => 
                this.m_MiddleDockHint;
            set => 
                this.m_MiddleDockHint = value;
        }
    }
}

