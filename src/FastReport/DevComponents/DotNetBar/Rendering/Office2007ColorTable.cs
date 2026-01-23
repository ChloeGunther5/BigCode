namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Schedule;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;

    public class Office2007ColorTable : IElementStyleClassProvider, IDisposable
    {
        private Office2007ButtonItemColorTableCollection m_ButtonItemColors;
        private Office2007ButtonItemColorTableCollection m_RibbonButtonItemColors;
        private Office2007ButtonItemColorTableCollection m_MenuButtonItemColors;
        private Office2007ButtonItemColorTableCollection _ApplicationButtonColors;
        private Office2007ButtonItemColorTableCollection _BackstageButtonColors;
        private Office2007ButtonItemColorTableCollection _NavigationPaneButtonItemColors;
        private Office2007RibbonTabItemColorTableCollection m_RibbonTabItemColors;
        private Office2007RibbonTabGroupColorTableCollection m_RibbonTabGroupColors;
        private eOffice2007ColorScheme m_ColorScheme;
        private Hashtable m_StyleClasses;
        private Dictionary<string, object> m_ContextualTables;
        private ColorFactory m_ColorFactory;
        public Office2007RibbonBarColorTable RibbonBar;
        private static Office2007ButtonItemColorTable FallBackButtonItemColorTable;
        public Office2007ItemGroupColorTable ItemGroup;
        public Office2007BarColorTable Bar;
        public Office2007RibbonColorTable RibbonControl;
        public Office2007ColorItemColorTable ColorItem;
        public Office2007MenuColorTable Menu;
        public Office2007ComboBoxColorTable ComboBox;
        public Office2007DialogLauncherColorTable DialogLauncher;
        public ColorScheme LegacyColors;
        public Office2007SystemButtonColorTable SystemButton;
        public Office2007SystemButtonColorTable SystemButtonClose;
        public Office2007FormColorTable Form;
        public Office2007QuickAccessToolbarColorTable QuickAccessToolbar;
        public Office2007TabColorTable TabControl;
        public Office2007TabColorTable DockTabStrip;
        public Office2007KeyTipsColorTable KeyTips;
        public Office2007CheckBoxColorTable CheckBoxItem;
        public Office2007ScrollBarColorTable ScrollBar;
        public Office2007ScrollBarColorTable AppScrollBar;
        public Office2007ProgressBarColorTable ProgressBarItem;
        public Office2007ProgressBarColorTable ProgressBarItemPaused;
        public Office2007ProgressBarColorTable ProgressBarItemError;
        public Office2007GalleryColorTable Gallery;
        public Office2007NavigationPaneColorTable NavigationPane;
        public Office2007SliderColorTable Slider;
        public Office2010RangeSliderColorTable RangeSlider;
        public Office2007SuperTooltipColorTable SuperTooltip;
        public Office2007ListViewColorTable ListViewEx;
        public Office2007DataGridViewColorTable DataGridView;
        public Office2007SideBarColorTable SideBar;
        public TreeColorTable AdvTree;
        public CrumbBarItemViewColorTable CrumbBarItemView;
        public Office2007WarningBoxColorTable WarningBox;
        public Office2007CalendarViewColorTable CalendarView;
        public SuperTabColorTable SuperTab;
        public SuperTabItemColorTable SuperTabItem;
        public SuperTabPanelColorTable SuperTabPanel;
        public SuperTabColorTable Backstage;
        public SuperTabItemColorTable BackstageItem;
        public SuperTabPanelColorTable BackstagePanel;
        public SwitchButtonColors SwitchButton;
        public Dictionary<string, LabelColors> LabelItemColors;
        public StepIndicatorColorTable StepIndicator;
        public OfficeStepItemColorTable StepItem;
        public OfficeListBoxItemColorTable ListBoxItem;
        public RadialMenuColorTable RadialMenu;
        private static bool _CloneImagesOnAccess;

        public Office2007ColorTable()
        {
            this.m_ButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_MenuButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this._ApplicationButtonColors = new Office2007ButtonItemColorTableCollection();
            this._BackstageButtonColors = new Office2007ButtonItemColorTableCollection();
            this._NavigationPaneButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonTabItemColors = new Office2007RibbonTabItemColorTableCollection();
            this.m_RibbonTabGroupColors = new Office2007RibbonTabGroupColorTableCollection();
            this.m_StyleClasses = new Hashtable();
            this.m_ContextualTables = new Dictionary<string, object>();
            this.m_ColorFactory = new ColorFactory();
            this.RibbonBar = new Office2007RibbonBarColorTable();
            this.ItemGroup = new Office2007ItemGroupColorTable();
            this.Bar = new Office2007BarColorTable();
            this.RibbonControl = new Office2007RibbonColorTable();
            this.ColorItem = new Office2007ColorItemColorTable();
            this.Menu = new Office2007MenuColorTable();
            this.ComboBox = new Office2007ComboBoxColorTable();
            this.DialogLauncher = new Office2007DialogLauncherColorTable();
            this.LegacyColors = new ColorScheme(eDotNetBarStyle.Office2007);
            this.SystemButton = new Office2007SystemButtonColorTable();
            this.Form = new Office2007FormColorTable();
            this.QuickAccessToolbar = new Office2007QuickAccessToolbarColorTable();
            this.TabControl = new Office2007TabColorTable();
            this.KeyTips = new Office2007KeyTipsColorTable();
            this.CheckBoxItem = new Office2007CheckBoxColorTable();
            this.ScrollBar = new Office2007ScrollBarColorTable();
            this.AppScrollBar = new Office2007ScrollBarColorTable();
            this.ProgressBarItem = new Office2007ProgressBarColorTable();
            this.ProgressBarItemPaused = new Office2007ProgressBarColorTable();
            this.ProgressBarItemError = new Office2007ProgressBarColorTable();
            this.Gallery = new Office2007GalleryColorTable();
            this.NavigationPane = new Office2007NavigationPaneColorTable();
            this.Slider = new Office2007SliderColorTable();
            this.RangeSlider = new Office2010RangeSliderColorTable();
            this.SuperTooltip = new Office2007SuperTooltipColorTable();
            this.ListViewEx = new Office2007ListViewColorTable();
            this.DataGridView = new Office2007DataGridViewColorTable();
            this.SideBar = new Office2007SideBarColorTable();
            this.WarningBox = new Office2007WarningBoxColorTable();
            this.CalendarView = new Office2007CalendarViewColorTable();
            this.SuperTab = new SuperTabColorTable();
            this.SuperTabItem = new SuperTabItemColorTable();
            this.SuperTabPanel = new SuperTabPanelColorTable();
            this.Backstage = new SuperTabColorTable();
            this.BackstageItem = new SuperTabItemColorTable();
            this.BackstagePanel = new SuperTabPanelColorTable();
            this.LabelItemColors = new Dictionary<string, LabelColors>();
            this.StepIndicator = new StepIndicatorColorTable();
            this.StepItem = new OfficeStepItemColorTable();
            this.ListBoxItem = new OfficeListBoxItemColorTable();
            this.RadialMenu = new RadialMenuColorTable();
            this.InitializeBlueColorTable(this.m_ColorFactory);
        }

        public Office2007ColorTable(ColorFactory colorFactory)
        {
            this.m_ButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_MenuButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this._ApplicationButtonColors = new Office2007ButtonItemColorTableCollection();
            this._BackstageButtonColors = new Office2007ButtonItemColorTableCollection();
            this._NavigationPaneButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonTabItemColors = new Office2007RibbonTabItemColorTableCollection();
            this.m_RibbonTabGroupColors = new Office2007RibbonTabGroupColorTableCollection();
            this.m_StyleClasses = new Hashtable();
            this.m_ContextualTables = new Dictionary<string, object>();
            this.m_ColorFactory = new ColorFactory();
            this.RibbonBar = new Office2007RibbonBarColorTable();
            this.ItemGroup = new Office2007ItemGroupColorTable();
            this.Bar = new Office2007BarColorTable();
            this.RibbonControl = new Office2007RibbonColorTable();
            this.ColorItem = new Office2007ColorItemColorTable();
            this.Menu = new Office2007MenuColorTable();
            this.ComboBox = new Office2007ComboBoxColorTable();
            this.DialogLauncher = new Office2007DialogLauncherColorTable();
            this.LegacyColors = new ColorScheme(eDotNetBarStyle.Office2007);
            this.SystemButton = new Office2007SystemButtonColorTable();
            this.Form = new Office2007FormColorTable();
            this.QuickAccessToolbar = new Office2007QuickAccessToolbarColorTable();
            this.TabControl = new Office2007TabColorTable();
            this.KeyTips = new Office2007KeyTipsColorTable();
            this.CheckBoxItem = new Office2007CheckBoxColorTable();
            this.ScrollBar = new Office2007ScrollBarColorTable();
            this.AppScrollBar = new Office2007ScrollBarColorTable();
            this.ProgressBarItem = new Office2007ProgressBarColorTable();
            this.ProgressBarItemPaused = new Office2007ProgressBarColorTable();
            this.ProgressBarItemError = new Office2007ProgressBarColorTable();
            this.Gallery = new Office2007GalleryColorTable();
            this.NavigationPane = new Office2007NavigationPaneColorTable();
            this.Slider = new Office2007SliderColorTable();
            this.RangeSlider = new Office2010RangeSliderColorTable();
            this.SuperTooltip = new Office2007SuperTooltipColorTable();
            this.ListViewEx = new Office2007ListViewColorTable();
            this.DataGridView = new Office2007DataGridViewColorTable();
            this.SideBar = new Office2007SideBarColorTable();
            this.WarningBox = new Office2007WarningBoxColorTable();
            this.CalendarView = new Office2007CalendarViewColorTable();
            this.SuperTab = new SuperTabColorTable();
            this.SuperTabItem = new SuperTabItemColorTable();
            this.SuperTabPanel = new SuperTabPanelColorTable();
            this.Backstage = new SuperTabColorTable();
            this.BackstageItem = new SuperTabItemColorTable();
            this.BackstagePanel = new SuperTabPanelColorTable();
            this.LabelItemColors = new Dictionary<string, LabelColors>();
            this.StepIndicator = new StepIndicatorColorTable();
            this.StepItem = new OfficeStepItemColorTable();
            this.ListBoxItem = new OfficeListBoxItemColorTable();
            this.RadialMenu = new RadialMenuColorTable();
            this.m_ColorFactory = colorFactory;
            this.InitializeBlueColorTable(this.m_ColorFactory);
        }

        public Office2007ColorTable(eOffice2007ColorScheme scheme)
        {
            this.m_ButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_MenuButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this._ApplicationButtonColors = new Office2007ButtonItemColorTableCollection();
            this._BackstageButtonColors = new Office2007ButtonItemColorTableCollection();
            this._NavigationPaneButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonTabItemColors = new Office2007RibbonTabItemColorTableCollection();
            this.m_RibbonTabGroupColors = new Office2007RibbonTabGroupColorTableCollection();
            this.m_StyleClasses = new Hashtable();
            this.m_ContextualTables = new Dictionary<string, object>();
            this.m_ColorFactory = new ColorFactory();
            this.RibbonBar = new Office2007RibbonBarColorTable();
            this.ItemGroup = new Office2007ItemGroupColorTable();
            this.Bar = new Office2007BarColorTable();
            this.RibbonControl = new Office2007RibbonColorTable();
            this.ColorItem = new Office2007ColorItemColorTable();
            this.Menu = new Office2007MenuColorTable();
            this.ComboBox = new Office2007ComboBoxColorTable();
            this.DialogLauncher = new Office2007DialogLauncherColorTable();
            this.LegacyColors = new ColorScheme(eDotNetBarStyle.Office2007);
            this.SystemButton = new Office2007SystemButtonColorTable();
            this.Form = new Office2007FormColorTable();
            this.QuickAccessToolbar = new Office2007QuickAccessToolbarColorTable();
            this.TabControl = new Office2007TabColorTable();
            this.KeyTips = new Office2007KeyTipsColorTable();
            this.CheckBoxItem = new Office2007CheckBoxColorTable();
            this.ScrollBar = new Office2007ScrollBarColorTable();
            this.AppScrollBar = new Office2007ScrollBarColorTable();
            this.ProgressBarItem = new Office2007ProgressBarColorTable();
            this.ProgressBarItemPaused = new Office2007ProgressBarColorTable();
            this.ProgressBarItemError = new Office2007ProgressBarColorTable();
            this.Gallery = new Office2007GalleryColorTable();
            this.NavigationPane = new Office2007NavigationPaneColorTable();
            this.Slider = new Office2007SliderColorTable();
            this.RangeSlider = new Office2010RangeSliderColorTable();
            this.SuperTooltip = new Office2007SuperTooltipColorTable();
            this.ListViewEx = new Office2007ListViewColorTable();
            this.DataGridView = new Office2007DataGridViewColorTable();
            this.SideBar = new Office2007SideBarColorTable();
            this.WarningBox = new Office2007WarningBoxColorTable();
            this.CalendarView = new Office2007CalendarViewColorTable();
            this.SuperTab = new SuperTabColorTable();
            this.SuperTabItem = new SuperTabItemColorTable();
            this.SuperTabPanel = new SuperTabPanelColorTable();
            this.Backstage = new SuperTabColorTable();
            this.BackstageItem = new SuperTabItemColorTable();
            this.BackstagePanel = new SuperTabPanelColorTable();
            this.LabelItemColors = new Dictionary<string, LabelColors>();
            this.StepIndicator = new StepIndicatorColorTable();
            this.StepItem = new OfficeStepItemColorTable();
            this.ListBoxItem = new OfficeListBoxItemColorTable();
            this.RadialMenu = new RadialMenuColorTable();
            if (scheme == eOffice2007ColorScheme.Black)
            {
                Office2007ColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.Silver)
            {
                Office2007SilverColorTableFactory.InitializeColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.VistaGlass)
            {
                Office2007VistaBlackColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else
            {
                this.InitializeBlueColorTable(this.m_ColorFactory);
            }
            this.m_ColorScheme = scheme;
        }

        public Office2007ColorTable(eOffice2007ColorScheme scheme, ColorFactory colorFactory)
        {
            this.m_ButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_MenuButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this._ApplicationButtonColors = new Office2007ButtonItemColorTableCollection();
            this._BackstageButtonColors = new Office2007ButtonItemColorTableCollection();
            this._NavigationPaneButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonTabItemColors = new Office2007RibbonTabItemColorTableCollection();
            this.m_RibbonTabGroupColors = new Office2007RibbonTabGroupColorTableCollection();
            this.m_StyleClasses = new Hashtable();
            this.m_ContextualTables = new Dictionary<string, object>();
            this.m_ColorFactory = new ColorFactory();
            this.RibbonBar = new Office2007RibbonBarColorTable();
            this.ItemGroup = new Office2007ItemGroupColorTable();
            this.Bar = new Office2007BarColorTable();
            this.RibbonControl = new Office2007RibbonColorTable();
            this.ColorItem = new Office2007ColorItemColorTable();
            this.Menu = new Office2007MenuColorTable();
            this.ComboBox = new Office2007ComboBoxColorTable();
            this.DialogLauncher = new Office2007DialogLauncherColorTable();
            this.LegacyColors = new ColorScheme(eDotNetBarStyle.Office2007);
            this.SystemButton = new Office2007SystemButtonColorTable();
            this.Form = new Office2007FormColorTable();
            this.QuickAccessToolbar = new Office2007QuickAccessToolbarColorTable();
            this.TabControl = new Office2007TabColorTable();
            this.KeyTips = new Office2007KeyTipsColorTable();
            this.CheckBoxItem = new Office2007CheckBoxColorTable();
            this.ScrollBar = new Office2007ScrollBarColorTable();
            this.AppScrollBar = new Office2007ScrollBarColorTable();
            this.ProgressBarItem = new Office2007ProgressBarColorTable();
            this.ProgressBarItemPaused = new Office2007ProgressBarColorTable();
            this.ProgressBarItemError = new Office2007ProgressBarColorTable();
            this.Gallery = new Office2007GalleryColorTable();
            this.NavigationPane = new Office2007NavigationPaneColorTable();
            this.Slider = new Office2007SliderColorTable();
            this.RangeSlider = new Office2010RangeSliderColorTable();
            this.SuperTooltip = new Office2007SuperTooltipColorTable();
            this.ListViewEx = new Office2007ListViewColorTable();
            this.DataGridView = new Office2007DataGridViewColorTable();
            this.SideBar = new Office2007SideBarColorTable();
            this.WarningBox = new Office2007WarningBoxColorTable();
            this.CalendarView = new Office2007CalendarViewColorTable();
            this.SuperTab = new SuperTabColorTable();
            this.SuperTabItem = new SuperTabItemColorTable();
            this.SuperTabPanel = new SuperTabPanelColorTable();
            this.Backstage = new SuperTabColorTable();
            this.BackstageItem = new SuperTabItemColorTable();
            this.BackstagePanel = new SuperTabPanelColorTable();
            this.LabelItemColors = new Dictionary<string, LabelColors>();
            this.StepIndicator = new StepIndicatorColorTable();
            this.StepItem = new OfficeStepItemColorTable();
            this.ListBoxItem = new OfficeListBoxItemColorTable();
            this.RadialMenu = new RadialMenuColorTable();
            this.m_ColorFactory = colorFactory;
            if (scheme == eOffice2007ColorScheme.Black)
            {
                Office2007ColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.Silver)
            {
                Office2007SilverColorTableFactory.InitializeColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.VistaGlass)
            {
                Office2007VistaBlackColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else
            {
                this.InitializeBlueColorTable(this.m_ColorFactory);
            }
            this.m_ColorScheme = scheme;
        }

        public Office2007ColorTable(eOffice2007ColorScheme scheme, Color baseSchemeColor)
        {
            this.m_ButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_MenuButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this._ApplicationButtonColors = new Office2007ButtonItemColorTableCollection();
            this._BackstageButtonColors = new Office2007ButtonItemColorTableCollection();
            this._NavigationPaneButtonItemColors = new Office2007ButtonItemColorTableCollection();
            this.m_RibbonTabItemColors = new Office2007RibbonTabItemColorTableCollection();
            this.m_RibbonTabGroupColors = new Office2007RibbonTabGroupColorTableCollection();
            this.m_StyleClasses = new Hashtable();
            this.m_ContextualTables = new Dictionary<string, object>();
            this.m_ColorFactory = new ColorFactory();
            this.RibbonBar = new Office2007RibbonBarColorTable();
            this.ItemGroup = new Office2007ItemGroupColorTable();
            this.Bar = new Office2007BarColorTable();
            this.RibbonControl = new Office2007RibbonColorTable();
            this.ColorItem = new Office2007ColorItemColorTable();
            this.Menu = new Office2007MenuColorTable();
            this.ComboBox = new Office2007ComboBoxColorTable();
            this.DialogLauncher = new Office2007DialogLauncherColorTable();
            this.LegacyColors = new ColorScheme(eDotNetBarStyle.Office2007);
            this.SystemButton = new Office2007SystemButtonColorTable();
            this.Form = new Office2007FormColorTable();
            this.QuickAccessToolbar = new Office2007QuickAccessToolbarColorTable();
            this.TabControl = new Office2007TabColorTable();
            this.KeyTips = new Office2007KeyTipsColorTable();
            this.CheckBoxItem = new Office2007CheckBoxColorTable();
            this.ScrollBar = new Office2007ScrollBarColorTable();
            this.AppScrollBar = new Office2007ScrollBarColorTable();
            this.ProgressBarItem = new Office2007ProgressBarColorTable();
            this.ProgressBarItemPaused = new Office2007ProgressBarColorTable();
            this.ProgressBarItemError = new Office2007ProgressBarColorTable();
            this.Gallery = new Office2007GalleryColorTable();
            this.NavigationPane = new Office2007NavigationPaneColorTable();
            this.Slider = new Office2007SliderColorTable();
            this.RangeSlider = new Office2010RangeSliderColorTable();
            this.SuperTooltip = new Office2007SuperTooltipColorTable();
            this.ListViewEx = new Office2007ListViewColorTable();
            this.DataGridView = new Office2007DataGridViewColorTable();
            this.SideBar = new Office2007SideBarColorTable();
            this.WarningBox = new Office2007WarningBoxColorTable();
            this.CalendarView = new Office2007CalendarViewColorTable();
            this.SuperTab = new SuperTabColorTable();
            this.SuperTabItem = new SuperTabItemColorTable();
            this.SuperTabPanel = new SuperTabPanelColorTable();
            this.Backstage = new SuperTabColorTable();
            this.BackstageItem = new SuperTabItemColorTable();
            this.BackstagePanel = new SuperTabPanelColorTable();
            this.LabelItemColors = new Dictionary<string, LabelColors>();
            this.StepIndicator = new StepIndicatorColorTable();
            this.StepItem = new OfficeStepItemColorTable();
            this.ListBoxItem = new OfficeListBoxItemColorTable();
            this.RadialMenu = new RadialMenuColorTable();
            this.m_ColorFactory = !baseSchemeColor.IsEmpty ? new ColorBlendFactory(baseSchemeColor) : ColorFactory.Empty;
            if (scheme == eOffice2007ColorScheme.Black)
            {
                Office2007ColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.Silver)
            {
                Office2007SilverColorTableFactory.InitializeColorTable(this, this.m_ColorFactory);
            }
            else if (scheme == eOffice2007ColorScheme.VistaGlass)
            {
                Office2007VistaBlackColorTableFactory.InitializeVistaBlackColorTable(this, this.m_ColorFactory);
            }
            else
            {
                this.InitializeBlueColorTable(this.m_ColorFactory);
            }
            this.m_ColorScheme = scheme;
        }

        public void Dispose()
        {
            if (this.RibbonControl.StartButtonDefault != null)
            {
                this.RibbonControl.StartButtonDefault.Dispose();
                this.RibbonControl.StartButtonDefault = null;
            }
            if (this.RibbonControl.StartButtonMouseOver != null)
            {
                this.RibbonControl.StartButtonMouseOver.Dispose();
                this.RibbonControl.StartButtonMouseOver = null;
            }
            if (this.RibbonControl.StartButtonPressed != null)
            {
                this.RibbonControl.StartButtonPressed.Dispose();
                this.RibbonControl.StartButtonPressed = null;
            }
        }

        public ElementStyle GetClass(string className) => 
            !this.m_StyleClasses.ContainsKey(className) ? null : ((ElementStyle) this.m_StyleClasses[className]);

        public static string GetContextualKey(Type colorTableType) => 
            colorTableType.Name;

        public static string GetContextualKey(Type colorTableType, string containerQualifier) => 
            colorTableType.Name + "+" + containerQualifier;

        public static string GetContextualKey(Type colorTableType, Type containerType) => 
            colorTableType.Name + "+" + containerType.FullName;

        internal static Office2007ButtonItemColorTable GetFallBackButtonItemColorTable()
        {
            if (FallBackButtonItemColorTable != null)
            {
                return FallBackButtonItemColorTable;
            }
            Office2007ButtonItemColorTable buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueOrange(ColorFactory.Empty);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            FallBackButtonItemColorTable = buttonItemBlueOrange;
            return buttonItemBlueOrange;
        }

        private void InitializeBlueColorTable(ColorFactory factory)
        {
            this.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonNormal.png");
            this.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonHot.png");
            this.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonPressed.png");
            this.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8db2e3), factory.GetColor(0x88a1c2));
            this.RibbonControl.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe7eff8), factory.GetColor(0xc0f9ff));
            this.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0xbfdbff), Color.Empty);
            this.RibbonControl.TabDividerBorder = factory.GetColor(0xaecaf0);
            this.RibbonControl.TabDividerBorderLight = factory.GetColor(0xd4e3f5);
            this.RibbonControl.CornerSize = 3;
            this.RibbonControl.PanelTopBackgroundHeight = 15f;
            this.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xdbe6f4), factory.GetColor(0xcfddef));
            this.RibbonControl.PanelBottomBackground = new LinearGradientColorTable(factory.GetColor(0xc9d9ed), factory.GetColor(0xe7f2ff));
            this.ItemGroup.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x99b6e0), factory.GetColor(0x7394bd));
            this.ItemGroup.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd5e3f1), factory.GetColor(0xe3edfb));
            this.ItemGroup.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc8dbee), factory.GetColor(0xc9ddf6));
            this.ItemGroup.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xbcd0e9), factory.GetColor(0xd0e1f7));
            this.ItemGroup.ItemGroupDividerDark = Color.FromArgb(0xc4, factory.GetColor(0xb8c8dc));
            this.ItemGroup.ItemGroupDividerLight = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            this.RibbonBar.Default = Office2007ColorTableFactory.GetRibbonBarBlue(factory);
            this.RibbonBar.MouseOver = Office2007ColorTableFactory.GetRibbonBarBlueMouseOver(factory);
            this.RibbonBar.Expanded = Office2007ColorTableFactory.GetRibbonBarBlueExpanded(factory);
            Office2007ButtonItemColorTable buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueOrangeWithBackground(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueBlue(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueBlueWithBackground(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagenta(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagentaWithBackground(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemOffice2007WithBackground(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            this.m_ButtonItemColors.Add(buttonItemBlueOrange);
            this.m_ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            Office2007RibbonTabItemColorTable ribbonTabItemBlueDefault = Office2007ColorTableFactory.GetRibbonTabItemBlueDefault(factory);
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Default);
            this.m_RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = Office2007ColorTableFactory.GetRibbonTabItemBlueMagenta(factory);
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            this.m_RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = Office2007ColorTableFactory.GetRibbonTabItemBlueGreen(factory);
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            this.m_RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = Office2007ColorTableFactory.GetRibbonTabItemBlueOrange(factory);
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            this.m_RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            Office2007RibbonTabGroupColorTable ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueDefault(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            this.m_RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueMagenta(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            this.m_RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueGreen(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            this.m_RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueOrange(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            this.m_RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            this.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            this.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            this.Bar.ToolbarBottomBorder = factory.GetColor(0xbad4f7);
            this.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            this.Bar.PopupToolbarBorder = factory.GetColor(0x868686);
            this.Bar.StatusBarTopBorder = factory.GetColor(0x567db0);
            this.Bar.StatusBarTopBorderLight = factory.GetColor(Color.FromArgb(0x94, Color.White));
            this.Bar.StatusBarAltBackground.Clear();
            this.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xc5dcf8), 0f));
            this.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xa9caf7), 0.4f));
            this.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x90b6ea), 0.4f));
            this.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x7495c2), 1f));
            this.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            this.Menu.Border = new LinearGradientColorTable(factory.GetColor(0x868686), Color.Empty);
            this.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xe9eeee), Color.Empty);
            this.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xc5c5c5), Color.Empty);
            this.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xf5f5f5), Color.Empty);
            this.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            this.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xd7, 0xe5, 0xf7), 0f), new BackgroundColorBlend(Color.FromArgb(0xda, 0xe7, 0xf7), 4f), new BackgroundColorBlend(Color.FromArgb(0xcf, 0xdf, 0xf3), 4f), new BackgroundColorBlend(Color.FromArgb(0xbd, 0xd3, 0xef), 1f) };
            this.Menu.FileBackgroundBlend.AddRange(items);
            this.Menu.FileContainerBorder = Color.White;
            this.Menu.FileContainerBorderLight = Color.FromArgb(0x9b, 0xaf, 0xca);
            this.Menu.FileColumnOneBackground = factory.GetColor(0xfafafa);
            this.Menu.FileColumnOneBorder = factory.GetColor(0xc5c5c5);
            this.Menu.FileColumnTwoBackground = factory.GetColor(0xe9eaee);
            this.Menu.FileBottomContainerBackgroundBlend.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xbd, 0xd3, 0xef), 0f), new BackgroundColorBlend(Color.FromArgb(190, 0xd4, 240), 0.4f), new BackgroundColorBlend(Color.FromArgb(0xb0, 0xc9, 0xea), 0.4f), new BackgroundColorBlend(Color.FromArgb(0xcf, 0xe0, 0xf5), 1f) };
            this.Menu.FileBottomContainerBackgroundBlend.AddRange(blendArray2);
            this.ComboBox.Default.Background = factory.GetColor(0xeaf2fb);
            this.ComboBox.Default.Border = factory.GetColor(0xabc1de);
            this.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            this.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            this.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            this.ComboBox.Default.ExpandText = factory.GetColor(0x15428b);
            this.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            int color = 0xb3c7e1;
            this.ComboBox.DefaultStandalone.Border = factory.GetColor(color);
            this.ComboBox.DefaultStandalone.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe4f0fe), factory.GetColor(0xcfdff3), 90);
            this.ComboBox.DefaultStandalone.ExpandBorderInner = new LinearGradientColorTable();
            this.ComboBox.DefaultStandalone.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xafc4df), Color.Empty, 90);
            this.ComboBox.DefaultStandalone.ExpandText = factory.GetColor(0x15428b);
            this.ComboBox.MouseOver.Background = factory.GetColor(0xffffff);
            this.ComboBox.MouseOver.Border = factory.GetColor(color);
            this.ComboBox.MouseOver.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xfffce2), factory.GetColor(0xffe7a5), 90);
            this.ComboBox.MouseOver.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xfffcf3), 90);
            this.ComboBox.MouseOver.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xdbce99), Color.Empty, 90);
            this.ComboBox.MouseOver.ExpandText = factory.GetColor(0x15428b);
            this.ComboBox.DroppedDown.Background = factory.GetColor(0xffffff);
            this.ComboBox.DroppedDown.Border = factory.GetColor(color);
            this.ComboBox.DroppedDown.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xeae0bf), factory.GetColor(0xffd456), 90);
            this.ComboBox.DroppedDown.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xf1ebd5), factory.GetColor(0xffe694), 90);
            this.ComboBox.DroppedDown.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x9a8f63), Color.Empty, 90);
            this.ComboBox.DroppedDown.ExpandText = factory.GetColor(0x15428b);
            this.DialogLauncher.Default.DialogLauncher = factory.GetColor(0x668eaf);
            this.DialogLauncher.Default.DialogLauncherShade = factory.GetColor(0xffffff);
            this.DialogLauncher.MouseOver.DialogLauncher = factory.GetColor(0x668eaf);
            this.DialogLauncher.MouseOver.DialogLauncherShade = Color.FromArgb(0xc0, factory.GetColor(0xffffff));
            this.DialogLauncher.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffcdf), factory.GetColor(0xffefa7));
            this.DialogLauncher.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd975), factory.GetColor(0xffe398));
            this.DialogLauncher.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xfffbf2));
            this.DialogLauncher.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xdbce99), Color.Empty);
            this.DialogLauncher.Pressed.DialogLauncher = factory.GetColor(0x668eaf);
            this.DialogLauncher.Pressed.DialogLauncherShade = Color.FromArgb(0xc0, factory.GetColor(0xffffff));
            this.DialogLauncher.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe8debd), factory.GetColor(0xeac68d));
            this.DialogLauncher.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffa738), factory.GetColor(0xffcc4e));
            this.DialogLauncher.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf0ead4), factory.GetColor(0xffe391));
            this.DialogLauncher.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9a8f63), factory.GetColor(0xb0a472));
            this.SystemButton.Default = new Office2007SystemButtonStateColorTable();
            this.SystemButton.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            this.SystemButton.Default.LightShade = factory.GetColor(0xf8f9fa);
            this.SystemButton.Default.DarkShade = factory.GetColor(0x656565);
            this.SystemButton.MouseOver = new Office2007SystemButtonStateColorTable();
            this.SystemButton.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            this.SystemButton.MouseOver.LightShade = factory.GetColor(0xf8f9fa);
            this.SystemButton.MouseOver.DarkShade = factory.GetColor(0x656565);
            this.SystemButton.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf5f8fe), factory.GetColor(0xeaf2ff));
            this.SystemButton.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2e4fe), factory.GetColor(0xd1e2fb));
            this.SystemButton.MouseOver.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xfbfcff), Color.Transparent);
            this.SystemButton.MouseOver.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xfbfcff), Color.Transparent);
            this.SystemButton.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1d4ee), factory.GetColor(0xaac4e9));
            this.SystemButton.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfefeff), factory.GetColor(0xe6f4fe));
            this.SystemButton.Pressed = new Office2007SystemButtonStateColorTable();
            this.SystemButton.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            this.SystemButton.Pressed.LightShade = factory.GetColor(0xf8f9fa);
            this.SystemButton.Pressed.DarkShade = factory.GetColor(0x656565);
            this.SystemButton.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xbad5f8), factory.GetColor(0x9ec2ed));
            this.SystemButton.Pressed.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xb8cee9), Color.Transparent);
            this.SystemButton.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x84b2e9), factory.GetColor(0xafd6f7));
            this.SystemButton.Pressed.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xc6eafd), Color.Transparent);
            this.SystemButton.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa1bfe5), factory.GetColor(0xb2cae7));
            this.SystemButton.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd3e6ff), factory.GetColor(0xdce9fb));
            Color[] borderColors = new Color[] { factory.GetColor(0x3b5a82), factory.GetColor(0xb1c6e1), factory.GetColor(0xc2d9f7), factory.GetColor(0xbfdbff), factory.GetColor(0xbfdbff) };
            this.Form.Active.BorderColors = borderColors;
            this.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0xc0c6ce), factory.GetColor(0xccd6e2), factory.GetColor(0xd4deec), factory.GetColor(0xbfdbff), factory.GetColor(0xbfdbff) };
            this.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xe4ebf6), factory.GetColor(0xdae9fd));
            this.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xcadef7), factory.GetColor(0xe4effd));
            this.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0xdcf4fe), factory.GetColor(0xb0cff7) };
            this.Form.Active.CaptionText = factory.GetColor(0x3e6aaa);
            this.Form.Active.CaptionTextExtra = factory.GetColor(0x697079);
            this.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xe3e7ec), factory.GetColor(0xdee5ed));
            this.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xd8e1ec), factory.GetColor(0xe3e8ef));
            this.Form.Inactive.CaptionText = factory.GetColor(0xa0a0a0);
            this.Form.Inactive.CaptionTextExtra = factory.GetColor(0xa0a0a0);
            this.Form.BackColor = factory.GetColor(0xc2d9f7);
            this.Form.TextColor = factory.GetColor(0x15428b);
            this.QuickAccessToolbar.Active.TopBackground = new LinearGradientColorTable(factory.GetColor(0xdee7f4), factory.GetColor(0xe6eef9));
            this.QuickAccessToolbar.Active.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xdbe7f7), factory.GetColor(0xc9d9ee));
            this.QuickAccessToolbar.Active.OutterBorderColor = factory.GetColor(0xf6f9fc);
            this.QuickAccessToolbar.Active.MiddleBorderColor = factory.GetColor(0x9ab3d5);
            this.QuickAccessToolbar.Active.InnerBorderColor = Color.Empty;
            this.QuickAccessToolbar.Inactive.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe6ecf3), factory.GetColor(0xced8e6));
            this.QuickAccessToolbar.Inactive.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xced8e6), factory.GetColor(0xc8d3e3));
            this.QuickAccessToolbar.Inactive.OutterBorderColor = factory.GetColor(0xf6f9fc);
            this.QuickAccessToolbar.Inactive.MiddleBorderColor = factory.GetColor(0x9ab3d5);
            this.QuickAccessToolbar.Inactive.InnerBorderColor = Color.Empty;
            this.QuickAccessToolbar.Standalone.TopBackground = new LinearGradientColorTable();
            this.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb2cded), factory.GetColor(0xaac5ea));
            this.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0x7ea1cd);
            this.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            this.QuickAccessToolbar.Standalone.InnerBorderColor = factory.GetColor(0xdce8f7);
            this.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xdde7ee);
            this.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0x156e);
            this.QuickAccessToolbar.Active.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            this.QuickAccessToolbar.Inactive.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            this.TabControl.Default = new Office2007TabItemStateColorTable();
            this.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            this.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            this.TabControl.Default.InnerBorder = factory.GetColor(0xf3f7fd);
            this.TabControl.Default.OuterBorder = factory.GetColor(0x92a5c7);
            this.TabControl.Default.Text = factory.GetColor(0x154a93);
            this.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            this.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffdeb), factory.GetColor(0xffeca8));
            this.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffda59), factory.GetColor(0xffe68d));
            this.TabControl.MouseOver.InnerBorder = factory.GetColor(0xfffffb);
            this.TabControl.MouseOver.OuterBorder = factory.GetColor(0xb69d73);
            this.TabControl.MouseOver.Text = factory.GetColor(0x154a93);
            this.TabControl.Selected = new Office2007TabItemStateColorTable();
            this.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(Color.White), factory.GetColor(0xfdfdfe));
            this.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfdfdfe), factory.GetColor(0xfdfdfe));
            this.TabControl.Selected.InnerBorder = factory.GetColor(Color.White);
            this.TabControl.Selected.OuterBorder = factory.GetColor(0x92a5c7);
            this.TabControl.Selected.Text = factory.GetColor(0x154a93);
            this.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0xe3efff), factory.GetColor(0xb0d2ff));
            this.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xfdfdfe), factory.GetColor(0x9dbce3));
            this.TabControl.TabPanelBorder = factory.GetColor(0x92a5c7);
            Office2007CheckBoxColorTable checkBoxItem = this.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0xabc1de);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xa2acb9)), Color.FromArgb(0xa4, factory.GetColor(0xf6f6f6)));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xa2acb9);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0x15428b);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xdeeafa), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0x5577a3);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xfad57a)), Color.FromArgb(0x80, factory.GetColor(0xfef8e7)));
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xfad57a);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0x15428b);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xc1d8f5), Color.Empty);
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0x5577a3);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xf28926)), Color.FromArgb(0xa4, factory.GetColor(0xfff4d5)));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0xf28926);
            checkBoxItem.Pressed.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.Pressed.Text = factory.GetColor(0x15428b);
            checkBoxItem.Disabled.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            checkBoxItem.Disabled.CheckBorder = factory.GetColor(0xaeb1b5);
            checkBoxItem.Disabled.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xe0e2e5)), Color.FromArgb(0xa4, factory.GetColor(0xfbfbfb)));
            checkBoxItem.Disabled.CheckInnerBorder = factory.GetColor(0xe0e2e5);
            checkBoxItem.Disabled.CheckSign = new LinearGradientColorTable(factory.GetColor(0x8d8d8d), Color.Empty);
            checkBoxItem.Disabled.Text = factory.GetColor(0x8d8d8d);
            Office2007ColorTableFactory.InitializeScrollBarColorTable(this, factory);
            Office2007ColorTableFactory.InitializeAppBlueScrollBarColorTable(this, factory);
            Office2007ProgressBarColorTable progressBarItem = this.ProgressBarItem;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0x69922a, 0xe7f2d4, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xeeffd7)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0x8db254)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0x69922b)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray3);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = this.ProgressBarItemPaused;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0xaea700, 0xfffdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xfffba3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd2ca00)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfef400)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray4);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = this.ProgressBarItemError;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0xd20000, 0xffcdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xff8f8f)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd20000)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfe0000)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray5);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            Office2007GalleryColorTable gallery = this.Gallery;
            gallery.GroupLabelBackground = factory.GetColor(0xdde7ee);
            gallery.GroupLabelText = factory.GetColor(0x156e);
            gallery.GroupLabelBorder = factory.GetColor(0xc5c5c5);
            this.LegacyColors.BarBackground = factory.GetColor(0xe3efff);
            this.LegacyColors.BarBackground2 = factory.GetColor(0xa9cefe);
            this.LegacyColors.BarStripeColor = factory.GetColor(0x6f9dd9);
            this.LegacyColors.BarCaptionBackground = factory.GetColor(0x6593cf);
            this.LegacyColors.BarCaptionBackground2 = factory.GetColor(0x3764a0);
            this.LegacyColors.BarCaptionInactiveBackground = factory.GetColor(0xe3efff);
            this.LegacyColors.BarCaptionInactiveBackground2 = factory.GetColor(0xafd2ff);
            this.LegacyColors.BarCaptionInactiveText = factory.GetColor(0x83772);
            this.LegacyColors.BarCaptionText = factory.GetColor(0xffffff);
            this.LegacyColors.BarFloatingBorder = factory.GetColor(0x3764a0);
            this.LegacyColors.BarPopupBackground = factory.GetColor(0xf6f6f6);
            this.LegacyColors.BarPopupBorder = factory.GetColor(0x6593cf);
            this.LegacyColors.ItemBackground = Color.Empty;
            this.LegacyColors.ItemBackground2 = Color.Empty;
            this.LegacyColors.ItemCheckedBackground = factory.GetColor(0xfcd578);
            this.LegacyColors.ItemCheckedBackground2 = factory.GetColor(0xfbc84f);
            this.LegacyColors.ItemCheckedBorder = factory.GetColor(0xbb5503);
            this.LegacyColors.ItemCheckedText = factory.GetColor(0);
            this.LegacyColors.ItemDisabledBackground = Color.Empty;
            this.LegacyColors.ItemDisabledText = factory.GetColor(0x8d8d8d);
            this.LegacyColors.ItemExpandedShadow = Color.Empty;
            this.LegacyColors.ItemExpandedBackground = factory.GetColor(0xe3effe);
            this.LegacyColors.ItemExpandedBackground2 = factory.GetColor(0x99bff0);
            this.LegacyColors.ItemExpandedText = factory.GetColor(0);
            this.LegacyColors.ItemHotBackground = factory.GetColor(0xfff5cc);
            this.LegacyColors.ItemHotBackground2 = factory.GetColor(0xffdb75);
            this.LegacyColors.ItemHotBorder = factory.GetColor(0xffbd69);
            this.LegacyColors.ItemHotText = factory.GetColor(0);
            this.LegacyColors.ItemPressedBackground = factory.GetColor(0xfc973d);
            this.LegacyColors.ItemPressedBackground2 = factory.GetColor(0xffb85e);
            this.LegacyColors.ItemPressedBorder = factory.GetColor(0xfb8c3c);
            this.LegacyColors.ItemPressedText = factory.GetColor(0);
            this.LegacyColors.ItemSeparator = Color.FromArgb(80, factory.GetColor(0x9ac6ff));
            this.LegacyColors.ItemSeparatorShade = Color.FromArgb(250, factory.GetColor(0xffffff));
            this.LegacyColors.ItemText = factory.GetColor(0);
            this.LegacyColors.MenuBackground = factory.GetColor(0xf6f6f6);
            this.LegacyColors.MenuBackground2 = Color.Empty;
            this.LegacyColors.MenuBarBackground = factory.GetColor(0xbfdbff);
            this.LegacyColors.MenuBorder = factory.GetColor(0x6593cf);
            this.LegacyColors.ItemExpandedBorder = this.LegacyColors.MenuBorder;
            this.LegacyColors.MenuSide = factory.GetColor(0xe9eeee);
            this.LegacyColors.MenuSide2 = Color.Empty;
            this.LegacyColors.MenuUnusedBackground = this.LegacyColors.MenuBackground;
            this.LegacyColors.MenuUnusedSide = factory.GetColor(0xdadada);
            this.LegacyColors.MenuUnusedSide2 = Color.Empty;
            this.LegacyColors.ItemDesignTimeBorder = Color.Black;
            this.LegacyColors.BarDockedBorder = factory.GetColor(0x6f9dd9);
            this.LegacyColors.DockSiteBackColor = factory.GetColor(0xbfdbff);
            this.LegacyColors.DockSiteBackColor2 = Color.Empty;
            this.LegacyColors.CustomizeBackground = factory.GetColor(0xd7e8ff);
            this.LegacyColors.CustomizeBackground2 = factory.GetColor(0x6f9dd9);
            this.LegacyColors.CustomizeText = factory.GetColor(0);
            this.LegacyColors.PanelBackground = factory.GetColor(0xe3efff);
            this.LegacyColors.PanelBackground2 = factory.GetColor(0xafd2ff);
            this.LegacyColors.PanelText = factory.GetColor(0x83772);
            this.LegacyColors.PanelBorder = factory.GetColor(0x6593cf);
            this.LegacyColors.ExplorerBarBackground = factory.GetColor(0xc4c8d4);
            this.LegacyColors.ExplorerBarBackground2 = factory.GetColor(0xb1b3c8);
            this.NavigationPane.ButtonBackground = new GradientColorTable();
            this.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe3efff), 0f));
            this.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc4ddff), 0.4f));
            this.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xadd1ff), 0.4f));
            this.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc0dbff), 1f));
            this.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xc9d9ef));
            this.SuperTooltip.TextColor = factory.GetColor(0x4c4c4c);
            Office2007SliderColorTable slider = this.Slider;
            slider.Default.LabelColor = factory.GetColor(0xa207d);
            slider.Default.SliderLabelColor = factory.GetColor(0x1e395b);
            slider.Default.PartBackground = new GradientColorTable();
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf1f6fc), 0.15f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xaec9ee), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x6a98d0), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf1f6fc), 1f));
            slider.Default.PartBorderColor = factory.GetColor(0x2f578d);
            slider.Default.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.Default.PartForeColor = factory.GetColor(0x566375);
            slider.Default.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.Default.TrackLineColor = factory.GetColor(0x7496c2);
            slider.Default.TrackLineLightColor = factory.GetColor(0xdee2ec);
            slider.MouseOver.LabelColor = factory.GetColor(0x92061);
            slider.MouseOver.SliderLabelColor = factory.GetColor(0x1e395b);
            slider.MouseOver.PartBackground = new GradientColorTable();
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffdf5), 0.2f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffdf83), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdda70d), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 0.85f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 1f));
            slider.MouseOver.PartBorderColor = factory.GetColor(0x2f578d);
            slider.MouseOver.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.MouseOver.PartForeColor = factory.GetColor(0x67624a);
            slider.MouseOver.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.MouseOver.TrackLineColor = factory.GetColor(0x7496c2);
            slider.MouseOver.TrackLineLightColor = factory.GetColor(0xdee2ec);
            slider.Pressed.LabelColor = factory.GetColor(0x92061);
            slider.Pressed.SliderLabelColor = factory.GetColor(0x1e395b);
            slider.Pressed.PartBackground = new GradientColorTable();
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdb7518), 0f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf7902f), 0.2f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9c18b), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xed7400), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffc188), 0.85f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf2d2b5), 1f));
            slider.Pressed.PartBorderColor = factory.GetColor(0x2f578d);
            slider.Pressed.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.Pressed.PartForeColor = factory.GetColor(0x67513e);
            slider.Pressed.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.Pressed.TrackLineColor = factory.GetColor(0x7496c2);
            slider.Pressed.TrackLineLightColor = factory.GetColor(0xdee2ec);
            ColorBlendFactory factory2 = new ColorBlendFactory(ColorScheme.GetColor(0xcfcfcf));
            slider.Disabled.LabelColor = factory.GetColor(0x8d8d8d);
            slider.Disabled.SliderLabelColor = factory.GetColor(0x8d8d8d);
            slider.Disabled.PartBackground = new GradientColorTable();
            foreach (BackgroundColorBlend blend in slider.Default.PartBackground.Colors)
            {
                slider.Disabled.PartBackground.Colors.Add(new BackgroundColorBlend(factory2.GetColor(blend.Color), blend.Position));
            }
            slider.Disabled.PartBorderColor = factory2.GetColor(slider.Default.PartBorderColor);
            slider.Disabled.PartBorderLightColor = factory2.GetColor(slider.Default.PartBorderLightColor);
            slider.Disabled.PartForeColor = factory2.GetColor(slider.Default.PartForeColor);
            slider.Disabled.PartForeLightColor = factory2.GetColor(slider.Default.PartForeLightColor);
            slider.Disabled.TrackLineColor = factory2.GetColor(slider.Default.TrackLineColor);
            slider.Disabled.TrackLineLightColor = factory2.GetColor(slider.Default.TrackLineLightColor);
            InitRangeSlider(this, factory);
            this.ListViewEx.Border = factory.GetColor(color);
            this.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xc4ddff));
            this.ListViewEx.ColumnSeparator = factory.GetColor(0x9ac6ff);
            this.ListViewEx.ColumnForeColor = factory.GetColor(0x15428b);
            this.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xa7cdf0), Color.Empty);
            this.ListViewEx.SelectionBorder = factory.GetColor(0xe3efff);
            this.DataGridView.ColumnHeaderNormalBorder = factory.GetColor(0x9eb6ce);
            this.DataGridView.ColumnHeaderNormalBackground = new LinearGradientColorTable(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), 90);
            this.DataGridView.ColumnHeaderSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf9d99f), factory.GetColor(0xf1c15f), 90);
            this.DataGridView.ColumnHeaderSelectedBorder = factory.GetColor(0xf29536);
            this.DataGridView.ColumnHeaderSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d), factory.GetColor(0xf2923a), 90);
            this.DataGridView.ColumnHeaderSelectedMouseOverBorder = factory.GetColor(0xf29536);
            this.DataGridView.ColumnHeaderMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xdfe2e4), factory.GetColor(0xbcc5d2), 90);
            this.DataGridView.ColumnHeaderMouseOverBorder = factory.GetColor(0x879fb7);
            this.DataGridView.ColumnHeaderPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbcc5d2), factory.GetColor(0xdfe2e4), 90);
            this.DataGridView.ColumnHeaderPressedBorder = factory.GetColor(0xffffff);
            this.DataGridView.RowNormalBackground = new LinearGradientColorTable(factory.GetColor(0xe4ecf7));
            this.DataGridView.RowNormalBorder = factory.GetColor(0x9eb6ce);
            this.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d));
            this.DataGridView.RowSelectedBorder = factory.GetColor(0xf29536);
            this.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            this.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xf29536);
            this.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            this.DataGridView.RowMouseOverBorder = factory.GetColor(0xf29536);
            this.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbbc4d1));
            this.DataGridView.RowPressedBorder = factory.GetColor(0xffffff);
            this.DataGridView.GridColor = factory.GetColor(0xd0d7e5);
            this.DataGridView.SelectorBackground = new LinearGradientColorTable(factory.GetColor(0xa9c4e9));
            this.DataGridView.SelectorBorder = factory.GetColor(0x9eb6ce);
            this.DataGridView.SelectorBorderDark = factory.GetColor(0xb0cff7);
            this.DataGridView.SelectorBorderLight = factory.GetColor(0xd5e4f2);
            this.DataGridView.SelectorSign = new LinearGradientColorTable(factory.GetColor(0xf9fafb), factory.GetColor(0xd7dae2));
            this.DataGridView.SelectorMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0x8ba0b5));
            this.DataGridView.SelectorMouseOverBorder = factory.GetColor(0x9eb6ce);
            this.DataGridView.SelectorMouseOverBorderDark = factory.GetColor(0xb0cff7);
            this.DataGridView.SelectorMouseOverBorderLight = factory.GetColor(0xd5e4f2);
            this.DataGridView.SelectorMouseOverSign = new LinearGradientColorTable(factory.GetColor(0xf9fafb), factory.GetColor(0xd7dae2));
            this.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            this.SideBar.Border = factory.GetColor(0x6593cf);
            this.SideBar.SideBarPanelItemText = factory.GetColor(0x15428b);
            this.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            this.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe3efff), 0f));
            this.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc4ddff), 0.4f));
            this.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xadd1ff), 0.4f));
            this.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc0dbff), 1f));
            this.SideBar.SideBarPanelItemExpanded = new GradientColorTable();
            this.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfbdbb5), 0f));
            this.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfec778), 0.4f));
            this.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfeb456), 0.4f));
            this.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfdeb9f), 1f));
            this.SideBar.SideBarPanelItemMouseOver = new GradientColorTable();
            this.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffcd9), 0f));
            this.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffe78d), 0.4f));
            this.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffd748), 0.4f));
            this.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffe793), 1f));
            this.SideBar.SideBarPanelItemPressed = new GradientColorTable();
            this.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8b869), 0f));
            this.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfda361), 0.4f));
            this.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfb8a3c), 0.4f));
            this.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfebb60), 1f));
            this.AdvTree = new TreeColorTable();
            ColorTableInitializer.InitOffice2007Blue(this.AdvTree, factory);
            this.CrumbBarItemView = new CrumbBarItemViewColorTable();
            CrumbBarItemViewStateColorTable table8 = new CrumbBarItemViewStateColorTable();
            this.CrumbBarItemView.Default = table8;
            table8.Foreground = factory.GetColor(0x15428b);
            table8 = new CrumbBarItemViewStateColorTable();
            this.CrumbBarItemView.MouseOver = table8;
            table8.Foreground = factory.GetColor(0x15428b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFCD9"), 0f), new BackgroundColorBlend(factory.GetColor("FFE78D"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFD748"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFE793"), 1f) };
            table8.Background.AddRange(blendArray6);
            table8.Border = factory.GetColor("FFB8A98E");
            table8.BorderLight = factory.GetColor("90FFFFFF");
            table8 = new CrumbBarItemViewStateColorTable();
            this.CrumbBarItemView.MouseOverInactive = table8;
            table8.Foreground = factory.GetColor(0x15428b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFDEC"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFF4CA"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFEBA6"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFF2C5"), 1f) };
            table8.Background.AddRange(blendArray7);
            table8.Border = factory.GetColor("FF8E8F8F");
            table8.BorderLight = factory.GetColor("90FFFFFF");
            table8 = new CrumbBarItemViewStateColorTable();
            this.CrumbBarItemView.Pressed = table8;
            table8.Foreground = factory.GetColor(0x15428b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray8 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFC59B61"), 0f), new BackgroundColorBlend(factory.GetColor("FFEEB469"), 0.1f), new BackgroundColorBlend(factory.GetColor("FFFCA060"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFB8E3D"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFEBB60"), 1f) };
            table8.Background.AddRange(blendArray8);
            table8.Border = factory.GetColor("FF8B7654");
            table8.BorderLight = factory.GetColor("408B7654");
            this.WarningBox.BackColor = factory.GetColor(Color.FromArgb(0xff, 0xc4, 0xdb, 0xf9));
            this.WarningBox.WarningBorderColor = factory.GetColor(Color.FromArgb(0xff, 0xa2, 0xbc, 0xd5));
            this.WarningBox.WarningBackColor1 = factory.GetColor(Color.FromArgb(0xff, 0xff, 0xff, 0xff));
            this.WarningBox.WarningBackColor2 = factory.GetColor(Color.FromArgb(0xff, 0xe5, 0xf4, 0xfe));
            ColorDef[] defArray = new ColorDef[] { new ColorDef(factory.GetColor(0x5d8cc9)), new ColorDef(factory.GetColor(0)) };
            Color[] colors = new Color[] { factory.GetColor(0xe4ecf6), factory.GetColor(0xd6e2f1), factory.GetColor(0xc2d4eb), factory.GetColor(0xd0deef) };
            float[] cPositions = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray[2] = new ColorDef(colors, cPositions, 90f);
            defArray[3] = new ColorDef(factory.GetColor(0x8daed9));
            defArray[4] = new ColorDef(factory.GetColor(0xffffff));
            defArray[5] = new ColorDef(factory.GetColor(0x8daed9));
            defArray[6] = new ColorDef(factory.GetColor(0xe6edf7));
            defArray[7] = new ColorDef(factory.GetColor(0xa5bfe1));
            defArray[8] = new ColorDef(factory.GetColor(0xd5e1f1));
            defArray[9] = new ColorDef(factory.GetColor(0x294c7a));
            defArray[10] = new ColorDef(factory.GetColor(0x5d8cc9));
            Color[] colorArray5 = new Color[] { factory.GetColor(0xbbcfe9), factory.GetColor(0x8daed9) };
            float[] numArray = new float[2];
            numArray[1] = 1f;
            defArray[11] = new ColorDef(colorArray5, numArray, 90f);
            defArray[12] = new ColorDef(factory.GetColor(0));
            defArray[13] = new ColorDef(factory.GetColor(0x8daed9));
            defArray[14] = new ColorDef(factory.GetColor(0));
            defArray[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray[0x10] = new ColorDef(factory.GetColor(0xf5f5f5));
            defArray[0x11] = new ColorDef(factory.GetColor(0xeb8900));
            defArray[0x12] = new ColorDef(factory.GetColor(0));
            Color[] colorArray6 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray2 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[0x13] = new ColorDef(colorArray6, singleArray2, 90f);
            Color[] colorArray7 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray3 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[20] = new ColorDef(colorArray7, singleArray3, 90f);
            defArray[0x15] = new ColorDef(factory.GetColor(0xeb8900));
            this.CalendarView.WeekDayViewColors = defArray;
            ColorDef[] defArray2 = new ColorDef[] { new ColorDef(factory.GetColor(0xe3efff)), new ColorDef(factory.GetColor(0x6593cf)), new ColorDef(factory.GetColor(0x6593cf)), new ColorDef(factory.GetColor(0x6593cf)) };
            Color[] colorArray8 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray4 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray2[4] = new ColorDef(colorArray8, singleArray4, 90f);
            defArray2[5] = new ColorDef(factory.GetColor(0xeb8900));
            this.CalendarView.TimeRulerColors = defArray2;
            ColorDef[] defArray3 = new ColorDef[] { new ColorDef(factory.GetColor(0x8daed9)) };
            Color[] colorArray9 = new Color[] { factory.GetColor(0xe1e9f4), factory.GetColor(0xd6e2f1), factory.GetColor(0xc2d4eb), factory.GetColor(0xd0deef) };
            float[] singleArray5 = new float[] { 0f, 0.6f, 0.6f, 1f };
            defArray3[1] = new ColorDef(colorArray9, singleArray5);
            defArray3[2] = new ColorDef(factory.GetColor(0));
            defArray3[3] = new ColorDef(factory.GetColor(0x5d8cc9));
            Color[] colorArray10 = new Color[] { factory.GetColor(0xe1e9f4), factory.GetColor(0xd6e2f1), factory.GetColor(0xc2d4eb), factory.GetColor(0xd0deef) };
            float[] singleArray6 = new float[] { 0f, 0.6f, 0.6f, 1f };
            defArray3[4] = new ColorDef(colorArray10, singleArray6, 0f);
            defArray3[5] = new ColorDef(factory.GetColor(0));
            defArray3[6] = new ColorDef(factory.GetColor(0x5d8cc9));
            Color[] colorArray11 = new Color[] { factory.GetColor(0xe1e9f4), factory.GetColor(0xd6e2f1), factory.GetColor(0xc2d4eb), factory.GetColor(0xd0deef) };
            float[] singleArray7 = new float[] { 0f, 0.6f, 0.6f, 1f };
            defArray3[7] = new ColorDef(colorArray11, singleArray7);
            defArray3[8] = new ColorDef(factory.GetColor(0));
            defArray3[9] = new ColorDef(factory.GetColor(0x8daed9));
            defArray3[10] = new ColorDef(factory.GetColor(0xe6edf7));
            defArray3[11] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[12] = new ColorDef(factory.GetColor(0xa5bfe1));
            defArray3[13] = new ColorDef(factory.GetColor(0x5d8cc9));
            Color[] colorArray12 = new Color[] { factory.GetColor(0xbbcfe9), factory.GetColor(0x8daed9) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            defArray3[14] = new ColorDef(colorArray12, numArray2, 90f);
            defArray3[15] = new ColorDef(factory.GetColor(0));
            defArray3[0x10] = new ColorDef(factory.GetColor(0x8daed9));
            defArray3[0x11] = new ColorDef(factory.GetColor(0));
            defArray3[0x12] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[0x13] = new ColorDef(factory.GetColor(0xeb8900));
            defArray3[20] = new ColorDef(factory.GetColor(0));
            Color[] colorArray13 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray8 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray3[0x15] = new ColorDef(colorArray13, singleArray8, 90f);
            defArray3[0x16] = new ColorDef(factory.GetColor(0));
            defArray3[0x17] = new ColorDef(factory.GetColor(0xffffff));
            this.CalendarView.MonthViewColors = defArray3;
            ColorDef[] defArray4 = new ColorDef[] { new ColorDef(factory.GetColor(0x4b71a2)) };
            Color[] colorArray14 = new Color[] { factory.GetColor(0xfdfeff), factory.GetColor(0xc1d3ea) };
            float[] numArray3 = new float[2];
            numArray3[1] = 1f;
            defArray4[1] = new ColorDef(colorArray14, numArray3, 90f);
            defArray4[2] = new ColorDef(factory.GetColor(0x28518e));
            Color[] colorArray15 = new Color[] { factory.GetColor(0xb1c5ec), factory.GetColor(0x759dda) };
            float[] numArray4 = new float[2];
            numArray4[1] = 1f;
            defArray4[3] = new ColorDef(colorArray15, numArray4, 90f);
            defArray4[4] = new ColorDef(factory.GetColor(0x2c6524));
            Color[] colorArray16 = new Color[] { factory.GetColor(0xc2e8bc), factory.GetColor(0x84d17b) };
            float[] numArray5 = new float[2];
            numArray5[1] = 1f;
            defArray4[5] = new ColorDef(colorArray16, numArray5, 90f);
            defArray4[6] = new ColorDef(factory.GetColor(0x8b3e0a));
            Color[] colorArray17 = new Color[] { factory.GetColor(0xf9c7a0), factory.GetColor(0xf49758) };
            float[] numArray6 = new float[2];
            numArray6[1] = 1f;
            defArray4[7] = new ColorDef(colorArray17, numArray6, 90f);
            defArray4[8] = new ColorDef(factory.GetColor(0x3e2771));
            Color[] colorArray18 = new Color[] { factory.GetColor(0xc5b5e6), factory.GetColor(0x957bd2) };
            float[] numArray7 = new float[2];
            numArray7[1] = 1f;
            defArray4[9] = new ColorDef(colorArray18, numArray7, 90f);
            defArray4[10] = new ColorDef(factory.GetColor(0x86171c));
            Color[] colorArray19 = new Color[] { factory.GetColor(0xf1aaac), factory.GetColor(0xe5676e) };
            float[] numArray8 = new float[2];
            numArray8[1] = 1f;
            defArray4[11] = new ColorDef(colorArray19, numArray8, 90f);
            defArray4[12] = new ColorDef(factory.GetColor(0x7c7814));
            Color[] colorArray20 = new Color[] { factory.GetColor(0xfffcaa), factory.GetColor(0xfff958) };
            float[] numArray9 = new float[2];
            numArray9[1] = 1f;
            defArray4[13] = new ColorDef(colorArray20, numArray9, 90f);
            defArray4[14] = new ColorDef(factory.GetColor(-1));
            defArray4[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray4[0x10] = new ColorDef(factory.GetColor(0x800080));
            this.CalendarView.AppointmentColors = defArray4;
            this.SuperTab = Office2007ColorTableFactory.GetSuperTabBlueDefault(factory);
            this.SuperTabItem = Office2007ColorTableFactory.GetSuperTabItemBlueDefault(factory);
            this.SuperTabPanel = Office2007ColorTableFactory.GetSuperTabPanelBlueDefault(factory);
            this.Backstage = Office2007ColorTableFactory.GetBackstageBlueDefault(factory);
            this.BackstageItem = Office2007ColorTableFactory.GetBackstageItemBlueDefault(factory);
            this.BackstagePanel = Office2007ColorTableFactory.GetBackstagePanelBlueDefault(factory);
            SwitchButtonColorTable table9 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(0xabc1de),
                OffBackColor = factory.GetColor(0xdae5f3),
                OffTextColor = factory.GetColor(0x15428b),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0x15428b),
                SwitchBackColor = factory.GetColor(0xc1d8f0),
                SwitchBorderColor = factory.GetColor(0x86a5cf),
                TextColor = factory.GetColor(0x15428b)
            };
            this.SwitchButton = new SwitchButtonColors();
            this.SwitchButton.Default = table9;
            this.SwitchButton.Disabled.BorderColor = this.CheckBoxItem.Disabled.CheckBorder;
            this.SwitchButton.Disabled.SwitchBorderColor = this.SwitchButton.Disabled.BorderColor;
            this.SwitchButton.Disabled.OffTextColor = this.CheckBoxItem.Disabled.Text;
            this.SwitchButton.Disabled.OnTextColor = this.SwitchButton.Disabled.OffTextColor;
            this.SwitchButton.Disabled.TextColor = this.SwitchButton.Disabled.OffTextColor;
            this.SwitchButton.Disabled.SwitchBackColor = this.CheckBoxItem.Disabled.CheckInnerBackground.Start;
            this.SwitchButton.Disabled.OffBackColor = this.CheckBoxItem.Disabled.CheckInnerBackground.Start;
            this.SwitchButton.Disabled.OnBackColor = this.SwitchButton.Disabled.OffBackColor;
            ElementStyle fileMenuContainerStyle = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonGalleryContainerKey,
                BorderColor = factory.GetColor(0xb9d0ed),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xd4e6f8)
            };
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetFileMenuContainerStyle(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetTwoColumnMenuContainerStyle(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuColumnOneContainerStyle(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuColumnTwoContainerStyle(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuBottomContainer(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetTextBoxStyle(factory.GetColor(color));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRichTextBoxStyle(factory.GetColor(color));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetItemPanelStyle(factory.GetColor(color));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListBoxAdvStyle(factory.GetColor(color));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDateTimeInputBackgroundStyle(factory.GetColor(color), SystemColors.Window);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRibbonClientPanelStyle(factory, eOffice2007ColorScheme.Blue);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListViewBorderStyle(this.ListViewEx);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetStatusBarAltStyle(this.Bar);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnsHeaderStyle(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), factory.GetColor(0x9eb6ce));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeNodesColumnsHeaderStyle(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), factory.GetColor(0x9eb6ce));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnStyle(factory.GetColor(0));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetCrumbBarBackgroundStyle(factory.GetColor(Color.White), factory.GetColor("FF567DB0"), factory.GetColor("FF2F578D"));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewStyle();
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewDateTimeStyle();
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewNumericStyle();
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewIpAddressStyle();
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetSlideOutButtonStyle(this.CheckBoxItem.Default.CheckBorder);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMetroTilePanelStyle(factory.GetColor(Color.White));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMetroTileGroupStyle(factory.GetColor(Color.DarkGray));
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMonthCalendarStyle(SystemColors.Window);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetProgressStepsStyle(this);
            this.m_StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            Office2010ColorTable.InitAppButtonColors(this, ColorFactory.Empty);
            this.StepIndicator.BackgroundColor = factory.GetColor(ColorFunctions.GetShade(this.Form.BackColor, 10));
            this.StepIndicator.IndicatorColor = factory.GetColor(0xa4cc28);
            this.RadialMenu = new RadialMenuColorTable();
            Color[] backColors = new Color[] { factory.GetColor(0xe3efff), factory.GetColor(0xc4ddff), factory.GetColor(0xadd1ff), factory.GetColor(0xc0dbff) };
            float[] backColorsPositions = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray22 = new Color[] { factory.GetColor(0x7793b9), factory.GetColor(0xfffff7) };
            this.StepItem.Default = new OfficeStepItemStateColorTable(backColors, 90, backColorsPositions, factory.GetColor(0x15428b), colorArray22);
            Color[] colorArray23 = new Color[] { factory.GetColor(0xd8f577), factory.GetColor(0x75c300), factory.GetColor(0x75c300), factory.GetColor(0xa9e923) };
            float[] singleArray10 = new float[] { 0f, 0.6f, 0.6f, 1f };
            this.StepItem.Progress = new OfficeStepItemStateColorTable(colorArray23, 90, singleArray10, Color.Empty, new Color[0]);
            Color[] colorArray24 = new Color[] { factory.GetColor(0xfffcd9), factory.GetColor(0xffe78d), factory.GetColor(0xffd748), factory.GetColor(0xffe793) };
            float[] singleArray11 = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray25 = new Color[] { factory.GetColor(0xc0a776), factory.GetColor(0xfff2be) };
            this.StepItem.MouseOver = new OfficeStepItemStateColorTable(colorArray24, 90, singleArray11, factory.GetColor(0x15428b), colorArray25);
            borderColors = new Color[] { factory.GetColor(0xf8b869), factory.GetColor(0xfda361), factory.GetColor(0xfb8a3c), factory.GetColor(0xfebb60) };
            Color[] colorArray1 = borderColors;
            float[] singleArray12 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x5f7fb6), factory.GetColor(0xb1905d) };
            this.StepItem.Pressed = new OfficeStepItemStateColorTable(colorArray1, 90, singleArray12, factory.GetColor(0x156e), borderColors);
            this.ListBoxItem.Default = new OfficeListBoxItemStateColorTable(factory.GetColor(0));
            borderColors = new Color[] { factory.GetColor(0xfffcd9), factory.GetColor(0xffe793) };
            numArray = new float[2];
            numArray[1] = 1f;
            this.ListBoxItem.MouseOver = new OfficeListBoxItemStateColorTable(factory.GetColor(0), borderColors, 90, numArray);
            borderColors = new Color[] { factory.GetColor(0xfcd578), factory.GetColor(0xfbc84f) };
            numArray = new float[2];
            numArray[1] = 1f;
            this.ListBoxItem.Selected = new OfficeListBoxItemStateColorTable(factory.GetColor(0), borderColors, 90, numArray);
        }

        internal static void InitRangeSlider(Office2007ColorTable table, ColorFactory factory)
        {
            Office2010RangeSliderColorTable rangeSlider = table.RangeSlider;
            Office2007SliderColorTable slider = table.Slider;
            rangeSlider.TickLineColor = slider.Default.TrackLineColor;
            rangeSlider.RangeBackground = slider.Default.PartBackground.Clone();
            rangeSlider.RangeLineColor = slider.Default.PartBorderColor;
            rangeSlider.RangeValueBackground = new GradientColorTable();
            rangeSlider.RangeValueBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe1f8d4), 0f));
            rangeSlider.RangeValueBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x95e56a), 0.8f));
            rangeSlider.RangeValueBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x95e56a), 0.85f));
            rangeSlider.RangeValueBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xb4ee95), 1f));
            rangeSlider.RangeValueLineColor = rangeSlider.RangeLineColor;
            rangeSlider.MinRangeSlider.Default.Background = slider.Default.PartBackground.Clone();
            rangeSlider.MinRangeSlider.Default.BorderColor = slider.Default.PartBorderColor;
            rangeSlider.MinRangeSlider.Default.BorderLightColor = slider.Default.PartBorderLightColor;
            rangeSlider.MinRangeSlider.Disabled.Background = slider.Disabled.PartBackground.Clone();
            rangeSlider.MinRangeSlider.Disabled.BorderColor = slider.Disabled.PartBorderColor;
            rangeSlider.MinRangeSlider.Disabled.BorderLightColor = slider.Disabled.PartBorderLightColor;
            rangeSlider.MinRangeSlider.MouseOver.Background = slider.MouseOver.PartBackground.Clone();
            rangeSlider.MinRangeSlider.MouseOver.BorderColor = slider.MouseOver.PartBorderColor;
            rangeSlider.MinRangeSlider.MouseOver.BorderLightColor = slider.MouseOver.PartBorderLightColor;
            rangeSlider.MinRangeSlider.Pressed.Background = slider.Pressed.PartBackground.Clone();
            rangeSlider.MinRangeSlider.Pressed.BorderColor = slider.Pressed.PartBorderColor;
            rangeSlider.MinRangeSlider.Pressed.BorderLightColor = slider.Pressed.PartBorderLightColor;
            rangeSlider.MaxRangeSlider = rangeSlider.MinRangeSlider;
        }

        public Office2007ButtonItemColorTableCollection ButtonItemColors =>
            this.m_ButtonItemColors;

        public Office2007ButtonItemColorTableCollection RibbonButtonItemColors =>
            this.m_RibbonButtonItemColors;

        public Office2007ButtonItemColorTableCollection MenuButtonItemColors =>
            this.m_MenuButtonItemColors;

        public Office2007ButtonItemColorTableCollection ApplicationButtonColors =>
            this._ApplicationButtonColors;

        public Office2007ButtonItemColorTableCollection BackstageButtonItemColors =>
            this._BackstageButtonColors;

        public Office2007ButtonItemColorTableCollection NavigationPaneButtonItemColors =>
            this._NavigationPaneButtonItemColors;

        public Office2007RibbonTabItemColorTableCollection RibbonTabItemColors =>
            this.m_RibbonTabItemColors;

        public Office2007RibbonTabGroupColorTableCollection RibbonTabGroupColors =>
            this.m_RibbonTabGroupColors;

        public eOffice2007ColorScheme InitialColorScheme =>
            this.m_ColorScheme;

        public Hashtable StyleClasses =>
            this.m_StyleClasses;

        public static bool CloneImagesOnAccess
        {
            get => 
                _CloneImagesOnAccess;
            set => 
                _CloneImagesOnAccess = value;
        }

        public Dictionary<string, object> ContextualTables =>
            this.m_ContextualTables;
    }
}

