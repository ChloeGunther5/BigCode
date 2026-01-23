namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false)]
    public class Separator : BaseItem
    {
        private FastReport.DevComponents.DotNetBar.Padding _Padding;
        private Size _FixedSize;

        public Separator();
        public Separator(string sItemName);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetPadding();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePadding();

        [Description("Gets or sets separator padding."), Browsable(true), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.Padding Padding { get; }

        public Size FixedSize { get; set; }
    }
}

