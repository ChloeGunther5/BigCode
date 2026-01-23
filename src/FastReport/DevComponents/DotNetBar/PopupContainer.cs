namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ComVisible(false), ToolboxItem(false)]
    public class PopupContainer : Control
    {
        private const int WM_MOUSEACTIVATE = 0x21;
        private const int MA_NOACTIVATE = 3;
        private const int MA_NOACTIVATEANDEAT = 4;
        private const uint WS_POPUP = 0x80000000;
        private const uint WS_CLIPSIBLINGS = 0x4000000;
        private const uint WS_CLIPCHILDREN = 0x2000000;
        private const int WS_EX_TOPMOST = 8;
        private const int WS_EX_TOOLWINDOW = 0x80;
        private const int SHADOW_OFFSET = 5;
        private PopupShadow m_DropShadow;
        private bool m_ShowDropShadow;

        public PopupContainer()
        {
            base.IsAccessible = false;
            base.SetStyle(ControlStyles.Selectable, false);
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_DropShadow != null)
            {
                this.m_DropShadow.Hide();
                this.m_DropShadow.Dispose();
                this.m_DropShadow = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnResize(EventArgs e)
        {
            if (this.m_DropShadow != null)
            {
                NativeFunctions.SetWindowPos(this.m_DropShadow.Handle, new IntPtr(-2), base.Left + 5, base.Top + 5, base.Width - 2, base.Height - 2, 80);
                this.m_DropShadow.UpdateShadow();
            }
            base.OnResize(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!base.Visible && (this.m_DropShadow != null))
            {
                this.m_DropShadow.Hide();
                this.m_DropShadow.Dispose();
                this.m_DropShadow = null;
            }
        }

        public void ShowShadow()
        {
            NativeFunctions.SetWindowPos(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 0x13);
            if (this.m_ShowDropShadow)
            {
                if (this.m_DropShadow != null)
                {
                    this.m_DropShadow.Hide();
                    this.m_DropShadow.Dispose();
                    this.m_DropShadow = null;
                }
                if ((base.Width > 5) && (base.Height > 5))
                {
                    this.m_DropShadow = new PopupShadow(true);
                    this.m_DropShadow.CreateControl();
                    NativeFunctions.SetWindowPos(this.m_DropShadow.Handle, new IntPtr(-2), base.Left + 5, base.Top + 5, base.Width - 2, base.Height - 2, 80);
                    this.m_DropShadow.UpdateShadow();
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x21)
            {
                m.Result = new IntPtr(3);
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        private MenuPanel HostedMenu =>
            ((base.Controls.Count <= 0) || !(base.Controls[0] is MenuPanel)) ? null : (base.Controls[0] as MenuPanel);

        private Bar HostedBar =>
            ((base.Controls.Count <= 0) || !(base.Controls[0] is Bar)) ? null : (base.Controls[0] as Bar);

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                createParams.Style = -2046820352;
                createParams.ExStyle = 0x80;
                createParams.Caption = "";
                return createParams;
            }
        }

        public bool ShowDropShadow
        {
            get => 
                this.m_ShowDropShadow;
            set => 
                this.m_ShowDropShadow = value;
        }
    }
}

