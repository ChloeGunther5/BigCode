namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.RadialMenuItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false)]
    public class RadialMenuItem : BaseItem
    {
        private EventHandler CheckedChanged;
        private Size _SymbolTextSize;
        private Size _TextSize;
        private GraphicsPath _DisplayPath;
        private string _Symbol;
        private float _SymbolSize;
        private System.Drawing.Image _Image;
        private Rectangle _OutterBounds;
        private Rectangle _CenterBounds;
        private int _ItemAngle;
        private int _ItemPieAngle;
        private bool _TextVisible;
        private bool _IsMouseOver;
        private bool _TracksMouse;
        private bool _Checked;
        private Point _TextOffset;
        private EventHandler BeforeMenuOpened;
        private EventHandler BeforeMenuClosed;
        private int _CircularMenuDiameter;
        private Color _CircularBackColor;
        private Color _CircularForeColor;
        private Color _CircularBorderColor;

        [Description("Occurs before radial menu item is closed.")]
        public event EventHandler BeforeMenuClosed;

        [Description("Occurs before radial menu item is expanded and its sub-items displayed.")]
        public event EventHandler BeforeMenuOpened;

        [Description("Occurs after Checked property has changed.")]
        public event EventHandler CheckedChanged;

        public RadialMenuItem();
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        private string GetText(string text);
        internal void InternalCopyToItem(RadialMenuItem copy);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        protected virtual void OnBeforeMenuClosed(EventArgs e);
        protected virtual void OnBeforeMenuOpened(EventArgs e);
        protected virtual void OnCheckedChanged(EventArgs e);
        protected virtual void OnCheckedChanged(bool oldValue, bool newValue);
        protected virtual void OnCircularMenuDiameterChanged(int oldValue, int newValue);
        protected override void OnClick();
        protected virtual void OnDisplayPathChanged(GraphicsPath oldValue, GraphicsPath newValue);
        protected internal override void OnExpandChange();
        protected virtual void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue);
        protected virtual void OnIsMouseOverChanged();
        protected internal override void OnSubItemExpandChange(BaseItem item);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        protected virtual void OnTextOffsetChanged(Point oldValue, Point newValue);
        protected virtual void OnTextVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnTracksMouseChanged(bool oldValue, bool newValue);
        public override void Paint(ItemPaintArgs p);
        private void PaintCircularItem(ItemPaintArgs p);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextOffset();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextOffset();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GraphicsPath DisplayPath { get; internal set; }

        [Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), Category("Appearance"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Symbol { get; set; }

        [DefaultValue((float) 0f), Description("Indicates the size of the symbol in points."), Category("Appearance")]
        public float SymbolSize { get; set; }

        [Description("Indicates image displayed on the item."), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image { get; set; }

        internal Rectangle OutterBounds { get; set; }

        internal Rectangle CenterBounds { get; set; }

        internal int ItemAngle { get; set; }

        internal int ItemPieAngle { get; set; }

        [DefaultValue(true), Description("Indicates whether text on item is visible"), Category("Appearance")]
        public bool TextVisible { get; set; }

        [Browsable(false)]
        public bool IsMouseOver { get; internal set; }

        [Description("Indicates whether item changes its appearance when mouse is over it or pressed"), Category("Behavior"), DefaultValue(true)]
        public bool TracksMouse { get; set; }

        [Description("Indicates whether item is in checked state."), DefaultValue(false), Category("Appearance")]
        public bool Checked { get; set; }

        [Category("Appearance"), Description("Specifies optional text offset.")]
        public Point TextOffset { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override object ContainerControl { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Specifies explicit circular menu type diameter. Applies to circular menu type only.")]
        public int CircularMenuDiameter { get; set; }

        [Description("Indicates background color of the circular menu item type."), Category("Appearance")]
        public Color CircularBackColor { get; set; }

        [Category("Appearance"), Description("Indicates text color of the circular menu item type.")]
        public Color CircularForeColor { get; set; }

        [Category("Appearance"), Description("Indicates border color of the circular menu item type.")]
        public Color CircularBorderColor { get; set; }
    }
}

