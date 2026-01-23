namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class RadialMenuPopup : Control
    {
        private const uint WS_POPUP = 0x80000000;
        private const uint WS_CLIPSIBLINGS = 0x4000000;
        private const uint WS_CLIPCHILDREN = 0x2000000;
        private const uint WS_EX_TOPMOST = 8;
        private const uint WS_EX_TOOLWINDOW = 0x80;
        private bool _Painting;
        private RadialMenuContainer _DisplayItem;
        private Bitmap _ContentImage;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode;
        private ColorScheme m_ColorScheme;

        public RadialMenuPopup();
        internal virtual void ExKeyDown(KeyEventArgs e);
        protected virtual ColorScheme GetColorScheme();
        internal ItemPaintArgs GetItemPaintArgs(Graphics g);
        public virtual BaseRenderer GetRenderer();
        private ISite GetSite();
        protected virtual void InternalMouseMove(MouseEventArgs e);
        protected virtual void InternalOnClick(MouseButtons mb, Point mousePos);
        protected override void OnClick(EventArgs e);
        protected virtual void OnDisplayItemChanged(RadialMenuContainer oldValue, RadialMenuContainer newValue);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnInvalidated(InvalidateEventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLocationChanged(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        private void PaintLayeredWindow(Bitmap windowContentImage);
        protected override void WndProc(ref Message m);

        public RadialMenuContainer DisplayItem { get; set; }

        protected override System.Windows.Forms.CreateParams CreateParams { get; }

        public Bitmap ContentImage { get; set; }

        [Browsable(false), DefaultValue(1)]
        public eRenderMode RenderMode { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer { get; set; }
    }
}

