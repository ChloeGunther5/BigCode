namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;

    public class PropertyNodeColor : PropertyNode
    {
        private Image _SwatchImage;
        private Color _SwatchHatchForeColor;
        private Color _SwatchBorderColor;
        private Color _SwatchBackColor;

        public PropertyNodeColor(PropertyDescriptor property) : base(property)
        {
            this._SwatchHatchForeColor = ColorScheme.GetColor(0xc5c5c5);
            this._SwatchBorderColor = Color.Black;
            this._SwatchBackColor = Color.White;
        }

        private Image CreateSwatchImage(Color color)
        {
            Rectangle r = new Rectangle(0, 0, 20, 13);
            Bitmap image = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                DisplayHelp.DrawRectangle(graphics, this.SwatchBorderColor, r);
                r.Inflate(-1, -1);
                if (color == Color.Empty)
                {
                    using (HatchBrush brush = new HatchBrush(HatchStyle.BackwardDiagonal, this.SwatchHatchForeColor, this.SwatchBackColor))
                    {
                        graphics.FillRectangle(brush, r);
                    }
                }
                else if ((color != Color.Transparent) && (color.A >= 0xff))
                {
                    using (SolidBrush brush4 = new SolidBrush(color))
                    {
                        graphics.FillRectangle(brush4, r);
                    }
                }
                else
                {
                    using (HatchBrush brush2 = new HatchBrush(HatchStyle.LargeCheckerBoard, this.SwatchHatchForeColor, this.SwatchBackColor))
                    {
                        graphics.FillRectangle(brush2, r);
                    }
                    if (color != Color.Transparent)
                    {
                        using (SolidBrush brush3 = new SolidBrush(color))
                        {
                            graphics.FillRectangle(brush3, r);
                        }
                    }
                }
            }
            image.Tag = color;
            return image;
        }

        protected override void Dispose(bool disposing)
        {
            this.DisposeSwatchImage();
            base.Dispose(disposing);
        }

        private void DisposeSwatchImage()
        {
            if (this._SwatchImage != null)
            {
                this._SwatchImage.Dispose();
                this._SwatchImage = null;
                Cell editCell = this.EditCell;
                if (editCell != null)
                {
                    editCell.Images.Image = null;
                }
            }
        }

        protected override void UpdateDisplayedValue(object propertyValue, bool refreshSubProperties)
        {
            base.UpdateDisplayedValue(propertyValue, refreshSubProperties);
            if (!base.IsDisposing && !base.IsDisposed)
            {
                Cell editCell = this.EditCell;
                if (propertyValue is Color)
                {
                    Color color = (Color) propertyValue;
                    if ((this._SwatchImage == null) || !((Color) this._SwatchImage.Tag).Equals(color))
                    {
                        this.DisposeSwatchImage();
                        this._SwatchImage = this.CreateSwatchImage(color);
                        editCell.Images.Image = this._SwatchImage;
                    }
                }
                else
                {
                    this.DisposeSwatchImage();
                    editCell.Images.Image = null;
                }
            }
        }

        protected override bool IsTypeEditorPaintValueSupported =>
            false;

        private Color SwatchHatchForeColor =>
            this._SwatchHatchForeColor;

        private Color SwatchBorderColor =>
            this._SwatchBorderColor;

        private Color SwatchBackColor =>
            this._SwatchBackColor;
    }
}

