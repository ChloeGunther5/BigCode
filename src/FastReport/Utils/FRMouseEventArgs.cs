namespace FastReport.Utils
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class FRMouseEventArgs
    {
        public float X;
        public float Y;
        public MouseButtons Button;
        public Keys ModifierKeys;
        public bool Handled;
        public PointF Delta;
        public int WheelDelta;
        public System.Windows.Forms.Cursor Cursor;
        public WorkspaceMode2 Mode;
        public FastReport.Utils.SizingPoint SizingPoint;
        public RectangleF SelectionRect;
        public ComponentBase ActiveObject;
        public ComponentBase DragSource;
        public ComponentBase DragTarget;
        public string DragMessage;
        public object Data;
    }
}

