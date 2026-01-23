namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class ScrollBarReplacement : IDisposable
    {
        private FastReport.DevComponents.DotNetBar.ScrollBar.ScrollBarCore m_ScrollBarCore;
        private ScrollBar m_ParentScrollBar;
        private ScrollBarReplacement.IScrollBarExtender m_ParentScrollBarWndProc;
        private bool m_IsVScrollBar;
        private ColorScheme m_ColorScheme;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode;

        public ScrollBarReplacement(ScrollBar sb);
        public void Dispose();
        protected virtual ColorScheme GetColorScheme();
        private ItemPaintArgs GetItemPaintArgs(Graphics g);
        public virtual BaseRenderer GetRenderer();
        internal void NotifyInvalidate(Rectangle invalidatedArea);
        internal void OnHandleCreated();
        internal void OnMouseDown(MouseEventArgs e);
        internal void OnMouseEnter(EventArgs e);
        internal void OnMouseLeave(EventArgs e);
        internal void OnMouseMove(MouseEventArgs e);
        internal void OnMouseUp(MouseEventArgs e);
        internal void OnPaint(PaintEventArgs e);
        private void ParentScrollBar_EnabledChanged(object sender, EventArgs e);
        private void ScrollBarCore_ValueChanged(object sender, EventArgs e);
        private void SetValue(int v);
        internal void UpdateScrollValues();

        private bool IsVScroll { get; }

        public eRenderMode RenderMode { get; set; }

        public BaseRenderer Renderer { get; set; }

        internal FastReport.DevComponents.DotNetBar.ScrollBar.ScrollBarCore ScrollBarCore { get; }

        public bool AppStyleScrollBar { get; set; }

        internal interface IScrollBarExtender
        {
            void SetValue(int newValue, ScrollEventType type);
        }
    }
}

