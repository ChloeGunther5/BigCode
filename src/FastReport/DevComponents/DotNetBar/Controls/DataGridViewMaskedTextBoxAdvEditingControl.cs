namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class DataGridViewMaskedTextBoxAdvEditingControl : MaskedTextBoxAdv, IDataGridViewEditingControl
    {
        private DataGridView _DataGridView;
        private int _RowIndex;
        private bool _ValueChanged;

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle);
        public bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey);
        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context);
        protected override void OnTextChanged(EventArgs e);
        public void PrepareEditingControlForEdit(bool selectAll);

        public DataGridView EditingControlDataGridView { get; set; }

        public object EditingControlFormattedValue { get; set; }

        public int EditingControlRowIndex { get; set; }

        public bool EditingControlValueChanged { get; set; }

        public Cursor EditingPanelCursor { get; }

        public bool RepositionEditingControlOnValueChange { get; }
    }
}

