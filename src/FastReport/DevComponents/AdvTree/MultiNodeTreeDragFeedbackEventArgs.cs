namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Windows.Forms;

    public class MultiNodeTreeDragFeedbackEventArgs : TreeDragFeedbackEventArgs
    {
        private Node[] _DragNodes;

        public MultiNodeTreeDragFeedbackEventArgs(Node parentNode, int insertPosition, Node[] dragNodes);
        public MultiNodeTreeDragFeedbackEventArgs(Node parentNode, int insertPosition, Node[] dragNodes, DragDropEffects effect);

        public Node[] DragNodes { get; set; }
    }
}

