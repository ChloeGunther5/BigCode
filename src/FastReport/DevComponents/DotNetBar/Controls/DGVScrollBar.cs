namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class DGVScrollBar : VScrollBar, ScrollBarReplacement.IScrollBarExtender
    {
        private ScrollBarReplacement m_ScrollBarImpl;
        private bool m_EnableStyling;

        public DGVScrollBar();
        protected override void Dispose(bool disposing);
        void ScrollBarReplacement.IScrollBarExtender.SetValue(int newValue, ScrollEventType type);
        protected override void NotifyInvalidate(Rectangle invalidatedArea);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        public void UpdateScrollValues();

        protected override System.Windows.Forms.CreateParams CreateParams { get; }

        [Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates whether custom styling (Office 2007 style) is enabled.")]
        public bool EnableStyling { get; set; }

        public bool AppStyleScrollBar { get; set; }
    }
}

