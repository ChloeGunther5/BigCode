namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class CellEditEventArgs : EventArgs
    {
        public eTreeAction Action;
        public FastReport.DevComponents.AdvTree.Cell Cell;
        public string NewText;
        public bool Cancel;
        public readonly bool IsUserCanceled;

        public CellEditEventArgs(FastReport.DevComponents.AdvTree.Cell cell, eTreeAction action, string newText);
        public CellEditEventArgs(FastReport.DevComponents.AdvTree.Cell cell, eTreeAction action, string newText, bool isUserCanceled);
    }
}

