namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class SolidBorder : Border
    {
        private System.Drawing.Color _Color;

        public SolidBorder();
        public SolidBorder(System.Drawing.Color color);
        public SolidBorder(System.Drawing.Color color, int width);
        private bool CanCreatePen();
        public override Pen CreatePen();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColor();

        [Description("Indicates the fill color.")]
        public System.Drawing.Color Color { get; set; }
    }
}

