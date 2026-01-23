namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class PopupContainerControl : UserControl
    {
        private BaseItem m_Parent;
        private bool m_DesignMode;
        private object m_Owner;
        private Point m_ParentScreenPos;
        private PopupShadow m_DropShadow;

        public PopupContainerControl();
        protected override void Dispose(bool disposing);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        public void RecalcSize();
        internal void SetDesignMode(bool b);
        private void SetupRegion();
        public void Show();
        protected override void WndProc(ref Message m);

        protected override System.Windows.Forms.CreateParams CreateParams { get; }

        public BaseItem ParentItem { get; set; }

        public object Owner { get; set; }

        public Rectangle ClientRectangle { get; }

        public Size ClientSize { get; set; }

        private bool IsGradientStyle { get; }

        private bool DisplayShadow { get; }

        private bool AlphaShadow { get; }
    }
}

