namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;

    public class NodeDisplay
    {
        private Point m_Offset;
        private Point m_LockedOffset;
        private FastReport.DevComponents.AdvTree.AdvTree m_Tree;
        internal ArrayList _PaintedNodes;
        internal static bool keyInvalid;

        public NodeDisplay(FastReport.DevComponents.AdvTree.AdvTree tree);
        internal static bool DrawExpandPart(Node node);
        internal static Rectangle GetCellRectangle(eCellRectanglePart part, Cell cell, Point offset);
        protected ElementStyle GetDefaultNodeStyle();
        protected NodeExpandDisplay GetExpandDisplay(eExpandButtonType e);
        public Point GetLockedOffset();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Rectangle GetNodeRectangle(eNodeRectanglePart part, Node node, Point offset);
        internal static bool HasColumnsVisible(Node node);
        protected bool IsRootNode(Node node);
        public void MoveHostedControls();
        public virtual void Paint(Graphics g, Rectangle clipRectangle);
        internal virtual void PaintColumnHeaders(ColumnHeaderCollection columns, Graphics g, bool treeControlHeader);
        public void SetLockedOffset(Point p);

        public virtual Point Offset { get; set; }

        public bool LockOffset { get; set; }

        public virtual Point DefaultOffset { get; }

        protected virtual FastReport.DevComponents.AdvTree.AdvTree Tree { get; set; }

        public ArrayList PaintedNodes { get; }
    }
}

