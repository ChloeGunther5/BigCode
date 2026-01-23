namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class VisualNumericInput : VisualInputBase
    {
        private EventHandler ValueChanged;
        private bool _MouseWheelValueChangeEnabled = true;
        private bool _AllowEmptyState = true;
        private bool _AllowsNegativeValue = true;
        private bool _LeadingZero;

        public event EventHandler ValueChanged
        {
            add
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand + value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand - value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        protected override bool AcceptKeyPress(KeyPressEventArgs e)
        {
            if (((e.KeyChar < '0') || (e.KeyChar > '9')) && (!this.AllowsNegativeValue || ((e.KeyChar != '-') || (!this.IsEmpty && (this.IsEmpty || ((base.InputStack != "") && (base.InputStack != "0")))))))
            {
                return false;
            }
            e.Handled = true;
            return true;
        }

        public virtual void DecreaseValue()
        {
            this.InputComplete(false);
            base.ResetInputPosition();
        }

        protected virtual string GetMeasureString() => 
            "";

        protected virtual string GetRenderString() => 
            "";

        public virtual void IncreaseValue()
        {
            this.InputComplete(false);
            base.ResetInputPosition();
        }

        protected virtual void NegateValue()
        {
        }

        protected override bool OnCmdKey(ref Message msg, Keys keyData)
        {
            if (!this.IsReadOnly)
            {
                if (keyData == Keys.Up)
                {
                    this.IncreaseValue();
                    return true;
                }
                if (keyData == Keys.Down)
                {
                    this.DecreaseValue();
                    return true;
                }
            }
            return base.OnCmdKey(ref msg, keyData);
        }

        protected override void OnInputLostFocus()
        {
            if (base.InputStack == "-")
            {
                this.OnClear();
            }
            else
            {
                this.ResetInputStack();
            }
            base.OnInputLostFocus();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((((e.KeyCode == Keys.Subtract) || (e.KeyCode == Keys.OemMinus)) && this.AllowsNegativeValue) && (base.InputStack.Length > 0))
            {
                if (!this.IsEmpty)
                {
                    this.NegateValue();
                }
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (this._MouseWheelValueChangeEnabled && !this.IsReadOnly)
            {
                if (e.Delta > 0)
                {
                    this.IncreaseValue();
                }
                else
                {
                    this.DecreaseValue();
                }
            }
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintInfo p)
        {
            Graphics g = p.Graphics;
            Font defaultFont = p.DefaultFont;
            Color foreColor = p.ForeColor;
            if (!this.GetIsEnabled(p))
            {
                foreColor = p.DisabledForeColor;
            }
            eTextFormat noPadding = eTextFormat.NoPadding;
            if (base.IsFocused)
            {
                if (p.Colors.Highlight.IsEmpty)
                {
                    g.FillRectangle(SystemBrushes.Highlight, base.RenderBounds);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(p.Colors.Highlight))
                    {
                        g.FillRectangle(brush, base.RenderBounds);
                    }
                }
                foreColor = p.Colors.HighlightText.IsEmpty ? SystemColors.HighlightText : p.Colors.HighlightText;
            }
            if (!this.IsEmpty || !this.AllowEmptyState)
            {
                TextDrawing.DrawString(g, this.GetRenderString(), defaultFont, foreColor, base.RenderBounds, noPadding);
            }
            base.OnPaint(p);
        }

        protected virtual void OnValueChanged()
        {
            if (this.ValueChanged != null)
            {
                this.ValueChanged(this, new EventArgs());
            }
        }

        public override void PerformLayout(PaintInfo p)
        {
            Size empty = Size.Empty;
            empty = TextDrawing.MeasureString(p.Graphics, this.GetMeasureString(), p.DefaultFont, 0, eTextFormat.NoPadding);
            base.Size = empty;
            base.PerformLayout(p);
        }

        protected virtual string ProcessNewInputStack(string s)
        {
            if ((base.InputStack != "0") || ((s == "0") || !s.StartsWith("0")))
            {
                this._LeadingZero = false;
            }
            else
            {
                s = s.Substring(1);
                base.SetInputPosition(base.InputPosition - 1);
                this._LeadingZero = true;
            }
            return s;
        }

        protected override void ResetInputStack()
        {
            this._LeadingZero = false;
            base.ResetInputStack();
        }

        protected override bool SetInputStack(string s)
        {
            s = this.ProcessNewInputStack(s);
            return base.SetInputStack(s);
        }

        [Description("Indicates whether mouse wheel increases or decreases the input value when used."), Category("Behavior"), DefaultValue(true)]
        public bool MouseWheelValueChangeEnabled
        {
            get => 
                this._MouseWheelValueChangeEnabled;
            set => 
                this._MouseWheelValueChangeEnabled = value;
        }

        public bool AllowEmptyState
        {
            get => 
                this._AllowEmptyState;
            set => 
                this._AllowEmptyState = value;
        }

        public bool AllowsNegativeValue
        {
            get => 
                this._AllowsNegativeValue;
            set => 
                this._AllowsNegativeValue = value;
        }

        protected virtual bool IsLeadingZero =>
            this._LeadingZero;
    }
}

