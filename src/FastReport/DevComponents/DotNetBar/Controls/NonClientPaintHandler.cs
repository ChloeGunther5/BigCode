namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class NonClientPaintHandler : ISkinHook
    {
        private const int HC_ACTION = 0;
        private INonClientControl m_Control;
        private Rectangle m_ClientRectangle;
        private ScrollBarCore m_VScrollBar;
        private ScrollBarCore m_HScrollBar;
        private eScrollBarSkin m_SkinScrollbars;
        private bool m_SuspendPaint;
        private bool m_IsVista;
        private bool m_IsListView;
        private bool m_IsAppScrollBarStyle;
        private CustomNCPaintEventHandler BeforeBorderPaint;
        private CustomNCPaintEventHandler AfterBorderPaint;
        private bool m_Painting;

        public event CustomNCPaintEventHandler AfterBorderPaint;

        public event CustomNCPaintEventHandler BeforeBorderPaint;

        public NonClientPaintHandler(INonClientControl c, eScrollBarSkin skinScrollbars);
        private void AfterPaintBorder(Graphics g, Rectangle r);
        private void BeforePaintBorder(Graphics g, Rectangle r);
        private void CallBaseWndProcAndPaint(ref Message m);
        private void CallBaseWndProcAndPaintWndStyle(ref Message m);
        private void Control_HandleCreated(object sender, EventArgs e);
        private void Control_HandleDestroyed(object sender, EventArgs e);
        private void CreateScrollbars();
        public void Dispose();
        private Color GetBackColor();
        internal int GetBottomBorderWidth(ElementStyle style);
        private Rectangle GetClientRectangle();
        internal Rectangle GetClientRectangleForBorderStyle(Rectangle rect, ElementStyle style);
        private Rectangle GetControlRectangle();
        internal int GetLeftBorderWidth(ElementStyle style);
        private BufferedBitmap GetNonClientAreaBitmap();
        internal int GetRightBorderWidth(ElementStyle style);
        internal int GetTopBorderWidth(ElementStyle style);
        private void PaintBorder(Graphics g);
        protected virtual void PaintNonClientArea(Graphics g);
        public void PaintNonClientAreaBuffered();
        public void PostMouseMove(IntPtr hWnd, Point mousePos);
        private void PostMouseMoveSafe(IntPtr hWnd, Point mousePos);
        public void PostMouseUp(IntPtr hWnd, Point mousePos);
        public void PostMouseUpSafe(IntPtr hWnd, Point mousePos);
        private void RegisterHook();
        private void RenderNonClientAreaBitmap(BufferedBitmap bmp);
        private Point ScreenToNonClientPoint(Point p);
        private Rectangle ScreenToNonClientRectangle(Rectangle r);
        private void UnRegisterHook();
        public void UpdateScrollValues();
        private void WindowsMessageCustomNotify(ref Message m);
        private bool WindowsMessageEmGetModify(ref Message m);
        private bool WindowsMessageEraseBkgnd(ref Message m);
        private bool WindowsMessageHScroll(ref Message m);
        private void WindowsMessageMouseMove(IntPtr hWnd, Point mousePosition);
        private bool WindowsMessageMouseWheel(ref Message m);
        protected virtual bool WindowsMessageNCCalcSize(ref Message m);
        private bool WindowsMessageNcLButtonDown(ref Message m);
        private bool WindowsMessageNcLButtonUp(ref Message m);
        private bool WindowsMessageNcMouseLeave(ref Message m);
        private bool WindowsMessageNcMouseMove(ref Message m);
        protected virtual bool WindowsMessageNCPaint(ref Message m);
        private bool WindowsMessageSbmSetPos(ref Message m);
        private bool WindowsMessageSize(ref Message m);
        private bool WindowsMessageVScroll(ref Message m);
        public virtual bool WndProc(ref Message m);

        public bool IsAppScrollBarStyle { get; set; }

        private bool ShouldSkinScrollbars { get; }

        public bool SuspendPaint { get; set; }

        public eScrollBarSkin SkinScrollbars { get; set; }

        public Rectangle ClientRectangle { get; }

        public delegate void InvokeMouseMethodDelegate(IntPtr handle, Point mousePos);
    }
}

