namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    public class VisualButton : VisualButtonBase
    {
        private bool _IsMouseOver;
        private bool _IsMouseDown;
        private bool _Checked;
        private string _Text = "";
        private System.Drawing.Image _DisabledImage;
        private System.Drawing.Image _Image;
        private string _Symbol = "";
        private Color _SymbolColor = Color.Empty;

        private System.Drawing.Image GetDisabledImage()
        {
            if ((this._DisabledImage == null) && (this._Image != null))
            {
                this._DisabledImage = ImageHelper.CreateGrayScaleImage(this._Image as Bitmap);
            }
            return this._DisabledImage;
        }

        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTable(PaintInfo p)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                return null;
            }
            Office2007ButtonItemColorTable table2 = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground)];
            return (this.GetIsEnabled(p) ? (!this.IsMouseDown ? (!this.IsMouseOver ? (!this.Checked ? table2.Default : table2.Checked) : table2.MouseOver) : table2.Pressed) : table2.Disabled);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.IsMouseDown = true;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter()
        {
            if (this.GetIsEnabled())
            {
                this.IsMouseOver = true;
            }
            base.OnMouseEnter();
        }

        protected override void OnMouseLeave()
        {
            this.IsMouseOver = false;
            base.OnMouseLeave();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.IsMouseDown = false;
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintInfo p)
        {
            Graphics g = p.Graphics;
            Rectangle renderBounds = base.RenderBounds;
            this.PaintButtonBackground(p);
            Rectangle bounds = renderBounds;
            bounds.Inflate(-3, -3);
            if (this._Text.Length > 0)
            {
                TextDrawing.DrawString(g, this._Text, p.DefaultFont, this.GetIsEnabled(p) ? p.ForeColor : p.DisabledForeColor, bounds, eTextFormat.VerticalCenter);
            }
            if (string.IsNullOrEmpty(this._Symbol))
            {
                if (this._Image != null)
                {
                    g.DrawImage(this.GetIsEnabled(p) ? this._Image : this.GetDisabledImage(), new Rectangle(bounds.Right - this._Image.Width, bounds.Y + ((bounds.Height - this._Image.Height) / 2), this._Image.Width, this._Image.Height));
                }
            }
            else
            {
                Office2007ButtonItemStateColorTable table = this.GetOffice2007StateColorTable(p);
                Color text = this.GetIsEnabled(p) ? p.ForeColor : p.DisabledForeColor;
                if (!this._SymbolColor.IsEmpty)
                {
                    text = this._SymbolColor;
                }
                else if (!table.Text.IsEmpty)
                {
                    text = table.Text;
                }
                float fontSize = Math.Max((float) 1f, (float) ((((float) (Math.Min(renderBounds.Width, renderBounds.Height) * 0x48)) / g.DpiX) - 1f));
                Rectangle rectangle1 = new Rectangle(bounds.Right - bounds.Height, bounds.Y, bounds.Height, bounds.Height);
                TextDrawing.DrawStringLegacy(g, this._Symbol, Symbols.GetFontAwesome(fontSize), text, renderBounds, eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
            }
            base.OnPaint(p);
        }

        protected virtual void OnSymbolChanged(string oldValue, string newValue)
        {
            this.InvalidateArrange();
        }

        protected virtual void PaintButtonBackground(PaintInfo p)
        {
            this.PaintButtonBackground(p, this.GetOffice2007StateColorTable(p));
        }

        protected virtual void PaintButtonBackground(PaintInfo p, Office2007ButtonItemStateColorTable ct)
        {
            Graphics g = p.Graphics;
            Rectangle renderBounds = base.RenderBounds;
            if (this.RenderBackground(p))
            {
                Office2007ButtonItemPainter.PaintBackground(g, ct, renderBounds, RoundRectangleShapeDescriptor.RectangleShape);
            }
        }

        public override unsafe void PerformLayout(PaintInfo pi)
        {
            Size size = new Size(0, pi.AvailableSize.Height);
            Graphics g = pi.Graphics;
            Size* sizePtr1 = &size;
            sizePtr1.Width += 6;
            if (this._Text.Length > 0)
            {
                Size size2 = TextDrawing.MeasureString(g, this._Text, pi.DefaultFont);
                Size* sizePtr2 = &size;
                sizePtr2.Width += size2.Width;
                if (this._Image != null)
                {
                    Size* sizePtr3 = &size;
                    sizePtr3.Width += 4;
                }
            }
            if (!string.IsNullOrEmpty(this._Symbol))
            {
                Size* sizePtr4 = &size;
                sizePtr4.Width += size.Height;
            }
            else if (this._Image != null)
            {
                Size* sizePtr5 = &size;
                sizePtr5.Width += this._Image.Width;
            }
            if ((this._Text.Length == 0) && ((this._Image == null) && string.IsNullOrEmpty(this._Symbol)))
            {
                Size* sizePtr6 = &size;
                sizePtr6.Width += 9;
            }
            base.Size = size;
            base.CalculatedSize = size;
            base.PerformLayout(pi);
        }

        private bool RenderBackground(PaintInfo p) => 
            !base.RenderDefaultBackground ? ((p.MouseOver || (this.IsMouseDown || (this.IsMouseOver || this.Checked))) ? this.GetIsEnabled() : false) : true;

        public bool IsMouseOver
        {
            get => 
                this._IsMouseOver;
            internal set
            {
                if (this._IsMouseOver != value)
                {
                    this._IsMouseOver = value;
                    this.InvalidateRender();
                }
            }
        }

        public bool IsMouseDown
        {
            get => 
                this._IsMouseDown;
            internal set
            {
                if (this._IsMouseDown != value)
                {
                    this._IsMouseDown = value;
                    this.InvalidateRender();
                }
            }
        }

        public bool Checked
        {
            get => 
                this._Checked;
            set
            {
                if (this._Checked != value)
                {
                    this._Checked = value;
                    this.InvalidateRender();
                }
            }
        }

        [DefaultValue("")]
        public string Text
        {
            get => 
                this._Text;
            set
            {
                value ??= "";
                if (this._Text != value)
                {
                    this._Text = value;
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(this._Image, value))
                {
                    this._Image = value;
                    if (this._DisabledImage != null)
                    {
                        this._DisabledImage.Dispose();
                        this._DisabledImage = null;
                    }
                    this.InvalidateArrange();
                }
            }
        }

        [Category("Appearance"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting.")]
        public string Symbol
        {
            get => 
                this._Symbol;
            set
            {
                if (value != this._Symbol)
                {
                    string oldValue = this._Symbol;
                    this._Symbol = value;
                    this.OnSymbolChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates color of the Symbol."), Category("Appearance")]
        public Color SymbolColor
        {
            get => 
                this._SymbolColor;
            set
            {
                this._SymbolColor = value;
                this.InvalidateRender();
            }
        }
    }
}

