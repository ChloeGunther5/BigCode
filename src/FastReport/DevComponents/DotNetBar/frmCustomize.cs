namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class frmCustomize : Form
    {
        private TabControl tabCtrl;
        private Label label1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage1;
        private Button cmdNew;
        private Button cmdDelete;
        private Button cmdRename;
        private Button cmdReset;
        private CheckedListBox lstBars;
        private DotNetBarManager m_DotNetBar;
        private Button cmdKeyboard;
        private Button cmdClose;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListBox lstCategories;
        private ItemsListBox lstCommands;
        private bool m_ItemDrag;
        private Cursor m_MoveCursor;
        private Cursor m_CopyCursor;
        private Cursor m_NACursor;
        private IDesignTimeProvider m_DesignTimeProvider;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private bool m_DragCopy;
        private Point m_MouseDownPt;
        public BaseItem DragItem;
        private BaseItem m_EditItem;
        private ButtonItem m_PopupMenu;
        private Label label5;
        private CheckBox chkShowFullMenus;
        private CheckBox chkFullAfterDelay;
        private Label label6;
        private Button button1;
        private CheckBox chkShowScreenTips;
        private CheckBox chkTipsShowShortcuts;
        private Label label7;
        private ComboItem comboItem1;
        private ComboItem comboItem2;
        private ComboItem comboItem3;
        private ComboItem comboItem4;
        private ComboItem comboItem5;
        private ComboBoxEx cboAnimations;
        private ComboItem comboItem6;
        private Timer m_Timer;
        private Container components;
        private bool m_BarsLoading;

        public frmCustomize(DotNetBarManager ctrl);
        protected void BarsCheck(object sender, ItemCheckEventArgs ec);
        private void BarSelectionChanged(object sender, EventArgs e);
        private void BeginGroupClick(object sender, EventArgs e);
        private void ButtonStyleClick(object sender, EventArgs e);
        internal void CancelDrag();
        protected void CatSelectedIndexChanged(object sender, EventArgs e);
        protected void Close_Click(object sender, EventArgs e);
        protected void Commands_OnMouseDown(object sender, MouseEventArgs e);
        protected void Commands_OnMouseMove(object sender, MouseEventArgs e);
        private void CreateTimer();
        private void DeleteBar(object sender, EventArgs e);
        private void DeleteClick(object sender, EventArgs e);
        public void DesignTimeContextMenu(BaseItem objItem);
        private void DestroyTimer();
        protected override void Dispose(bool disposing);
        internal DotNetBarManager GetDotNetBarManager();
        private void InitializeComponent();
        private void ItemNameLostFocus(object sender, EventArgs arg);
        private void MouseMoveDrag(Point pScreen);
        private void MouseUpDrag(Point pScreen);
        private void NewBar(object sender, EventArgs e);
        protected override void OnClosed(EventArgs e);
        protected override void OnClosing(CancelEventArgs e);
        protected override void OnLoad(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override bool ProcessDialogKey(Keys keyData);
        public void RefreshBars();
        public void RefreshCategories();
        private void RenameBar(object sender, EventArgs e);
        private void ResetBar(object sender, EventArgs e);
        private void ResetItemClick(object sender, EventArgs e);
        private void ResetUsageData(object sender, EventArgs e);
        private void TimerTick(object sender, EventArgs e);
        protected override void WndProc(ref Message m);

        public bool DragInProgress { get; }
    }
}

