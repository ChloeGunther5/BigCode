namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class DataGridViewDoubleInputEditingControl : DoubleInput, IDataGridViewEditingControl
    {
        private DataGridView _DataGridView;
        private int _RowIndex;
        private bool _ValueChanged;
        private bool _EditCancelled;

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
        {
            this.Font = dataGridViewCellStyle.Font;
            this.ForeColor = dataGridViewCellStyle.ForeColor;
            this.BackColor = dataGridViewCellStyle.BackColor;
        }

        public bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
        {
            if ((keyData & Keys.Right) == Keys.Right)
            {
                return true;
            }
            if ((keyData & Keys.Left) == Keys.Left)
            {
                return true;
            }
            if ((keyData & Keys.Escape) == Keys.Escape)
            {
                this._EditCancelled = true;
            }
            return !dataGridViewWantsInputKey;
        }

        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context) => 
            this.EditingControlFormattedValue;

        protected override void OnValueChanged(EventArgs e)
        {
            this._ValueChanged = true;
            this._DataGridView.NotifyCurrentCellDirty(true);
            base.OnValueChanged(e);
        }

        public void PrepareEditingControlForEdit(bool selectAll)
        {
        }

        internal bool EditCancelled
        {
            get => 
                this._EditCancelled;
            set => 
                this._EditCancelled = value;
        }

        public DataGridView EditingControlDataGridView
        {
            get => 
                this._DataGridView;
            set => 
                this._DataGridView = value;
        }

        public object EditingControlFormattedValue
        {
            get => 
                base.Value.ToString();
            set
            {
                string s = value as string;
                if (s != null)
                {
                    base.Value = int.Parse(s);
                }
            }
        }

        public int EditingControlRowIndex
        {
            get => 
                this._RowIndex;
            set => 
                this._RowIndex = value;
        }

        public bool EditingControlValueChanged
        {
            get => 
                this._ValueChanged;
            set => 
                this._ValueChanged = value;
        }

        public Cursor EditingPanelCursor =>
            base.Cursor;

        public bool RepositionEditingControlOnValueChange =>
            false;
    }
}

