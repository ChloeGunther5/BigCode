namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class BubbleBarOverlay : Control
    {
        private BubbleBar m_BubbleBar;
        private Timer m_VisibilityTimer;

        public BubbleBarOverlay(BubbleBar parent);
        internal void AfterClose();
        internal void BeforeShow();
        private void CheckVisibility(object sender, EventArgs e);
        private void CreateTimer();
        private void DestroyTimer();
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        private void OnOverlayInactive();
        protected override void OnPaint(PaintEventArgs e);
        internal void UpdateWindow();
        protected override void WndProc(ref Message m);

        protected override System.Windows.Forms.CreateParams CreateParams { get; }
    }
}

