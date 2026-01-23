namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false)]
    public abstract class Border : Component
    {
        internal int _Width;

        protected Border();
        public abstract Pen CreatePen();
        internal static Rectangle Deflate(Rectangle bounds, Border border);

        [Description("Indicates border width."), DefaultValue(0)]
        public int Width { get; set; }
    }
}

