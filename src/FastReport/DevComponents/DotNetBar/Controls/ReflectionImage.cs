namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ReflectionImageDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(ReflectionImage), "Controls.ReflectionImage.ico"), ToolboxItem(true)]
    public class ReflectionImage : ControlWithBackgroundStyle
    {
        private Bitmap _ReflectionBitmap;
        private Bitmap _DisabledBitmap;
        private System.Drawing.Image _Image;
        private bool _ReflectionEnabled;

        public ReflectionImage();
        private void CreateReflectionImage();
        protected override void Dispose(bool disposing);
        private void DisposeDisabledImage();
        private void DisposeReflectionImage();
        private System.Drawing.Image GetImage();
        protected override void OnEnabledChanged(EventArgs e);
        private void OnImageChanged();
        protected override void PaintContent(PaintEventArgs e);

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates image displayed on the control.")]
        public System.Drawing.Image Image { get; set; }

        protected override Size DefaultSize { get; }

        [DefaultValue(true), Description("Indicates whether reflection effect is enabled.")]
        public bool ReflectionEnabled { get; set; }

        [Browsable(false)]
        public override System.Drawing.Image BackgroundImage { get; set; }

        [Browsable(false)]
        public override System.Drawing.Font Font { get; set; }

        [Browsable(false)]
        public override Color ForeColor { get; set; }

        [Browsable(false)]
        public override ImageLayout BackgroundImageLayout { get; set; }

        [Browsable(false)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text { get; set; }
    }
}

