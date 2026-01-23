namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DataGridViewX), "Controls.DataGridViewX.bmp")]
    public class DataGridViewX : DataGridView
    {
        private int m_MouseOverColumnHeader;
        private int m_MouseDownColumnHeader;
        private int m_MouseDownRowIndex;
        private int m_MouseOverRowIndex;
        private bool m_Office2007StyleEnabled;
        private Office2007DataGridViewColorTable m_ColorTable;
        private Office2007ButtonItemStateColorTable m_ButtonStateColorTable;
        private DataGridViewX.SelectionInfo[] m_ColumnSelectionState;
        private int m_SelectedRowIndex;
        private bool m_HighlightSelectedColumnHeaders;
        private bool m_SelectAllSignVisible;
        private bool m_PaintEnhancedSelection;
        private eScrollBarAppearance _ScrollBarAppearance;
        private bool _UseCustomBackgroundColor;

        public DataGridViewX();
        private void CallBaseOnResize(EventArgs e);
        private void CleanUpOnCellMouseUp();
        private void DelayedInvokeTimerTick(object sender, EventArgs e);
        protected virtual Office2007DataGridViewColorTable GetColorTable();
        private DGHScrollBar GetHScrollBar();
        private GraphicsPath GetSelectorPath(Rectangle inner);
        private DGVScrollBar GetVScrollBar();
        private void InvalidatePreviousColumn(int displayIndex);
        private void InvokeDelayed(MethodInvoker method);
        protected override void OnCellMouseDown(DataGridViewCellMouseEventArgs e);
        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e);
        protected override void OnCellMouseLeave(DataGridViewCellEventArgs e);
        protected override void OnCellMouseUp(DataGridViewCellMouseEventArgs e);
        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e);
        protected override void OnCurrentCellChanged(EventArgs e);
        protected override void OnDataSourceChanged(EventArgs e);
        protected override void OnDragDrop(DragEventArgs drgevent);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnScroll(ScrollEventArgs e);
        private void OnScrollBarAppearance();
        protected override void OnSelectionChanged(EventArgs e);
        private void SetupScrollBars();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void UpdateOffice2007Styles(Office2007DataGridViewColorTable ct);
        private void UpdateSelectionState();

        internal Office2007ButtonItemStateColorTable ButtonStateColorTable { get; }

        [Description("Gets or sets the scroll-bar visual style."), DefaultValue(1), Category("Appearance")]
        public eScrollBarAppearance ScrollBarAppearance { get; set; }

        [Browsable(true), Description("Indicates whether selected column header is highlighted."), DefaultValue(true), Category("Behavior")]
        public bool HighlightSelectedColumnHeaders { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether select all sign displayed in top-left corner of the grid is visible."), Category("Behavior")]
        public bool SelectAllSignVisible { get; set; }

        [Browsable(true), Description("Indicates whether enhanced selection for the cells is painted in Office 2007 style"), DefaultValue(true), Category("Appearance")]
        public bool PaintEnhancedSelection { get; set; }

        [DefaultValue(false), Description("Indicates whether BackgroundColor property set on DataGridView is obeyed instead of using system color scheme color."), Category("Appearance")]
        public bool UseCustomBackgroundColor { get; set; }

        [StructLayout(LayoutKind.Sequential)]
        private struct SelectionInfo
        {
            public bool Selected;
            public int ColumnIndex;
        }
    }
}

