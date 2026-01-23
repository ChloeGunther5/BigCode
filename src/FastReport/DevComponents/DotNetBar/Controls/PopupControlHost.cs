namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Security.Permissions;
    using System.Windows.Forms;

    internal class PopupControlHost : ToolStripDropDown
    {
        private ePopupResizeEdge _ResizeEdge;
        private Rectangle _ResizeGripBounds = Rectangle.Empty;
        private bool _CanResizeHostControl;
        private bool _CanResizePopup;
        private bool _RefreshSize;
        private static readonly Size ResizeGripSize = new Size(0x10, 0x10);
        private ResizeGripColors _ResizeGripColors;
        private bool _PopupUserSize;
        private BaseItemController _CloseButtonController;
        private bool _CloseButtonVisible = true;

        public PopupControlHost()
        {
            this.AutoSize = false;
            base.Padding = System.Windows.Forms.Padding.Empty;
            base.Margin = System.Windows.Forms.Padding.Empty;
        }

        private void ClosePopupButtonClick(object sender, EventArgs e)
        {
            base.Close(ToolStripDropDownCloseReason.CloseCalled);
        }

        private ResizeGripColors GetColors() => 
            this._ResizeGripColors;

        public Control GetHostedControl()
        {
            if (this.Items.Count > 0)
            {
                ToolStripControlHost host = this.Items[0] as ToolStripControlHost;
                if (host != null)
                {
                    return host.Control;
                }
            }
            return null;
        }

        protected void HostControlSizeChanged(object sender, EventArgs e)
        {
            if (!this._CanResizeHostControl)
            {
                this.UpdateContentBasedSize(-1);
            }
        }

        public bool IsResizeEnabled(ePopupResizeEdge edge) => 
            (this.ResizeEdge & edge) == edge;

        protected override void OnClosing(ToolStripDropDownClosingEventArgs e)
        {
            Control hostedControl = this.GetHostedControl();
            if (hostedControl != null)
            {
                hostedControl.SizeChanged -= new EventHandler(this.HostControlSizeChanged);
            }
            base.OnClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            this.ResizeGripBounds = Rectangle.Empty;
            if (this.IsResizeEnabled(ePopupResizeEdge.BottomLeft))
            {
                ResizeGripColors colors = this.GetColors();
                using (SolidBrush brush = new SolidBrush(colors.BackColor))
                {
                    e.Graphics.FillRectangle(brush, 1, base.Height - ResizeGripSize.Height, base.Width - 2, ResizeGripSize.Height - 1);
                }
                this.ResizeGripBounds = new Rectangle(1, base.Height - ResizeGripSize.Height, ResizeGripSize.Width, ResizeGripSize.Height);
                ResizeHandlePainter.DrawResizeHandle(e.Graphics, this.ResizeGripBounds, colors.GripLightColor, colors.GripColor, true);
            }
            else if (this.IsResizeEnabled(ePopupResizeEdge.BottomRight))
            {
                ResizeGripColors colors = this.GetColors();
                using (SolidBrush brush2 = new SolidBrush(colors.BackColor))
                {
                    e.Graphics.FillRectangle(brush2, 1, base.Height - ResizeGripSize.Height, base.Width - 2, ResizeGripSize.Height - 1);
                }
                this.ResizeGripBounds = new Rectangle((base.Width - ResizeGripSize.Width) - 1, base.Height - ResizeGripSize.Height, ResizeGripSize.Width, ResizeGripSize.Height);
                ResizeHandlePainter.DrawResizeHandle(e.Graphics, this.ResizeGripBounds, colors.GripLightColor, colors.GripColor, false);
            }
            base.OnPaint(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (!this._CanResizePopup)
            {
                this.UpdateHostControlSize();
                this._PopupUserSize = true;
            }
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.UnmanagedCode)]
        private bool ProcessGetMinMaxInfo(ref Message m)
        {
            Control hostedControl = this.GetHostedControl();
            if (hostedControl != null)
            {
                WinApi.MINMAXINFO structure = (WinApi.MINMAXINFO) Marshal.PtrToStructure(m.LParam, typeof(WinApi.MINMAXINFO));
                if (hostedControl.MaximumSize.Width != 0)
                {
                    structure.maxTrackSize.Width = hostedControl.MaximumSize.Width;
                }
                if (hostedControl.MaximumSize.Height != 0)
                {
                    structure.maxTrackSize.Height = hostedControl.MaximumSize.Height;
                }
                structure.minTrackSize = new Size(0x20, 0x20);
                if (hostedControl.MinimumSize.Width > structure.minTrackSize.Width)
                {
                    structure.minTrackSize.Width = hostedControl.MinimumSize.Width;
                }
                if (hostedControl.MinimumSize.Height > structure.minTrackSize.Height)
                {
                    structure.minTrackSize.Height = hostedControl.MinimumSize.Height;
                }
                Marshal.StructureToPtr(structure, m.LParam, false);
            }
            return true;
        }

        private bool ProcessNcHitTest(ref Message m, bool contentControl)
        {
            Point pt = base.PointToClient(new Point(WinApi.LOWORD(m.LParam), WinApi.HIWORD(m.LParam)));
            IntPtr ptr = new IntPtr(-1);
            if (this.ResizeGripBounds.Contains(pt))
            {
                if (this.IsResizeEnabled(ePopupResizeEdge.BottomLeft))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 0x10);
                    return true;
                }
                if (this.IsResizeEnabled(ePopupResizeEdge.BottomRight))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 0x11);
                    return true;
                }
                if (this.IsResizeEnabled(ePopupResizeEdge.TopLeft))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 13);
                    return true;
                }
                if (this.IsResizeEnabled(ePopupResizeEdge.TopRight))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 14);
                    return true;
                }
            }
            else
            {
                Rectangle clientRectangle = base.ClientRectangle;
                if ((pt.X > (clientRectangle.Right - 3)) && ((pt.X <= clientRectangle.Right) && this.IsResizeEnabled(ePopupResizeEdge.Right)))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 11);
                    return true;
                }
                if ((pt.Y > (clientRectangle.Bottom - 3)) && ((pt.Y <= clientRectangle.Bottom) && this.IsResizeEnabled(ePopupResizeEdge.Bottom)))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 15);
                    return true;
                }
                if ((pt.X > -1) && ((pt.X < 3) && this.IsResizeEnabled(ePopupResizeEdge.Left)))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 10);
                    return true;
                }
                if ((pt.Y > -1) && ((pt.Y < 3) && this.IsResizeEnabled(ePopupResizeEdge.Top)))
                {
                    m.Result = contentControl ? ptr : ((IntPtr) 12);
                    return true;
                }
            }
            return false;
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.UnmanagedCode)]
        public bool ProcessResizeGripMessages(ref Message m) => 
            this.ProcessResizeGripMessages(ref m, true);

        [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.UnmanagedCode)]
        private bool ProcessResizeGripMessages(ref Message m, bool contentControl) => 
            (this.ResizeEdge != ePopupResizeEdge.None) && ((m.Msg != 0x84) ? ((m.Msg == 0x24) && this.ProcessGetMinMaxInfo(ref m)) : this.ProcessNcHitTest(ref m, contentControl));

        public void Show(int x, int y)
        {
            this.Show(x, y, -1, -1);
        }

        public void Show(int x, int y, int width, int height)
        {
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                Office2007ColorTable colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
                this._ResizeGripColors = new ResizeGripColors(colorTable.Form.BackColor, colorTable.LegacyColors.SplitterBackground2, colorTable.LegacyColors.BarStripeColor);
            }
            else
            {
                this._ResizeGripColors = new ResizeGripColors(SystemColors.ButtonFace, Color.White, SystemColors.ControlDark);
            }
            Control hostedControl = this.GetHostedControl();
            if (hostedControl != null)
            {
                this._CanResizeHostControl = true;
                this._CanResizePopup = true;
                base.Size = new Size(1, 1);
                base.Show(x, y);
                this._CanResizeHostControl = false;
                this._CanResizePopup = false;
                this.UpdateContentBasedSize(width);
                if (!this._CloseButtonVisible || !this.IsResizeGripShown)
                {
                    if (this._CloseButtonController != null)
                    {
                        this._CloseButtonController.Dispose();
                        this._CloseButtonController = null;
                    }
                }
                else if (this._CloseButtonController == null)
                {
                    ButtonItem item = new ButtonItem {
                        Symbol = "",
                        SymbolSize = 8f,
                        Style = eDotNetBarStyle.StyleManagerControlled,
                        ButtonStyle = eButtonStyle.ImageAndText,
                        LeftInternal = 1
                    };
                    item.Click += new EventHandler(this.ClosePopupButtonClick);
                    this._CloseButtonController = new BaseItemController(item, this);
                    item.RecalcSize();
                    item.TopInternal = (base.Height - item.HeightInternal) - 1;
                }
                if (this._RefreshSize)
                {
                    this.UpdateHostControlSize();
                }
                if ((y > base.Top) && (y <= base.Bottom))
                {
                    this.Top = (y - base.Height) - ((height != -1) ? height : 0);
                }
                hostedControl.SizeChanged += new EventHandler(this.HostControlSizeChanged);
            }
        }

        protected unsafe Size SizeFromContent(int proposedWidth)
        {
            Size empty = Size.Empty;
            this._RefreshSize = false;
            Control hostedControl = this.GetHostedControl();
            if (hostedControl != null)
            {
                hostedControl.Location = (this.IsResizeEnabled(ePopupResizeEdge.TopLeft) || this.IsResizeEnabled(ePopupResizeEdge.TopRight)) ? new Point(1, 0x10) : new Point(1, 1);
                empty = this.SizeFromClientSize(hostedControl.Size);
                if ((proposedWidth > 0) && (empty.Width < proposedWidth))
                {
                    empty.Width = proposedWidth;
                    this._RefreshSize = true;
                }
            }
            if (this.IsResizeGripShown)
            {
                Size* sizePtr1 = &empty;
                sizePtr1.Height += 0x10;
            }
            Size* sizePtr2 = &empty;
            sizePtr2.Width += 2;
            Size* sizePtr3 = &empty;
            sizePtr3.Height += 2;
            return empty;
        }

        protected unsafe void UpdateContentBasedSize(int proposedWidth)
        {
            if (!this._CanResizePopup)
            {
                this._CanResizeHostControl = true;
                try
                {
                    Rectangle bounds = base.Bounds;
                    bounds.Size = this.SizeFromContent(proposedWidth);
                    if (!this.IsResizeEnabled(ePopupResizeEdge.None) && ((proposedWidth > 0) && (((bounds.Width - 2) > proposedWidth) && !this.IsResizeEnabled(ePopupResizeEdge.Right))))
                    {
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.X -= (bounds.Width - 2) - proposedWidth;
                    }
                    base.Bounds = bounds;
                }
                finally
                {
                    this._CanResizeHostControl = false;
                }
            }
        }

        protected unsafe void UpdateHostControlSize()
        {
            if (!this._CanResizeHostControl)
            {
                this._CanResizePopup = true;
                try
                {
                    Control hostedControl = this.GetHostedControl();
                    if (hostedControl != null)
                    {
                        Rectangle bounds = hostedControl.Bounds;
                        bounds.Location = (this.IsResizeEnabled(ePopupResizeEdge.TopLeft) || this.IsResizeEnabled(ePopupResizeEdge.TopRight)) ? new Point(1, ResizeGripSize.Height) : new Point(1, 1);
                        bounds.Width = base.ClientRectangle.Width - 2;
                        bounds.Height = base.ClientRectangle.Height - 2;
                        if (this.IsResizeGripShown)
                        {
                            Rectangle* rectanglePtr1 = &bounds;
                            rectanglePtr1.Height -= ResizeGripSize.Height;
                        }
                        if (bounds.Size != hostedControl.Size)
                        {
                            hostedControl.Size = bounds.Size;
                        }
                        if (bounds.Location != hostedControl.Location)
                        {
                            hostedControl.Location = bounds.Location;
                        }
                        if (this._CloseButtonController != null)
                        {
                            this._CloseButtonController.Item.TopInternal = (base.Height - this._CloseButtonController.Item.HeightInternal) - 1;
                        }
                    }
                }
                finally
                {
                    this._CanResizePopup = false;
                }
            }
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.UnmanagedCode)]
        protected override void WndProc(ref Message m)
        {
            if (!this.ProcessResizeGripMessages(ref m, false))
            {
                base.WndProc(ref m);
            }
        }

        public bool PopupUserSize
        {
            get => 
                this._PopupUserSize;
            set => 
                this._PopupUserSize = value;
        }

        public ePopupResizeEdge ResizeEdge
        {
            get => 
                this._ResizeEdge;
            set
            {
                if (value != this._ResizeEdge)
                {
                    this._ResizeEdge = value;
                    base.Invalidate();
                }
            }
        }

        public bool CloseButtonVisible
        {
            get => 
                this._CloseButtonVisible;
            set => 
                this._CloseButtonVisible = value;
        }

        public Rectangle ResizeGripBounds
        {
            get => 
                this._ResizeGripBounds;
            private set => 
                this._ResizeGripBounds = value;
        }

        private bool IsResizeGripShown =>
            (this.ResizeEdge == ePopupResizeEdge.BottomLeft) || (this.ResizeEdge == ePopupResizeEdge.BottomRight);

        [StructLayout(LayoutKind.Sequential)]
        private struct ResizeGripColors
        {
            public Color BackColor;
            public Color GripLightColor;
            public Color GripColor;
            public ResizeGripColors(Color backColor, Color gripLightColor, Color gripColor)
            {
                this.BackColor = backColor;
                this.GripLightColor = gripLightColor;
                this.GripColor = gripColor;
            }
        }
    }
}

