namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class DayPaintEventArgs : EventArgs
    {
        public readonly System.Drawing.Graphics Graphics;
        public eDayPaintParts RenderParts = eDayPaintParts.All;
        internal DayLabel _Item;
        internal ItemPaintArgs _ItemPaintArgs;

        public DayPaintEventArgs(ItemPaintArgs p, DayLabel item)
        {
            this.Graphics = p.Graphics;
            this._ItemPaintArgs = p;
            this._Item = item;
        }

        public void PaintBackground()
        {
            this._Item.PaintBackground(this._ItemPaintArgs);
        }

        public void PaintImage()
        {
            this._Item.PaintImage(this._ItemPaintArgs, this._Item.Image, this._Item.ImageAlign);
        }

        public void PaintImage(eLabelPartAlignment imageAlign)
        {
            this._Item.PaintImage(this._ItemPaintArgs, this._Item.Image, imageAlign);
        }

        public void PaintText()
        {
            this._Item.PaintText(this._ItemPaintArgs, null, Color.Empty, this._Item.TextAlign);
        }

        public void PaintText(Color textColor)
        {
            this._Item.PaintText(this._ItemPaintArgs, null, textColor, this._Item.TextAlign);
        }

        public void PaintText(Color textColor, eLabelPartAlignment textAlign)
        {
            this._Item.PaintText(this._ItemPaintArgs, null, textColor, textAlign);
        }

        public void PaintText(Color textColor, Font textFont)
        {
            this._Item.PaintText(this._ItemPaintArgs, textFont, textColor, this._Item.TextAlign);
        }

        public void PaintText(Color textColor, Font textFont, eLabelPartAlignment textAlign)
        {
            this._Item.PaintText(this._ItemPaintArgs, textFont, textColor, textAlign);
        }
    }
}

