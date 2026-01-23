namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    internal class DoubleCellEditor : DoubleInput, ICellEditControl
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

        public void BeginEdit()
        {
            this.MinimumSize = new Size(0x20, 10);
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
                if (value is int)
                {
                    base.Value = (int) value;
                }
                else if (value == null)
                {
                    base.ValueObject = null;
                }
                else
                {
                    double result = 0.0;
                    double.TryParse(Utilities.StripNonNumeric(value.ToString()), out result);
                    base.Value = result;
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

