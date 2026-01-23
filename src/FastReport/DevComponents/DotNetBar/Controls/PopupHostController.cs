namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    internal class PopupHostController : IDisposable
    {
        private ToolStripControlHost _ControlHost;
        private PopupControlHost _PopupControlHost;
        private System.Windows.Forms.Padding _Padding = System.Windows.Forms.Padding.Empty;
        private System.Windows.Forms.Padding _Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
        private ToolStripDropDownClosedEventHandler Closed;
        private ToolStripDropDownClosingEventHandler Closing;

        public event ToolStripDropDownClosedEventHandler Closed
        {
            add
            {
                ToolStripDropDownClosedEventHandler closed = this.Closed;
                while (true)
                {
                    ToolStripDropDownClosedEventHandler comparand = closed;
                    ToolStripDropDownClosedEventHandler handler3 = comparand + value;
                    closed = Interlocked.CompareExchange<ToolStripDropDownClosedEventHandler>(ref this.Closed, handler3, comparand);
                    if (ReferenceEquals(closed, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ToolStripDropDownClosedEventHandler closed = this.Closed;
                while (true)
                {
                    ToolStripDropDownClosedEventHandler comparand = closed;
                    ToolStripDropDownClosedEventHandler handler3 = comparand - value;
                    closed = Interlocked.CompareExchange<ToolStripDropDownClosedEventHandler>(ref this.Closed, handler3, comparand);
                    if (ReferenceEquals(closed, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ToolStripDropDownClosingEventHandler Closing
        {
            add
            {
                ToolStripDropDownClosingEventHandler closing = this.Closing;
                while (true)
                {
                    ToolStripDropDownClosingEventHandler comparand = closing;
                    ToolStripDropDownClosingEventHandler handler3 = comparand + value;
                    closing = Interlocked.CompareExchange<ToolStripDropDownClosingEventHandler>(ref this.Closing, handler3, comparand);
                    if (ReferenceEquals(closing, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ToolStripDropDownClosingEventHandler closing = this.Closing;
                while (true)
                {
                    ToolStripDropDownClosingEventHandler comparand = closing;
                    ToolStripDropDownClosingEventHandler handler3 = comparand - value;
                    closing = Interlocked.CompareExchange<ToolStripDropDownClosingEventHandler>(ref this.Closing, handler3, comparand);
                    if (ReferenceEquals(closing, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PopupHostController()
        {
            this.InitializePopupControlHost();
        }

        public void Dispose()
        {
            this.DisposeToolstripControlHost();
            if (this._PopupControlHost != null)
            {
                this._PopupControlHost.Closed -= new ToolStripDropDownClosedEventHandler(this.DropDownClosed);
                this._PopupControlHost.Closing -= new ToolStripDropDownClosingEventHandler(this.DropDownClosing);
                this._PopupControlHost.Dispose();
                this._PopupControlHost = null;
            }
        }

        private void DisposeToolstripControlHost()
        {
            if (this._ControlHost != null)
            {
                if (this._PopupControlHost != null)
                {
                    this._PopupControlHost.Items.Clear();
                }
                this._ControlHost.Dispose();
                this._ControlHost = null;
            }
        }

        private void DropDownClosed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            this.OnClosed(e);
        }

        private void DropDownClosing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            this.OnClosing(e);
        }

        public void Hide()
        {
            if ((this._PopupControlHost != null) && this._PopupControlHost.Visible)
            {
                this._PopupControlHost.Hide();
            }
        }

        private void InitializeHost(System.Windows.Forms.Control control)
        {
            this.InitializePopupControlHost();
            if (!ReferenceEquals(control, this.Control))
            {
                this.DisposeToolstripControlHost();
            }
            if (this._ControlHost == null)
            {
                this._ControlHost = new ToolStripControlHost(control);
                this._ControlHost.Padding = this.Padding;
                this._ControlHost.Margin = this.Margin;
            }
            this._PopupControlHost.Items.Clear();
            this._PopupControlHost.Padding = this._PopupControlHost.Margin = System.Windows.Forms.Padding.Empty;
            this._PopupControlHost.Items.Add(this._ControlHost);
        }

        private void InitializePopupControlHost()
        {
            if (this._PopupControlHost == null)
            {
                this._PopupControlHost = new PopupControlHost();
                this._PopupControlHost.Closed += new ToolStripDropDownClosedEventHandler(this.DropDownClosed);
                this._PopupControlHost.Closing += new ToolStripDropDownClosingEventHandler(this.DropDownClosing);
            }
        }

        protected virtual void OnClosed(ToolStripDropDownClosedEventArgs e)
        {
            ToolStripDropDownClosedEventHandler closed = this.Closed;
            if (closed != null)
            {
                closed(this, e);
            }
        }

        protected virtual void OnClosing(ToolStripDropDownClosingEventArgs e)
        {
            ToolStripDropDownClosingEventHandler closing = this.Closing;
            if (closing != null)
            {
                closing(this, e);
            }
        }

        public void Show(System.Windows.Forms.Control control, int x, int y)
        {
            this.Show(control, x, y, ePopupResizeEdge.None);
        }

        public void Show(System.Windows.Forms.Control control, int x, int y, ePopupResizeEdge resizeEdge)
        {
            this.Show(control, x, y, -1, -1, resizeEdge);
        }

        public void Show(System.Windows.Forms.Control control, int x, int y, int width, int height, ePopupResizeEdge resizeEdge)
        {
            Size size = control.Size;
            this.InitializeHost(control);
            this._PopupControlHost.ResizeEdge = resizeEdge;
            this._PopupControlHost.Show(x, y, width, height);
            control.Focus();
        }

        public bool Visible =>
            (this._PopupControlHost != null) && this._PopupControlHost.Visible;

        public System.Windows.Forms.Control Control =>
            this._ControlHost?.Control;

        public System.Windows.Forms.Padding Padding
        {
            get => 
                this._Padding;
            set => 
                this._Padding = value;
        }

        public System.Windows.Forms.Padding Margin
        {
            get => 
                this._Margin;
            set => 
                this._Margin = value;
        }

        public bool PopupUserSize
        {
            get => 
                (this._PopupControlHost != null) ? this._PopupControlHost.PopupUserSize : false;
            set
            {
                if (this._PopupControlHost != null)
                {
                    this._PopupControlHost.PopupUserSize = value;
                }
            }
        }
    }
}

