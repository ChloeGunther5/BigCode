namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class MetroTabStrip : ItemControl
    {
        private MetroStripContainerItem _StripContainer;
        private int _CaptionHeight;
        private bool _CaptionVisible;
        private Rectangle _CaptionBounds;
        private Rectangle _QuickToolbarBounds;
        private Rectangle _SystemCaptionItemBounds;
        private Font _CaptionFont;
        private bool _CanCustomize;
        private ElementStyle _DefaultBackgroundStyle;
        private bool _KeyTipsEnabled;
        private string _TitleText;
        private MarkupLinkClickEventHandler TitleTextMarkupLinkClick;
        private BodyElement _TitleTextMarkup;
        internal Rectangle TitleTextMarkupLastArrangeBounds;
        private bool _AltFocus;
        private IKeyTipsControl _AltFocusedControl;
        private bool _ShowIcon;
        private bool _MouseDownOnCaption;

        [Description("Occurs when text markup link from TitleText markup is clicked.")]
        public event MarkupLinkClickEventHandler TitleTextMarkupLinkClick;

        public MetroTabStrip();
        internal void BackstageTabClosed(SuperTabControl tabControl);
        private char CharFromInt(int key);
        internal void ClearMDIChildSystemItems(bool bRecalcLayout);
        internal void CloseParentForm();
        protected override void Dispose(bool disposing);
        public void ExitKeyTipsMode();
        internal int GetAbsoluteCaptionHeight();
        internal BaseItem GetApplicationButton();
        public override int GetAutoSizeHeight();
        protected override ElementStyle GetBackgroundStyle();
        internal Rectangle GetCaptionContainerBounds();
        public int GetCaptionHeight();
        protected override ColorScheme GetColorScheme();
        public override BaseItem GetItem(string ItemName);
        internal Rectangle GetItemContainerBounds();
        public override ArrayList GetItems(string ItemName);
        public override ArrayList GetItems(string ItemName, Type itemType);
        public override ArrayList GetItems(string ItemName, Type itemType, bool useGlobalName);
        protected override Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip);
        private MetroShell GetMetroTab();
        internal int GetTotalCaptionHeight();
        private void GiveKeyTipsAltFocus();
        protected bool HitTestCaption(Point p);
        internal void InitDefaultStyles();
        internal ElementStyle InternalGetBackgroundStyle();
        protected override void InternalOnClick(MouseButtons mb, Point mousePos);
        private void InternalTitleTextMarkupLinkClick(object sender, EventArgs e);
        internal void InvokeClick(EventArgs e);
        internal void InvokeMouseDown(MouseEventArgs e);
        internal void InvokeMouseMove(MouseEventArgs e);
        internal void InvokeMouseUp(MouseEventArgs e);
        private void MDISysItemClick(object sender, EventArgs e);
        protected override void OnActiveWindowChanged();
        private void OnCaptionVisibleChanged();
        internal void OnChildItemClick(BaseItem item);
        protected override void OnClick(EventArgs e);
        protected override void OnDoubleClick(EventArgs e);
        protected override bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnPopupItemRightClick(BaseItem item);
        protected override void OnResize(EventArgs e);
        internal void OnRibbonBarShowKeyTips(RibbonBar bar);
        protected override void OnShowKeyTipsChanged();
        protected override bool OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override bool OnSysMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void PaintControlBackground(ItemPaintArgs pa);
        protected override void PaintKeyTips(Graphics g);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        protected override bool ProcessDialogKey(Keys keyData);
        protected override bool ProcessMnemonic(char charCode);
        public override bool ProcessMnemonicEx(char charCode);
        protected override void RecalcSize();
        private void ReleaseAltFocus();
        internal void ShowMDIChildSystemItems(Form objMdiChild, bool bRecalcLayout);
        internal void ShowSystemMenu(Point p);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void SystemCaptionClick(object sender, EventArgs e);
        private MouseEventArgs TranslateMouseEventArgs(MouseEventArgs e);
        protected override void WndProc(ref Message m);

        [Category("Appearance"), Browsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), EditorBrowsable(EditorBrowsableState.Always), Description("Indicates text displayed on Ribbon Title instead of the Form.Text property.")]
        public string TitleText { get; set; }

        internal BodyElement TitleTextMarkupBody { get; }

        [DefaultValue(true), Description("Indicates whether KeyTips functionality is enabled."), Browsable(true), Category("Behavior")]
        public bool KeyTipsEnabled { get; set; }

        [Description("Indicates whether control can be customized. Caption must be visible for customization to be fully enabled."), DefaultValue(true), Browsable(true), Category("Customization")]
        public bool CanCustomize { get; set; }

        [Browsable(true), Description("Indicates explicit height of the caption provided by control"), DefaultValue(0), Category("Appearance")]
        public int CaptionHeight { get; set; }

        internal bool HasVisibleTabs { get; }

        internal Rectangle CaptionBounds { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Rectangle QuickToolbarBounds { get; set; }

        internal Rectangle SystemCaptionItemBounds { get; set; }

        internal FastReport.DevComponents.DotNetBar.SystemCaptionItem SystemCaptionItem { get; }

        [Browsable(true), Description("Indicates whether custom caption line provided by the control is visible."), DefaultValue(false), Category("Appearance")]
        public bool CaptionVisible { get; set; }

        [Description(""), Category("Appearance"), Browsable(true), DefaultValue((string) null)]
        public Font CaptionFont { get; set; }

        internal eDotNetBarStyle EffectiveStyle { get; }

        [DefaultValue(7), Description("Specifies the visual style of the control."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public eDotNetBarStyle Style { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [Browsable(false)]
        public MetroTabItem SelectedTab { get; }

        internal bool IsMaximized { get; }

        internal override bool IsGlassEnabled { get; }

        [Browsable(false)]
        public bool IsInKeyTipsMode { get; }

        [DefaultValue(true), Description("Indicates whether Form.Icon is shown in top-left corner."), Category("Appearance")]
        public bool ShowIcon { get; set; }

        internal bool MouseDownOnCaption { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection QuickToolbarItems { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GenericItemContainer CaptionContainerItem { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SimpleItemContainer StripContainerItem { get; }

        internal MetroStripContainerItem MetroStripContainer { get; }
    }
}

