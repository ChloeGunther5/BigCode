namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(MetroShell), "MetroToolbar.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.MetroToolbarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false), ToolboxItem(true)]
    public class MetroToolbar : ItemControl
    {
        private CancelEventHandler ExpandedChanging;
        private EventHandler ExpandedChanged;
        private MetroToolbarContainer _ItemContainer;
        private bool _ToolbarRegistered;
        private bool _AutoRegister;
        private bool _SetExpandedDelayed;
        private bool _ExpandedDelayed;
        private bool _Expanded;
        private eExpandDirection _LastExpandDirection;
        private bool _ChangingExpanded;
        private Timer _ActiveWindowTimer;
        private IntPtr _ForegroundWindow;
        private IntPtr _ActiveWindow;
        private bool _AutoCollapse;
        private int _AnimationSpeed;
        private eExpandDirection _ExpandDirection;
        private string _LicenseKey;

        [Description("Occurs after Expanded property value has changed, i.e. control was expanded or collapsed.")]
        public event EventHandler ExpandedChanged;

        [Description("Occurs before Expanded property has changed, i.e. control expanded or collapsed and allows you to cancel action by setting Cancel=true on event arguments.")]
        public event CancelEventHandler ExpandedChanging;

        public MetroToolbar();
        private void ActiveWindowTimer_Tick(object sender, EventArgs e);
        private void ChildItemAdded(object sender, EventArgs e);
        private void ChildItemRemoved(object sender, ItemRemovedEventArgs e);
        private void CollapseToolbar(eEventSource source);
        protected override void Dispose(bool disposing);
        private MetroShell GetAppMetroTab();
        public override int GetAutoSizeHeight();
        private eExpandDirection GetExpandDirection();
        private MetroShell GetMetroTab();
        private void OnActiveWindowTrackingChanged();
        protected virtual void OnAnimationSpeedChanged(int oldValue, int newValue);
        protected virtual void OnAutoCollapseChanged(bool oldValue, bool newValue);
        protected virtual void OnExpandDirectionChanged(eExpandDirection oldValue, eExpandDirection newValue);
        private void OnExpandedChanged();
        protected virtual void OnExpandedChanged(EventArgs e);
        protected virtual void OnExpandedChanging(CancelEventArgs e);
        protected override void OnForeColorChanged(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnItemClick(BaseItem item);
        protected override void OnItemMouseUp(BaseItem item, MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override bool OnSysMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void PaintControlBackground(ItemPaintArgs pa);
        protected override void RecalcSize();
        private void RegisterToolbar();
        public void RegisterToolbar(MetroShell tab);
        private void StopAutoCollapseTracking();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void TrackAutoCollapse();
        private void UnregisterToolbar();
        public void UnregisterToolbar(MetroShell tab);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection Items { get; }

        [DefaultValue(0), Category("Appearance"), Description("Gets or sets spacing between items.")]
        public int ItemSpacing { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection ExtraItems { get; }

        [DefaultValue(true), Browsable(false), Category("Behavior"), Description("Indicates whether toolbar is attempted to be automatically registered with parent MetroTab control so it can participate in Quick Access Toolbar operations")]
        public bool AutoRegister { get; set; }

        [Description("Indicates whether control is expanded or not. When control is expanded both main and extra toolbar items are visible."), Browsable(true), Category("Layout"), DefaultValue(false)]
        public bool Expanded { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether control is automatically collapsed, Expanded property set to False, if control was expanded and any button on the control was clicked or mouse is clicked elsewhere, parent form has lost input focus or some other control gains input focus.")]
        public bool AutoCollapse { get; set; }

        [DefaultValue(150), Category("Behavior"), Description("Indicates animation speed duration in milliseconds. Default value is 150 milliseconds. Set to zero, 0 to disable animation.")]
        public int AnimationSpeed { get; set; }

        [Category("Behavior"), Description("Indicates expand direction for the toolbar"), DefaultValue(0)]
        public eExpandDirection ExpandDirection { get; set; }

        [DefaultValue(true), Description("Indicates whether Expand button is visible"), Category("Appearance")]
        public bool ExpandButtonVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Layout"), Description("Indicates whether control height is set automatically."), DefaultValue(true)]
        public override bool AutoSize { get; set; }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey { get; set; }
    }
}

