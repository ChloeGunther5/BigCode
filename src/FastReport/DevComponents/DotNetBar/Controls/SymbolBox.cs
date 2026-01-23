namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(SymbolBox), "Controls.SymbolBox.ico"), ToolboxItem(true)]
    public class SymbolBox : Control
    {
        private ElementStyle _BackgroundStyle;
        private string _Symbol;
        private Color _SymbolColor;
        private float _SymbolSize;

        public SymbolBox();
        protected virtual ColorScheme GetColorScheme();
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        protected virtual void PaintBackground(PaintEventArgs e);
        private void PaintContent(PaintEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor();
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Category("Style"), Browsable(true), Description("Gets or sets bar background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), Category("Appearance"), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue("")]
        public string Symbol { get; set; }

        [Description("Indicates color of the Symbol."), Category("Appearance")]
        public Color SymbolColor { get; set; }

        [Category("Appearance"), Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f)]
        public float SymbolSize { get; set; }
    }
}

