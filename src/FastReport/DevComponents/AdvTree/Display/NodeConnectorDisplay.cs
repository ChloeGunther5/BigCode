namespace FastReport.DevComponents.AdvTree.Display
{
    using System;
    using System.Drawing;

    public abstract class NodeConnectorDisplay
    {
        public virtual void DrawConnector(ConnectorRendererEventArgs info);
        protected Pen GetLinePen(ConnectorRendererEventArgs info);
    }
}

