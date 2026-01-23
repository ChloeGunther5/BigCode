namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(true), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.ContextMenuBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ProvideProperty("ContextMenuEx", typeof(Control)), DefaultEvent("ItemClick")]
    public class ContextMenuBar : Bar, IExtenderProvider
    {
        private Hashtable m_ContextExMenus;
        private Hashtable m_ContextExHandlers;
        private bool m_ContextMenuSubclass;

        public ContextMenuBar();
        private void ContextExHandleCreate(object sender, EventArgs e);
        private void ContextExHandleDestroy(object sender, EventArgs e);
        private void ContextExMouseUp(object sender, MouseEventArgs e);
        private Control FindControl(Control parent, IntPtr handle);
        private BaseItem GetContextExItem(Control ctrl);
        [DefaultValue((string) null), Editor(typeof(ContextExMenuTypeEditor), typeof(UITypeEditor))]
        public BaseItem GetContextMenuEx(Control control);
        internal bool HasContextMenu(Control ctrl);
        protected override bool IsContextPopup(BaseItem popup);
        private void OnContextMenu(object sender, ContextMenuBar.WmContextEventArgs e);
        public void SetContextMenuEx(Control control, BaseItem value);
        bool IExtenderProvider.CanExtend(object target);

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Visible { get; set; }

        private class ContextMessageHandler : NativeWindow
        {
            private const int WM_CONTEXTMENU = 0x7b;
            private const int WM_RBUTTONUP = 0x205;
            private const int WM_NCRBUTTONUP = 0xa5;
            private const int WM_RBUTTONDOWN = 0x204;
            private ContextMenuBar.WmContextEventHandler ContextMenu;
            public Control ParentControl;

            public event ContextMenuBar.WmContextEventHandler ContextMenu;

            protected override void WndProc(ref Message m);
        }

        private class WmContextEventArgs : EventArgs
        {
            private readonly int x;
            private readonly int y;
            private readonly MouseButtons button;
            private readonly IntPtr hwnd;
            private readonly bool wmcontext;
            public bool Handled;
            private IntPtr sourceHandle;

            public WmContextEventArgs(IntPtr phwnd, int ix, int iy, MouseButtons eButton, bool WmContextMessage, IntPtr sourceHandle);

            public int X { get; }

            public int Y { get; }

            public MouseButtons Button { get; }

            public IntPtr Handle { get; }

            public bool WmContext { get; }

            public IntPtr SourceHandle { get; }
        }

        private delegate void WmContextEventHandler(object sender, ContextMenuBar.WmContextEventArgs e);
    }
}

