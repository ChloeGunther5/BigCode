namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class VisualLabel : VisualItem
    {
        private Padding _TextPadding = new Padding(0);
        private string _Text = "";

        protected override unsafe void OnPaint(PaintInfo p)
        {
            Graphics g = p.Graphics;
            Font defaultFont = p.DefaultFont;
            Rectangle renderBounds = base.RenderBounds;
            eTextFormat noPadding = eTextFormat.NoPadding;
            Color foreColor = p.ForeColor;
            Rectangle* rectanglePtr1 = &renderBounds;
            rectanglePtr1.X += this._TextPadding.Left;
            Rectangle* rectanglePtr2 = &renderBounds;
            rectanglePtr2.Y += this._TextPadding.Top;
            if (!this.GetIsEnabled(p))
            {
                foreColor = p.DisabledForeColor;
            }
            if (this._Text.Length > 0)
            {
                TextDrawing.DrawString(g, this._Text, defaultFont, foreColor, renderBounds, noPadding);
            }
            base.OnPaint(p);
        }

        public override unsafe void PerformLayout(PaintInfo p)
        {
            Size empty = Size.Empty;
            Graphics g = p.Graphics;
            Font defaultFont = p.DefaultFont;
            eTextFormat leftAndRightPadding = eTextFormat.LeftAndRightPadding;
            if (this._Text.Length > 0)
            {
                if (this.Text.Trim().Length != 0)
                {
                    empty = TextDrawing.MeasureString(g, this.Text, defaultFont, 0, leftAndRightPadding);
                }
                else
                {
                    empty = TextDrawing.MeasureString(g, this.Text.Replace(' ', '-'), defaultFont, 0, leftAndRightPadding);
                    empty.Width = empty.Width;
                }
            }
            Size* sizePtr1 = &empty;
            sizePtr1.Height += this._TextPadding.Vertical;
            Size* sizePtr2 = &empty;
            sizePtr2.Width += this._TextPadding.Horizontal;
            base.Size = empty;
            base.PerformLayout(p);
        }

        public Padding TextPadding
        {
            get => 
                this._TextPadding;
            set
            {
                this._TextPadding = value;
                this.InvalidateArrange();
            }
        }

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
    }
}

