namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using System;

    public class NodeExpandImageDisplay : NodeExpandDisplay
    {
        public override void DrawExpandButton(NodeExpandPartRendererEventArgs e)
        {
            if (!e.Node.Expanded)
            {
                if (e.ExpandImage != null)
                {
                    e.Graphics.DrawImage(e.ExpandImage, e.ExpandPartBounds);
                }
            }
            else if (e.ExpandImageCollapse != null)
            {
                e.Graphics.DrawImage(e.ExpandImageCollapse, e.ExpandPartBounds);
            }
        }
    }
}

