namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class HighlightPanel : Control
    {
        private Dictionary<Control, eHighlightColor> _Highlights;
        private List<HighlightPanel.HighlightRegion> _HighlightRegions;
        private bool _RegionInitialized;
        private bool _UpdatingRegion;
        private Control _FocusHighlightControl;
        private eHighlightColor _FocusHighlightColor;
        private Color[] _CustomHighlightColors;

        public HighlightPanel(Dictionary<Control, eHighlightColor> highlights);
        private Color GetBackColor(Control control);
        private Rectangle GetControlRect(Control c);
        private Color[] GetHighlightColors(eHighlightColor color);
        private bool GetIsVisible(Control control);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        internal void UpdateRegion();

        public Control FocusHighlightControl { get; set; }

        public eHighlightColor FocusHighlightColor { get; set; }

        public Color[] CustomHighlightColors { get; set; }

        [StructLayout(LayoutKind.Sequential)]
        private struct HighlightRegion
        {
            public Rectangle Bounds;
            public Color BackColor;
            public eHighlightColor HighlightColor;
            public HighlightRegion(Rectangle bounds, Color backColor, eHighlightColor highlightColor);
        }
    }
}

