namespace FastReport.DevComponents.DotNetBar.Ribbon
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Windows.Forms;

    internal class QatToolbar : ItemControl
    {
        private CaptionItemContainer m_ItemContainer;
        private ElementStyle m_DefaultBackgroundStyle;

        public QatToolbar();
        protected override ElementStyle GetBackgroundStyle();
        public override BaseItem GetItem(string ItemName);
        public override ArrayList GetItems(string ItemName);
        public override ArrayList GetItems(string ItemName, Type itemType);
        public override ArrayList GetItems(string ItemName, Type itemType, bool useGlobalName);
        private void InitDefaultStyles();
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override bool ProcessMnemonic(char charCode);
        protected override void RecalcSize();

        [DevCoBrowsable(true), Description("Specifies the visual style of the control."), DefaultValue(4), Browsable(true), Category("Appearance")]
        public eDotNetBarStyle Style { get; set; }

        internal eDotNetBarStyle EffectiveStyle { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }
    }
}

