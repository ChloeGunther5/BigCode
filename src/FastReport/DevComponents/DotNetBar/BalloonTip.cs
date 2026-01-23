namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(true), ComVisible(false), ProvideProperty("BalloonCaption", typeof(Control)), ProvideProperty("BalloonText", typeof(Control))]
    public class BalloonTip : Component, IExtenderProvider
    {
        private EventHandler BalloonDisplaying;
        private CancelEventHandler BalloonClosing;
        private bool m_BalloonFocus;
        private bool m_Enabled;
        private bool m_ShowAlways;
        private eBallonStyle m_Style;
        private int m_InitialDelay;
        private bool m_AutoClose;
        private int m_AutoCloseTimeOut;
        private eAlertAnimation m_AlertAnimation;
        private int m_AlertAnimationDuration;
        private bool m_ShowBalloonOnFocus;
        private bool m_ShowCloseButton;
        private Balloon m_BalloonControl;
        private Image m_CaptionImage;
        private Icon m_CaptionIcon;
        private Hashtable m_BalloonsInfo;
        private Control m_MouseOverControl;
        private Control m_FocusedControl;
        private Timer m_DelayTimer;
        private Control m_BalloonTriggerControl;
        private int m_DefaultBalloonWidth;
        private bool m_AntiAlias;
        private int _MinimumBalloonWidth;

        [Description("Occurs before balloon is closed and allows to cancel the action.")]
        public event CancelEventHandler BalloonClosing;

        [Description("Occurs before balloon is displayed.")]
        public event EventHandler BalloonDisplaying;

        public BalloonTip();
        private void AddControl(Control control, BalloonTip.BalloonTipInfo info);
        public virtual void CloseBalloon();
        private void ControlGotFocus(object sender, EventArgs e);
        private void ControlLeave(object sender, EventArgs e);
        private void ControlMouseEnter(object sender, EventArgs e);
        private void ControlMouseLeave(object sender, EventArgs e);
        private Balloon CreateBalloonControl(BalloonTip.BalloonTipInfo info);
        private void DelayTimerTick(object sender, EventArgs e);
        private void DestroyDelayTimer();
        protected override void Dispose(bool disposing);
        [DefaultValue(""), Localizable(true)]
        public string GetBalloonCaption(Control control);
        [DefaultValue(""), Localizable(true)]
        public string GetBalloonText(Control control);
        private void OnControlGotFocus();
        private void OnControlLeave();
        private void OnMouseEnter();
        private void OnMouseLeave();
        public void Remove(Control control);
        public void RemoveAll();
        [Localizable(true)]
        public void SetBalloonCaption(Control control, string caption);
        [Localizable(true)]
        public void SetBalloonText(Control control, string text);
        public virtual void ShowBalloon(Control control);
        private void ShowBalloonDelayed(Control control);
        bool IExtenderProvider.CanExtend(object target);

        [Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(true), Browsable(true), Category("Appearance")]
        public bool AntiAlias { get; set; }

        [DefaultValue(true), Description("Gets or sets a value indicating whether the BalloonTip is currently active."), Category("Misc")]
        public bool Enabled { get; set; }

        public Control BalloonTriggerControl { get; }

        [Description("Indicates minimum balloon width when auto sizing balloon."), DefaultValue(180), Category("Appearance")]
        public int MinimumBalloonWidth { get; set; }

        [Category("Misc"), DefaultValue(false), Description("Gets or sets a value indicating whether Balloon receives input focus when displayed.")]
        public bool BalloonFocus { get; set; }

        [DefaultValue(500), Category("Misc"), Description("Indicates the time (in milliseconds) that passes before the BalloonTip appears.")]
        public int InitialDelay { get; set; }

        [Category("Misc"), DefaultValue(false), Description("Indicates whether a Balloon window is displayed even when its parent form is not active.")]
        public bool ShowAlways { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Balloon BalloonControl { get; set; }

        [Browsable(true), Description("Specifies balloon style."), DevCoBrowsable(true), Category("Style"), DefaultValue(0)]
        public eBallonStyle Style { get; set; }

        [Category("Behavior"), Browsable(true), Description("Gets or sets the animation type used to display Alert type balloon."), DefaultValue(1)]
        public eAlertAnimation AlertAnimation { get; set; }

        [Category("Behavior"), Description("Gets or sets the total time in milliseconds alert animation takes."), Browsable(true), DefaultValue(200)]
        public int AlertAnimationDuration { get; set; }

        [Browsable(true), Description("Indicates whether balloon will close automatically when user click the close button."), Category("Behavior"), DefaultValue(true)]
        public bool AutoClose { get; set; }

        [Category("Behavior"), Description("Indicates time period in seconds after balloon closes automatically."), Browsable(true), DefaultValue(5)]
        public int AutoCloseTimeOut { get; set; }

        [Browsable(true), Description("Indicates whether Balloon is shown after control receives input focus."), Category("Behavior"), DefaultValue(false)]
        public bool ShowBalloonOnFocus { get; set; }

        [Browsable(true), Description("Indicates whether the Balloon Close button is displayed."), Category("Behavior"), DefaultValue(true)]
        public bool ShowCloseButton { get; set; }

        [Browsable(true), Description("Indicates default balloon width. Usually the width of the balloon is calculated based on the width of the caption text. If caption text is not set then this value will be used as default width of the balloon."), Category("Appearance"), DefaultValue(0x100)]
        public int DefaultBalloonWidth { get; set; }

        [Browsable(true), DefaultValue((string) null), Description("Indicates Balloon Caption image."), Category("Appearance")]
        public Image CaptionImage { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates Balloon Caption icon. Icon is used to provide support for alpha-blended images in caption."), DefaultValue((string) null)]
        public Icon CaptionIcon { get; set; }

        private class BalloonTipInfo
        {
            public string Caption;
            public string Text;
        }
    }
}

