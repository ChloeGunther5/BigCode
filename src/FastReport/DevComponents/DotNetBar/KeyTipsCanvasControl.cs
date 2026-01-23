namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class KeyTipsCanvasControl : Control
    {
        private Control m_ParentControl;
        private IKeyTipsRenderer m_Renderer;

        public KeyTipsCanvasControl(IKeyTipsRenderer renderer)
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            base.SetStyle(ControlStyles.ContainerControl, false);
            base.SetStyle(ControlStyles.Selectable, false);
            this.BackColor = Color.Transparent;
            this.m_Renderer = renderer;
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_ParentControl != null)
            {
                this.m_ParentControl.Resize -= new EventHandler(this.ParentControlResize);
                this.m_ParentControl = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.m_Renderer != null)
            {
                this.m_Renderer.PaintKeyTips(e.Graphics);
            }
            base.OnPaint(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnParentChanged(EventArgs e)
        {
            if (this.m_ParentControl != null)
            {
                this.m_ParentControl.Resize -= new EventHandler(this.ParentControlResize);
            }
            this.m_ParentControl = base.Parent;
            if (this.m_ParentControl != null)
            {
                this.m_ParentControl.Resize += new EventHandler(this.ParentControlResize);
            }
            base.OnParentChanged(e);
        }

        private void ParentControlResize(object sender, EventArgs e)
        {
            if (this.m_ParentControl != null)
            {
                base.Bounds = new Rectangle(0, 0, this.m_ParentControl.Width, this.m_ParentControl.Height);
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84)
            {
                m.Result = new IntPtr(-1);
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                createParams.ExStyle |= 0x20;
                return createParams;
            }
        }
    }
}

