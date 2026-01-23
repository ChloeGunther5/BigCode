namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class ScrollButton : UserControl
    {
        private bool m_MouseOver;
        private bool m_MouseDown;
        private eOrientation m_Orientation;
        private eItemAlignment m_ButtonAlignment;
        private Timer m_ScrollTimer;
        public ColorScheme _Scheme;
        private FastReport.DevComponents.DotNetBar.ThemeScrollBar m_ThemeScrollBar;
        public bool UseThemes;
        public bool UseTimer;
        public bool StandardButton;

        public ScrollButton();
        protected override void Dispose(bool disposing);
        private void DisposeThemes();
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        private void PaintArrow(Graphics g, Rectangle rect, Color c, bool up);
        private void PaintStandardButton(PaintEventArgs e);
        private void RefreshThemes();
        private void ScrollTimerTick(object sender, EventArgs e);
        private void SetupScrollTimer();
        protected override void WndProc(ref Message m);

        public eOrientation Orientation { get; set; }

        public eItemAlignment ButtonAlignment { get; set; }

        private FastReport.DevComponents.DotNetBar.ThemeScrollBar ThemeScrollBar { get; }
    }
}

