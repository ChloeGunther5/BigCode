namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class RibbonForm : Form
    {
        private IContainer components;
        private int m_TopLeftCornerSize = 6;
        private int m_TopRightCornerSize = 6;
        private int m_BottomLeftCornerSize = 6;
        private int m_BottomRightCornerSize = 6;
        protected int m_DisplayRectangleReductionTop = 1;
        protected int m_DisplayRectangleReductionBottom = 2;
        protected int m_DisplayRectangleReductionHorizontal = 5;
        private FastReport.DevComponents.DotNetBar.RibbonControl m_RibbonControl;
        private FormWindowState m_WindowStateDelayed;
        private bool m_TrackWindowStateSetting;
        private bool m_IsLoaded;
        private bool m_FlattenMDIBorder = true;
        private bool m_NonClientActive = true;
        private Point m_NonClientOffset = Point.Empty;
        protected bool m_EnableCustomStyle = true;
        private int m_GlassHeight;
        private bool m_IsGlassEnabled;
        private bool m_GlassHitTestTrack;
        private bool m_EnableGlass = true;
        private bool _BackColorSet;
        private BufferedBitmap m_CashedCaptionBitmap;
        private Rectangle[] m_CashedCaptionRegion;
        private Point m_CashedCaptionBitmapLocation = Point.Empty;
        private bool m_NoStyleChangeProcessing;
        private bool m_TrackSetBoundsCore;
        private bool _NonClientPaintEnabled = true;
        private bool _BackgroundImageUnderCaption;
        private bool _RenderFormIcon = true;
        private bool _RenderFormText = true;

        public RibbonForm()
        {
            this.m_IsGlassEnabled = this.GetGlassEnabled();
            this.InitializeComponent();
            this.UpdateFormControlStyle();
            StyleManager.Register(this);
        }

        protected virtual void AdjustBounds(ref int width, ref int height)
        {
            this.AdjustBounds(ref width, ref height, BoundsSpecified.Size);
        }

        protected virtual void AdjustBounds(ref int width, ref int height, BoundsSpecified specified)
        {
            WinApi.RECT lpRect = new WinApi.RECT(0, 0, width, height);
            CreateParams createParams = this.CreateParams;
            WinApi.AdjustWindowRectEx(ref lpRect, createParams.Style, false, createParams.ExStyle);
            NonClientInfo nonClientInfo = this.GetNonClientInfo();
            if ((specified & BoundsSpecified.Height) == BoundsSpecified.Height)
            {
                height -= lpRect.Height - height;
                if (this.IsGlassEnabled)
                {
                    height += nonClientInfo.BottomBorder;
                }
            }
            if (((specified & BoundsSpecified.Width) == BoundsSpecified.Width) && !this.IsGlassEnabled)
            {
                width -= lpRect.Width - width;
            }
        }

        protected virtual void BaseWndProc(ref Message m)
        {
            base.WndProc(ref m);
        }

        private unsafe void CreateCashedCaptionBitmap()
        {
            if ((this.m_RibbonControl != null) && ((this.WindowState != FormWindowState.Minimized) && (base.IsHandleCreated && (this.m_RibbonControl.IsHandleCreated && ((this.m_RibbonControl.RibbonStrip != null) && ((this.m_RibbonControl.RibbonStrip.Width > 0) && ((this.m_RibbonControl.RibbonStrip.Height > 0) && this.m_RibbonControl.Visible)))))))
            {
                if (this.m_CashedCaptionBitmap != null)
                {
                    this.m_CashedCaptionBitmap.Dispose();
                    this.m_CashedCaptionBitmap = null;
                }
                if (this.m_CashedCaptionRegion != null)
                {
                    this.m_CashedCaptionRegion = null;
                }
                Rectangle bounds = this.m_RibbonControl.RibbonStrip.Bounds;
                bounds.Location = this.m_RibbonControl.PointToScreen(bounds.Location);
                bounds.Location = base.PointToClient(bounds.Location);
                NonClientInfo nonClientInfo = this.GetNonClientInfo();
                if (this.IsGlassEnabled)
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.X += nonClientInfo.LeftBorder;
                }
                this.m_CashedCaptionBitmapLocation = bounds.Location;
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.m_CashedCaptionBitmapLocation.Offset(this.m_NonClientOffset.X, this.m_NonClientOffset.Y);
                }
                ArrayList list = new ArrayList(10);
                Size size = new Size(this.m_RibbonControl.RibbonStrip.Width, Math.Min(this.m_RibbonControl.RibbonStrip.Height, this.m_RibbonControl.Height));
                IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
                this.m_CashedCaptionBitmap = new BufferedBitmap(windowDC, new Rectangle(this.m_CashedCaptionBitmapLocation, size));
                WinApi.ReleaseDC(base.Handle, windowDC);
                using (PaintEventArgs args = new PaintEventArgs(this.m_CashedCaptionBitmap.Graphics, Rectangle.Empty))
                {
                    this.m_RibbonControl.RibbonStrip.InternalPaint(args);
                }
                foreach (Control control in this.m_RibbonControl.RibbonStrip.Controls)
                {
                    if (control.Visible)
                    {
                        Rectangle rectangle2 = control.Bounds;
                        rectangle2.Location = this.m_RibbonControl.RibbonStrip.PointToScreen(rectangle2.Location);
                        rectangle2.Location = base.PointToClient(rectangle2.Location);
                        list.Add(rectangle2);
                    }
                }
                this.m_CashedCaptionRegion = new Rectangle[list.Count];
                list.CopyTo(this.m_CashedCaptionRegion);
            }
        }

        internal void DelayedInvokeTimerTick(object sender, EventArgs e)
        {
            Timer timer = (Timer) sender;
            MethodInvoker tag = (MethodInvoker) timer.Tag;
            timer.Stop();
            timer.Dispose();
            tag();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            if (this.m_CashedCaptionBitmap != null)
            {
                this.m_CashedCaptionBitmap.Dispose();
                this.m_CashedCaptionBitmap = null;
            }
            base.Dispose(disposing);
        }

        private void DrawCashedCaptionBitmap()
        {
            if (this.m_CashedCaptionBitmap != null)
            {
                try
                {
                    IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
                    try
                    {
                        using (Graphics graphics = Graphics.FromHdc(windowDC))
                        {
                            this.m_CashedCaptionBitmap.Render(graphics, this.m_CashedCaptionRegion);
                        }
                    }
                    finally
                    {
                        WinApi.ReleaseDC(base.Handle, windowDC);
                    }
                }
                finally
                {
                    this.m_CashedCaptionBitmap.Dispose();
                    this.m_CashedCaptionBitmap = null;
                    this.m_CashedCaptionRegion = null;
                }
                if (Environment.OSVersion.Version.Major >= 6)
                {
                    this.RedrawBorder();
                }
                else if (this.m_RibbonControl != null)
                {
                    foreach (Control control in this.m_RibbonControl.RibbonStrip.Controls)
                    {
                        if (control.Visible)
                        {
                            control.Refresh();
                        }
                    }
                }
            }
        }

        protected eStyleBackgroundImage GetBackgroundImagePosition(ImageLayout layout) => 
            (layout != ImageLayout.Center) ? ((layout != ImageLayout.None) ? ((layout != ImageLayout.Stretch) ? ((layout != ImageLayout.Tile) ? ((layout != ImageLayout.Zoom) ? eStyleBackgroundImage.TopLeft : eStyleBackgroundImage.Zoom) : eStyleBackgroundImage.Tile) : eStyleBackgroundImage.Stretch) : eStyleBackgroundImage.TopLeft) : eStyleBackgroundImage.Center;

        protected virtual Color[] GetBorderColors(int borderSize)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                return new Color[] { Color.FromArgb(0x3b, 90, 130), Color.FromArgb(0xb1, 0xc6, 0xe1) };
            }
            Office2007FormStateColorTable active = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.Active;
            if (!this.m_NonClientActive && !base.DesignMode)
            {
                active = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.Inactive;
            }
            return active.BorderColors;
        }

        protected virtual unsafe Rectangle GetClientRectangle(Rectangle r)
        {
            if ((this.WindowState == FormWindowState.Maximized) && !this.IsGlassEnabled)
            {
                WinApi.RECT lpRect = new WinApi.RECT(0, 0, 100, 100);
                CreateParams createParams = this.CreateParams;
                WinApi.AdjustWindowRectEx(ref lpRect, createParams.Style, false, createParams.ExStyle);
                Rectangle rectangle = lpRect.ToRectangle();
                int num = Math.Abs(rectangle.X);
                int bottom = rectangle.Bottom;
                int num2 = 3;
                int num3 = (this.m_DisplayRectangleReductionHorizontal + 1) - 3;
                this.m_NonClientOffset.X = num - num3;
                this.m_NonClientOffset.Y = (num - num2) - 1;
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.X += this.m_NonClientOffset.X;
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Width -= ((num * 2) - (num3 * 2)) - 1;
                Rectangle* rectanglePtr3 = &r;
                rectanglePtr3.Height -= ((num * 2) - (num2 * 2)) - 1;
                Rectangle* rectanglePtr4 = &r;
                rectanglePtr4.Y += this.m_NonClientOffset.Y;
                Screen screen = Screen.FromHandle(base.Handle);
                if ((r.Height > screen.Bounds.Height) && screen.Primary)
                {
                    r.Height = screen.Bounds.Height;
                }
            }
            else
            {
                this.m_NonClientOffset = Point.Empty;
                if (!this.IsGlassEnabled)
                {
                    if (BarFunctions.IsVista && !BarFunctions.IsWindows7)
                    {
                        Rectangle* rectanglePtr8 = &r;
                        rectanglePtr8.Height--;
                    }
                }
                else
                {
                    NonClientInfo nonClientInfo = this.GetNonClientInfo();
                    int leftBorder = nonClientInfo.LeftBorder;
                    int bottomBorder = nonClientInfo.BottomBorder;
                    Rectangle* rectanglePtr5 = &r;
                    rectanglePtr5.X += leftBorder;
                    Rectangle* rectanglePtr6 = &r;
                    rectanglePtr6.Width -= leftBorder * 2;
                    Rectangle* rectanglePtr7 = &r;
                    rectanglePtr7.Height -= bottomBorder;
                    if ((this.WindowState == FormWindowState.Maximized) || WinApi.IsZoomed(base.Handle))
                    {
                        Screen screen2 = Screen.FromHandle(base.Handle);
                        if ((r.Height > screen2.Bounds.Height) && screen2.Primary)
                        {
                            r.Height = (screen2.Bounds.Height + bottomBorder) - 2;
                        }
                    }
                }
            }
            return r;
        }

        private System.Type GetControlType()
        {
            System.Type baseType = base.GetType().BaseType;
            while ((baseType != null) && (baseType.Name != "Control"))
            {
                baseType = baseType.BaseType;
            }
            return baseType;
        }

        protected virtual GraphicsPath GetFormPath(Rectangle bounds)
        {
            ArcData data;
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = bounds;
            if (StyleManager.IsMetro(StyleManager.GetEffectiveStyle()))
            {
                path.AddRectangle(rect);
                return path;
            }
            bool flag = this.RightToLeft == RightToLeft.Yes;
            int cornerDiameter = flag ? this.m_TopRightCornerSize : (this.m_TopLeftCornerSize + ((this.m_TopLeftCornerSize > 0) ? 1 : 0));
            if (cornerDiameter > 0)
            {
                data = ElementStyleDisplay.GetCornerArc(rect, cornerDiameter, eCornerArc.TopLeft);
                path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            }
            else
            {
                path.AddLine(bounds.X, bounds.Y + 2, bounds.X, bounds.Y);
                path.AddLine(bounds.X, bounds.Y, bounds.X + 2, bounds.Y);
            }
            cornerDiameter = flag ? (((this.m_TopLeftCornerSize + this.m_TopLeftCornerSize) > 0) ? 1 : 0) : this.m_TopRightCornerSize;
            if (cornerDiameter > 0)
            {
                data = ElementStyleDisplay.GetCornerArc(rect, cornerDiameter, eCornerArc.TopRight);
                path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            }
            else
            {
                path.AddLine(bounds.Right - 2, bounds.Y, bounds.Right, bounds.Y);
                path.AddLine(bounds.Right, bounds.Y, bounds.Right, bounds.Y + 2);
            }
            if (this.m_BottomRightCornerSize > 0)
            {
                data = ElementStyleDisplay.GetCornerArc(rect, this.m_BottomRightCornerSize, eCornerArc.BottomRight);
                path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            }
            else
            {
                path.AddLine(bounds.Right, bounds.Bottom - 2, bounds.Right, bounds.Bottom);
                path.AddLine(bounds.Right, bounds.Bottom, bounds.Right - 2, bounds.Bottom);
            }
            if (this.m_BottomLeftCornerSize > 0)
            {
                data = ElementStyleDisplay.GetCornerArc(rect, this.m_BottomLeftCornerSize, eCornerArc.BottomLeft);
                path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            }
            else
            {
                path.AddLine(bounds.X + 2, bounds.Bottom, bounds.X, bounds.Bottom);
                path.AddLine(bounds.X, bounds.Bottom, bounds.X, bounds.Bottom - 2);
            }
            path.CloseAllFigures();
            return path;
        }

        private bool GetGlassEnabled() => 
            !base.DesignMode ? WinApi.IsGlassEnabled : false;

        internal NonClientInfo GetNonClientInfo()
        {
            WinApi.RECT lpRect = new WinApi.RECT(0, 0, 200, 200);
            CreateParams createParams = this.CreateParams;
            WinApi.AdjustWindowRectEx(ref lpRect, createParams.Style, false, createParams.ExStyle);
            NonClientInfo info = new NonClientInfo {
                CaptionTotalHeight = Math.Abs(lpRect.Top)
            };
            info.BottomBorder = (lpRect.Height - 200) - info.CaptionTotalHeight;
            info.LeftBorder = Math.Abs(lpRect.Left);
            info.RightBorder = (lpRect.Width - 200) - info.LeftBorder;
            return info;
        }

        protected virtual Region GetRegion()
        {
            bool flag = this.IsCustomFormStyleEnabled();
            if (!flag || ((this.WindowState != FormWindowState.Maximized) || (!BarFunctions.ThemedOS || Themes.ThemesActive)))
            {
                return (((this.WindowState == FormWindowState.Maximized) || !flag) ? null : this.GetRegion(new Rectangle(0, 0, base.Width - 1, base.Height - 1)));
            }
            int leftBorder = this.GetNonClientInfo().LeftBorder;
            return this.GetRegion(new Rectangle(leftBorder, 0, base.Width - ((leftBorder * 2) + 1), base.Height - 1));
        }

        private Region GetRegion(Rectangle bounds)
        {
            GraphicsPath formPath = this.GetFormPath(bounds);
            Region region = new Region();
            region.MakeEmpty();
            region.Union(formPath);
            formPath.Widen(SystemPens.Control);
            Region region1 = new Region(formPath);
            region.Union(formPath);
            formPath.Dispose();
            return region;
        }

        private Bar GetStatusBar()
        {
            Bar bar;
            using (IEnumerator enumerator = base.Controls.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Control current = (Control) enumerator.Current;
                        if ((current.Dock != DockStyle.Bottom) || !(current is Bar))
                        {
                            continue;
                        }
                        bar = current as Bar;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return bar;
        }

        private SystemCaptionItem GetSystemCaptionItem() => 
            ((this.m_RibbonControl == null) || !this.IsCustomFormStyleEnabled()) ? null : this.m_RibbonControl.RibbonStrip.SystemCaptionItem;

        private Size GetSystemFormBorderSize()
        {
            NonClientInfo nonClientInfo = this.GetNonClientInfo();
            return new Size(nonClientInfo.LeftBorder, nonClientInfo.BottomBorder);
        }

        private void InitializeComponent()
        {
        }

        internal void InvalidateRibbonCaption()
        {
            if (this.IsCustomFormStyleEnabled())
            {
                if ((this.m_RibbonControl != null) && this.m_RibbonControl.RibbonStrip.CaptionVisible)
                {
                    this.m_RibbonControl.RibbonStrip.Invalidate(this.m_RibbonControl.RibbonStrip.CaptionBounds);
                }
                if (!this.IsGlassEnabled)
                {
                    Rectangle clientRectangle = base.ClientRectangle;
                    clientRectangle.Inflate(-this.m_DisplayRectangleReductionHorizontal * 2, -((this.m_DisplayRectangleReductionTop * 2) + (this.m_DisplayRectangleReductionBottom * 2)));
                    Region region = new Region(base.ClientRectangle);
                    using (GraphicsPath path = this.GetFormPath(clientRectangle))
                    {
                        region.Exclude(path);
                        base.Invalidate(region);
                    }
                }
            }
        }

        internal void InvokeDelayed(MethodInvoker method)
        {
            this.InvokeDelayed(method, 10);
        }

        internal void InvokeDelayed(MethodInvoker method, int timeOut)
        {
            Timer timer = new Timer();
            timer = new Timer {
                Tag = method,
                Interval = timeOut
            };
            timer.Tick += new EventHandler(this.DelayedInvokeTimerTick);
            timer.Start();
        }

        protected virtual bool IsCustomFormStyleEnabled() => 
            this.m_EnableCustomStyle;

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            this.InvalidateRibbonCaption();
        }

        protected virtual void OnBackgroundImageUnderCaptionChanged(bool oldValue, bool newValue)
        {
            if (base.IsHandleCreated)
            {
                base.Invalidate();
                this.RedrawNonClient();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (this.ShouldForwardCornerEvents())
            {
                Point point = base.PointToClient(Control.MousePosition);
                if ((point.X <= this.m_DisplayRectangleReductionHorizontal) || (point.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal)))
                {
                    this.RibbonControl.RibbonStrip.InvokeClick(e);
                }
            }
            base.OnClick(e);
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            if (e.Control is FastReport.DevComponents.DotNetBar.RibbonControl)
            {
                this.m_RibbonControl = e.Control as FastReport.DevComponents.DotNetBar.RibbonControl;
                this.m_RibbonControl.CanSupportGlass = this.IsGlassEnabled;
                this.UpdateRibbonSystemCaptionItem();
                this.UpdateGlass();
            }
            base.OnControlAdded(e);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            if (ReferenceEquals(e.Control, this.m_RibbonControl))
            {
                this.m_RibbonControl.CanSupportGlass = false;
                this.m_RibbonControl = null;
            }
            base.OnControlRemoved(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            this.InvalidateRibbonCaption();
        }

        protected virtual void OnEnableCustomStyleChanged()
        {
            base.Region = null;
            FormBorderStyle formBorderStyle = base.FormBorderStyle;
            base.FormBorderStyle = FormBorderStyle.None;
            base.FormBorderStyle = formBorderStyle;
            if (this.IsGlassEnabled)
            {
                WinApi.ExtendGlass(base.Handle, 0);
            }
        }

        private void OnFlattenMDIBorderChanged()
        {
            if (base.IsMdiContainer && base.IsHandleCreated)
            {
                BarUtilities.ChangeMDIClientBorder(this, this.m_FlattenMDIBorder);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (base.IsMdiContainer)
            {
                BarUtilities.ChangeMDIClientBorder(this, this.m_FlattenMDIBorder);
            }
            this.UpdateGlass();
            base.OnHandleCreated(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.UpdateFormStyling();
            this.m_IsLoaded = true;
            if (this.m_TrackWindowStateSetting)
            {
                base.WindowState = this.m_WindowStateDelayed;
                this.m_TrackWindowStateSetting = false;
            }
        }

        protected override void OnMdiChildActivate(EventArgs e)
        {
            this.InvalidateRibbonCaption();
            base.OnMdiChildActivate(e);
            if (this.IsGlassEnabled && (WinApi.GetMenu(base.Handle) != IntPtr.Zero))
            {
                WinApi.SetMenu(base.Handle, IntPtr.Zero);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if ((this.ShouldForwardCornerEvents() && ((e.X <= this.m_DisplayRectangleReductionHorizontal) || (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal)))) && (e.Y <= this.m_DisplayRectangleReductionHorizontal))
            {
                MouseEventArgs args = e;
                if (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal))
                {
                    args = new MouseEventArgs(e.Button, e.Clicks, e.X - (this.m_DisplayRectangleReductionHorizontal * 2), e.Y, e.Delta);
                }
                this.RibbonControl.RibbonStrip.InvokeMouseDown(args);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.ShouldForwardCornerEvents() && ((e.X <= this.m_DisplayRectangleReductionHorizontal) || (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal))))
            {
                MouseEventArgs args = e;
                if (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal))
                {
                    args = new MouseEventArgs(e.Button, e.Clicks, e.X - (this.m_DisplayRectangleReductionHorizontal * 2), e.Y, e.Delta);
                }
                this.RibbonControl.RibbonStrip.InvokeMouseMove(args);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if ((this.ShouldForwardCornerEvents() && ((e.X <= this.m_DisplayRectangleReductionHorizontal) || (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal)))) && (e.Y <= this.m_DisplayRectangleReductionHorizontal))
            {
                MouseEventArgs args = e;
                if (e.X >= (base.ClientRectangle.Width - this.m_DisplayRectangleReductionHorizontal))
                {
                    args = new MouseEventArgs(e.Button, e.Clicks, e.X - (this.m_DisplayRectangleReductionHorizontal * 2), e.Y, e.Delta);
                }
                this.RibbonControl.RibbonStrip.InvokeMouseUp(args);
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.HasCustomRegion)
            {
                base.Region ??= this.GetRegion();
            }
            if (this.IsGlassEnabled && (this.m_GlassHeight > 0))
            {
                e.Graphics.SetClip(new Rectangle(0, 0, base.Width, this.m_GlassHeight), CombineMode.Exclude);
            }
            if (!this.RightToLeftLayout)
            {
                base.OnPaint(e);
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillRectangle(brush, new Rectangle(0, 0, base.Width, base.Height));
                }
            }
            if (this.PaintClientBorder && !this.IsGlassEnabled)
            {
                this.PaintFormBorder(e);
            }
            if (this.PaintRibbonCaption && !this.IsGlassEnabled)
            {
                this.PaintCaptionParts(e.Graphics);
            }
        }

        protected override unsafe void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (this.IsGlassEnabled && (this.m_GlassHeight > 0))
            {
                g.SetClip(new Rectangle(0, 0, base.Width, this.m_GlassHeight), CombineMode.Exclude);
            }
            if (!this._BackgroundImageUnderCaption || (this.BackgroundImage == null))
            {
                base.OnPaintBackground(e);
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    g.FillRectangle(brush, base.ClientRectangle);
                }
                Rectangle clientRectangle = base.ClientRectangle;
                NonClientInfo nonClientInfo = this.GetNonClientInfo();
                Rectangle* rectanglePtr1 = &clientRectangle;
                rectanglePtr1.Y -= nonClientInfo.CaptionTotalHeight;
                Rectangle* rectanglePtr2 = &clientRectangle;
                rectanglePtr2.Height += nonClientInfo.CaptionTotalHeight;
                BarFunctions.PaintBackgroundImage(g, clientRectangle, this.BackgroundImage, this.GetBackgroundImagePosition(this.BackgroundImageLayout), 0xff);
            }
        }

        protected virtual void OnRenderFormIconChanged(bool oldValue, bool newValue)
        {
            if (base.IsHandleCreated)
            {
                if (this.m_RibbonControl != null)
                {
                    this.m_RibbonControl.RibbonStrip.GetBaseItemContainer().NeedRecalcSize = true;
                }
                this.RedrawNonClient();
            }
        }

        protected virtual void OnRenderFormTextChanged(bool oldValue, bool newValue)
        {
            if (base.IsHandleCreated)
            {
                this.RedrawNonClient();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            if (this.HasCustomRegion)
            {
                base.Region = this.GetRegion();
                base.Invalidate();
            }
            base.OnResize(e);
        }

        protected override void OnStyleChanged(EventArgs e)
        {
            this.UpdateRibbonSystemCaptionItem();
            this.UpdateFormControlStyle();
            base.OnStyleChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.InvalidateRibbonCaption();
        }

        protected virtual void OnWindowsGlassStateChanged()
        {
        }

        protected virtual void PaintCaptionParts(Graphics g)
        {
            if (((this.m_RibbonControl != null) && this.m_RibbonControl.CaptionVisible) && (this.m_DisplayRectangleReductionHorizontal > 2))
            {
                RibbonControlRendererEventArgs e = new RibbonControlRendererEventArgs(g, this.m_RibbonControl, this.IsGlassEnabled) {
                    ItemPaintArgs = this.m_RibbonControl.RibbonStrip.GetItemPaintArgs(g)
                };
                BaseRenderer renderer = this.m_RibbonControl.RibbonStrip.GetRenderer();
                if (renderer != null)
                {
                    Region clip = g.Clip;
                    Rectangle bounds = new Rectangle(1, 1, base.Width - 3, base.Height - 3);
                    eDotNetBarStyle effectiveStyle = this.m_RibbonControl.EffectiveStyle;
                    if (effectiveStyle == eDotNetBarStyle.Office2010)
                    {
                        bounds = new Rectangle(2, 2, base.Width - 5, base.Height - 4);
                    }
                    else if (StyleManager.IsMetro(effectiveStyle))
                    {
                        bounds = new Rectangle(1, 1, base.Width - 3, base.Height - 3);
                    }
                    Region region = this.GetRegion(bounds);
                    Rectangle rect = new Rectangle(bounds.X, this.m_RibbonControl.RibbonStrip.CaptionBounds.Height + 5, bounds.Width, base.Height - (this.m_RibbonControl.RibbonStrip.CaptionBounds.Height + 2));
                    g.SetClip(region, CombineMode.Replace);
                    g.SetClip(rect, CombineMode.Exclude);
                    g.TranslateTransform(1f, 1f);
                    renderer.DrawRibbonControlBackground(e);
                    renderer.DrawQuickAccessToolbarBackground(e);
                    if (StyleManager.IsMetro(effectiveStyle))
                    {
                        if (this.m_RibbonControl.GetApplicationButton() != null)
                        {
                            ButtonItem applicationButton = this.m_RibbonControl.GetApplicationButton() as ButtonItem;
                            g.TranslateTransform(-1f, 0f);
                            if ((applicationButton != null) && applicationButton.Displayed)
                            {
                                g.SetClip(region, CombineMode.Replace);
                                renderer.DrawButtonItem(new ButtonItemRendererEventArgs(g, applicationButton, this.m_RibbonControl.RibbonStrip.GetItemPaintArgs(g)));
                                if (this.m_RibbonControl.Expanded)
                                {
                                    g.TranslateTransform(0f, 1f);
                                    renderer.DrawButtonItem(new ButtonItemRendererEventArgs(g, applicationButton, this.m_RibbonControl.RibbonStrip.GetItemPaintArgs(g)));
                                }
                            }
                        }
                        g.ResetTransform();
                        if (this.m_RibbonControl.TabGroups.Count > 0)
                        {
                            g.SetClip(region, CombineMode.Replace);
                            g.TranslateTransform((float) this.m_RibbonControl.Left, 0f);
                            this.m_RibbonControl.RibbonStrip.PaintTabGroups(this.m_RibbonControl.RibbonStrip.GetItemPaintArgs(g));
                            g.ResetTransform();
                        }
                        Office2007ColorTable colorTable = ((Office2007Renderer) renderer).ColorTable;
                        if (this.m_RibbonControl.Expanded && !colorTable.RibbonControl.OuterBorder.Start.IsEmpty)
                        {
                            using (Pen pen = new Pen(colorTable.RibbonControl.OuterBorder.Start))
                            {
                                g.DrawLine(pen, base.Width - 5, this.m_RibbonControl.RibbonStrip.Height, base.Width - 1, this.m_RibbonControl.RibbonStrip.Height);
                                g.DrawLine(pen, (int) (base.Width - 5), (int) (this.m_RibbonControl.Height - this.m_RibbonControl.Padding.Bottom), (int) (base.Width - 1), (int) (this.m_RibbonControl.Height - this.m_RibbonControl.Padding.Bottom));
                                g.DrawLine(pen, 1, this.m_RibbonControl.Height - this.m_RibbonControl.Padding.Bottom, 5, this.m_RibbonControl.Height - this.m_RibbonControl.Padding.Bottom);
                            }
                        }
                        if ((StyleManager.Style == eStyle.OfficeMobile2014) && !colorTable.RibbonControl.TabsBackground.IsEmpty)
                        {
                            DisplayHelp.FillRectangle(g, new Rectangle(base.Width - 14, this.m_RibbonControl.RibbonStrip.CaptionBounds.Height, 14, (this.m_RibbonControl.RibbonStrip.Height - this.m_RibbonControl.RibbonStrip.CaptionBounds.Height) + 1), colorTable.RibbonControl.TabsBackground);
                            DisplayHelp.FillRectangle(g, new Rectangle(1, this.m_RibbonControl.RibbonStrip.CaptionBounds.Height, 5, this.m_RibbonControl.RibbonStrip.Height - this.m_RibbonControl.RibbonStrip.CaptionBounds.Height), colorTable.RibbonControl.TabsBackground);
                        }
                    }
                    g.ResetTransform();
                    if ((this.m_RibbonControl.BackgroundImage != null) && !this.m_RibbonControl.RibbonStrip.IsBackstageOpen)
                    {
                        Rectangle targetRect = new Rectangle(1, 1, base.Width - 2, this.m_RibbonControl.RibbonStrip.Height - this.m_RibbonControl.Padding.Bottom);
                        BarFunctions.PaintBackgroundImage(g, targetRect, this.m_RibbonControl.BackgroundImage, this.m_RibbonControl.BackgroundImagePosition, 0xff);
                    }
                    Bar statusBar = this.GetStatusBar();
                    if ((statusBar != null) && (BarFunctions.IsOffice2007Style(statusBar.Style) && !statusBar.IsThemed))
                    {
                        renderer = statusBar.GetRenderer();
                        if (renderer != null)
                        {
                            g.SetClip(region, CombineMode.Replace);
                            ToolbarRendererEventArgs args2 = new ToolbarRendererEventArgs(statusBar, g, new Rectangle(0, statusBar.Top, base.Width, statusBar.Height + 4)) {
                                ItemPaintArgs = statusBar.GetItemPaintArgs(g)
                            };
                            args2.ItemPaintArgs.CachedPaint = true;
                            renderer.DrawToolbarBackground(args2);
                        }
                    }
                    g.Clip = clip;
                    if (clip != null)
                    {
                        clip.Dispose();
                    }
                    region.Dispose();
                }
            }
        }

        protected virtual void PaintFormBorder(PaintEventArgs e)
        {
            this.PaintFormBorder(e.Graphics, this.BorderSize);
        }

        protected virtual void PaintFormBorder(Graphics g, int borderSize)
        {
            if (!this.IsGlassEnabled)
            {
                if (!this.BackColor.IsEmpty && (this.BackColor != Color.Transparent))
                {
                    Rectangle clientRectangle = base.ClientRectangle;
                    clientRectangle.Inflate(1, 1);
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillRectangle(brush, clientRectangle);
                    }
                }
                this.PaintNonClientBackgroundImage(g, base.ClientRectangle);
                Color[] borderColors = this.GetBorderColors(borderSize);
                Rectangle bounds = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
                SmoothingMode smoothingMode = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.None;
                if (borderColors.Length > 1)
                {
                    using (SolidBrush brush2 = new SolidBrush(borderColors[borderColors.Length - 1]))
                    {
                        g.FillRectangle(brush2, new Rectangle(0, 0, 8, 8));
                        g.FillRectangle(brush2, new Rectangle(base.Width - 8, 0, 8, 8));
                    }
                }
                int index = 0;
                for (int i = 0; i < borderSize; i++)
                {
                    Color color = borderColors[index];
                    using (GraphicsPath path = this.GetFormPath(bounds))
                    {
                        DisplayHelp.DrawGradientPathBorder(g, path, color, Color.Empty, 90, 1);
                    }
                    bounds.Inflate(-1, -1);
                    if (index < (borderColors.Length - 1))
                    {
                        index++;
                    }
                }
                if ((this.m_RibbonControl != null) && (this.m_RibbonControl.Visible && (this.m_RibbonControl.Expanded && (StyleManager.IsMetro(StyleManager.Style) && (GlobalManager.Renderer is Office2007Renderer)))))
                {
                    Point point = base.PointToClient(this.m_RibbonControl.RibbonStrip.PointToScreen(new Point(0, this.m_RibbonControl.RibbonStrip.Height)));
                    using (SolidBrush brush3 = new SolidBrush(((Office2007Renderer) GlobalManager.Renderer).ColorTable.RibbonControl.PanelTopBackground.Start))
                    {
                        Rectangle rect = new Rectangle(1, point.Y, borderSize - 1, (this.m_RibbonControl.Height - this.m_RibbonControl.RibbonStrip.Height) - this.m_RibbonControl.Padding.Bottom);
                        g.FillRectangle(brush3, rect);
                        rect.X = base.Width - borderSize;
                        g.FillRectangle(brush3, rect);
                    }
                }
                g.SmoothingMode = smoothingMode;
            }
        }

        protected virtual void PaintNonClientBackgroundImage(Graphics g, Rectangle targetRectangle)
        {
            if (this._BackgroundImageUnderCaption && (this.BackgroundImage != null))
            {
                BarFunctions.PaintBackgroundImage(g, targetRectangle, this.BackgroundImage, this.GetBackgroundImagePosition(this.BackgroundImageLayout), 0xff);
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                FastReport.DevComponents.DotNetBar.RibbonControl ribbonControl = this.RibbonControl;
                if (ribbonControl != null)
                {
                    ApplicationButton applicationButton = ribbonControl.GetApplicationButton() as ApplicationButton;
                    if ((applicationButton != null) && applicationButton.ProcessEscapeKey(keyData))
                    {
                        return true;
                    }
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        protected virtual void Redraw()
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                WinApi.RedrawWindow(base.Handle, IntPtr.Zero, IntPtr.Zero, WinApi.RedrawWindowFlags.RDW_ALLCHILDREN | WinApi.RedrawWindowFlags.RDW_INTERNALPAINT | WinApi.RedrawWindowFlags.RDW_INVALIDATE | WinApi.RedrawWindowFlags.RDW_UPDATENOW);
            }
        }

        protected virtual void RedrawBorder()
        {
            Region region = new Region();
            Size size = new Size(SystemInformation.Border3DSize.Width, SystemInformation.Border3DSize.Height);
            region.Union(new Rectangle(0, 0, base.Width, size.Height));
            region.Union(new Rectangle(base.Height - size.Height, 0, base.Width, size.Height));
            region.Union(new Rectangle(0, 0, size.Width, base.Height));
            region.Union(new Rectangle(base.Width - size.Width, 0, size.Width, base.Height));
            base.Invalidate(region, true);
            region.Dispose();
            base.Update();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void RedrawNonClient()
        {
            WinApi.RedrawWindow(base.Handle, IntPtr.Zero, IntPtr.Zero, WinApi.RedrawWindowFlags.RDW_FRAME | WinApi.RedrawWindowFlags.RDW_INVALIDATE | WinApi.RedrawWindowFlags.RDW_UPDATENOW);
        }

        protected virtual unsafe Rectangle ReduceDisplayRectangle(Rectangle r)
        {
            if (this.IsCustomFormStyleEnabled() && !this.IsGlassEnabled)
            {
                r.Inflate(-this.m_DisplayRectangleReductionHorizontal, 0);
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.Y += this.m_DisplayRectangleReductionTop;
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Height -= this.m_DisplayRectangleReductionTop + this.m_DisplayRectangleReductionBottom;
            }
            return r;
        }

        private void RefreshGlassState()
        {
            if (this.m_RibbonControl != null)
            {
                this.m_RibbonControl.CanSupportGlass = this.IsGlassEnabled;
            }
            this.UpdateFormGlassState();
            this.UpdateFormBackColor();
            if (this.IsGlassEnabled && (this.WindowState == FormWindowState.Maximized))
            {
                this.WindowState = FormWindowState.Normal;
                this.EnableGlass = false;
                Application.DoEvents();
                this.EnableGlass = true;
                this.WindowState = FormWindowState.Maximized;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void ResetBackColor()
        {
            base.ResetBackColor();
            this._BackColorSet = false;
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.IsCustomFormStyleEnabled() && (this.m_TrackSetBoundsCore || (base.DesignMode && (((specified & BoundsSpecified.Height) == BoundsSpecified.Height) || ((specified & BoundsSpecified.Width) == BoundsSpecified.Width)))))
            {
                if ((width != base.Width) || (height != base.Height))
                {
                    this.AdjustBounds(ref width, ref height, specified);
                }
                this.m_TrackSetBoundsCore = false;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        protected override void SetClientSizeCore(int x, int y)
        {
            bool flag = true;
            if (!base.DesignMode && this.IsCustomFormStyleEnabled())
            {
                flag = this.SetClientSizeCoreCustom(x, y);
            }
            if (flag)
            {
                base.SetClientSizeCore(x, y);
            }
        }

        protected virtual bool SetClientSizeCoreCustom(int x, int y)
        {
            this.m_TrackSetBoundsCore = true;
            if (!this.IsGlassEnabled)
            {
                base.Size = new Size(x, y);
            }
            else
            {
                Size systemFormBorderSize = this.GetSystemFormBorderSize();
                base.Size = new Size(x + (systemFormBorderSize.Width * 2), (y + (systemFormBorderSize.Height * 2)) + SystemInformation.CaptionHeight);
            }
            System.Type type = typeof(Control);
            try
            {
                object[] args = new object[] { x };
                type.InvokeMember("clientWidth", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, args);
                object[] objArray2 = new object[] { y };
                type.InvokeMember("clientHeight", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, objArray2);
            }
            catch
            {
            }
            this.OnClientSizeChanged(EventArgs.Empty);
            return false;
        }

        private bool ShouldForwardCornerEvents() => 
            (this.WindowState == FormWindowState.Maximized) && ((this.RibbonControl != null) && !this.IsGlassEnabled);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.UpdateFormStyling();
            this.UpdateRibbonSystemCaptionItem();
        }

        private void UpdateFormBackColor()
        {
            if (!this._BackColorSet)
            {
                if (!this.IsCustomFormStyleEnabled())
                {
                    base.BackColor = SystemColors.Control;
                }
                else if (GlobalManager.Renderer is Office2007Renderer)
                {
                    base.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
                }
            }
        }

        protected virtual void UpdateFormControlStyle()
        {
            if (!this.IsCustomFormStyleEnabled())
            {
                if (base.GetStyle(ControlStyles.AllPaintingInWmPaint))
                {
                    base.SetStyle((ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw) | DisplayHelp.DoubleBufferFlag, false);
                }
            }
            else if (!base.GetStyle(ControlStyles.AllPaintingInWmPaint))
            {
                base.SetStyle(((ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw) | DisplayHelp.DoubleBufferFlag) | ControlStyles.UserPaint, true);
            }
        }

        protected void UpdateFormGlassState()
        {
            bool glassEnabled = this.GetGlassEnabled();
            bool flag2 = this.m_IsGlassEnabled != glassEnabled;
            this.m_IsGlassEnabled = glassEnabled;
            bool flag3 = false;
            if (base.IsMdiContainer && ((base.ActiveMdiChild != null) && (base.ActiveMdiChild.WindowState == FormWindowState.Maximized)))
            {
                base.ActiveMdiChild.WindowState = FormWindowState.Normal;
                flag3 = true;
            }
            string text = this.Text;
            NativeFunctions.SetWindowPos(base.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x37);
            if (this.IsGlassEnabled)
            {
                base.Region = null;
                if (this.m_RibbonControl != null)
                {
                    this.m_RibbonControl.Region = null;
                }
                this.UpdateGlass();
            }
            if (flag3 && (base.IsMdiContainer && (base.ActiveMdiChild != null)))
            {
                base.ActiveMdiChild.WindowState = FormWindowState.Maximized;
            }
            this.Text = text;
            if (this.IsGlassEnabled && (flag2 && (this.WindowState != FormWindowState.Minimized)))
            {
                FormWindowState windowState = this.WindowState;
                this.WindowState = FormWindowState.Minimized;
                this.WindowState = windowState;
            }
            if (flag2)
            {
                this.OnWindowsGlassStateChanged();
            }
        }

        protected virtual void UpdateFormStyling()
        {
            base.Region = !this.HasCustomRegion ? null : this.GetRegion();
            this.UpdateFormBackColor();
            if (this.IsGlassEnabled)
            {
                if (StyleManager.IsMetro(StyleManager.PreviousStyle))
                {
                    this.RefreshGlassState();
                }
                else
                {
                    this.UpdateGlass();
                }
            }
            this.UpdateMdiClientBackgroundImage();
            base.Invalidate();
        }

        internal void UpdateGlass()
        {
            if (this.IsGlassEnabled && (BarFunctions.IsHandleValid(this) && this.EnableGlassExtend))
            {
                int glassHeight = 0;
                glassHeight = ((this.m_RibbonControl == null) || !this.m_RibbonControl.CaptionVisible) ? this.GetNonClientInfo().BottomBorder : this.m_RibbonControl.RibbonStrip.GetGlassCaptionHeight();
                WinApi.ExtendGlass(base.Handle, glassHeight);
                this.m_GlassHeight = glassHeight;
            }
        }

        private void UpdateMdiClientBackgroundImage()
        {
            if (base.IsMdiContainer)
            {
                MdiClient mdiClient = BarFunctions.GetMdiClient(this);
                if (mdiClient != null)
                {
                    if (GlobalManager.Renderer is Office2007Renderer)
                    {
                        mdiClient.BackgroundImage = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.MdiClientBackgroundImage;
                    }
                    if (StyleManager.IsMetro(StyleManager.Style) && (mdiClient != null))
                    {
                        mdiClient.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
                    }
                }
            }
        }

        private void UpdateRibbonSystemCaptionItem()
        {
            SystemCaptionItem systemCaptionItem = this.GetSystemCaptionItem();
            if (systemCaptionItem != null)
            {
                systemCaptionItem.MinimizeVisible = base.MinimizeBox;
                systemCaptionItem.RestoreMaximizeVisible = (!this.IsGlassEnabled || (!base.MinimizeBox || (base.FormBorderStyle != FormBorderStyle.Sizable))) ? base.MaximizeBox : true;
                systemCaptionItem.HelpVisible = base.HelpButton;
                systemCaptionItem.Visible = base.ControlBox;
                this.m_RibbonControl.RecalcLayout();
            }
        }

        protected virtual bool WindowsMessageDwmCompositionChanged(ref Message m)
        {
            this.InvokeDelayed(delegate {
                this.RefreshGlassState();
            }, 800);
            return false;
        }

        protected virtual bool WindowsMessageInitMenuPopup(ref Message m)
        {
            base.WndProc(ref m);
            base.Invalidate(true);
            return false;
        }

        private bool WindowsMessageMdiActivate(ref Message m)
        {
            if ((this.IsGlassEnabled && (this.m_RibbonControl != null)) && (WinApi.GetMenu(base.Handle) != IntPtr.Zero))
            {
                WinApi.SetMenu(base.Handle, IntPtr.Zero);
            }
            return true;
        }

        protected virtual bool WindowsMessageMdiRefreshMenu(ref Message m) => 
            false;

        protected virtual bool WindowsMessageMdiSetMenu(ref Message m) => 
            false;

        protected virtual bool WindowsMessageMouseActivate(ref Message m)
        {
            base.Activate();
            return true;
        }

        protected virtual bool WindowsMessageNCActivate(ref Message m)
        {
            this.m_NonClientActive = m.WParam != IntPtr.Zero;
            if ((this.m_RibbonControl == null) || (!StyleManager.IsMetro(this.m_RibbonControl.EffectiveStyle) || ((this.m_RibbonControl.GetApplicationButton() == null) || !this.m_RibbonControl.GetApplicationButton().Expanded)))
            {
                this.CreateCashedCaptionBitmap();
                IntPtr lParam = m.LParam;
                m.LParam = new IntPtr(-1);
                base.WndProc(ref m);
                m.LParam = lParam;
                this.DrawCashedCaptionBitmap();
                if (!this.m_NonClientActive && (BarFunctions.IsWindowsXP && ((this.WindowState == FormWindowState.Maximized) && (this.m_RibbonControl != null))))
                {
                    this.m_RibbonControl.Invalidate(true);
                }
                return false;
            }
            NativeFunctions.LockWindowUpdate(base.Handle);
            base.WndProc(ref m);
            NativeFunctions.LockWindowUpdate(IntPtr.Zero);
            if (this.WindowState == FormWindowState.Maximized)
            {
                ApplicationButton applicationButton = this.m_RibbonControl.GetApplicationButton() as ApplicationButton;
                if ((applicationButton != null) && (applicationButton.BackstageTab != null))
                {
                    applicationButton.BackstageTab.Refresh();
                }
                this.m_RibbonControl.Refresh();
            }
            return false;
        }

        protected virtual bool WindowsMessageNCCalcSize(ref Message m)
        {
            if (m.WParam == IntPtr.Zero)
            {
                WinApi.RECT rect = (WinApi.RECT) Marshal.PtrToStructure(m.LParam, typeof(WinApi.RECT));
                Marshal.StructureToPtr(WinApi.RECT.FromRectangle(this.GetClientRectangle(rect.ToRectangle())), m.LParam, false);
                m.Result = IntPtr.Zero;
            }
            else
            {
                WinApi.NCCALCSIZE_PARAMS structure = (WinApi.NCCALCSIZE_PARAMS) Marshal.PtrToStructure(m.LParam, typeof(WinApi.NCCALCSIZE_PARAMS));
                WinApi.WINDOWPOS windowpos = (WinApi.WINDOWPOS) Marshal.PtrToStructure(structure.lppos, typeof(WinApi.WINDOWPOS));
                WinApi.RECT rect3 = WinApi.RECT.FromRectangle(this.GetClientRectangle(new Rectangle(windowpos.x, windowpos.y, windowpos.cx, windowpos.cy)));
                structure.rgrc0 = rect3;
                structure.rgrc1 = rect3;
                Marshal.StructureToPtr(structure, m.LParam, false);
                m.Result = new IntPtr(0x400);
            }
            return false;
        }

        protected virtual bool WindowsMessageNCDblClk(ref Message m) => 
            true;

        protected virtual unsafe bool WindowsMessageNCHitTest(ref Message m)
        {
            int x = WinApi.LOWORD(m.LParam);
            int y = WinApi.HIWORD(m.LParam);
            Point pt = base.PointToClient(new Point(x, y));
            int height = 5;
            int num4 = 1;
            int num5 = 5;
            NonClientInfo nonClientInfo = this.GetNonClientInfo();
            if (this.IsGlassEnabled)
            {
                height = nonClientInfo.LeftBorder;
                IntPtr zero = IntPtr.Zero;
                WinApi.DwmDefWindowProc(base.Handle, m.Msg, m.WParam, m.LParam, out zero);
                int num6 = WinApi.ToInt(zero);
                if ((num6 == 8) || ((num6 == 9) || ((num6 == 20) || ((num6 == 9) || (num6 == 0x15)))))
                {
                    m.Result = zero;
                    this.m_GlassHitTestTrack = true;
                    return false;
                }
                Point* pointPtr1 = &pt;
                pointPtr1.X += nonClientInfo.LeftBorder;
            }
            Rectangle empty = Rectangle.Empty;
            if (this.IsSizable)
            {
                empty = new Rectangle(this.m_TopLeftCornerSize, 0, base.Width - (this.m_BottomLeftCornerSize + this.m_BottomRightCornerSize), height);
                if (empty.Contains(pt))
                {
                    m.Result = new IntPtr(12);
                    return false;
                }
                empty = new Rectangle(this.m_BottomLeftCornerSize, base.Height - height, base.Width - (this.m_BottomLeftCornerSize + this.m_BottomRightCornerSize), height);
                if (empty.Contains(pt))
                {
                    m.Result = new IntPtr(15);
                    return false;
                }
                if (this.RightToLeftLayout && (this.RightToLeft == RightToLeft.Yes))
                {
                    empty = new Rectangle(base.Width - this.m_TopRightCornerSize, 0, this.m_TopRightCornerSize + num4, this.m_TopRightCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(13);
                        return false;
                    }
                    empty = new Rectangle(0, 0, this.m_TopLeftCornerSize + num4, this.m_TopLeftCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(14);
                        return false;
                    }
                    empty = new Rectangle(base.Width - this.m_BottomRightCornerSize, base.Height - this.m_BottomRightCornerSize, this.m_BottomRightCornerSize + num4, this.m_BottomRightCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(0x10);
                        return false;
                    }
                    empty = new Rectangle(0, base.Height - this.m_BottomLeftCornerSize, this.m_BottomLeftCornerSize + num4, this.m_BottomLeftCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(0x11);
                        return false;
                    }
                    empty = new Rectangle(base.Width - height, 0, height, base.Height);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(10);
                        return false;
                    }
                    empty = new Rectangle(0, 0, height, base.Height);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(11);
                        return false;
                    }
                }
                else
                {
                    empty = new Rectangle(0, 0, this.m_TopLeftCornerSize + num4, this.m_TopLeftCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(13);
                        return false;
                    }
                    empty = new Rectangle(base.Width - this.m_TopRightCornerSize, 0, this.m_TopRightCornerSize + num4, this.m_TopRightCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(14);
                        return false;
                    }
                    empty = new Rectangle(0, base.Height - this.m_BottomLeftCornerSize, this.m_BottomLeftCornerSize + num4, this.m_BottomLeftCornerSize + num4);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(0x10);
                        return false;
                    }
                    empty = new Rectangle(base.Width - this.m_BottomRightCornerSize, base.Height - this.m_BottomRightCornerSize, this.m_BottomRightCornerSize + num5, this.m_BottomRightCornerSize + num5);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(0x11);
                        return false;
                    }
                    empty = new Rectangle(0, 0, height, base.Height);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(10);
                        return false;
                    }
                    empty = new Rectangle(base.Width - height, 0, height, base.Height);
                    if (empty.Contains(pt))
                    {
                        m.Result = new IntPtr(11);
                        return false;
                    }
                }
            }
            FastReport.DevComponents.DotNetBar.RibbonControl ribbonControl = this.m_RibbonControl;
            if ((ribbonControl != null) && ((ribbonControl.EffectiveStyle == eDotNetBarStyle.Office2010) || ((ribbonControl.EffectiveStyle == eDotNetBarStyle.Windows7) || StyleManager.IsMetro(ribbonControl.EffectiveStyle))))
            {
                empty = new Rectangle((this.RightToLeft == RightToLeft.No) ? height : ((base.Width - height) - 0x18), height, 0x18, 0x18);
                if (empty.Contains(pt))
                {
                    m.Result = new IntPtr(5);
                    return false;
                }
            }
            if ((this.WindowState == FormWindowState.Maximized) && ((pt.X >= (base.ClientRectangle.Width - (height + 12))) && ((pt.Y <= ((base.ClientRectangle.Y + height) + 0x16)) && ((ribbonControl != null) && (ribbonControl.CaptionVisible && (this.GetSystemCaptionItem() != null))))))
            {
                SystemCaptionItem systemCaptionItem = this.GetSystemCaptionItem();
                if (systemCaptionItem.CloseEnabled && systemCaptionItem.Visible)
                {
                    m.Result = new IntPtr(1);
                    return false;
                }
            }
            if ((!BarFunctions.IsWindows7 || ((this.WindowState != FormWindowState.Maximized) || ((ribbonControl == null) || !ribbonControl.CaptionVisible))) || !ribbonControl.RibbonStrip.CaptionBounds.Contains(ribbonControl.RibbonStrip.PointToClient(new Point(x, y))))
            {
                return true;
            }
            m.Result = new IntPtr(2);
            return false;
        }

        protected virtual bool WindowsMessageNCLButtonDown(ref Message m) => 
            true;

        protected virtual bool WindowsMessageNCLButtonUp(ref Message m) => 
            true;

        protected virtual bool WindowsMessageNCMouseLeave(ref Message m)
        {
            if (this.m_GlassHitTestTrack)
            {
                IntPtr zero = IntPtr.Zero;
                WinApi.DwmDefWindowProc(base.Handle, 0x84, IntPtr.Zero, IntPtr.Zero, out zero);
                this.m_GlassHitTestTrack = false;
            }
            return true;
        }

        protected virtual bool WindowsMessageNCMouseMove(ref Message m) => 
            true;

        protected virtual bool WindowsMessageNCPaint(ref Message m)
        {
            if (this.IsGlassEnabled)
            {
                return true;
            }
            if (BarFunctions.IsVista && (!BarFunctions.IsWindows7 && this._NonClientPaintEnabled))
            {
                IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
                try
                {
                    using (Graphics graphics = Graphics.FromHdc(windowDC))
                    {
                        using (BufferedBitmap bitmap = new BufferedBitmap(graphics, new Rectangle(0, 0, base.Width, base.Height)))
                        {
                            bitmap.Graphics.SetClip(this.GetClientRectangle(new Rectangle(0, 0, base.Width, base.Height)), CombineMode.Exclude);
                            this.PaintFormBorder(new PaintEventArgs(bitmap.Graphics, Rectangle.Empty));
                            bitmap.Render(graphics, this.GetClientRectangle(new Rectangle(0, 0, base.Width, base.Height)));
                        }
                    }
                }
                finally
                {
                    WinApi.ReleaseDC(base.Handle, windowDC);
                }
            }
            m.Result = IntPtr.Zero;
            return false;
        }

        protected virtual bool WindowsMessageSetCursor(ref Message m)
        {
            IntPtr ptr2;
            if ((((!this.m_NonClientActive && ((WinApi.HIWORD(m.LParam) == 0x202) || (WinApi.HIWORD(m.LParam) == 0x201))) && (WinApi.LOWORD(m.LParam) == -2)) || this.IsGlassEnabled) || (!base.Enabled || BarUtilities.IsModalFormOpen))
            {
                return true;
            }
            this.m_NoStyleChangeProcessing = true;
            IntPtr windowLongPtr = WinApi.GetWindowLongPtr(base.Handle, -16);
            if (IntPtr.Size == 8)
            {
                long num = windowLongPtr.ToInt64();
                ptr2 = new IntPtr(num & ~(num & 0x10000000L));
            }
            else
            {
                int num2 = windowLongPtr.ToInt32();
                ptr2 = new IntPtr(num2 & ~(num2 & 0x10000000));
            }
            WinApi.SetWindowLongPtr(base.Handle, -16, ptr2);
            base.WndProc(ref m);
            WinApi.SetWindowLongPtr(base.Handle, -16, windowLongPtr);
            this.m_NoStyleChangeProcessing = false;
            return false;
        }

        protected virtual bool WindowsMessageSetIcon(ref Message m)
        {
            if ((this.WindowState != FormWindowState.Maximized) || base.IsMdiChild)
            {
                return true;
            }
            bool flag = WinApi.ModifyHwndStyle(m.HWnd, 0xc00000, 0);
            this.CreateCashedCaptionBitmap();
            base.WndProc(ref m);
            if (flag)
            {
                WinApi.ModifyHwndStyle(m.HWnd, 0, 0xc00000);
            }
            this.DrawCashedCaptionBitmap();
            return false;
        }

        protected virtual bool WindowsMessageSetText(ref Message m)
        {
            bool flag = WinApi.ModifyHwndStyle(m.HWnd, 0x10000000, 0);
            base.DefWndProc(ref m);
            if ((this.m_RibbonControl != null) && (this.m_RibbonControl.RibbonStrip != null))
            {
                this.m_RibbonControl.RibbonStrip.Refresh();
            }
            if (flag)
            {
                WinApi.ModifyHwndStyle(m.HWnd, 0, 0x10000000);
            }
            return false;
        }

        protected virtual bool WindowsMessageStyleChanged(ref Message m)
        {
            if (this.m_NoStyleChangeProcessing)
            {
                return true;
            }
            this.CreateCashedCaptionBitmap();
            base.WndProc(ref m);
            this.DrawCashedCaptionBitmap();
            return false;
        }

        protected virtual bool WindowsMessageWindowsPosChanged(ref Message m)
        {
            if ((this.WindowState != FormWindowState.Minimized) && (this.WindowState != FormWindowState.Maximized))
            {
                return true;
            }
            this.m_TrackSetBoundsCore = true;
            base.WndProc(ref m);
            this.m_TrackSetBoundsCore = true;
            return false;
        }

        protected override void WndProc(ref Message m)
        {
            if (!this.IsCustomFormStyleEnabled())
            {
                if (!this.m_IsGlassEnabled && WinApi.IsGlassEnabled)
                {
                    this.UpdateFormGlassState();
                }
                base.WndProc(ref m);
                return;
            }
            bool flag = true;
            int msg = m.Msg;
            if (msg > 0xa3)
            {
                if (msg > 0x222)
                {
                    if (msg <= 0x234)
                    {
                        if (msg == 560)
                        {
                            flag = this.WindowsMessageMdiSetMenu(ref m);
                        }
                        else if (msg == 0x234)
                        {
                            flag = this.WindowsMessageMdiRefreshMenu(ref m);
                        }
                    }
                    else if (msg == 0x2a2)
                    {
                        flag = this.WindowsMessageNCMouseLeave(ref m);
                    }
                    else if (msg == 0x31e)
                    {
                        flag = this.WindowsMessageDwmCompositionChanged(ref m);
                    }
                    goto TR_0005;
                }
                else if (msg != 0xae)
                {
                    if (msg == 0x117)
                    {
                        flag = this.WindowsMessageInitMenuPopup(ref m);
                    }
                    else if (msg == 0x222)
                    {
                        flag = this.WindowsMessageMdiActivate(ref m);
                    }
                    goto TR_0005;
                }
            }
            else if (msg > 0x21)
            {
                if (msg > 0x86)
                {
                    if (msg != 0x92)
                    {
                        switch (msg)
                        {
                            case 160:
                                flag = this.WindowsMessageNCMouseMove(ref m);
                                break;

                            case 0xa1:
                                flag = this.WindowsMessageNCLButtonDown(ref m);
                                break;

                            case 0xa2:
                                flag = this.WindowsMessageNCLButtonUp(ref m);
                                break;

                            case 0xa3:
                                flag = this.WindowsMessageNCDblClk(ref m);
                                break;

                            default:
                                break;
                        }
                        goto TR_0005;
                    }
                }
                else
                {
                    if (msg == 0x47)
                    {
                        flag = this.WindowsMessageWindowsPosChanged(ref m);
                    }
                    else
                    {
                        switch (msg)
                        {
                            case 0x7d:
                                flag = this.WindowsMessageStyleChanged(ref m);
                                break;

                            case 0x80:
                                flag = this.WindowsMessageSetIcon(ref m);
                                break;

                            case 0x83:
                                base.WndProc(ref m);
                                this.WindowsMessageNCCalcSize(ref m);
                                flag = false;
                                break;

                            case 0x84:
                                flag = this.WindowsMessageNCHitTest(ref m);
                                break;

                            case 0x85:
                                flag = this.WindowsMessageNCPaint(ref m);
                                break;

                            case 0x86:
                                flag = this.WindowsMessageNCActivate(ref m);
                                break;

                            default:
                                break;
                        }
                    }
                    goto TR_0005;
                }
            }
            else
            {
                if (msg == 12)
                {
                    flag = this.WindowsMessageSetText(ref m);
                }
                else if (msg == 20)
                {
                    flag = false;
                    m.Result = new IntPtr(1);
                }
                else
                {
                    switch (msg)
                    {
                        case 0x20:
                            flag = this.WindowsMessageSetCursor(ref m);
                            break;

                        case 0x21:
                            flag = this.WindowsMessageMouseActivate(ref m);
                            break;

                        default:
                            break;
                    }
                }
                goto TR_0005;
            }
            flag = false;
        TR_0005:
            if (flag)
            {
                base.WndProc(ref m);
            }
        }

        internal int DisplayRectangleReductionHorizontal =>
            this.m_DisplayRectangleReductionHorizontal;

        public override Color BackColor
        {
            get => 
                base.BackColor;
            set
            {
                base.BackColor = value;
                if ((value != SystemColors.Control) || !base.DesignMode)
                {
                    this._BackColorSet = true;
                }
            }
        }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether Windows Vista Glass support is enabled when form is running on Windows Vista with Glass support."), Browsable(true)]
        public virtual bool EnableGlass
        {
            get => 
                this.m_EnableGlass;
            set
            {
                if (this.m_EnableGlass != value)
                {
                    this.m_EnableGlass = value;
                    if (this.m_RibbonControl != null)
                    {
                        this.m_RibbonControl.CanSupportGlass = this.IsGlassEnabled;
                    }
                    if (this.m_IsGlassEnabled && (base.IsHandleCreated && !base.DesignMode))
                    {
                        bool flag = false;
                        if (base.IsMdiContainer && ((base.ActiveMdiChild != null) && (base.ActiveMdiChild.WindowState == FormWindowState.Maximized)))
                        {
                            flag = true;
                        }
                        NativeFunctions.SetWindowPos(base.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x37);
                        this.UpdateFormGlassState();
                        if (flag && (base.IsMdiContainer && (base.ActiveMdiChild != null)))
                        {
                            base.ActiveMdiChild.WindowState = FormWindowState.Maximized;
                        }
                    }
                }
            }
        }

        [Browsable(false)]
        protected virtual FastReport.DevComponents.DotNetBar.RibbonControl RibbonControl
        {
            get => 
                this.m_RibbonControl;
            set
            {
                this.m_RibbonControl = value;
                if (this.m_RibbonControl != null)
                {
                    this.UpdateRibbonSystemCaptionItem();
                }
            }
        }

        protected virtual bool EnableGlassExtend =>
            true;

        internal int GlassHeight =>
            this.m_GlassHeight;

        [Browsable(true), DefaultValue(0)]
        public FormWindowState WindowState
        {
            get => 
                !this.m_TrackWindowStateSetting ? base.WindowState : this.m_WindowStateDelayed;
            set
            {
                base.WindowState = value;
                if ((value == FormWindowState.Maximized) && (!base.IsHandleCreated && !this.m_IsLoaded))
                {
                    base.StartPosition = FormStartPosition.CenterScreen;
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EnableCustomStyle
        {
            get => 
                this.m_EnableCustomStyle;
            set
            {
                this.m_EnableCustomStyle = value;
                this.OnEnableCustomStyleChanged();
            }
        }

        [Description("Indicates top left rounded corner size"), Category("Border"), Browsable(true), DefaultValue(6)]
        public int TopLeftCornerSize
        {
            get => 
                this.m_TopLeftCornerSize;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_TopLeftCornerSize = value;
                base.Region = null;
            }
        }

        [Category("Border"), Browsable(true), DefaultValue(6), Description("Indicates top right rounded corner size")]
        public int TopRightCornerSize
        {
            get => 
                this.m_TopRightCornerSize;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_TopRightCornerSize = value;
                base.Region = null;
            }
        }

        [Browsable(true), Description("Indicates bottom left rounded corner size"), DefaultValue(6), Category("Border")]
        public int BottomLeftCornerSize
        {
            get => 
                this.m_BottomLeftCornerSize;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_BottomLeftCornerSize = value;
                base.Region = null;
            }
        }

        [Browsable(true), Category("Border"), DefaultValue(6), Description("Indicates bottom right rounded corner size")]
        public int BottomRightCornerSize
        {
            get => 
                this.m_BottomRightCornerSize;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_BottomRightCornerSize = value;
                base.Region = null;
            }
        }

        protected virtual bool PaintClientBorder =>
            this._NonClientPaintEnabled && this.IsCustomFormStyleEnabled();

        protected virtual bool PaintRibbonCaption =>
            this._NonClientPaintEnabled && !ReferenceEquals(this.m_RibbonControl, null);

        internal int BorderSize =>
            this.GetBorderColors(0).Length;

        [DefaultValue(true), Description("Indicates whether 3D MDI border is removed."), Browsable(true), Category("Appearance")]
        public bool FlattenMDIBorder
        {
            get => 
                this.m_FlattenMDIBorder;
            set
            {
                this.m_FlattenMDIBorder = value;
                this.OnFlattenMDIBorderChanged();
            }
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle displayRectangle = base.DisplayRectangle;
                return this.ReduceDisplayRectangle(displayRectangle);
            }
        }

        protected virtual bool HasCustomRegion =>
            this.IsCustomFormStyleEnabled() && !this.IsGlassEnabled;

        internal bool NonClientActive
        {
            get => 
                this.m_NonClientActive;
            set => 
                this.m_NonClientActive = value;
        }

        [Browsable(false)]
        public bool IsGlassEnabled =>
            !base.DesignMode && (!base.IsMdiChild && (!StyleManager.IsMetro(StyleManager.Style) && (this.m_IsGlassEnabled && this.m_EnableGlass)));

        protected virtual bool IsSizable =>
            ((base.FormBorderStyle == FormBorderStyle.Sizable) || (base.FormBorderStyle == FormBorderStyle.SizableToolWindow)) ? (this.WindowState == FormWindowState.Normal) : false;

        internal bool TrackSetBoundsCore
        {
            get => 
                this.m_TrackSetBoundsCore;
            set => 
                this.m_TrackSetBoundsCore = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NonClientPaintEnabled
        {
            get => 
                this._NonClientPaintEnabled;
            set => 
                this._NonClientPaintEnabled = value;
        }

        [DefaultValue(false), Description("Indicates whether form BackgroundImage is pulled up and rendered under form caption as well."), Category("Behavior")]
        public bool BackgroundImageUnderCaption
        {
            get => 
                this._BackgroundImageUnderCaption;
            set
            {
                if (value != this._BackgroundImageUnderCaption)
                {
                    bool oldValue = this._BackgroundImageUnderCaption;
                    this._BackgroundImageUnderCaption = value;
                    this.OnBackgroundImageUnderCaptionChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether form icon is drawn. This is different from ShowIcon property which when set to false also removes the form icon from task-bar. Setting this property to false will keep form icon in task-bar but will hide on the form.")]
        public bool RenderFormIcon
        {
            get => 
                this._RenderFormIcon;
            set
            {
                if (value != this._RenderFormIcon)
                {
                    bool oldValue = this._RenderFormIcon;
                    this._RenderFormIcon = value;
                    this.OnRenderFormIconChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates whether form Text is rendered in form caption."), Category("Appearance"), DefaultValue(true)]
        public bool RenderFormText
        {
            get => 
                this._RenderFormText;
            set
            {
                if (value != this._RenderFormText)
                {
                    bool oldValue = this._RenderFormText;
                    this._RenderFormText = value;
                    this.OnRenderFormTextChanged(oldValue, value);
                }
            }
        }
    }
}

