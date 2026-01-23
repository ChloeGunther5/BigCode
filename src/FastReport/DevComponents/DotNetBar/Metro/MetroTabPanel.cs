namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.MetroTabPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class MetroTabPanel : PanelControl, IKeyTipsControl
    {
        private const string INFO_TEXT = "Drop controls here. Drag and Drop tabs and items to re-order.";
        private FastReport.DevComponents.DotNetBar.Metro.MetroTabItem _TabItem;
        private bool _UseCustomStyle;
        private bool _PopupMode;
        private MetroShell _MetroTab;
        private bool _ShowKeyTips;
        private string m_KeyTipsKeysStack;

        public MetroTabPanel();
        bool IKeyTipsControl.ProcessMnemonicEx(char charCode);
        private ElementStyle GetDefaultStyle();
        internal MetroShell GetMetroTab();
        protected override ElementStyle GetStyle();
        private Rectangle GetThemedRect(Rectangle r);
        protected override void OnLayout(LayoutEventArgs levent);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        internal void SetPopupMode(bool popupMode, MetroShell rc);

        internal bool IsPopupMode { get; }

        [Category("Appearance"), Browsable(true), DefaultValue(false), Description("Indicates whether style of the panel is managed by tab control automatically. Set this to true if you would like to control style of the panel.")]
        public bool UseCustomStyle { get; set; }

        [Browsable(false), DefaultValue((string) null), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.DotNetBar.Metro.MetroTabItem MetroTabItem { get; set; }

        [DefaultValue(0), Browsable(false)]
        public override DockStyle Dock { get; set; }

        [Browsable(false)]
        public System.Drawing.Size Size { get; set; }

        [Browsable(false)]
        public Point Location { get; set; }

        [Browsable(false)]
        public bool Visible { get; set; }

        [Browsable(false)]
        public override AnchorStyles Anchor { get; set; }

        [Browsable(false), DefaultValue("")]
        public override string Text { get; set; }

        bool IKeyTipsControl.ShowKeyTips { get; set; }

        string IKeyTipsControl.KeyTipsKeysStack { get; set; }

        private class XPositionComparer : IComparer
        {
            int IComparer.Compare(object x, object y);
        }
    }
}

