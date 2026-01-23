namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [Designer("FastReport.DevComponents.DotNetBar.Design.NavigationBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ComVisible(false)]
    public class NavigationBar : BarBaseControl, ISupportInitialize
    {
        private const int SPLITTER_SIZE = 6;
        private NavigationBarContainer m_ItemContainer;
        private bool m_SplitterVisible;
        private Cursor m_SavedSplitterCursor;
        private bool m_SplitterMouseDown;
        private EventHandler OptionsDialogClosed;
        private bool m_Initializing;
        private static RoundRectangleShapeDescriptor _ButtonShape;

        public event EventHandler OptionsDialogClosed;

        static NavigationBar();
        public NavigationBar();
        private void ApplyColorSchemeDefaults();
        protected override Rectangle GetItemContainerRectangle();
        protected virtual Rectangle GetSplitterRectangle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool HitTestSplitter(int x, int y);
        internal void InvokeOptionsDialogClosed();
        public void LoadLayout(string fileName);
        public void LoadLayout(XmlElement xmlParent);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected virtual void OnOptionsDialogClosed(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnSystemColorsChanged(EventArgs e);
        protected override void PaintContentOnTop(ItemPaintArgs pa);
        protected virtual void PaintSplitter(ItemPaintArgs pa);
        protected override bool ProcessMnemonic(char charCode);
        protected override void RecalcSize();
        public void SaveLayout(string fileName);
        public void SaveLayout(XmlElement xmlParent);
        public override void SetDesignTimeDefaults();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageSizeSummaryLine();
        public void ShowFewerButtons();
        public void ShowMoreButtons();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SplitterMouseDown(MouseEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SplitterMouseLeave();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SplitterMouseMove(MouseEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SplitterMouseUp(MouseEventArgs e);
        void ISupportInitialize.BeginInit();
        void ISupportInitialize.EndInit();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [Description("Indicates Configure Buttons button is visible."), Browsable(true), DevCoBrowsable(true), Category("Behavior"), DefaultValue(true)]
        public bool ConfigureItemVisible { get; set; }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates whether Show More Buttons and Show Fewer Buttons menu items are visible on Configure buttons menu.")]
        public bool ConfigureShowHideVisible { get; set; }

        [Description("Gets or sets whether Navigation Pane Options menu item is visible on Configure buttons menu."), Browsable(true), DevCoBrowsable(true), Category("Behavior"), DefaultValue(true)]
        public bool ConfigureNavOptionsVisible { get; set; }

        [DefaultValue(true), Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates whether Navigation Pane Add/Remove Buttons menu item is visible on Configure buttons menu.")]
        public bool ConfigureAddRemoveVisible { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(true), Category("Behavior"), Description("Indicates whether summary line is visible.")]
        public bool SummaryLineVisible { get; set; }

        [Browsable(true), DefaultValue(4), DevCoBrowsable(true), Category("Layout"), Description("Indicates the padding in pixels at the top portion of the item.")]
        public int ItemPaddingTop { get; set; }

        [Browsable(true), DefaultValue(4), DevCoBrowsable(true), Category("Layout"), Description("Indicates the padding in pixels at the bottom of the item.")]
        public int ItemPaddingBottom { get; set; }

        [Browsable(false)]
        public NavigationBarContainer ItemsContainer { get; }

        [Browsable(false)]
        public ButtonItem CheckedButton { get; }

        [DefaultValue(true), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates whether images are automatically resized to size specified in ImageSizeSummaryLine when button is on the bottom summary line of navigation bar.")]
        public bool AutoSizeButtonImage { get; set; }

        [DevCoBrowsable(true), Category("Appearance"), Description("Indicates size of the image that will be use to resize images to when button button is on the bottom summary line of navigation bar and AutoSizeButtonImage=true."), Browsable(true)]
        public Size ImageSizeSummaryLine { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string LayoutDefinition { get; set; }

        [DevCoBrowsable(true), DefaultValue(2), Description("Specifies the visual style of the control."), Browsable(true), Category("Appearance")]
        public eDotNetBarStyle Style { get; set; }

        internal IShapeDescriptor ButtonShape { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool IsSplitterMouseDown { get; }

        [DevCoBrowsable(true), Description("Indicates whether splitter on top of the navigation bar is visible."), DefaultValue(false), Browsable(true), Category("Layout")]
        public bool SplitterVisible { get; set; }
    }
}

