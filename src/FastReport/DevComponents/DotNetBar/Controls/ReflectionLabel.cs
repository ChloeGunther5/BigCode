namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ReflectionLabelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ToolboxBitmap(typeof(LabelX), "Controls.ReflectionLabel.ico")]
    public class ReflectionLabel : ControlWithBackgroundStyle
    {
        private BodyElement _TextMarkup;
        private Bitmap _ReflectionBitmap;
        private float _ReflectionFactor;
        private Size _TextSize;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private bool _ReflectionEnabled;

        public event MarkupLinkClickEventHandler MarkupLinkClick;

        public ReflectionLabel();
        private void CreateReflection();
        protected override void Dispose(bool disposing);
        private void DisposeReflectionImage();
        private eTextFormat GetTextFormat(ElementStyle style);
        protected override void OnEnabledChanged(EventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnForeColorChanged(EventArgs e);
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnTextChanged(EventArgs e);
        protected override void OnVisualPropertyChanged();
        protected override void PaintContent(PaintEventArgs e);
        protected virtual void ResizeMarkup();
        private void TextMarkupLinkClicked(object sender, EventArgs e);
        private void UpdateDisplay();

        protected override Size DefaultSize { get; }

        [DefaultValue(true), Description("Indicates whether reflection effect is enabled.")]
        public bool ReflectionEnabled { get; set; }

        [Browsable(false)]
        public override Image BackgroundImage { get; set; }

        [Browsable(false)]
        public override ImageLayout BackgroundImageLayout { get; set; }

        [Browsable(false)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Description("Gets or sets the text displayed on label."), Browsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), EditorBrowsable(EditorBrowsableState.Always), Category("Appearance")]
        public override string Text { get; set; }
    }
}

