namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Drawing;

    internal class NodeTileLayout : NodeLayout
    {
        private bool _Groupping;
        private CellTileLayout _CellLayout;

        public NodeTileLayout(FastReport.DevComponents.AdvTree.AdvTree treeControl, Rectangle clientArea, LayoutSettings layoutSettings);
        private bool ExpandPartAlignedNear(Node node);
        protected internal override CellLayout GetCellLayout();
        protected override NodeColumnInfo GetDefaultColumnInfo();
        protected override NodeLayoutContextInfo GetDefaultNodeLayoutContextInfo(Graphics graphics);
        protected override NodeColumnInfo GetNodeColumnInfo(Node node);
        protected override bool HasExpandPart(NodeLayoutContextInfo layoutInfo);
        private void LayoutTopLevelColumns(NodeLayoutContextInfo layoutInfo);
        public override void PerformLayout();
        private Rectangle ProcessChildNodes(NodeLayoutContextInfo layoutInfo, Node node, int nodeVerticalSpacing, NodeColumnInfo childColumns);
        private void ProcessNode(NodeLayoutContextInfo layoutInfo);
        private Rectangle ProcessTopLevelNodes(Rectangle area, NodeLayoutContextInfo layoutInfo, Node[] topLevelNodes);
        public override void UpdateTopLevelColumnsWidth();

        protected override bool ReserveExpandPartSpace { get; }

        public bool Groupping { get; set; }
    }
}

