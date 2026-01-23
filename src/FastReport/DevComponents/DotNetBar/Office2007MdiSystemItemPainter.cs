namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;

    internal class Office2007MdiSystemItemPainter : MdiSystemItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private Office2007ButtonItemStateColorTable GetColorTable(MDISystemItem mdi, SystemButton button)
        {
            Office2007ButtonItemColorTable table = this.m_ColorTable.ButtonItemColors[eButtonColor.Orange.ToString()];
            Office2007ButtonItemStateColorTable pressed = table.Default;
            if (mdi.MouseDownButton == button)
            {
                pressed = table.Pressed;
            }
            else if (mdi.MouseOverButton == button)
            {
                pressed = table.MouseOver;
            }
            return pressed;
        }

        public override void Paint(MdiSystemItemRendererEventArgs e)
        {
            MDISystemItem mdiSystemItem = e.MdiSystemItem;
            Graphics g = e.Graphics;
            Rectangle displayRectangle = mdiSystemItem.DisplayRectangle;
            if (mdiSystemItem.IsSystemIcon)
            {
                displayRectangle.Offset((displayRectangle.Width - 0x10) / 2, (displayRectangle.Height - 0x10) / 2);
                if (mdiSystemItem.Icon != null)
                {
                    g.DrawIconUnstretched(mdiSystemItem.Icon, displayRectangle);
                }
            }
            else
            {
                displayRectangle = new Rectangle(mdiSystemItem.DisplayRectangle.Location, mdiSystemItem.GetButtonSize());
                if (mdiSystemItem.Orientation == eOrientation.Horizontal)
                {
                    displayRectangle.Offset(0, (mdiSystemItem.DisplayRectangle.Height - displayRectangle.Height) / 2);
                }
                else
                {
                    displayRectangle.Offset((mdiSystemItem.WidthInternal - displayRectangle.Width) / 2, 0);
                }
                this.PaintButton(g, mdiSystemItem, SystemButton.Minimize, displayRectangle, this.GetColorTable(mdiSystemItem, SystemButton.Minimize), this.m_ColorTable.LegacyColors);
                if (mdiSystemItem.Orientation == eOrientation.Horizontal)
                {
                    displayRectangle.Offset(displayRectangle.Width, 0);
                }
                else
                {
                    displayRectangle.Offset(0, displayRectangle.Height);
                }
                this.PaintButton(g, mdiSystemItem, SystemButton.Restore, displayRectangle, this.GetColorTable(mdiSystemItem, SystemButton.Restore), this.m_ColorTable.LegacyColors);
                if (mdiSystemItem.Orientation == eOrientation.Horizontal)
                {
                    displayRectangle.Offset(displayRectangle.Width + 2, 0);
                }
                else
                {
                    displayRectangle.Offset(0, displayRectangle.Height + 2);
                }
                this.PaintButton(g, mdiSystemItem, SystemButton.Close, displayRectangle, this.GetColorTable(mdiSystemItem, SystemButton.Close), this.m_ColorTable.LegacyColors);
            }
        }

        private void PaintButton(Graphics g, MDISystemItem mdi, SystemButton button, Rectangle r, Office2007ButtonItemStateColorTable ct, ColorScheme colorScheme)
        {
            Region clip = g.Clip;
            g.SetClip(r);
            Office2007ButtonItemPainter.PaintBackground(g, ct, r, RoundRectangleShapeDescriptor.RoundCorner2);
            r.Inflate(-1, -1);
            r.Offset(1, 0);
            using (Bitmap bitmap = mdi.GetButtonBitmap(g, button, r, colorScheme))
            {
                if (((button != SystemButton.Minimize) || mdi.MinimizeEnabled) && (((button != SystemButton.Restore) || mdi.RestoreEnabled) && ((button != SystemButton.Close) || mdi.CloseEnabled)))
                {
                    if (button == mdi.MouseDownButton)
                    {
                        r.Offset(1, 1);
                    }
                    g.DrawImageUnscaled(bitmap, r);
                }
                else
                {
                    float[][] newColorMatrix = new float[5][];
                    newColorMatrix[0] = new float[5];
                    newColorMatrix[1] = new float[5];
                    newColorMatrix[2] = new float[5];
                    newColorMatrix[3] = new float[] { 0.5f, 0.5f, 0.5f, 0.5f, 0f };
                    newColorMatrix[4] = new float[5];
                    ImageAttributes imageAttr = new ImageAttributes();
                    imageAttr.ClearColorKey();
                    imageAttr.SetColorMatrix(new ColorMatrix(newColorMatrix));
                    g.DrawImage(bitmap, r, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, imageAttr);
                }
            }
            g.Clip = clip;
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }
    }
}

