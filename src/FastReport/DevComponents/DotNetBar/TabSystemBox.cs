namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public class TabSystemBox
    {
        public Rectangle DisplayRectangle;
        private Rectangle m_CloseRect;
        private Rectangle m_ForwardRect;
        private Rectangle m_BackRect;
        public int DefaultWidth;
        private bool m_BackEnabled;
        private bool m_ForwardEnabled;
        private bool m_CloseVisible;
        private EventHandler Back;
        private EventHandler Forward;
        private EventHandler Close;
        private eMouseState m_CloseMouseState;
        private eMouseState m_BackMouseState;
        private eMouseState m_ForwardMouseState;
        private TabStrip m_Parent;
        protected ToolTip m_ToolTipWnd;
        private Timer m_ClickTimer;
        private bool m_ScrollBack;
        private bool m_ScrollForward;
        public bool Visible;

        public event EventHandler Back;

        public event EventHandler Close;

        public event EventHandler Forward;

        public TabSystemBox(TabStrip parent);
        private void DestroyTimer();
        public void Dispose();
        private void DrawBackgroundHot(Graphics g, Rectangle r);
        private void DrawBackgroundPressed(Graphics g, Rectangle r);
        private void HideToolTip();
        public void MouseDown(MouseEventArgs e);
        public void MouseHover();
        public void MouseLeave();
        public void MouseMove(MouseEventArgs e);
        public void MouseUp(MouseEventArgs e);
        public void MouseWheel(MouseEventArgs e);
        public void Paint(Graphics g);
        private void ResetButtonMouseState();
        private void ScrollClickTimer(object sender, EventArgs e);

        public bool CloseVisible { get; set; }

        public Rectangle ForwardRect { get; }

        public Rectangle BackRect { get; }

        public bool ForwardEnabled { get; set; }

        public bool BackEnabled { get; set; }
    }
}

