namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class CustomCellEditorEventArgs : EventArgs
    {
        public ICellEditControl EditControl;
        public readonly FastReport.DevComponents.AdvTree.Cell Cell;

        public CustomCellEditorEventArgs(FastReport.DevComponents.AdvTree.Cell cell);
    }
}

