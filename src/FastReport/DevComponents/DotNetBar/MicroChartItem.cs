namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.MicroCharts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DefaultEvent("Click"), ToolboxItem(false), DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.MicroChartItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class MicroChartItem : PopupItem, IPersonalizedMenuItem
    {
        internal static readonly int TextChartSpacing;
        private int _TextWidth;
        private Size _TextSize;
        private string _TooltipValueFormatString;
        private List<double> _DataPoints;
        private List<string> _DataPointTooltips;
        private Image _TransitionImage;
        private float _TransitionOpacity;
        private BackgroundWorker _TransitionWorker;
        private bool _AnimationEnabled;
        private bool _TrackChartPoints;
        private bool _MouseOverEnabled;
        private bool _MouseOverDataPointTooltipEnabled;
        private EventHandler MouseOverDataPointChanged;
        private MicroChartHotPoint _HotPoint;
        private bool _IsMouseOver;
        private bool _IsPressed;
        private Bitmap _ChartImage;
        private Point _ChartLocation;
        private static RoundRectangleShapeDescriptor _MenuShape;
        private MicroChartHotPoint[] _ChartHotPoints;
        private int _LastDataPointCount;
        private LineMicroChartStyle _LineMicroChartStyle;
        private PlotMicroChartStyle _PlotMicroChartStyle;
        private BarMicroChartStyle _ColumnMicroChartStyle;
        private BarMicroChartStyle _BarMicroChartStyle;
        private BarMicroChartStyle _WinLoseMicroChartStyle;
        private PieMicroChartStyle _PieMicroChartStyle;
        private AreaMicroChartStyle _AreaMicroChartStyle;
        private HundredPctMicroChartStyle _HundredPctMicroChartStyle;
        private int _ChartWidth;
        private int _ChartHeight;
        private eMicroChartType _ChartType;
        private bool _EnableMarkup;
        private eMicroChartTextPosition _TextPosition;
        private bool _TextVisible;
        private Padding _TextPadding;
        private Padding _Margin;
        private Color _TextColor;
        private eBackgroundImagePosition _BackgroundImagePosition;
        private Image _BackgroundImage;
        private double _DataMaxValue;
        private double _DataMinValue;
        private eMenuVisibility _MenuVisibility;
        private bool _RecentlyUsed;

        public event EventHandler MouseOverDataPointChanged;

        static MicroChartItem();
        public MicroChartItem();
        public MicroChartItem(string sItemName);
        public MicroChartItem(string sItemName, string ItemText);
        private void ChartStyleChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private Bitmap CreateChartImage();
        protected override void Dispose(bool disposing);
        private void DrawMenuSideBar(ItemPaintArgs pa, eDotNetBarStyle effectiveStyle);
        private void DrawMouseOverState(ItemPaintArgs p, eDotNetBarStyle effectiveStyle);
        private Size GetMaxImageSize();
        private Rectangle GetMenuSideBounds(bool rtl);
        private MicroChartBase GetMicroChart();
        internal void InternalCopyToItem(MicroChartItem copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseEnter();
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        public void InvalidateChart(bool animateTransition);
        private void InvalidateChartImage(bool isPainting);
        private void MarginPropertyChanged(object sender, PropertyChangedEventArgs e);
        private void OnChartHeightChanged(int oldValue, int newValue);
        private void OnChartTypeChanged(eMicroChartType oldValue, eMicroChartType newValue);
        private void OnChartWidthChanged(int oldValue, int newValue);
        protected virtual void OnDataMaxValueChanged(double oldValue, double newValue);
        protected virtual void OnDataMinValueChanged(double oldValue, double newValue);
        private void OnDataPointsChanged(List<double> oldValue, List<double> newValue);
        private void OnDataPointTooltipsChanged(List<string> oldValue, List<string> newValue);
        protected virtual void OnMouseOverDataPointChanged(EventArgs e);
        private void OnTextPositionChanged(eMicroChartTextPosition oldValue, eMicroChartTextPosition newValue);
        private void OnTooltipValueFormatStringChanged(string oldValue, string newValue);
        public override void Paint(ItemPaintArgs p);
        private bool PieSliceContains(Point point, MicroChartHotPoint hotPoint);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetMargin();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextPadding();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMargin();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextPadding();
        private void TextPaddingPropertyChanged(object sender, PropertyChangedEventArgs e);
        private void TransitionChart();
        private void TransitionWorkerCompleted(object sender, RunWorkerCompletedEventArgs e);
        private void TransitionWorkerDoWork(object sender, DoWorkEventArgs e);

        [Description("Indicates suggested text-width. If you want to make sure that text you set wraps over multiple lines you can set suggested text-width so word break is performed."), DefaultValue(0), Category("Appearance")]
        public int TextWidth { get; set; }

        [Description("Indicates format string for the value when it is displayed as tool-tip for data point."), Category("Appearance"), DefaultValue("")]
        public string TooltipValueFormatString { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<double> DataPoints { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public List<string> DataPointTooltips { get; set; }

        [Description("Indicates  whether transition animation between same chart with different data-points is enabled."), Category("Behavior"), DefaultValue(true)]
        public bool AnimationEnabled { get; set; }

        private bool IsAnimationEnabled { get; }

        [Description("Indicates whether chart is tracking mouse movement to show data-point and its value on tooltip."), Category("Behavior"), DefaultValue(true)]
        public bool TrackChartPoints { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether button like mouse over tracking is enabled for whole control. When enabled control looks like a button when mouse is over it.")]
        public bool MouseOverEnabled { get; set; }

        [Browsable(false)]
        public int MouseOverDataPointIndex { get; }

        [Category("Behavior"), Description("Indicates whether mouse over tooltip for data point is enabled"), DefaultValue(true)]
        public bool MouseOverDataPointTooltipEnabled { get; set; }

        private MicroChartHotPoint HotPoint { get; set; }

        [Description("Identifies style used to customize appearance of Line micro-chart."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style")]
        public LineMicroChartStyle LineChartStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Description("Identifies style used to customize appearance of Plot micro-chart.")]
        public PlotMicroChartStyle PlotChartStyle { get; }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Identifies style used to customize appearance of Column micro-chart.")]
        public BarMicroChartStyle ColumnChartStyle { get; }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Identifies style used to customize appearance of Bar micro-chart.")]
        public BarMicroChartStyle BarChartStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Description("Identifies style used to customize appearance of Win-Lose micro-chart.")]
        public BarMicroChartStyle WinLoseChartStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Description("Identifies style used to customize appearance of Pie micro-chart.")]
        public PieMicroChartStyle PieChartStyle { get; }

        [Description("Identifies style used to customize appearance of Area micro-chart."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AreaMicroChartStyle AreaChartStyle { get; }

        [Category("Style"), Description("Identifies style used to customize appearance of 100% micro-chart."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public HundredPctMicroChartStyle HundredPctChartStyle { get; }

        [DefaultValue(0x36), Description("Indicates width of the chart part of the control."), Category("Appearance")]
        public int ChartWidth { get; set; }

        [Description("Indicates height of the chart part of the control."), DefaultValue(15), Category("Appearance")]
        public int ChartHeight { get; set; }

        [DefaultValue(3), Description("Indicates type of the chart rendered."), Category("Appearance")]
        public eMicroChartType ChartType { get; set; }

        protected override bool IsMarkupSupported { get; }

        [Description("Indicates whether text-markup support is enabled for items Text property."), DefaultValue(true), Category("Appearance")]
        public bool EnableMarkup { get; set; }

        [Description("Indicates text-position in relation to the chart."), DefaultValue(0), Category("Appearance")]
        public eMicroChartTextPosition TextPosition { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), Category("Appearance"), Description("The text contained in the item."), Localizable(true), DefaultValue("")]
        public override string Text { get; set; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether caption/label set using Text property is visible.")]
        public bool TextVisible { get; set; }

        [Description("Gets or sets text padding."), Category("Appearance"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Padding TextPadding { get; }

        [Browsable(true), Category("Appearance"), Description("Gets or sets switch margin."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Padding Margin { get; }

        [Category("Appearance"), Description("Indicates text color.")]
        public Color TextColor { get; set; }

        [DefaultValue(2), Browsable(true), Category("Appearance"), Description("Specifies background image position")]
        public eBackgroundImagePosition BackgroundImagePosition { get; set; }

        [Description("Indicates background image used by the control."), Browsable(true), Category("Appearance"), DefaultValue((string) null)]
        public Image BackgroundImage { get; set; }

        [DefaultValue(double.NaN), Description("Indicates maximum value for data points. By default maximum data point is calculated based on that data displayed by the chart, but when two charts need to be scaled the same setting maximum and minimum values for them will ensure that scales are visually the same."), Category("Behavior")]
        public double DataMaxValue { get; set; }

        [Description("Indicates minimum value for data points. By default minimum data point is calculated based on that data displayed by the chart, but when two charts need to be scaled the same setting maximum and minimum values for them will ensure that scales are visually the same."), DefaultValue(double.NaN), Category("Behavior")]
        public double DataMinValue { get; set; }

        [Browsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates item's visibility when on pop-up menu."), DevCoBrowsable(true)]
        public eMenuVisibility MenuVisibility { get; set; }

        [DefaultValue(false), Browsable(false)]
        public bool RecentlyUsed { get; set; }
    }
}

