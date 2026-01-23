namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DefaultEvent("ValueChanged"), ToolboxBitmap(typeof(CircularProgress), "Controls.CircularProgress.ico"), ToolboxItem(true)]
    public class CircularProgress : BaseItemControl
    {
        private CircularProgressItem _Item;
        private EventHandler ValueChanged;

        public event EventHandler ValueChanged;

        public CircularProgress();
        protected override void Dispose(bool disposing);
        private void ItemValueChanged(object sender, EventArgs e);
        protected virtual void OnValueChanged(EventArgs e);
        protected override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPieBorderDark();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPieBorderLight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetProgressColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetProgressTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSpokeBorderDark();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSpokeBorderLight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePieBorderDark();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePieBorderLight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeProgressColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeProgressTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSpokeBorderDark();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSpokeBorderLight();

        [Description("Indicates circular progress bar type."), Category("Appearance"), DefaultValue(0)]
        public eCircularProgressType ProgressBarType { get; set; }

        [DefaultValue(100), Category("Behavior"), Description("Indicates maximum value of the progress bar.")]
        public int Maximum { get; set; }

        [DefaultValue(0), Description("Indicates minimum value of the progress bar."), Category("Behavior")]
        public int Minimum { get; set; }

        [Category("Appearance"), Description("Indicates color of progress percentage text")]
        public Color ProgressTextColor { get; set; }

        [DefaultValue(false), Category("Appearance"), Description("Indicates whether text that displays the progress bar completion percentage text is visible")]
        public bool ProgressTextVisible { get; set; }

        [Category("Appearance"), DefaultValue(""), Description("Indicates text displayed on top of the circular progress bar.")]
        public string ProgressText { get; set; }

        [DefaultValue(0), Category("Behavior"), Description("Indicates current value of the progress bar.")]
        public int Value { get; set; }

        [DefaultValue(false), Browsable(false)]
        public bool IsRunning { get; set; }

        [Category("Columns"), Description("Indicates color of progress indicator.")]
        public Color ProgressColor { get; set; }

        [Category("Pie"), Description("Indicates color of pie progress bar dark border.")]
        public Color PieBorderDark { get; set; }

        [Description("Indicates color of pie progress bar light border. "), Category("Pie")]
        public Color PieBorderLight { get; set; }

        [Category("Spoke"), Description("Indicates color of spoke progress bar dark border.")]
        public Color SpokeBorderDark { get; set; }

        [Category("Spoke"), Description("Indicates color of spoke progress bar light border..")]
        public Color SpokeBorderLight { get; set; }

        [Description("Indicates format string for progress value."), DefaultValue("{0}%"), Category("Appearance")]
        public string ProgressTextFormat { get; set; }

        [DefaultValue(100), Category("Behavior"), Description("Indicates the animation speed for endless running progress. Lower number means faster running.")]
        public int AnimationSpeed { get; set; }

        [Browsable(false)]
        public override eDotNetBarStyle Style { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override Color ForeColor { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override System.Windows.Forms.RightToLeft RightToLeft { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override string Text { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image BackgroundImage { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override ImageLayout BackgroundImageLayout { get; set; }
    }
}

