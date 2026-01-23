namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [ToolboxItem(true), ComVisible(false), ToolboxBitmap(typeof(RibbonBarMergeContainer), "Ribbon.RibbonControl.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.RibbonBarMergeContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class RibbonBarMergeContainer : RibbonPanel
    {
        private bool m_AutoActivateTab;
        private string m_RibbonTabText;
        private string m_MergeIntoRibbonTabItemName;
        private ArrayList m_MergedRibbonBarsList;
        private bool m_RibbonTabItemCreated;
        private bool m_PreMergedVisibleState;
        private bool m_AllowMerge;
        private string m_MergeRibbonGroupName;
        private int m_MergeRibbonTabItemIndex;
        private eRibbonTabColor m_RibbonTabColorTable;
        private EventHandler BeforeRibbonMerge;
        private EventHandler AfterRibbonMerge;
        private EventHandler BeforeRibbonUnmerge;
        private EventHandler AfterRibbonUnmerge;
        private string _RibbonTabKeyTips;

        public event EventHandler AfterRibbonMerge;

        public event EventHandler AfterRibbonUnmerge;

        public event EventHandler BeforeRibbonMerge;

        public event EventHandler BeforeRibbonUnmerge;

        public RibbonBarMergeContainer();
        private RibbonTabItem GetCreateRibbonTabItem(RibbonControl ribbon);
        public virtual void MergeRibbonBars(RibbonControl ribbon);
        protected virtual void OnAfterRibbonMerge(EventArgs e);
        protected virtual void OnAfterRibbonUnmerge(EventArgs e);
        protected virtual void OnBeforeRibbonMerge(EventArgs e);
        protected virtual void OnBeforeRibbonUnmerge(EventArgs e);
        public virtual void RemoveMergedRibbonBars(RibbonControl ribbon);

        public bool IsMerged { get; }

        [DefaultValue(true), Category("Behaviour"), Description("Indicates whether RibbonTab item the RibbonBar controls are added to when merged is automatically activated (selected) after controls are merged."), Browsable(true)]
        public bool AutoActivateTab { get; set; }

        [Category("Behaviour"), DefaultValue(true), Browsable(true), Description("Indicates whether merge functionality is enabled for the container.")]
        public bool AllowMerge { get; set; }

        [Localizable(true), Category("Data"), Description("Indicates the Ribbon Tab text for the tab that will be created when ribbon bar objects from this container are merged into the ribbon."), DefaultValue(""), Browsable(true)]
        public string RibbonTabText { get; set; }

        [DefaultValue(""), Category("Appearance"), Browsable(true), Description("Indicates the Key Tips access key or keys for the Ribbon Tab.")]
        public virtual string RibbonTabKeyTips { get; set; }

        [Category("Appearance"), Description("Indicates predefined color for the ribbon tab that is created when ribbon bar controls are merged into the ribbon."), DefaultValue(0), Browsable(true)]
        public eRibbonTabColor RibbonTabColorTable { get; set; }

        [Browsable(true), DefaultValue(""), Category("Data"), Description("Indicates the name of RibbonTabItem object that already exists on Ribbon control into which the RibbonBar controls are merged.")]
        public string MergeIntoRibbonTabItemName { get; set; }

        [DefaultValue(""), Category("Data"), Description("Indicates the name of the RibbonTabItemGroup the new Ribbon Tab Item that is created will be added to."), Browsable(true)]
        public string MergeRibbonGroupName { get; set; }

        [Description("Indicates the insertion index for the ribbon tab item that is created when ribbon bars are merged into the ribbon control."), Browsable(true), Category("Data"), DefaultValue(-1)]
        public int MergeRibbonTabItemIndex { get; set; }
    }
}

