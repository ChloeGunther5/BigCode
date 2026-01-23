namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false)]
    public abstract class Fill : Component
    {
        protected Fill()
        {
        }

        public abstract Brush CreateBrush(Rectangle bounds);
        public abstract Pen CreatePen(int width);
    }
}

