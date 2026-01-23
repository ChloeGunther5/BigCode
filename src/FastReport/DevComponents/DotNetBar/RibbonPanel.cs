namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.RibbonPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class RibbonPanel : PanelControl, IKeyTipsControl
    {
        private const string INFO_TEXT = "Drop RibbonBar or other controls here. Drag and Drop tabs and items to re-order.";
        private FastReport.DevComponents.DotNetBar.RibbonTabItem m_RibbonTabItem;
        private bool m_UseCustomStyle;
        private bool m_DefaultLayout;
        private bool m_StretchLastRibbonBar;
        private ElementStyle m_DefaultStyle;
        private RightToLeft m_RightToLeft;
        private bool m_InternalLayoutSuspend;
        private ButtonX m_ButtonScrollRight;
        private ButtonX m_ButtonScrollLeft;
        private Rectangle m_ViewBounds;
        private int m_ScrollOffset;
        private bool m_PopupMode;
        private RibbonControl m_RibbonControl;
        private bool m_ShowKeyTips;
        private string m_KeyTipsKeysStack;

        public RibbonPanel();
        bool IKeyTipsControl.ProcessMnemonicEx(char charCode);
        private ElementStyle GetDefaultStyle();
        private Rectangle GetLayoutRectangle();
        internal RibbonControl GetRibbonControl();
        protected override ElementStyle GetStyle();
        private Rectangle GetThemedRect(Rectangle r);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void LayoutRibbons();
        protected override void OnControlAdded(ControlEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        protected override void OnLayout(LayoutEventArgs levent);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        private void RepositionRibbons(ArrayList layoutOrder, Rectangle layoutRectangle, int spacing, Control lastVisibleControl, int lastControlIncrease);
        public void ResetScrollPosition();
        public void ScrollLeft();
        private void ScrollPanelLeftClick(object sender, EventArgs e);
        private void ScrollPanelRightClick(object sender, EventArgs e);
        public void ScrollRight();
        internal void SetPopupMode(bool popupMode, RibbonControl rc);
        private void SetScrollOffset(int offset);

        internal bool IsPopupMode { get; }

        internal bool InternalLayoutSuspend { get; set; }

        [Category("Layout"), Browsable(true), DefaultValue(false), Description("Indicates whether default control layout is used instead of Rendering layout for RibbonBar controls positioning.")]
        public bool DefaultLayout { get; set; }

        [Browsable(true), Category("Appearance"), DefaultValue(false), Description("Indicates whether style of the panel is managed by tab control automatically. Set this to true if you would like to control style of the panel.")]
        public bool UseCustomStyle { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.RibbonTabItem RibbonTabItem { get; set; }

        [Description("Whether last RibbonBar is stretched to fill available space inside of the panel."), DefaultValue(false), Browsable(true), Category("Layout")]
        public bool StretchLastRibbonBar { get; set; }

        [Browsable(false), DefaultValue(0)]
        public override DockStyle Dock { get; set; }

        [Browsable(false)]
        public System.Drawing.Size Size { get; set; }

        [Browsable(false)]
        public Point Location { get; set; }

        [Browsable(false)]
        public bool Visible { get; set; }

        [Browsable(false)]
        public override AnchorStyles Anchor { get; set; }

        [DefaultValue(""), Browsable(false)]
        public override string Text { get; set; }

        bool IKeyTipsControl.ShowKeyTips { get; set; }

        string IKeyTipsControl.KeyTipsKeysStack { get; set; }

        private class ResizeOrderComparer : IComparer
        {
            int IComparer.Compare(object x, object y);
        }

        private class XPositionComparer : IComparer
        {
            int IComparer.Compare(object x, object y);
        }
    }
}

