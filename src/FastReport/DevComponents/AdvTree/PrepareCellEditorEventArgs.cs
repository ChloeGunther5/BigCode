namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class PrepareCellEditorEventArgs : EventArgs
    {
        public readonly Cell EditedCell;
        public readonly ICellEditControl Editor;

        public PrepareCellEditorEventArgs(Cell editedCell, ICellEditControl editor);
    }
}

