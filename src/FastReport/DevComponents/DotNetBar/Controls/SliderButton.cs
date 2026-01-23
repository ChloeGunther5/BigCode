namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class SliderButton : Control
    {
        private SlidePanel _SlidePanel;
        private Point _MouseOffset;
        private Point _MouseDownPoint;
        private Point _OriginalSlidePanelLocation;
        private bool _IsSlidingActive;
        private int MaximizedOffset;
        private static readonly Point SlideOffsetStart;
        private static readonly Point SlideOutSnapOffset;
        private Timer _Timer;
        private bool _AutoTopMostEnabled;
        internal static readonly Size DefaultSliderSize;
        private Size _SliderSize;
        internal static readonly Size DefaultActiveSliderSize;
        private Size _ActiveSliderSize;
        private bool _IsActive;
        private bool _IsMouseDown;
        private ElementStyle _Style;

        static SliderButton();
        public SliderButton(SlidePanel slidePanel);
        private void CheckAutoTopMostTimerTick(object sender, EventArgs e);
        private void DestroyTopmostCheckTimer();
        protected override void Dispose(bool disposing);
        private void ElementStyleChanged(object sender, EventArgs e);
        private Size GetSliderSize();
        protected virtual void OnActiveSliderSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnAutoTopMostEnabledChanged(bool oldValue, bool newValue);
        protected override void OnClick(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected virtual void OnIsActiveChanged(bool oldValue, bool newValue);
        protected virtual void OnIsMouseDownChanged(bool oldValue, bool newValue);
        protected override void OnMouseCaptureChanged(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected virtual void OnSliderSizeChanged(Size oldValue, Size newValue);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetActiveSliderSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSliderSize();
        private void SetupTopmostCheckTimer();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeActiveSliderSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSliderSize();
        internal void UpdatePosition();

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether slider button automatically checks whether its top-most control on the form, i.e. visible at all times on top of other controls")]
        public bool AutoTopMostEnabled { get; set; }

        [Description("Indicates slider size in default state. Notice that size specified here applies to Left and Right SlidePanel positions. For Top and Bottom positions the Width and Height are interchaged."), Category("Appearance")]
        public Size SliderSize { get; set; }

        [Description("Indicates slider size in active state. Notice that size specified here applies to Left and Right SlidePanel positions. For Top and Bottom positions the Width and Height are interchaged."), Category("Appearance")]
        public Size ActiveSliderSize { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Indicates  whether slider button is in active state.")]
        public bool IsActive { get; set; }

        protected override Size DefaultSize { get; }

        internal bool IsMouseDown { get; set; }

        public ElementStyle Style { get; set; }
    }
}

