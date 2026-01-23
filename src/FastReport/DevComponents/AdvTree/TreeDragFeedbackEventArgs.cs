namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Windows.Forms;

    public class TreeDragFeedbackEventArgs : EventArgs
    {
        public bool AllowDrop;
        public Node ParentNode;
        public int InsertPosition;
        private Node _DragNode;
        internal bool EffectSet;
        private DragDropEffects _Effect;

        public TreeDragFeedbackEventArgs();
        public TreeDragFeedbackEventArgs(Node parentNode, int insertPosition, Node dragNode);
        public TreeDragFeedbackEventArgs(Node parentNode, int insertPosition, Node dragNode, DragDropEffects effect);

        public Node DragNode { get; set; }

        public DragDropEffects Effect { get; set; }
    }
}

