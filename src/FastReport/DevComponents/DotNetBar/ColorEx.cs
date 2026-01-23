namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [EditorBrowsable(EditorBrowsableState.Never), ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class ColorEx
    {
        private System.Drawing.Color _Color;
        private byte _Alpha;
        private eColorSchemePart m_ColorSchemePart;
        internal bool Custom;
        private EventHandler ColorChanged;

        internal event EventHandler ColorChanged;

        public ColorEx();
        private ColorEx(System.Drawing.Color color);
        private ColorEx(System.Drawing.Color color, byte opacity);
        public System.Drawing.Color GetCompositeColor();
        internal void SetColor(System.Drawing.Color c);
        internal void SetColorSchemePart(eColorSchemePart p);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColor();

        [Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true)]
        public System.Drawing.Color Color { get; set; }

        [DefaultValue((byte) 0xff), NotifyParentProperty(true), Browsable(true), DevCoBrowsable(true)]
        public byte Alpha { get; set; }

        [DefaultValue(0x3d), DevCoBrowsable(true), NotifyParentProperty(true), Browsable(true)]
        public eColorSchemePart ColorSchemePart { get; set; }

        public static ColorEx Empty { get; }

        [Browsable(false), DevCoBrowsable(false)]
        public bool IsEmpty { get; }
    }
}

