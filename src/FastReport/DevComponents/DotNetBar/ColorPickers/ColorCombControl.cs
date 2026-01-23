namespace FastReport.DevComponents.DotNetBar.ColorPickers
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DefaultEvent("SelectedColorChanged"), ToolboxBitmap(typeof(ColorCombControl), "ColorPickerItem.ColorCombControl.ico"), DefaultProperty("SelectedColor"), ToolboxItem(true)]
    public class ColorCombControl : Control
    {
        private const float YOffset = 0.824f;
        private EventHandler SelectedColorChanged;
        private CombCell[] m_ColorCombs;
        private float[] arrXOffset;
        private float[] arrYOffset;
        private int CombDepth;
        private int m_MouseOverIndex;
        private int m_SelectedIndex;
        private Container components;
        private bool m_AntiAlias;
        private EventHandler MouseOverColorChanged;

        public event EventHandler MouseOverColorChanged;

        public event EventHandler SelectedColorChanged;

        public ColorCombControl();
        protected override void Dispose(bool disposing);
        private float GetAngleFromPoint(float nX, float nY);
        private int GetCellAt(int x, int y);
        private int GetCellSize(int height);
        private int GetCombColorIndex(Color value);
        private Color GetRGBFromHLSExtend(double H, double L, double S);
        private int GetRGBFromHue(float rm1, float rm2, float rh);
        private void InitializeColorComb();
        private void InitializeComponent();
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected virtual void OnMouseOverColorChanged(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected virtual void OnSelectedColorChanged(EventArgs e);
        private void SetMouseOver(int newMouseOver);

        [Browsable(true), DefaultValue(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting.")]
        public bool AntiAlias { get; set; }

        [Browsable(false)]
        public Color MouseOverColor { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectedColor { get; set; }
    }
}

