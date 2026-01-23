namespace FastReport.DevComponents.DotNetBar.Ribbon
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.RibbonClientPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class RibbonClientPanel : PanelControl
    {
        private bool m_IsShadowEnabled;

        public RibbonClientPanel();
        protected override void PaintInnerContent(PaintEventArgs e, ElementStyle style, bool paintText);

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether panel automatically provides shadows for child controls.")]
        public bool IsShadowEnabled { get; set; }
    }
}

