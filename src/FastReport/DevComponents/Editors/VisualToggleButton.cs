namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;
    using System.Threading;
    using System.Windows.Forms;

    public class VisualToggleButton : VisualItem
    {
        private EventHandler CheckedChanged;
        private bool _Checked;
        private bool _IsMouseDown;
        private bool _IsMouseOver;

        public event EventHandler CheckedChanged
        {
            add
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand + value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand - value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public VisualToggleButton()
        {
            base.Focusable = true;
        }

        protected virtual void OnCheckedChanged(EventArgs e)
        {
            if (this.CheckedChanged != null)
            {
                this.CheckedChanged(this, e);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && this.GetIsEnabled())
            {
                this.ToggleChecked();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && this.GetIsEnabled())
            {
                this.ToggleChecked();
                this.IsMouseDown = true;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter()
        {
            this.IsMouseOver = true;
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

        private void ToggleChecked()
        {
            this.Checked = !this.Checked;
        }

        [DefaultValue(false)]
        public virtual bool Checked
        {
            get => 
                this._Checked;
            set
            {
                if (this._Checked != value)
                {
                    this._Checked = value;
                    this.InvalidateRender();
                    this.OnCheckedChanged(new EventArgs());
                }
            }
        }

        [Browsable(false)]
        public bool IsMouseDown
        {
            get => 
                this._IsMouseDown;
            internal set
            {
                if (value != this._IsMouseDown)
                {
                    this._IsMouseDown = value;
                    this.InvalidateRender();
                }
            }
        }

        [Browsable(false)]
        public bool IsMouseOver
        {
            get => 
                this._IsMouseOver;
            internal set
            {
                if (value != this._IsMouseOver)
                {
                    this._IsMouseOver = value;
                    this.InvalidateRender();
                }
            }
        }
    }
}

