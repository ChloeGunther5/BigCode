namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [ToolboxItem(true), ToolboxBitmap(typeof(Line), "Controls.Line.ico"), Description("Horizontal or Vertical Line Control")]
    public class Line : Control
    {
        private eItemAlignment _LineAlignment;
        private float _DashOffset;
        private System.Drawing.Drawing2D.DashStyle _DashStyle;
        private int _Thickness;
        private bool _VerticalLine;
        private eLineEndType _StartLineCap;
        private static readonly Size DefaultCapSize;
        private Size _StartLineCapSize;
        private eLineEndType _EndLineCap;
        private Size _EndLineCapSize;

        static Line();
        public Line();
        private void AdjustSize();
        private void DrawLineCap(Graphics g, Point linePoint, eLineEndType lineCap, Size capSize, bool isStartCap);
        public override Size GetPreferredSize(Size proposedSize);
        protected virtual void OnEndLineCapChanged(eLineEndType oldValue, eLineEndType newValue);
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnStartLineCapChanged(eLineEndType oldValue, eLineEndType newValue);
        protected virtual void OnStartLineCapSizeChanged(Size oldValue, Size newValue);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetEndLineCapSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetStartLineCapSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeEndLineCapSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeStartLineCapSize();

        private Point LineStartPoint { get; }

        private Point LineEndPoint { get; }

        [DefaultValue(2), Category("Appearance"), Description("Specifies the line alignment within control bounds.")]
        public eItemAlignment LineAlignment { get; set; }

        [DefaultValue((float) 0f), Category("Appearance"), Description("Specifies distance from the start of a line to the beginning of a dash pattern.")]
        public float DashOffset { get; set; }

        [Category("Appearance"), DefaultValue(0), Description("Specifies the line dash style.")]
        public System.Drawing.Drawing2D.DashStyle DashStyle { get; set; }

        [DefaultValue(1), Category("Appearance"), Description("Indicates line thickness in pixels.")]
        public int Thickness { get; set; }

        [DefaultValue(false), Category("Appearance"), Description("Indicates whether vertical line is drawn.")]
        public bool VerticalLine { get; set; }

        [Browsable(true), DefaultValue(false), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoSize { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates the start of the line cap.")]
        public eLineEndType StartLineCap { get; set; }

        [Category("Appearance"), Description("Indicates the size of the start cap.")]
        public Size StartLineCapSize { get; set; }

        [Description("Indicates the start of the line cap."), Category("Appearance"), DefaultValue(0)]
        public eLineEndType EndLineCap { get; set; }

        [Description("Indicates end line cap size."), Category("Appearance")]
        public Size EndLineCapSize { get; set; }
    }
}

