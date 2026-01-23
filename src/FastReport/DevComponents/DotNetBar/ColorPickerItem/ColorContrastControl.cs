namespace FastReport.DevComponents.DotNetBar.ColorPickerItem
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class ColorContrastControl : Control
    {
        private EventHandler SelectedColorChanged;
        private Container components;
        private Color m_SelectedColor;
        private Bitmap m_BlendBitmap;
        private double m_SelectedLuminance;

        public event EventHandler SelectedColorChanged;

        public ColorContrastControl();
        private void CreateBlendBitmap();
        protected override void Dispose(bool disposing);
        private Color GetColorFromHSL(double H, double S, double L);
        private void GetHSLFromRGB(Color color, ref double H, ref double S, ref double L);
        private int GetRGBFromHue(float rm1, float rm2, float rh);
        private void InitializeComponent();
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected virtual void OnSelectedColorChanged(EventArgs e);
        private void SetLuminance(double d);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Color SelectedColor { get; set; }
    }
}

