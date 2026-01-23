namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal class BaseItemController : IDisposable
    {
        private BaseItem _Item;
        private Control _ParentControl;
        private bool _MouseOver;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;

        public BaseItemController(BaseItem item, Control parentControl)
        {
            this._Item = item;
            this._ParentControl = parentControl;
            this._ParentControl.MouseDown += new MouseEventHandler(this.ParentControlMouseDown);
            this._ParentControl.MouseEnter += new EventHandler(this.ParentControlMouseEnter);
            this._ParentControl.MouseMove += new MouseEventHandler(this.ParentControlMouseMove);
            this._ParentControl.MouseUp += new MouseEventHandler(this.ParentControlMouseUp);
            this._ParentControl.MouseLeave += new EventHandler(this.ParentControlMouseLeave);
            this._ParentControl.Paint += new PaintEventHandler(this.ParentControlPaint);
            this._Item.ContainerControl = this._ParentControl;
        }

        public void Dispose()
        {
            if (this._ParentControl != null)
            {
                this._ParentControl.MouseDown -= new MouseEventHandler(this.ParentControlMouseDown);
                this._ParentControl.MouseEnter -= new EventHandler(this.ParentControlMouseEnter);
                this._ParentControl.MouseMove -= new MouseEventHandler(this.ParentControlMouseMove);
                this._ParentControl.MouseUp -= new MouseEventHandler(this.ParentControlMouseUp);
                this._ParentControl.MouseLeave -= new EventHandler(this.ParentControlMouseLeave);
                this._ParentControl.Paint -= new PaintEventHandler(this.ParentControlPaint);
                this._Item.ContainerControl = null;
                this._Item = null;
                this._ParentControl = null;
            }
        }

        private ColorScheme GetColorScheme()
        {
            BaseRenderer renderer = this.GetRenderer();
            return (!(renderer is Office2007Renderer) ? new ColorScheme(eDotNetBarStyle.StyleManagerControlled) : ((Office2007Renderer) renderer).ColorTable.LegacyColors);
        }

        private ItemPaintArgs GetItemPaintArgs(Graphics g)
        {
            ItemPaintArgs args = new ItemPaintArgs(null, this._ParentControl, g, this.GetColorScheme()) {
                Renderer = this.GetRenderer()
            };
            args.ButtonStringFormat &= ~(args.ButtonStringFormat & eTextFormat.SingleLine);
            args.ButtonStringFormat |= eTextFormat.EndEllipsis | eTextFormat.WordBreak;
            return args;
        }

        public virtual BaseRenderer GetRenderer() => 
            GlobalManager.Renderer;

        private void ParentControlMouseDown(object sender, MouseEventArgs e)
        {
            if (this._Item.Bounds.Contains(e.Location))
            {
                this._Item.InternalMouseDown(e);
            }
        }

        private void ParentControlMouseEnter(object sender, EventArgs e)
        {
            if (this._Item.Bounds.Contains(this._ParentControl.PointToClient(Control.MousePosition)))
            {
                this._Item.InternalMouseEnter();
            }
        }

        private void ParentControlMouseLeave(object sender, EventArgs e)
        {
            if (this._MouseOver)
            {
                this._Item.InternalMouseLeave();
                this._MouseOver = false;
            }
        }

        private void ParentControlMouseMove(object sender, MouseEventArgs e)
        {
            if (!this._Item.Bounds.Contains(e.Location))
            {
                if (this._MouseOver)
                {
                    this._Item.InternalMouseLeave();
                    this._MouseOver = false;
                }
            }
            else
            {
                if (!this._MouseOver)
                {
                    this._Item.InternalMouseEnter();
                    this._MouseOver = true;
                }
                this._Item.InternalMouseMove(e);
            }
        }

        private void ParentControlMouseUp(object sender, MouseEventArgs e)
        {
            this._Item.InternalMouseUp(e);
        }

        private void ParentControlPaint(object sender, PaintEventArgs e)
        {
            if (this._Item.NeedRecalcSize)
            {
                this._Item.RecalcSize();
            }
            this._Item.Displayed = true;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            this._Item.Paint(this.GetItemPaintArgs(g));
            g.SmoothingMode = g.SmoothingMode;
            g.TextRenderingHint = g.TextRenderingHint;
        }

        public BaseItem Item =>
            this._Item;
    }
}

