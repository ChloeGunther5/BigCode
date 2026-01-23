namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class ControlWithBackgroundStyle : Control
    {
        private ElementStyle _BackgroundStyle;
        private bool _AntiAlias = true;

        public ControlWithBackgroundStyle()
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(ControlStyles.StandardDoubleClick, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this._BackgroundStyle = new ElementStyle();
            this._BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
        }

        protected virtual ElementStyle GetBackgroundStyle(out bool disposeStyle)
        {
            disposeStyle = false;
            return ElementStyleDisplay.GetElementStyle(this._BackgroundStyle, out disposeStyle);
        }

        protected virtual Rectangle GetContentRectangle()
        {
            bool disposeStyle = false;
            ElementStyle backgroundStyle = this.GetBackgroundStyle(out disposeStyle);
            Rectangle innerRect = ElementStyleLayout.GetInnerRect(backgroundStyle, base.ClientRectangle);
            if (disposeStyle)
            {
                backgroundStyle.Dispose();
            }
            return innerRect;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.BackColor.IsEmpty || (this.BackColor == Color.Transparent))
            {
                base.OnPaintBackground(e);
            }
            this.PaintBackground(e);
            this.PaintContent(e);
            base.OnPaint(e);
        }

        protected virtual void OnVisualPropertyChanged()
        {
            base.Invalidate();
        }

        protected virtual void PaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle clientRectangle = base.ClientRectangle;
            bool disposeStyle = false;
            ElementStyle backgroundStyle = this.GetBackgroundStyle(out disposeStyle);
            if (!this.BackColor.IsEmpty)
            {
                DisplayHelp.FillRectangle(g, clientRectangle, this.BackColor);
            }
            if (backgroundStyle.Custom)
            {
                SmoothingMode smoothingMode = g.SmoothingMode;
                if (this.AntiAlias)
                {
                    g.SmoothingMode = SmoothingMode.HighQuality;
                }
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(backgroundStyle, e.Graphics, clientRectangle));
                if (this.AntiAlias)
                {
                    g.SmoothingMode = smoothingMode;
                }
            }
            if (disposeStyle)
            {
                backgroundStyle.Dispose();
            }
        }

        protected virtual void PaintContent(PaintEventArgs e)
        {
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this._BackgroundStyle.StyleChanged -= new EventHandler(this.VisualPropertyChanged);
            this._BackgroundStyle = new ElementStyle();
            this._BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            base.Invalidate();
        }

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            this.OnVisualPropertyChanged();
        }

        [Category("Appearance"), DefaultValue(true), Description("Gets or sets whether anti-aliasing is used while painting.")]
        public virtual bool AntiAlias
        {
            get => 
                this._AntiAlias;
            set
            {
                if (this._AntiAlias != value)
                {
                    this._AntiAlias = value;
                    base.Invalidate();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Indicates control background style."), Category("Style")]
        public ElementStyle BackgroundStyle =>
            this._BackgroundStyle;
    }
}

