namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DefaultEvent("SelectedItemChanged"), ToolboxItem(true), ToolboxBitmap(typeof(CrumbBar), "CrumbBar.CrumbBar.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.CrumbBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false)]
    public class CrumbBar : ItemControl
    {
        private CrumbBarItemsCollection _Items;
        private CrumbBarViewContainer _ViewContainer;
        private Office2007Renderer _VistaRenderer;
        private CrumBarSelectionEventHandler SelectedItemChanging;
        private CrumBarSelectionEventHandler SelectedItemChanged;
        private CrumbBarItem _SelectedItem;
        private eCrumbBarStyle _Style;
        private Size _PreferredSize;
        private string _PathSeparator;
        private string m_LicenseKey;

        public event CrumBarSelectionEventHandler SelectedItemChanged;

        [Description("Occurs before SelectedItem has changed and provides opportunity to cancel the change.")]
        public event CrumBarSelectionEventHandler SelectedItemChanging;

        public CrumbBar();
        private void AdjustSize();
        public CrumbBarItem FindByName(string name);
        private CrumbBarItem FindCrumbBarItem(IList subitems, string name);
        private CrumbBarItemViewColorTable GetCrumbBarVistaColorTable();
        internal static CrumbBarItemViewColorTable GetCrumbBarVistaColorTable(ColorFactory factory);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public CrumbBarItem GetFirstVisibleItem();
        internal static string GetFullPath(CrumbBarItem item, string pathSeparator);
        public bool GetIsInSelectedPath(CrumbBarItem item);
        private object GetItemView(CrumbBarItem current, bool canCreateNewView);
        public override Size GetPreferredSize(Size proposedSize);
        public override BaseRenderer GetRenderer();
        private void InitializeVistaRenderer();
        private void InvalidateAutoSize();
        protected override void OnHandleCreated(EventArgs e);
        internal void OnItemsCleared();
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnSelectedItemChanged(CrumbBarSelectionEventArgs e);
        protected virtual void OnSelectedItemChanging(CrumbBarSelectionEventArgs e);
        protected virtual void OnStyleChanged(eCrumbBarStyle oldValue, eCrumbBarStyle newValue);
        internal void RefreshView();
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified);
        public void SetSelectedItem(CrumbBarItem selection, eEventSource source);
        public bool ShowSelectedItemPopupMenu();
        private void UpdateSelectedItemImage(CrumbBarItem selection);

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates currently selected item")]
        public CrumbBarItem SelectedItem { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Editor("FastReport.DevComponents.DotNetBar.Design.CrumbBarItemCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(false)]
        public CrumbBarItemsCollection Items { get; }

        [DefaultValue(5), Category("Appearance"), Description("Indicates visual style of the control.")]
        public eCrumbBarStyle Style { get; set; }

        [Browsable(false)]
        public Office2007ColorTable VistaColorTable { get; }

        protected override Size DefaultSize { get; }

        [Localizable(true), Browsable(false)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Browsable(true), DefaultValue(false), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoSize { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image BackgroundImage { get; set; }

        [Description("Indicates the delimiter string that the tree node path uses."), DefaultValue(@"\"), Browsable(false)]
        public string PathSeparator { get; set; }

        [Browsable(false)]
        public override eBarImageSize ImageSize { get; set; }

        [Browsable(false)]
        public override ImageList ImagesLarge { get; set; }

        [Browsable(false)]
        public override ImageList ImagesMedium { get; set; }

        [Browsable(false)]
        public override Font KeyTipsFont { get; set; }

        [Browsable(false)]
        public override bool ShowShortcutKeysInToolTips { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }
    }
}

