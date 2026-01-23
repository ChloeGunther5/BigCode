namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Animation;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SlidePanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(CircularProgress), "Controls.SlidePanel.ico"), ToolboxItem(true)]
    public class SlidePanel : UserControl
    {
        internal const int DefaultAnimationTime = 500;
        private EventHandler IsOpenChanged;
        private eSlideSide _SlideSide;
        private bool _IsOpen;
        private bool _UsesBlockingAnimation;
        private Rectangle _OpenBounds;
        private bool _IsWaiting;
        private FastReport.DevComponents.DotNetBar.Animation.Animation _CurrentAnimation;
        private bool _IsAnimating;
        private SliderButton _SlideOutButton;
        private int _AnimationTime;
        private bool _SlideOutButtonVisible;
        private Size _SlideOutButtonSize;
        private Size _SlideOutActiveButtonSize;
        private ElementStyle _SlideOutButtonStyle;
        private bool _CenterContent;

        [Description("Occurs when IsOpen property value has changed, i.e. slide-panel is shown or hidden.")]
        public event EventHandler IsOpenChanged;

        public SlidePanel();
        internal void AbortAnimation();
        private void AnimationCompleted(object sender, EventArgs e);
        private void CenterControl(Control item);
        private void CenterControls();
        private void CreateSlideOutButton();
        protected override void Dispose(bool disposing);
        private void DisposeSlideOutButton();
        private Rectangle GetSlideOutBounds();
        private Rectangle GetSlideOutBounds(Control parent);
        private Rectangle GetSlideOutBounds(Control parent, Rectangle panelBounds);
        protected virtual void OnAnimationTimeChanged(int oldValue, int newValue);
        protected virtual void OnCenterContentChanged(bool oldValue, bool newValue);
        protected override void OnControlAdded(ControlEventArgs e);
        protected virtual void OnIsOpenChanged(EventArgs e);
        protected virtual void OnIsOpenChanged(bool oldValue, bool newValue);
        protected override void OnResize(EventArgs e);
        protected virtual void OnSlideOutActiveButtonSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnSlideOutButtonSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnSlideOutButtonStyleChanged(ElementStyle oldValue, ElementStyle newValue);
        protected virtual void OnSlideOutButtonVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnSlideSideChanged(eSlideSide oldValue, eSlideSide newValue);
        private void ParentResize(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSlideOutActiveButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSlideOutButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSlideOutActiveButtonSize();
        public bool ShouldSerializeSlideOutButtonSize();
        private void SlideIntoView();
        private void SlideOutOfView();
        public void SlideOutOfViewSilent(Control parent);
        public void WaitForCurrentAnimationFinish();

        [DefaultValue(0), Description("Indicates side panel slides into."), Category("Behavior")]
        public eSlideSide SlideSide { get; set; }

        [Browsable(false), DefaultValue(true), Description("Indicates whether panel is open. When this property is changed panel will slide in or out of the view.")]
        public bool IsOpen { get; set; }

        [Browsable(false)]
        public bool UsesBlockingAnimation { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle OpenBounds { get; set; }

        internal bool IsAnimating { get; }

        [Category("Behavior"), Description("Indicates animation duration time in milliseconds. Setting this property to 0 will disable slide animation."), DefaultValue(500)]
        public int AnimationTime { get; set; }

        [DefaultValue(true), Description("Indicates whether slide out button is shown when panel is out of the view and which allows panel to be shown."), Category("Behavior")]
        public bool SlideOutButtonVisible { get; set; }

        [Description("Indicates slide-out buttton size in default state."), Category("Appearance")]
        public Size SlideOutButtonSize { get; set; }

        [Description("Indicates active (mouse over) slide out button size."), Category("Appearance")]
        public Size SlideOutActiveButtonSize { get; set; }

        [DefaultValue((string) null), Description("Indicates slide-out button style."), Category("Appearance")]
        public ElementStyle SlideOutButtonStyle { get; set; }

        internal bool CenterContent { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), Bindable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public override string Text { get; set; }
    }
}

