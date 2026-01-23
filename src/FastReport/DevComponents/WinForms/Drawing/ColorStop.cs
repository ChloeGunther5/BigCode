namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [DesignTimeVisible(false), TypeConverter(typeof(ColorStopConverter)), ToolboxItem(false)]
    public class ColorStop
    {
        private System.Drawing.Color _Color;
        private float _Position;

        public ColorStop();
        public ColorStop(System.Drawing.Color color, float position);
        private void OnColorBlendChanged();
        private bool ShouldSerializeColor();

        [Description("Indicates the Color to use in multicolor gradient blend at specified position."), Browsable(true)]
        public System.Drawing.Color Color { get; set; }

        [Browsable(true), DefaultValue((float) 0f), Description("")]
        public float Position { get; set; }
    }
}

