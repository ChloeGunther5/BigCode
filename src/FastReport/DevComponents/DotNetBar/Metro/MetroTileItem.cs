namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Animation;
    using FastReport.DevComponents.DotNetBar.Primitives;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DefaultProperty("Text"), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("Click"), ToolboxItem(false)]
    public class MetroTileItem : BaseItem
    {
        private EventHandler CheckedChanged;
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private static readonly Size DefaultTileSize;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private string _NotificationMarkText;
        private eNotificationMarkPosition _NotificationMarkPosition;
        private int _NotificationMarkSize;
        private Color _NotificationMarkColor;
        private static readonly Point DefaultNotificationMarkOffset;
        private Point _NotificationMarkOffset;
        private bool _NotificationMarkWasDisplayed;
        private Rectangle _LastRenderBounds;
        private static readonly Size DefaultMarkSize;
        private Size _TileSize;
        private bool _IsLeftMouseButtonDown;
        private bool _IsMouseOver;
        private EventHandler TitleTextMarkupLinkClick;
        private bool _Checked;
        private eMetroTileCheckBehavior _CheckBehavior;
        private string _OptionGroup;
        private CustomCollection<MetroTileFrame> _Frames;
        private int _CurrentFrame;
        private int _LastFrame;
        private FastReport.DevComponents.DotNetBar.Animation.Animation _CurrentAnimation;
        private int _CurrentFrameOffset;
        private bool _AnimationEnabled;
        private int _AnimationDuration;
        private int _AutoRotateFramesInterval;
        private Timer _AutoRotateTimer;
        private static readonly Color DefaultDisabledBackColor;
        private Color _DisabledBackColor;
        private bool _EnableMarkup;

        [Description("Occurs after Checked property has changed.")]
        public event EventHandler CheckedChanged;

        [Description("Occurs when text markup link is clicked. Markup links can be created using a tag.")]
        public event MarkupLinkClickEventHandler MarkupLinkClick;

        [Description("Occurs before an item in option group is checked and provides opportunity to cancel that.")]
        public event OptionGroupChangingEventHandler OptionGroupChanging;

        public event EventHandler TitleTextMarkupLinkClick;

        static MetroTileItem();
        public MetroTileItem();
        public MetroTileItem(string sItemName);
        public MetroTileItem(string sItemName, string ItemText);
        private void AutoRotateTimerTick(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private void CreateAutoRotateTimer();
        private void DestroyAutoRotateTimer();
        protected override void Dispose(bool disposing);
        private void DisposeCurrentAnimation();
        private void FrameMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        private void FramePropertyChanged(object sender, PropertyChangedEventArgs e);
        private void FramesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e);
        private MetroTileFrame GetCurrentFrame();
        private bool GetDesignMode();
        protected override Rectangle GetInvalidateBounds();
        internal Font GetTitleTextFont(MetroTileFrame frame, ElementStyle style, Control control);
        public override void InternalClick(MouseButtons mb, Point mpos);
        internal void InternalCopyToItem(MetroTileItem copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected virtual void OnAutoRotateFramesIntervalChanged(int oldValue, int newValue);
        protected virtual void OnCheckBehaviorChanged(eMetroTileCheckBehavior oldValue, eMetroTileCheckBehavior newValue);
        protected virtual void OnCheckedChanged(EventArgs e);
        protected virtual void OnCheckedChanged(bool oldValue, bool newValue);
        protected override void OnClick();
        protected virtual void OnCurrentFrameChanged(int oldValue, int newValue);
        protected override void OnDragStartPointChanged(Point oldValue, Point newValue);
        protected virtual void OnIsLeftMouseButtonDownChanged(bool oldValue, bool newValue);
        protected virtual void OnIsMouseOverChanged(bool oldValue, bool newValue);
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected virtual void OnNotificationMarkOffsetChanged(Point oldValue, Point newValue);
        protected virtual void OnNotificationMarkPositionChanged(eNotificationMarkPosition oldValue, eNotificationMarkPosition newValue);
        protected virtual void OnNotificationMarkSizeChanged(int oldValue, int newValue);
        protected virtual void OnNotificationMarkTextChanged(string oldValue, string newValue);
        protected virtual void OnOptionGroupChanging(OptionGroupChangingEventArgs e);
        protected virtual void OnTileSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnTitleTextMarkupLinkClick(EventArgs e);
        protected internal override void OnVisibleChanged(bool newValue);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageIndent();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNotificationMarkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNotificationMarkOffset();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTileSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTitleTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageIndent();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNotificationMarkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNotificationMarkOffset();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTileSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTitleTextColor();
        private void TileStyleChanged(object sender, EventArgs e);

        [DefaultValue(""), Description("Specifies maximum of 2 character text displayed inside of the notification mark on top of the button."), Category("Appearance")]
        public string NotificationMarkText { get; set; }

        [Category("Appearance"), Description("Indicates the position of the notification marker within the bounds of the button."), DefaultValue(0)]
        public eNotificationMarkPosition NotificationMarkPosition { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Specifies diameter of notification mark. When set to 0 system default value is used.")]
        public int NotificationMarkSize { get; set; }

        [Description("Indicates background color of the notification mark."), Category("Appearance")]
        public Color NotificationMarkColor { get; set; }

        [Description("Specifies the offset for the notification mark relative to its position."), Category("Appearance")]
        public Point NotificationMarkOffset { get; set; }

        [Category("Appearance"), Description("Indicates Tile Size")]
        public Size TileSize { get; set; }

        [Category("Appearance"), Description("Indicates predefined tile color for default tile frame.")]
        public eMetroTileColor TileColor { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets Tile style for default tile frame.")]
        public ElementStyle TileStyle { get; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(""), Category("Appearance"), Description("Indicates the symbol displayed on face of the tile instead of the image. Setting the symbol overrides the image setting.")]
        public string Symbol { get; set; }

        [Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f), Category("Appearance")]
        public float SymbolSize { get; set; }

        [Description("Indicates color of the symbol."), Category("Columns")]
        public Color SymbolColor { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates image displayed on the tile.")]
        public System.Drawing.Image Image { get; set; }

        [Description("Indicates the image alignment in relation to text."), DefaultValue(1), Category("Appearance")]
        public ContentAlignment ImageTextAlignment { get; set; }

        [Localizable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), Category("Appearance"), Description("The text contained in the item."), DefaultValue("")]
        public override string Text { get; set; }

        [Browsable(false)]
        public bool IsLeftMouseButtonDown { get; internal set; }

        [Browsable(false)]
        public bool IsMouseOver { get; internal set; }

        [Category("Appearance"), Description("Indicates tile title text displayed by default in lower left corner"), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue("")]
        public string TitleText { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Description("Gets or sets the title text font.")]
        public Font TitleTextFont { get; set; }

        [Category("Columns"), Description("Indicates color of title text.")]
        public Color TitleTextColor { get; set; }

        [DefaultValue(0x100), Category("Appearance"), Description("Indicates title text alignment.")]
        public ContentAlignment TitleTextAlignment { get; set; }

        [Category("Appearance"), Description("Indicates  top-left location of the image.")]
        public Point ImageIndent { get; set; }

        [Category("Appearance"), DefaultValue(false), Description("Indicates whether tile is checked.")]
        public bool Checked { get; set; }

        [Description("Indicates automatic check behavior of metro tile."), Category("Behavior"), DefaultValue(0)]
        public eMetroTileCheckBehavior CheckBehavior { get; set; }

        private eMetroTileCheckBehavior EffectiveCheckBehavior { get; }

        [DefaultValue(""), Browsable(true), Category("Behavior"), Description("Gets or set the Group item belongs to. The groups allows a user to choose from mutually exclusive options within the group.")]
        public virtual string OptionGroup { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("List of tile frames that are displayed when frame animation is enabled using AnimationEnabled property."), Category("Appearance")]
        public CustomCollection<MetroTileFrame> Frames { get; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates index of currently displayed frame in Frames collection."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int CurrentFrame { get; set; }

        internal int LastFrame { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentFrameOffset { get; set; }

        [DefaultValue(true), Description("Indicates whether Frame animation is enabled when CurrentFrame has changed."), Category("Appearance")]
        public bool AnimationEnabled { get; set; }

        [Category("Behavior"), DefaultValue(800), Description("Indicates frames animation duration in milliseconds.")]
        public int AnimationDuration { get; set; }

        [DefaultValue(0), Category("Behavior"), Description("Indicates automatic tile frame rotation interval in milliseconds. When set it will change the CurrentFrame property so each frame from Frames collection is displayed after interval set here.")]
        public int AutoRotateFramesInterval { get; set; }

        [Description("Indicates tile background color when Enabled=false."), Category("Columns")]
        public Color DisabledBackColor { get; set; }

        protected override bool IsMarkupSupported { get; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup { get; set; }
    }
}

