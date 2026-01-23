namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.TabControlPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class TabControlPanel : PanelEx
    {
        private const string INFO_TEXT = "Drop controls on this panel to associate them with currently selected tab.";
        private FastReport.DevComponents.DotNetBar.TabItem m_Tab;
        private bool m_UseCustomStyle;

        public TabControlPanel();
        private Rectangle GetThemedRect(Rectangle r);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);

        [DefaultValue((string) null), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.TabItem TabItem { get; set; }

        [DefaultValue(false), Description("Indicates whether style of the panel is managed by tab control automatically. Set this to true if you would like to control style of the panel."), Browsable(true), Category("Appearance")]
        public bool UseCustomStyle { get; set; }

        [DefaultValue(0), Browsable(false)]
        public override DockStyle Dock { get; set; }
    }
}

