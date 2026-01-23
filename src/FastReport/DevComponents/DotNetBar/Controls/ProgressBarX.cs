namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(ProgressBarX), "Controls.ProgressBarX.ico"), ToolboxItem(true), DefaultEvent("Click"), ComVisible(false)]
    public class ProgressBarX : BaseItemControl
    {
        private FastReport.DevComponents.DotNetBar.ProgressBarItem m_ProgressBar;

        public ProgressBarX();
        public void Increment(int value);
        protected override void PaintBackground(PaintEventArgs e);
        public void PerformStep();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor2();

        [DefaultValue(100), Browsable(true), Description("Gets or sets the maximum value of the range of the control."), Category("Behavior")]
        public int Maximum { get; set; }

        [Description("Gets or sets the minimum value of the range of the control."), DefaultValue(0), DevCoBrowsable(true), Browsable(true), Category("Behavior")]
        public int Minimum { get; set; }

        [Category("Behavior"), DefaultValue(0), DevCoBrowsable(true), Browsable(true), Description("Gets or sets the current position of the progress bar.")]
        public int Value { get; set; }

        [Browsable(true), Category("Behavior"), DefaultValue(1), Description("Gets or sets the amount by which a call to the PerformStep method increases the current position of the progress bar."), DevCoBrowsable(true)]
        public int Step { get; set; }

        [DevCoBrowsable(true), Category("Appearance"), Description("Gets or sets the color of the progress chunk."), Browsable(true)]
        public Color ChunkColor { get; set; }

        [Description("Gets or sets the target gradient color of the progress chunk."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Color ChunkColor2 { get; set; }

        [DefaultValue(0), Category("Appearance"), Browsable(true), DevCoBrowsable(true), Description("Gets or sets the gradient angle of the progress chunk.")]
        public int ChunkGradientAngle { get; set; }

        [DefaultValue(false), Browsable(true), Description("Gets or sets whether the text inside the progress bar is displayed."), Category("Behavior")]
        public bool TextVisible { get; set; }

        [Category("Behavior"), Browsable(true), DefaultValue(0), Description("Indicates type of progress bar used to indicate progress.")]
        public eProgressItemType ProgressType { get; set; }

        [Category("Behavior"), Browsable(true), DefaultValue(100), Description("Indicates marquee animation speed in milliseconds.")]
        public int MarqueeAnimationSpeed { get; set; }

        [Browsable(true), DefaultValue(0), Description("Indicates predefined color of item when Office 2007 style is used."), DevCoBrowsable(false), Category("Appearance")]
        public eProgressBarItemColor ColorTable { get; set; }

        [DefaultValue(0)]
        public eOrientation Orientation { get; set; }

        internal FastReport.DevComponents.DotNetBar.ProgressBarItem ProgressBarItem { get; }
    }
}

