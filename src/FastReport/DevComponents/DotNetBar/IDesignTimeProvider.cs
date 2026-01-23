namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public interface IDesignTimeProvider
    {
        void DrawReversibleMarker(int iPos, bool Before);
        InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem);
        void InsertItemAt(BaseItem objItem, int iPos, bool Before);
    }
}

