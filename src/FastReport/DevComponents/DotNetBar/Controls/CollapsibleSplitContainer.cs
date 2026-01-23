namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(CollapsibleSplitContainer), "Controls.CollapsibleSplitContainer.ico")]
    public class CollapsibleSplitContainer : SplitContainer
    {
        private const int ButtonSpacing = 2;
        private Rectangle _NearCollapseButton;
        private Rectangle _FarCollapseButton;
        private eButtonState _NearCollapseButtonState;
        private eButtonState _FarCollapseButtonState;
        private Orientation _CurrentOrientation;
        private Cursor _OriginalCursor;
        private PropertyInfo _OverrideCursorPropInfo;
        private CancelEventHandler BeforeNearCollapseButtonClick;
        private EventHandler NearCollapseButtonClicked;
        private int _OriginalSplitterDistance;
        private bool _IsPanel1Minimized;
        private bool _IsPanel2Minimized;
        private bool _InternalDistanceChange;
        private CancelEventHandler BeforeFarCollapseButtonClick;
        private EventHandler FarCollapseButtonClicked;
        private eSplitterButtonPosition _ButtonPosition;
        private eCollapseMode _CollapseMode;

        [Description("Occurs before far collapse button is clicked and allows you to cancel its action.")]
        public event CancelEventHandler BeforeFarCollapseButtonClick;

        [Description("Occurs before near collapse button is clicked and allows you to cancel its action.")]
        public event CancelEventHandler BeforeNearCollapseButtonClick;

        [Description("Occurs after far collapse button is clicked.")]
        public event EventHandler FarCollapseButtonClicked;

        [Description("Occurs after near collapse button is clicked.")]
        public event EventHandler NearCollapseButtonClicked;

        public CollapsibleSplitContainer();
        protected override void Dispose(bool disposing);
        private void FarCollapseButtonClick();
        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTable(eButtonState state);
        private bool IsButtonActive(eButtonState state);
        private void NearCollapseButtonClick();
        protected virtual void OnBeforeFarCollapseButtonClick(CancelEventArgs e);
        protected virtual void OnBeforeNearCollapseButtonClick(CancelEventArgs e);
        protected virtual void OnButtonPositionChanged(eSplitterButtonPosition oldValue, eSplitterButtonPosition newValue);
        protected virtual void OnCollapseModeChanged(eCollapseMode oldValue, eCollapseMode newValue);
        protected virtual void OnFarCollapseButtonClicked(EventArgs e);
        protected override void OnKeyUp(KeyEventArgs e);
        protected override void OnLayout(LayoutEventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected virtual void OnNearCollapseButtonClicked(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        private void RestoreOriginalCursor();
        private void SplitterMovedHandler(object sender, SplitterEventArgs e);
        private void UpdateButtonLayout();

        [Category("Appearance"), DefaultValue(0), Description("Indicates position of buttons inside container.")]
        public eSplitterButtonPosition ButtonPosition { get; set; }

        [Description("Specifies how panels are collapsed when collapse buttons are pressed."), Category("Behavior"), DefaultValue(0)]
        public eCollapseMode CollapseMode { get; set; }
    }
}

