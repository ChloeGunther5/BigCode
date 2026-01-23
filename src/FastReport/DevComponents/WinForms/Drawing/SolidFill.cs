namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class SolidFill : Fill
    {
        private System.Drawing.Color _Color;

        public SolidFill();
        public SolidFill(System.Drawing.Color color);
        public override Brush CreateBrush(Rectangle bounds);
        public override Pen CreatePen(int width);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColor();

        [Description("Indicates the fill color.")]
        public System.Drawing.Color Color { get; set; }
    }
}

