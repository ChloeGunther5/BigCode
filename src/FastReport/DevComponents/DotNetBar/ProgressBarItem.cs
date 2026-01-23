namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class ProgressBarItem : ImageItem, IPersonalizedMenuItem
    {
        private eMenuVisibility m_MenuVisibility;
        private bool m_RecentlyUsed;
        private int m_Maximum;
        private int m_Minimum;
        private int m_Value;
        private int m_Step;
        private bool m_TextVisible;
        private EventHandler ValueChanged;
        private int m_Width;
        private int m_Height;
        private ElementStyle m_BackgroundStyle;
        private Color m_ChunkColor;
        private Color m_ChunkColor2;
        private float m_ChunkGradientAngle;
        private eProgressItemType m_ProgressType;
        private int m_MarqueeAnimationSpeed;
        private int m_MarqueeValue;
        private eProgressBarItemColor m_ColorTable;
        private ElementStyle m_CachedStyle;
        private Timer m_MarqueeTimer;

        public event EventHandler ValueChanged;

        public ProgressBarItem();
        public ProgressBarItem(string sItemName);
        public ProgressBarItem(string sItemName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        public override void Deserialize(ItemSerializationContext context);
        protected override void Dispose(bool disposing);
        private void DisposeTimer();
        private ElementStyle GetBackgroundStyle();
        private Brush GetChunkBrush(Rectangle rect, ProgressBarItem.ColorDescription cd);
        private ProgressBarItem.ColorDescription GetColorDescription();
        private ColorScheme GetColorScheme();
        protected virtual Font GetFont();
        private bool GetNeedVisualUpdate(int oldValue, int newValue);
        public void Increment(int value);
        internal void InternalCopyToItem(ProgressBarItem copy);
        private void MarqueeTimer_Tick(object sender, EventArgs e);
        protected override void OnDesignModeChanged();
        private void OnProgressTypeChanged();
        protected override void OnStyleChanged();
        protected internal override void OnVisibleChanged(bool newValue);
        public override void Paint(ItemPaintArgs pa);
        private bool PaintThemed(ItemPaintArgs pa);
        public void PerformStep();
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor2();
        protected internal override void Serialize(ItemSerializationContext context);
        private void SetupTimer();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor2();
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Description("Gets or sets the background style."), Browsable(false), Category("Style"), Obsolete("BackgroundStyle property is replaced with the BackStyle property"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ItemStyle BackgroundStyle { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets bar background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackStyle { get; set; }

        [Description("Gets or sets the maximum value of the range of the control."), DevCoBrowsable(true), Browsable(true), Category("Behavior"), DefaultValue(100)]
        public int Maximum { get; set; }

        [DefaultValue(0), DevCoBrowsable(true), Browsable(true), Description("Gets or sets the minimum value of the range of the control."), Category("Behavior")]
        public int Minimum { get; set; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(0), Description("Gets or sets the current position of the progress bar."), Category("Behavior")]
        public int Value { get; set; }

        [DevCoBrowsable(true), DefaultValue(1), Browsable(true), Description("Gets or sets the amount by which a call to the PerformStep method increases the current position of the progress bar."), Category("Behavior")]
        public int Step { get; set; }

        [Description("Gets or sets whether the text inside the progress bar is displayed."), DevCoBrowsable(true), Browsable(true), Category("Behavior"), DefaultValue(false)]
        public bool TextVisible { get; set; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(0x60), Category("Layout"), Description("Indicates the width of the label in pixels.")]
        public int Width { get; set; }

        [Description("Indicates height of the label in pixels."), DevCoBrowsable(true), DefaultValue(0), Category("Layout"), Browsable(true)]
        public int Height { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Gets or sets the color of the progress chunk.")]
        public Color ChunkColor { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Gets or sets the target gradient color of the progress chunk.")]
        public Color ChunkColor2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Gets or sets the gradient angle of the progress chunk."), DefaultValue(0)]
        public float ChunkGradientAngle { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates item's visiblity when on pop-up menu.")]
        public eMenuVisibility MenuVisibility { get; set; }

        [Browsable(false)]
        public bool RecentlyUsed { get; set; }

        [Category("Behavior"), Browsable(true), DefaultValue(0), Description("Indicates type of progress bar used to indicate progress.")]
        public eProgressItemType ProgressType { get; set; }

        internal int MarqueeValue { get; }

        [Browsable(true), DefaultValue(100), Category("Behavior"), Description("Indicates marquee animation speed in milliseconds.")]
        public int MarqueeAnimationSpeed { get; set; }

        [DevCoBrowsable(false), Browsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates predefined color of item when Office 2007 style is used.")]
        public eProgressBarItemColor ColorTable { get; set; }

        private class ColorDescription
        {
            public ElementStyle BackgroundStyle;
            public Color ChunkColor;
            public Color ChunkColor2;
            public int ChunkGradientAngle;

            public ColorDescription();
            public ColorDescription(ElementStyle style, Color chunkColor, Color chunkColor2, int chunkGradientAngle);
        }
    }
}

