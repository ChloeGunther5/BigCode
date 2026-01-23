namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    internal class DateTimeCellEditor : DateTimeInput, ICellEditControl
    {
        private EventHandler EditComplete;
        private EventHandler CancelEdit;

        public event EventHandler CancelEdit
        {
            add
            {
                EventHandler cancelEdit = this.CancelEdit;
                while (true)
                {
                    EventHandler comparand = cancelEdit;
                    EventHandler handler3 = comparand + value;
                    cancelEdit = Interlocked.CompareExchange<EventHandler>(ref this.CancelEdit, handler3, comparand);
                    if (ReferenceEquals(cancelEdit, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler cancelEdit = this.CancelEdit;
                while (true)
                {
                    EventHandler comparand = cancelEdit;
                    EventHandler handler3 = comparand - value;
                    cancelEdit = Interlocked.CompareExchange<EventHandler>(ref this.CancelEdit, handler3, comparand);
                    if (ReferenceEquals(cancelEdit, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler EditComplete
        {
            add
            {
                EventHandler editComplete = this.EditComplete;
                while (true)
                {
                    EventHandler comparand = editComplete;
                    EventHandler handler3 = comparand + value;
                    editComplete = Interlocked.CompareExchange<EventHandler>(ref this.EditComplete, handler3, comparand);
                    if (ReferenceEquals(editComplete, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler editComplete = this.EditComplete;
                while (true)
                {
                    EventHandler comparand = editComplete;
                    EventHandler handler3 = comparand - value;
                    editComplete = Interlocked.CompareExchange<EventHandler>(ref this.EditComplete, handler3, comparand);
                    if (ReferenceEquals(editComplete, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DateTimeCellEditor()
        {
            base.BackgroundStyle.BorderColor = Color.Transparent;
        }

        public void BeginEdit()
        {
            this.MinimumSize = new Size(70, 10);
        }

        public void EndEdit()
        {
            base.Dispose();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == Keys.Enter) || (keyData == Keys.Tab))
            {
                if (this.EditComplete != null)
                {
                    this.EditComplete(this, new EventArgs());
                }
                return true;
            }
            if (keyData != Keys.Escape)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (this.CancelEdit != null)
            {
                this.CancelEdit(this, new EventArgs());
            }
            return true;
        }

        public object CurrentValue
        {
            get => 
                this.Text;
            set
            {
                if (value is DateTime)
                {
                    base.Value = (DateTime) value;
                }
                else if (value == null)
                {
                    base.ValueObject = null;
                }
                else if (value is string)
                {
                    DateTime minValue = DateTime.MinValue;
                    if (DateTime.TryParse((string) value, out minValue))
                    {
                        base.Value = minValue;
                    }
                }
            }
        }

        public bool EditWordWrap
        {
            get => 
                false;
            set
            {
            }
        }
    }
}

