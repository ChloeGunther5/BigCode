namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.PanelDockContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class PanelDockContainer : PanelEx
    {
        private const string INFO_TEXT = "Drop controls here. Drag and Drop tabs to perform docking.";
        private FastReport.DevComponents.DotNetBar.DockContainerItem m_DockContainerItem;
        private bool m_UseCustomStyle;

        public PanelDockContainer();
        private TabStrip GetDockTabStrip();
        private DotNetBarManager GetDotNetBarManager();
        private Rectangle GetThemedRect(Rectangle r);
        protected override void OnColorSchemeChanged();
        protected override void OnEnter(EventArgs e);
        protected override void OnLeave(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool AutoSize { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override System.Windows.Forms.AutoSizeMode AutoSizeMode { get; set; }

        private eTabStripAlignment TabAlignment { get; }

        [DefaultValue(false), Browsable(true), Description("Indicates whether style of the panel is managed by tab control automatically. Set this to true if you would like to control style of the panel."), Category("Appearance")]
        public bool UseCustomStyle { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.DockContainerItem DockContainerItem { get; set; }

        [DefaultValue(0), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override DockStyle Dock { get; set; }

        [Browsable(false)]
        public System.Drawing.Size Size { get; set; }

        [Browsable(false)]
        public Point Location { get; set; }

        [Browsable(false)]
        public bool Visible { get; set; }

        [Browsable(false)]
        public override AnchorStyles Anchor { get; set; }
    }
}

