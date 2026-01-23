namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class VisualInputBase : VisualItem
    {
        private int _InputPosition;
        private string _InputStack = "";
        private bool _InsertMode = true;
        private string _UndoInputStack = "";
        private EventHandler InputChanged;
        private InputValidationEventHandler ValidateInput;
        private EventHandler IsEmptyChanged;
        private bool _IsEmpty = true;
        private bool _AutoOverwrite = true;
        private string _WatermarkText = "";
        private bool _WatermarkEnabled = true;
        private bool _IsReadOnly;

        public event EventHandler InputChanged
        {
            add
            {
                EventHandler inputChanged = this.InputChanged;
                while (true)
                {
                    EventHandler comparand = inputChanged;
                    EventHandler handler3 = comparand + value;
                    inputChanged = Interlocked.CompareExchange<EventHandler>(ref this.InputChanged, handler3, comparand);
                    if (ReferenceEquals(inputChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler inputChanged = this.InputChanged;
                while (true)
                {
                    EventHandler comparand = inputChanged;
                    EventHandler handler3 = comparand - value;
                    inputChanged = Interlocked.CompareExchange<EventHandler>(ref this.InputChanged, handler3, comparand);
                    if (ReferenceEquals(inputChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler IsEmptyChanged
        {
            add
            {
                EventHandler isEmptyChanged = this.IsEmptyChanged;
                while (true)
                {
                    EventHandler comparand = isEmptyChanged;
                    EventHandler handler3 = comparand + value;
                    isEmptyChanged = Interlocked.CompareExchange<EventHandler>(ref this.IsEmptyChanged, handler3, comparand);
                    if (ReferenceEquals(isEmptyChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler isEmptyChanged = this.IsEmptyChanged;
                while (true)
                {
                    EventHandler comparand = isEmptyChanged;
                    EventHandler handler3 = comparand - value;
                    isEmptyChanged = Interlocked.CompareExchange<EventHandler>(ref this.IsEmptyChanged, handler3, comparand);
                    if (ReferenceEquals(isEmptyChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event InputValidationEventHandler ValidateInput
        {
            add
            {
                InputValidationEventHandler validateInput = this.ValidateInput;
                while (true)
                {
                    InputValidationEventHandler comparand = validateInput;
                    InputValidationEventHandler handler3 = comparand + value;
                    validateInput = Interlocked.CompareExchange<InputValidationEventHandler>(ref this.ValidateInput, handler3, comparand);
                    if (ReferenceEquals(validateInput, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                InputValidationEventHandler validateInput = this.ValidateInput;
                while (true)
                {
                    InputValidationEventHandler comparand = validateInput;
                    InputValidationEventHandler handler3 = comparand - value;
                    validateInput = Interlocked.CompareExchange<InputValidationEventHandler>(ref this.ValidateInput, handler3, comparand);
                    if (ReferenceEquals(validateInput, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public VisualInputBase()
        {
            base.Focusable = true;
        }

        protected virtual bool AcceptKeyPress(KeyPressEventArgs e)
        {
            e.Handled = true;
            return true;
        }

        protected virtual string GetInputStringValue() => 
            this._InputStack;

        protected virtual void InputComplete(bool sendNotification)
        {
            if (this._AutoOverwrite)
            {
                this.ResetInputStack();
            }
            if (sendNotification && (base.Parent != null))
            {
                base.Parent.ProcessInputComplete();
            }
        }

        protected virtual void OnClear()
        {
            if (this.SetInputStack(""))
            {
                this._InputPosition = 0;
            }
        }

        protected virtual void OnClipboardCopy()
        {
            Clipboard.SetText(this.GetInputStringValue());
        }

        protected virtual void OnClipboardCut()
        {
            this.OnClipboardCopy();
            this.OnClear();
        }

        protected virtual void OnClipboardPaste()
        {
            if (Clipboard.ContainsText() && this.SetInputStack(Clipboard.GetText()))
            {
                this._InputPosition = this._InputStack.Length;
                this.OnInputKeyAccepted();
            }
        }

        protected override void OnGotFocus()
        {
            this.OnInputGotFocus();
            base.OnGotFocus();
        }

        protected virtual void OnInputChanged()
        {
            if (base.Parent != null)
            {
                base.Parent.ProcessInputChanged(this);
            }
            if (this.InputChanged != null)
            {
                this.InputChanged(this, new EventArgs());
            }
        }

        protected virtual void OnInputGotFocus()
        {
            this.ResetInputStack();
            this._UndoInputStack = this.GetInputStringValue();
            this.InvalidateArrange();
        }

        protected virtual void OnInputKeyAccepted()
        {
        }

        protected virtual void OnInputKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                this.ProcessBackSpace(e);
            }
            else if (e.KeyCode == Keys.Delete)
            {
                this.ProcessDelete(e);
            }
            else if ((e.KeyCode == Keys.C) && (e.Modifiers == Keys.Control))
            {
                this.ProcessClipboardCopy();
                e.Handled = true;
            }
            else if ((e.KeyCode == Keys.X) && (e.Modifiers == Keys.Control))
            {
                this.ProcessClipboardCut();
                e.Handled = true;
            }
            else if ((e.KeyCode == Keys.V) && (e.Modifiers == Keys.Control))
            {
                this.ProcessClipboardPaste();
                e.Handled = true;
            }
            else if ((e.KeyCode == Keys.Z) && (e.Modifiers == Keys.Control))
            {
                this.ProcessUndo();
                e.Handled = true;
            }
        }

        protected virtual void OnInputKeyPress(KeyPressEventArgs e)
        {
            if (this.AcceptKeyPress(e))
            {
                this.UpdateInputStack(e.KeyChar);
            }
        }

        protected virtual void OnInputLostFocus()
        {
            this.InvalidateArrange();
        }

        protected virtual void OnInputStackChanged()
        {
            this.OnInputChanged();
        }

        protected virtual void OnIsEmptyChanged()
        {
            if (this.IsEmptyChanged != null)
            {
                this.IsEmptyChanged(this, new EventArgs());
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this.OnInputKeyDown(e);
            base.OnKeyDown(e);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            this.OnInputKeyPress(e);
            base.OnKeyPress(e);
        }

        protected override void OnLostFocus()
        {
            this.OnInputLostFocus();
            base.OnLostFocus();
        }

        protected override void OnPaint(PaintInfo p)
        {
            if (p.WatermarkEnabled && this.DrawWatermark)
            {
                Font defaultFont = p.DefaultFont;
                if (p.WatermarkFont != null)
                {
                    defaultFont = p.WatermarkFont;
                }
                TextDrawing.DrawString(p.Graphics, this.WatermarkText, defaultFont, p.WatermarkColor, base.RenderBounds, eTextFormat.Default);
            }
            base.OnPaint(p);
        }

        protected virtual void OnUndo()
        {
            if (this.SetInputStack(this._UndoInputStack))
            {
                this._InputPosition = this._InputStack.Length;
                this.OnInputKeyAccepted();
            }
        }

        public override void PerformLayout(PaintInfo p)
        {
            if (p.WatermarkEnabled && this.DrawWatermark)
            {
                Font defaultFont = p.DefaultFont;
                if (p.WatermarkFont != null)
                {
                    defaultFont = p.WatermarkFont;
                }
                Size size = TextDrawing.MeasureString(p.Graphics, this.WatermarkText, defaultFont, 0, eTextFormat.NoPadding);
                base.Size = size;
            }
            base.PerformLayout(p);
        }

        protected virtual void ProcessBackSpace(KeyEventArgs e)
        {
            if ((this._InputStack.Length <= 0) || (this._InputPosition <= 0))
            {
                this.OnClear();
            }
            else
            {
                string s = this._InputStack.Substring(0, this._InputPosition - 1) + this._InputStack.Substring(this._InputPosition);
                if (this.SetInputStack(s))
                {
                    this._InputPosition = Math.Max(0, this._InputPosition - 1);
                }
            }
            e.Handled = true;
        }

        internal virtual void ProcessClear()
        {
            this.OnClear();
        }

        internal virtual void ProcessClipboardCopy()
        {
            this.OnClipboardCopy();
        }

        internal virtual void ProcessClipboardCut()
        {
            this.OnClipboardCut();
        }

        internal virtual void ProcessClipboardPaste()
        {
            this.OnClipboardPaste();
        }

        internal override bool ProcessCmdKey(ref Message msg, Keys keyData) => 
            !this._IsReadOnly && base.ProcessCmdKey(ref msg, keyData);

        protected virtual void ProcessDelete(KeyEventArgs e)
        {
            this.OnClear();
            e.Handled = true;
        }

        internal override void ProcessKeyDown(KeyEventArgs e)
        {
            if (!this._IsReadOnly)
            {
                base.ProcessKeyDown(e);
            }
        }

        internal override void ProcessKeyPress(KeyPressEventArgs e)
        {
            if (!this._IsReadOnly)
            {
                base.ProcessKeyPress(e);
            }
        }

        internal override void ProcessKeyUp(KeyEventArgs e)
        {
            if (!this._IsReadOnly)
            {
                base.ProcessKeyUp(e);
            }
        }

        internal virtual void ProcessUndo()
        {
            this.OnUndo();
        }

        public void ResetInputPosition()
        {
            this.ResetInputStack();
        }

        protected virtual void ResetInputStack()
        {
            this._InputStack = "";
            this._InputPosition = 0;
        }

        protected virtual void ResetValue()
        {
        }

        protected void SetInputPosition(int position)
        {
            this._InputPosition = position;
        }

        protected virtual bool SetInputStack(string s)
        {
            if (!this.ValidateNewInputStack(s))
            {
                return false;
            }
            this._InputStack = s;
            this.OnInputStackChanged();
            return true;
        }

        public void UndoInput()
        {
            this.ProcessUndo();
        }

        protected virtual void UpdateInputStack(char c)
        {
            string s = this._InputStack;
            if (this._InputPosition >= this._InputStack.Length)
            {
                if (this._InputPosition > this._InputStack.Length)
                {
                    this._InputPosition = this._InputStack.Length;
                }
                s = s + c.ToString();
            }
            else if (this._InsertMode)
            {
                s.Insert(this._InputPosition, c.ToString());
            }
            else
            {
                s = this._InputStack.Substring(0, this._InputPosition - 1) + c.ToString() + this._InputStack.Substring(this._InputPosition + 1);
            }
            if (this.SetInputStack(s))
            {
                this._InputPosition++;
                this.OnInputKeyAccepted();
            }
        }

        protected virtual bool ValidateNewInputStack(string s)
        {
            if (this.ValidateInput == null)
            {
                return true;
            }
            InputValidationEventArgs e = new InputValidationEventArgs(s);
            this.ValidateInput(this, e);
            return e.AcceptInput;
        }

        protected string InputStack =>
            this._InputStack;

        public int InputPosition =>
            this._InputPosition;

        protected bool IsInputStackEmpty =>
            this._InputStack.Length == 0;

        protected virtual bool DrawWatermark =>
            this.WatermarkEnabled && (this.IsEmpty && ((this.WatermarkText.Length > 0) && !base.IsFocused));

        public virtual bool IsEmpty
        {
            get => 
                this._IsEmpty;
            set
            {
                if (value != this._IsEmpty)
                {
                    this._IsEmpty = value;
                    this.InvalidateArrange();
                    if (base.Parent is VisualInputGroup)
                    {
                        ((VisualInputGroup) base.Parent).UpdateIsEmpty();
                    }
                    if (value)
                    {
                        this.ResetValue();
                    }
                    this.OnIsEmptyChanged();
                }
            }
        }

        public bool AutoOverwrite
        {
            get => 
                this._AutoOverwrite;
            set => 
                this._AutoOverwrite = value;
        }

        [Localizable(true)]
        public string WatermarkText
        {
            get => 
                this._WatermarkText;
            set
            {
                if (value != null)
                {
                    this._WatermarkText = value;
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed if set.")]
        public virtual bool WatermarkEnabled
        {
            get => 
                this._WatermarkEnabled;
            set => 
                this._WatermarkEnabled = value;
        }

        public virtual bool IsReadOnly
        {
            get => 
                this._IsReadOnly;
            set => 
                this._IsReadOnly = value;
        }
    }
}

