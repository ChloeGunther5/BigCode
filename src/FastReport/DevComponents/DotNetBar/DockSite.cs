namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Xml;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.DockSiteDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class DockSite : Control
    {
        private eOrientation m_DockOrientation;
        private bool m_Layingout;
        private bool m_OversizeLayout;
        private DotNetBarManager m_Owner;
        private bool m_NeedsLayout;
        private bool m_NeedsNormalize;
        private FastReport.DevComponents.DotNetBar.ThemeRebar m_ThemeRebar;
        private eBackgroundImagePosition m_BackgroundImagePosition;
        private byte m_BackgroundImageAlpha;
        private Color m_BackColor2;
        private int m_BackColorGradientAngle;
        private bool m_Disposed;
        private DocumentDockUIManager m_DocumentUIManager;
        private bool m_LayoutSuspended;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool _DesignerLoading;
        private int m_OriginalSize;
        private bool m_OptimizeLayoutRedraw;
        private FastReport.DevComponents.DotNetBar.DocumentDockContainer m_DocumentDockContainer;

        public DockSite();
        public DockSite(DockStyle DockSide);
        internal void AddBar(Control objBar);
        internal void AddBar(Control objBar, int iInsertAtPosition);
        internal void AdjustBarPosition(Control objBar);
        protected override AccessibleObject CreateAccessibilityInstance();
        protected override void Dispose(bool disposing);
        private void EnforceClientMinSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Rectangle GetBarDockRectangle(Bar bar, ref DockSiteInfo pDockInfo);
        internal int GetClientHeight();
        internal int GetClientWidth();
        private ColorScheme GetColorScheme();
        internal bool GetDesignMode();
        private Rectangle GetDockLayoutRectangle();
        private int getDockLineHeight(int iStartPos, int iCurrentLine, bool bDirectionForward);
        private int getDockLineWidth(int iStartPos, int iCurrentLine, bool bDirectionForward);
        public DockSiteInfo GetDockSiteInfo(IDockInfo pDock, int x, int y);
        private DockSiteInfo GetDockSiteInfoH(IDockInfo pDock, int x, int y);
        private DockSiteInfo GetDockSiteInfoV(IDockInfo pDock, int x, int y);
        public DocumentDockUIManager GetDocumentUIManager();
        internal int GetFullSizeIndex();
        internal int GetPartialSizeIndex();
        internal Size GetSiteZOrderSize(DockSite dockSite, bool bFullSize);
        private void LayoutBars();
        public void LoadLayout(XmlElement xmlBars);
        private void NormalizeBars();
        protected override void OnControlAdded(ControlEventArgs e);
        protected override void OnControlRemoved(ControlEventArgs e);
        protected override void OnDockChanged(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs pevent);
        protected override void OnPaintBackground(PaintEventArgs pevent);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        private void ParentResized(object sender, EventArgs e);
        public void RecalcLayout();
        internal void RemoveBar(Control objBar);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackColor2();
        public void ResumeLayout();
        public void ResumeLayout(bool performLayout);
        public void SaveLayout(XmlElement xmlBars);
        internal void SetBarPosition(Control objBar, int iNewIndex);
        internal void SetBarPosition(Control objBar, int iNewIndex, bool bInNewLine);
        internal void SetOwner(DotNetBarManager owner);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackgroundImageAlpha();
        public void SuspendLayout();
        private void UpdateBarsCollection();
        protected override void WndProc(ref Message m);

        [Description("Indicates whether painting is disabled on dock site while layout of bars is performed."), DefaultValue(true)]
        public bool OptimizeLayoutRedraw { get; set; }

        [DefaultValue((string) null), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.DocumentDockContainer DocumentDockContainer { get; set; }

        [Description("Specifies background image position when container is larger than image."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), DefaultValue(0)]
        public eBackgroundImagePosition BackgroundImagePosition { get; set; }

        [Browsable(true), DefaultValue((byte) 0xff), Description("Specifies the transparency of background image."), Category("Appearance"), DevCoBrowsable(true)]
        public byte BackgroundImageAlpha { get; set; }

        [Category("Style"), Browsable(true), Description("Indicates the target gradient background color.")]
        public Color BackColor2 { get; set; }

        [Browsable(true), DefaultValue(90), Description("Indicates gradient fill angle."), Category("Style")]
        public int BackColorGradientAngle { get; set; }

        private bool IsToolbarDockSite { get; }

        private FastReport.DevComponents.DotNetBar.ThemeRebar ThemeRebar { get; }

        public override DockStyle Dock { get; set; }

        internal bool IsAnyControlVisible { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public bool NeedsLayout { get; set; }

        private bool IsLayoutSuspended { get; }

        internal int OriginalSize { get; set; }

        internal eOrientation DockOrientation { get; }

        internal bool IsDocumentDock { get; }

        [Browsable(false), DevCoBrowsable(false)]
        public DotNetBarManager Owner { get; }

        internal bool HasFixedBars { get; }

        public class DockSiteAccessibleObject : Control.ControlAccessibleObject
        {
            private DockSite m_Owner;

            public DockSiteAccessibleObject(DockSite owner);
            public override AccessibleObject GetChild(int iIndex);
            public override int GetChildCount();

            public override AccessibleRole Role { get; }

            public override Rectangle Bounds { get; }

            public override AccessibleStates State { get; }
        }
    }
}

