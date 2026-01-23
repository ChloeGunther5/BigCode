namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class MenuPanel : Control, IDesignTimeProvider, IAccessibilitySupport, IKeyTipsControl, IKeyTipsRenderer
    {
        private const int WM_MOUSEACTIVATE = 0x21;
        private const int MA_NOACTIVATE = 3;
        private const int MA_NOACTIVATEANDEAT = 4;
        private const int DEFAULT_SIDE_WIDTH = 0x10;
        private const int GROUP_SPACINGDOTNET = 3;
        private const int GROUP_SPACINGOFFICE = 9;
        private const int DEFAULT_EXPAND_BUTTON_HEIGHT = 14;
        private const int OFFICE2003_EXPAND_BUTTON_HEIGHT = 0x12;
        protected BaseItem m_ParentItem;
        protected BaseItem m_HotSubItem;
        protected Point m_ParentItemScreenPos;
        private bool m_Hover;
        private bool m_Scroll;
        private bool m_TopScroll;
        private bool m_BottomScroll;
        private int m_ScrollTopPosition;
        private int m_TopScrollHeight;
        private int m_BottomScrollHeight;
        private Rectangle m_ClientRect;
        private SideBarImage m_SideBarImage;
        private Rectangle m_SideRect;
        private object m_Owner;
        private bool m_IsCustomizeMenu;
        private Point m_MouseDownPt;
        private ePersonalizedMenus m_PersonalizedMenus;
        private int EXPAND_BUTTON_HEIGHT;
        private MenuPanel.ExpandButtonData m_ExpandButton;
        private Timer m_ScrollTimer;
        private ePopupAnimation m_PopupAnimation;
        private PopupShadow m_DropShadow;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_IgnoreDuplicateMouseMove;
        private MouseEventArgs m_LastMouseMoveEvent;
        internal bool m_AccessibleObjectCreated;
        private bool m_PopupMenu;
        private bool m_ShowToolTips;
        private BaseItem m_DelayedCollapseItem;
        private bool m_LastExpandedOnHover;
        private bool m_AntiAlias;
        private int m_CornerSize;
        private BaseItem m_DoDefaultActionItem;
        internal bool UseWholeScreenForSizeChecking;
        private bool m_ShowKeyTips;
        private string m_KeyTipsKeysStack;
        private Font m_KeyTipsFont;
        private KeyTipsCanvasControl m_KeyTipsCanvas;
        private bool m_DragDropInProgress;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private IDesignTimeProvider m_DesignTimeProvider;
        private BaseItem m_DragItem;
        private IDesignTimeProvider m_DragDropDesignTimeProvider;
        private bool m_DesignerParent;

        public MenuPanel();
        private bool AddtoDesignTimeContainer();
        private bool CanGetMouseFocus(BaseItem item);
        private bool CheckScrolling();
        internal void ClearHotSubItem();
        public void Close();
        private void CollapseItemDelayed(BaseItem item);
        protected override AccessibleObject CreateAccessibilityInstance();
        protected virtual void CreateKeyTipCanvas();
        private void DesignTimeMouseDown(MouseEventArgs e);
        private void DesignTimeMouseMove(MouseEventArgs e);
        private void DesignTimeMouseUp(MouseEventArgs e);
        protected virtual void DestroyKeyTipCanvas();
        protected override void Dispose(bool disposing);
        private bool DoPaintSide(BaseItem item);
        public void DrawReversibleMarker(int iPos, bool Before);
        internal void ExKeyDown(KeyEventArgs e);
        private BaseItem ExpandedItem();
        internal void ExpandRecentlyUsed();
        void IKeyTipsRenderer.PaintKeyTips(Graphics g);
        protected internal BaseItem FocusedItem();
        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem);
        protected virtual BaseItem GetItemForMnemonic(BaseItem container, char charCode, bool deepScan);
        internal ItemPaintArgs GetItemPaintArgs(Graphics g);
        private List<BaseItem> GetItemsForMnemonic(BaseItem container, char charCode);
        protected virtual Font GetKeyTipFont();
        protected virtual Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip);
        private MenuPanel.InternalMenuColors GetMenuColors(ItemPaintArgs pa);
        private BaseRenderer GetRenderer();
        private ISite GetSite();
        public void Hide();
        public void InsertItemAt(BaseItem objItem, int iPos, bool Before);
        internal void InternalMouseHover();
        internal void InternalMouseMove(MouseEventArgs e);
        internal void InternalMouseUp(MouseEventArgs e);
        private bool IsChildItem(BaseItem item);
        protected BaseItem ItemAtLocation(int x, int y);
        protected override void OnClick(EventArgs e);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected virtual void OnShowKeyTipsChanged();
        protected override void OnVisibleChanged(EventArgs e);
        internal virtual void PaintContainerKeyTips(BaseItem container, BaseRenderer renderer, KeyTipsRendererEventArgs e);
        protected void PaintDotNet(ItemPaintArgs pa);
        private void PaintExpandButton(ItemPaintArgs pa, MenuPanel.InternalMenuColors menuColors);
        private void PaintItems(ItemPaintArgs pa, MenuPanel.InternalMenuColors menuColors);
        protected virtual void PaintKeyTips(Graphics g);
        private void PaintMenuItemSide(ItemPaintArgs pa, Rectangle sideRect, MenuPanel.InternalMenuColors menuColors);
        protected void PaintOffice(ItemPaintArgs pa);
        private void PaintSideBar(ItemPaintArgs pa);
        private void ParentControlMouseWheel(object sender, MouseEventArgs e);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        private bool ProcessContainerAccessKey(BaseItem container, char key);
        public virtual bool ProcessMnemonicEx(char charCode);
        public void RecalcLayout();
        public void RecalcSize();
        private void RecalcSizeDotNet();
        private void RecalcSizeOffice();
        private void RefreshExpandButton();
        private void RepositionItems();
        private void ResetHover();
        private void RestoreContainer();
        private void ScrollItemsDown();
        private void ScrollItemsUp();
        private void ScrollTimerTick(object sender, EventArgs e);
        internal void SelectFirstItem();
        internal void SetFocusItem(BaseItem objFocus);
        private void SetRoundRegion(Control c);
        private void SetupAccessibility();
        private void SetupRegion();
        private void SetupScrollTimer();
        public void Show();
        protected override void WndProc(ref Message m);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool ShowKeyTips { get; set; }

        string IKeyTipsControl.KeyTipsKeysStack { get; set; }

        [DefaultValue((string) null), Browsable(true), Description("Indicates font that is used to display Key Tips (accelerator keys) when they are displayed."), Category("Appearance")]
        public virtual Font KeyTipsFont { get; set; }

        BaseItem IAccessibilitySupport.DoDefaultActionItem { get; set; }

        [DevCoBrowsable(true), DefaultValue(true), Browsable(true)]
        public bool PopupMenu { get; set; }

        private bool IsContainerMenu { get; }

        private bool IsGradientStyle { get; }

        public BaseItem ParentItem { get; set; }

        private bool IsRoundRegion { get; }

        private bool IsContextMenu { get; }

        private int ClientMarginLeft { get; }

        private int ClientMarginTop { get; }

        private int ClientMarginRight { get; }

        private int ClientMarginBottom { get; }

        internal bool DisplayShadow { get; }

        [DefaultValue(false), Browsable(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting.")]
        public bool AntiAlias { get; set; }

        internal bool AlphaShadow { get; }

        [Browsable(true), Description("Indicates whether Tooltips are shown on Bar and it's sub-items."), DevCoBrowsable(true), DefaultValue(true), Category("Run-time Behavior")]
        public bool ShowToolTips { get; set; }

        public SideBarImage SideBar { get; set; }

        public object Owner { get; set; }

        internal bool IsCustomizeMenu { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates when menu items are displayed when MenuVisiblity is set to VisibleIfRecentlyUsed and RecentlyUsed is true.")]
        public ePersonalizedMenus PersonalizedMenus { get; set; }

        public bool PersonalizedAllVisible { get; set; }

        public ePopupAnimation PopupAnimation { get; set; }

        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; set; }

        public BaseItem HotSubItem { get; set; }

        [StructLayout(LayoutKind.Sequential)]
        private struct ExpandButtonData
        {
            public bool PersonalizedAllVisible;
            public bool ShowExpandButton;
            public Rectangle Rect;
            public bool MouseOver;
            public ExpandButtonData(bool personalizedallvisible, bool showexpandbutton, Rectangle rExpandButton, bool mouseover);
        }

        private class InternalMenuColors
        {
            public LinearGradientColorTable Background;
            public LinearGradientColorTable Side;
            public LinearGradientColorTable SideUnused;
            public LinearGradientColorTable Border;
            public LinearGradientColorTable SideBorder;
            public LinearGradientColorTable SideBorderLight;

            public InternalMenuColors();
        }

        public class PopupMenuAccessibleObject : Control.ControlAccessibleObject
        {
            private MenuPanel m_Owner;

            public PopupMenuAccessibleObject(MenuPanel owner);
            public override void DoDefaultAction();
            internal void GenerateEvent(AccessibleEvents e);
            internal void GenerateEvent(BaseItem sender, AccessibleEvents e);
            public override AccessibleObject GetChild(int iIndex);
            public override int GetChildCount();
            public override void Select(AccessibleSelection flags);

            public override AccessibleRole Role { get; }

            public override AccessibleObject Parent { get; }

            public override Rectangle Bounds { get; }

            public override AccessibleStates State { get; }
        }
    }
}

