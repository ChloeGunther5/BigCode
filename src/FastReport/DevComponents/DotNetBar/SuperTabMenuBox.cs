namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class SuperTabMenuBox : PopupItem
    {
        private SuperTabControlBox _ControlBox;
        private Size _ItemSize;
        private bool _IsMouseOver;
        private bool _IsMouseDown;
        private bool _AutoHide;
        private bool _ShowTabsOnly;
        private bool _ShowImages;
        private bool _RaiseClickOnSelection;

        public SuperTabMenuBox(SuperTabControlBox controlBox);
        private bool AllItemsVisible();
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private Bitmap GetMenuButton1(Graphics g, Color color);
        private Bitmap GetMenuButton2(Graphics g, Color color);
        private Point GetPopupPosition();
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseEnter();
        public override void InternalMouseLeave();
        public override void InternalMouseUp(MouseEventArgs objArg);
        private void LoadItemsMenu(SubItemsCollection tabs);
        private void LoadTabMenu();
        private void LoadTabsMenu(SubItemsCollection tabs);
        private void MyRefresh();
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        private void SetMenuImage(ButtonItem bi, CompositeImage image);
        private void SetMenuImage(ButtonItem bi, SuperTabItem tab);
        private void SuperTabMenuBoxClick(object sender, EventArgs e);

        [Browsable(false)]
        public override bool BeginGroup { get; set; }

        [Browsable(false)]
        public override bool AutoCollapseOnClick { get; set; }

        [Browsable(false)]
        public override bool CanCustomize { get; set; }

        [Browsable(false)]
        public override string Category { get; set; }

        [Browsable(false)]
        public override bool ClickAutoRepeat { get; set; }

        [Browsable(false)]
        public override int ClickRepeatInterval { get; set; }

        [Browsable(false)]
        public override System.Windows.Forms.Cursor Cursor { get; set; }

        [Browsable(false)]
        public override bool Enabled { get; set; }

        [Browsable(false)]
        public override bool Stretch { get; set; }

        [Browsable(false)]
        public override string Text { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }

        [Browsable(false)]
        public override string Tooltip { get; set; }

        [Browsable(false)]
        public override eItemAlignment ItemAlignment { get; set; }

        [Browsable(false)]
        public override string KeyTips { get; set; }

        [Browsable(false)]
        public override ShortcutsCollection Shortcuts { get; set; }

        [Browsable(false)]
        public override string Description { get; set; }

        [Browsable(false)]
        public override bool GlobalItem { get; set; }

        [Browsable(false)]
        public override bool ShowSubItems { get; set; }

        [Browsable(false)]
        public override string GlobalName { get; set; }

        [Browsable(false)]
        public override FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        [Browsable(false)]
        public override object CommandParameter { get; set; }

        [Description("Indicates whether the MenuBox is automatically hidden when the tab items size does not exceed the size of the control."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public bool AutoHide { get; set; }

        [Browsable(true), Description("Indicates whether the MenuBox raises a ClickEvent when selected."), DefaultValue(false), Category("Behavior")]
        public bool RaiseClickOnSelection { get; set; }

        [Description("Indicates whether MenuBox shows only Tabs entries."), Browsable(true), DefaultValue(true), Category("Behavior")]
        public bool ShowTabsOnly { get; set; }

        [Category("Behavior"), Browsable(true), DefaultValue(true), Description("Indicates whether the MenuBox displays each menu entry with its associated Image/Icon.")]
        public bool ShowImages { get; set; }

        [Description("Indicates MenuBox Visible state."), DefaultValue(true), Category("Behavior"), Browsable(true)]
        public override bool Visible { get; set; }

        internal bool IsMouseDown { get; }

        internal bool IsMouseOver { get; }
    }
}

