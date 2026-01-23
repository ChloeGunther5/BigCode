namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class FormCaptionRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public System.Windows.Forms.Form Form;

        public FormCaptionRendererEventArgs(System.Drawing.Graphics g, Rectangle bounds, System.Windows.Forms.Form form);
    }
}

