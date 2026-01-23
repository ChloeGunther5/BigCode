namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class ToolTip : Control
    {
        private const long WS_POPUP = 0x80000000L;
        private const long WS_CLIPSIBLINGS = 0x4000000L;
        private const long WS_CLIPCHILDREN = 0x2000000L;
        private const long WS_EX_TOOLWINDOW = 0x80L;
        private const long WS_EX_TOPMOST = 8L;
        private string m_ToolTip;
        private BodyElement m_TextMarkup;
        private eDotNetBarStyle m_Style;
        private PopupShadow m_DropShadow;
        private bool m_AntiAlias;
        public Rectangle ReferenceRectangle;
        private static bool _MarkupEnabled;
        private int _ColorDepth;
        private bool _TooltipShown;
        private Point _FixedLocation;
        private bool _ShowDropShadow;

        static ToolTip();
        public ToolTip();
        private string GetDrawText();
        private eTextFormat GetStringFormat();
        private Color GetToolTipColor();
        private Size GetTooltipSize(Graphics g);
        protected override void OnLocationChanged(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        public void ShowToolTip();
        private void UpdateSize();

        public string Text { get; set; }

        public static bool MarkupEnabled { get; set; }

        public bool AntiAlias { get; set; }

        public Point FixedLocation { get; set; }

        protected override System.Windows.Forms.CreateParams CreateParams { get; }

        public eDotNetBarStyle Style { get; set; }

        public bool ShowDropShadow { get; set; }
    }
}

