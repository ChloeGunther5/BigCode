namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class DesignTimeProviderContainer
    {
        public static void DrawReversibleMarker(BaseItem containerItem, int iPos, bool Before);
        public static int GetAppendPosition(BaseItem objParent);
        public static InsertPosition GetInsertPosition(BaseItem containerItem, Point pScreen, BaseItem DragItem);
        public static void InsertItemAt(BaseItem containerItem, BaseItem objItem, int iPos, bool Before);
    }
}

