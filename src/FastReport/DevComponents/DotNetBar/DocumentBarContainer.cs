namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [DesignTimeVisible(false), ToolboxItem(false), TypeConverter(typeof(DocumentBarContainerConverter))]
    public class DocumentBarContainer : DocumentBaseContainer
    {
        private FastReport.DevComponents.DotNetBar.Bar m_Bar;

        public DocumentBarContainer();
        public DocumentBarContainer(FastReport.DevComponents.DotNetBar.Bar bar);
        public DocumentBarContainer(FastReport.DevComponents.DotNetBar.Bar bar, int proposedWidth, int proposedHeight);
        public override void Layout(Rectangle bounds);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.DotNetBar.Bar Bar { get; set; }

        public override bool Visible { get; }

        protected internal override Size MinimumSize { get; }
    }
}

