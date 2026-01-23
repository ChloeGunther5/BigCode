namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class VisualListInput : VisualInputBase
    {
        private bool _AllowEmptyState = true;

        protected virtual string GetMeasureString()
        {
            string renderString = this.GetRenderString();
            if (renderString.Length == 0)
            {
                renderString = "T";
            }
            return renderString;
        }

        protected virtual string GetRenderString() => 
            this.GetInputStringValue();

        protected override bool OnCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up)
            {
                this.SelectPrevious();
                return true;
            }
            if (keyData != Keys.Down)
            {
                return base.OnCmdKey(ref msg, keyData);
            }
            this.SelectNext();
            return true;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (!this.IsReadOnly)
            {
                if (e.Delta > 0)
                {
                    this.SelectNext();
                }
                else
                {
                    this.SelectPrevious();
                }
            }
            base.OnMouseWheel(e);
        }

        protected override unsafe void OnPaint(PaintInfo p)
        {
            Graphics g = p.Graphics;
            Font defaultFont = p.DefaultFont;
            Color foreColor = p.ForeColor;
            if (!this.GetIsEnabled(p))
            {
                foreColor = p.DisabledForeColor;
            }
            eTextFormat noPadding = eTextFormat.NoPadding;
            string renderString = this.GetRenderString();
            Rectangle renderBounds = base.RenderBounds;
            Region clip = null;
            if (base.IsFocused && ((base.InputStack.Length > 0) && (base.InputStack.Length < renderString.Length)))
            {
                Size size = TextDrawing.MeasureString(g, renderString.Substring(0, base.InputStack.Length), defaultFont);
                clip = g.Clip;
                Rectangle rect = renderBounds;
                if (base.IsRightToLeft)
                {
                    Rectangle* rectanglePtr1 = &rect;
                    rectanglePtr1.X += rect.Width - size.Width;
                    rect.Width = size.Width;
                    Rectangle* rectanglePtr2 = &renderBounds;
                    rectanglePtr2.Width -= size.Width;
                }
                else
                {
                    rect.Width = size.Width;
                    Rectangle* rectanglePtr3 = &renderBounds;
                    rectanglePtr3.X += size.Width;
                    Rectangle* rectanglePtr4 = &renderBounds;
                    rectanglePtr4.Width -= size.Width;
                }
                g.SetClip(rect, CombineMode.Intersect);
                TextDrawing.DrawString(g, renderString, defaultFont, foreColor, base.RenderBounds, noPadding);
                g.Clip = clip;
                g.SetClip(renderBounds, CombineMode.Intersect);
            }
            if (base.IsFocused)
            {
                if (p.Colors.Highlight.IsEmpty)
                {
                    g.FillRectangle(SystemBrushes.Highlight, renderBounds);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(p.Colors.Highlight))
                    {
                        g.FillRectangle(brush, renderBounds);
                    }
                }
                foreColor = p.Colors.HighlightText.IsEmpty ? SystemColors.HighlightText : p.Colors.HighlightText;
            }
            if (!this.IsEmpty)
            {
                TextDrawing.DrawString(g, renderString, defaultFont, foreColor, base.RenderBounds, noPadding);
            }
            if (clip != null)
            {
                g.Clip = clip;
            }
            base.OnPaint(p);
        }

        public override unsafe void PerformLayout(PaintInfo p)
        {
            Size empty = Size.Empty;
            empty = TextDrawing.MeasureString(p.Graphics, this.GetMeasureString(), p.DefaultFont, 0, eTextFormat.NoPadding);
            Size* sizePtr1 = &empty;
            sizePtr1.Width++;
            base.Size = empty;
            base.PerformLayout(p);
        }

        protected override void ResetValue()
        {
            if (this.SetInputStack(""))
            {
                base.SetInputPosition(base.InputStack.Length);
            }
            base.ResetValue();
        }

        public virtual void SelectNext()
        {
            if (!this.IsReadOnly)
            {
                this.ResetInputStack();
                this.InputComplete(false);
            }
        }

        public virtual void SelectPrevious()
        {
            if (!this.IsReadOnly)
            {
                this.ResetInputStack();
                this.InputComplete(false);
            }
        }

        protected override bool ValidateNewInputStack(string s) => 
            ((s.Length != 0) || this._AllowEmptyState) ? base.ValidateNewInputStack(s) : false;

        public override bool IsEmpty
        {
            get => 
                this.GetInputStringValue().Length == 0;
            set
            {
                if ((value != this.IsEmpty) && (value && this._AllowEmptyState))
                {
                    this.ResetValue();
                }
            }
        }

        public bool AllowEmptyState
        {
            get => 
                this._AllowEmptyState;
            set => 
                this._AllowEmptyState = value;
        }
    }
}

