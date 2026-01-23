namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), DesignTimeVisible(false), ToolboxItem(false)]
    public class SideBarPanelControlHost : Control, IThemeCache
    {
        private SideBarPanelItem m_ParentPanel;
        private BaseItem m_HotSubItem;
        private Point m_MouseDownPt;
        private ThemeWindow m_ThemeWindow;
        private ThemeRebar m_ThemeRebar;
        private ThemeToolbar m_ThemeToolbar;
        private ThemeHeader m_ThemeHeader;
        private ThemeScrollBar m_ThemeScrollBar;
        private ThemeExplorerBar m_ThemeExplorerBar;
        private ThemeProgress m_ThemeProgress;
        private ThemeButton m_ThemeButton;
        private ScrollButton m_TopScrollButton;
        private ScrollButton m_BottomScrollButton;

        public SideBarPanelControlHost(SideBarPanelItem parentPanel);
        private void DisposeThemes();
        private void InternalClick(MouseButtons mb, Point mpos);
        private void InternalDoubleClick(MouseButtons mb, Point mpos);
        private void InternalKeyDown(KeyEventArgs objArg);
        private void InternalMouseDown(MouseEventArgs objArg);
        private void InternalMouseHover();
        public virtual void InternalMouseLeave();
        private void InternalMouseMove(MouseEventArgs objArg);
        private BaseItem ItemAtLocation(int x, int y);
        protected override void OnClick(EventArgs e);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        private void RefreshThemes();
        private void ResetHover();
        private void ScrollButtonClick(object sender, MouseEventArgs e);
        public void SetupScrollButtons();
        protected override void WndProc(ref Message m);

        ThemeWindow IThemeCache.ThemeWindow { get; }

        ThemeRebar IThemeCache.ThemeRebar { get; }

        ThemeToolbar IThemeCache.ThemeToolbar { get; }

        ThemeHeader IThemeCache.ThemeHeader { get; }

        ThemeScrollBar IThemeCache.ThemeScrollBar { get; }

        ThemeExplorerBar IThemeCache.ThemeExplorerBar { get; }

        ThemeProgress IThemeCache.ThemeProgress { get; }

        ThemeButton IThemeCache.ThemeButton { get; }
    }
}

