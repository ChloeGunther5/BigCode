namespace FastReport.DevComponents.AdvTree
{
    using System;

    public interface ICellEditControl
    {
        event EventHandler CancelEdit;

        event EventHandler EditComplete;

        void BeginEdit();
        void EndEdit();

        object CurrentValue { get; set; }

        bool EditWordWrap { get; set; }
    }
}

