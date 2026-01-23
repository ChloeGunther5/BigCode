namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal class PopupShadow : Control
    {
        private bool m_AlphaShadow;

        public PopupShadow(bool bAlphaShadow);
        private GraphicsPath GetPath(Rectangle r, int pathSize);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        private void PaintShadow();
        public void UpdateShadow();
        protected override void WndProc(ref Message m);

        protected override System.Windows.Forms.CreateParams CreateParams { get; }
    }
}

