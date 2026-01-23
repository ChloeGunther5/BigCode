namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(StepIndicator), "Controls.StepIndicator.ico"), ToolboxItem(true)]
    public class StepIndicator : Control
    {
        private int _StepCount;
        private int _CurrentStep;
        private static readonly Color DefaultBackgroundColor;
        private Color _BackgroundColor;
        private static readonly Color DefaultIndicatorColor;
        private Color _IndicatorColor;
        private eOrientation _Orientation;

        static StepIndicator();
        public StepIndicator();
        private StepIndicatorColorTable GetColors();
        private int GetCurrentStep();
        protected virtual void OnCurrentStepChanged(int oldValue, int newValue);
        protected virtual void OnOrientationChanged(eOrientation oldValue, eOrientation newValue);
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnStepCountChanged(int oldValue, int newValue);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetIndicatorColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackgroundColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeIndicatorColor();

        [DefaultValue(10), Description("Indicates total number of steps that control will track."), Category("Behavior")]
        public int StepCount { get; set; }

        [DefaultValue(1), Category("Behavior"), Description("Indicates current step in sequence..")]
        public int CurrentStep { get; set; }

        [Description("Indicates background color of control."), Category("Appearance")]
        public Color BackgroundColor { get; set; }

        [Description("Indicates color of current step indicator."), Category("Appearance")]
        public Color IndicatorColor { get; set; }

        [Category("Appearance"), DefaultValue(0), Description("Indicates the control orientation.")]
        public eOrientation Orientation { get; set; }

        protected override Size DefaultSize { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor { get; set; }
    }
}

