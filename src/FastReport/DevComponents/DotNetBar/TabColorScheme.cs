namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class TabColorScheme
    {
        private EventHandler ColorChanged;
        private eTabStripStyle m_Style;
        private Color m_TabBackground;
        private bool m_TabBackgroundCustom;
        private Color m_TabBackground2;
        private bool m_TabBackground2Custom;
        private int m_TabBackgroundGradientAngle;
        private Color m_TabBorder;
        private bool m_TabBorderCustom;
        private Color m_TabPanelBackground;
        private bool m_TabPanelBackgroundCustom;
        private Color m_TabPanelBackground2;
        private bool m_TabPanelBackground2Custom;
        private int m_TabPanelBackgroundGradientAngle;
        private Color m_TabPanelBorder;
        private bool m_TabPanelBorderCustom;
        private Color m_TabItemBorder;
        private bool m_TabItemBorderCustom;
        private Color m_TabItemBorderLight;
        private bool m_TabItemBorderLightCustom;
        private Color m_TabItemBorderDark;
        private bool m_TabItemBorderDarkCustom;
        private Color m_TabItemBackground;
        private bool m_TabItemBackgroundCustom;
        private Color m_TabItemBackground2;
        private bool m_TabItemBackground2Custom;
        private int m_TabItemBackgroundGradientAngle;
        private BackgroundColorBlendCollection m_TabItemBackgroundColorBlend;
        private Color m_TabItemText;
        private bool m_TabItemTextCustom;
        private Color m_TabItemHotBorder;
        private bool m_TabItemHotBorderCustom;
        private Color m_TabItemHotBorderLight;
        private bool m_TabItemHotBorderLightCustom;
        private Color m_TabItemHotBorderDark;
        private bool m_TabItemHotBorderDarkCustom;
        private Color m_TabItemHotBackground;
        private bool m_TabItemHotBackgroundCustom;
        private Color m_TabItemHotBackground2;
        private bool m_TabItemHotBackground2Custom;
        private int m_TabItemHotBackgroundGradientAngle;
        private BackgroundColorBlendCollection m_TabItemHotBackgroundColorBlend;
        private Color m_TabItemHotText;
        private bool m_TabItemHotTextCustom;
        private Color m_TabItemSelectedBorder;
        private bool m_TabItemSelectedBorderCustom;
        private Color m_TabItemSelectedBorderLight;
        private bool m_TabItemSelectedBorderLightCustom;
        private Color m_TabItemSelectedBorderDark;
        private bool m_TabItemSelectedBorderDarkCustom;
        private Color m_TabItemSelectedBackground;
        private bool m_TabItemSelectedBackgroundCustom;
        private Color m_TabItemSelectedBackground2;
        private bool m_TabItemSelectedBackground2Custom;
        private int m_TabItemSelectedBackgroundGradientAngle;
        private BackgroundColorBlendCollection m_TabItemSelectedBackgroundColorBlend;
        private Color m_TabItemSelectedText;
        private bool m_TabItemSelectedTextCustom;
        private Color m_TabItemSeparator;
        private bool m_TabItemSeparatorCustom;
        private Color m_TabItemSeparatorShade;
        private bool m_TabItemSeparatorShadeCustom;
        private bool m_Themed;
        private bool m_OtherCustom;
        private eTabContext _TabContext;
        private Image _TabBackgroundImage;
        private Color m_NavigationBoxForeColor;
        private bool m_NavigationBoxForeColorCustom;

        public event EventHandler ColorChanged
        {
            add
            {
                EventHandler colorChanged = this.ColorChanged;
                while (true)
                {
                    EventHandler comparand = colorChanged;
                    EventHandler handler3 = comparand + value;
                    colorChanged = Interlocked.CompareExchange<EventHandler>(ref this.ColorChanged, handler3, comparand);
                    if (ReferenceEquals(colorChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler colorChanged = this.ColorChanged;
                while (true)
                {
                    EventHandler comparand = colorChanged;
                    EventHandler handler3 = comparand - value;
                    colorChanged = Interlocked.CompareExchange<EventHandler>(ref this.ColorChanged, handler3, comparand);
                    if (ReferenceEquals(colorChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public TabColorScheme()
        {
            this.m_Style = eTabStripStyle.OneNote;
            this.m_TabBackground = Color.Empty;
            this.m_TabBackground2 = Color.Empty;
            this.m_TabBackgroundGradientAngle = 90;
            this.m_TabBorder = Color.Empty;
            this.m_TabPanelBackground = Color.Empty;
            this.m_TabPanelBackground2 = Color.Empty;
            this.m_TabPanelBackgroundGradientAngle = 90;
            this.m_TabPanelBorder = Color.Empty;
            this.m_TabItemBorder = Color.Empty;
            this.m_TabItemBorderLight = Color.Empty;
            this.m_TabItemBorderDark = Color.Empty;
            this.m_TabItemBackground = Color.Empty;
            this.m_TabItemBackground2 = Color.Empty;
            this.m_TabItemBackgroundGradientAngle = 90;
            this.m_TabItemBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemText = Color.Empty;
            this.m_TabItemHotBorder = Color.Empty;
            this.m_TabItemHotBorderLight = Color.Empty;
            this.m_TabItemHotBorderDark = Color.Empty;
            this.m_TabItemHotBackground = Color.Empty;
            this.m_TabItemHotBackground2 = Color.Empty;
            this.m_TabItemHotBackgroundGradientAngle = 90;
            this.m_TabItemHotBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemHotText = Color.Empty;
            this.m_TabItemSelectedBorder = Color.Empty;
            this.m_TabItemSelectedBorderLight = Color.Empty;
            this.m_TabItemSelectedBorderDark = Color.Empty;
            this.m_TabItemSelectedBackground = Color.Empty;
            this.m_TabItemSelectedBackground2 = Color.Empty;
            this.m_TabItemSelectedBackgroundGradientAngle = 90;
            this.m_TabItemSelectedBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemSelectedText = Color.Empty;
            this.m_TabItemSeparator = Color.Empty;
            this.m_TabItemSeparatorShade = Color.Empty;
            this.m_NavigationBoxForeColor = Color.Empty;
            this.Refresh();
        }

        public TabColorScheme(eTabStripStyle style)
        {
            this.m_Style = eTabStripStyle.OneNote;
            this.m_TabBackground = Color.Empty;
            this.m_TabBackground2 = Color.Empty;
            this.m_TabBackgroundGradientAngle = 90;
            this.m_TabBorder = Color.Empty;
            this.m_TabPanelBackground = Color.Empty;
            this.m_TabPanelBackground2 = Color.Empty;
            this.m_TabPanelBackgroundGradientAngle = 90;
            this.m_TabPanelBorder = Color.Empty;
            this.m_TabItemBorder = Color.Empty;
            this.m_TabItemBorderLight = Color.Empty;
            this.m_TabItemBorderDark = Color.Empty;
            this.m_TabItemBackground = Color.Empty;
            this.m_TabItemBackground2 = Color.Empty;
            this.m_TabItemBackgroundGradientAngle = 90;
            this.m_TabItemBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemText = Color.Empty;
            this.m_TabItemHotBorder = Color.Empty;
            this.m_TabItemHotBorderLight = Color.Empty;
            this.m_TabItemHotBorderDark = Color.Empty;
            this.m_TabItemHotBackground = Color.Empty;
            this.m_TabItemHotBackground2 = Color.Empty;
            this.m_TabItemHotBackgroundGradientAngle = 90;
            this.m_TabItemHotBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemHotText = Color.Empty;
            this.m_TabItemSelectedBorder = Color.Empty;
            this.m_TabItemSelectedBorderLight = Color.Empty;
            this.m_TabItemSelectedBorderDark = Color.Empty;
            this.m_TabItemSelectedBackground = Color.Empty;
            this.m_TabItemSelectedBackground2 = Color.Empty;
            this.m_TabItemSelectedBackgroundGradientAngle = 90;
            this.m_TabItemSelectedBackgroundColorBlend = new BackgroundColorBlendCollection();
            this.m_TabItemSelectedText = Color.Empty;
            this.m_TabItemSeparator = Color.Empty;
            this.m_TabItemSeparatorShade = Color.Empty;
            this.m_NavigationBoxForeColor = Color.Empty;
            this.m_Style = style;
            this.Refresh();
        }

        public static void ApplyPredefinedColor(ISimpleTab item, eTabItemColor c)
        {
            Color color;
            Color color2;
            GetPredefinedColors(c, out color, out color2);
            item.BackColor = color;
            item.BackColor2 = color2;
            item.BackColorGradientAngle = 90;
            item.TextColor = Color.Black;
            item.BorderColor = Color.Empty;
            item.DarkBorderColor = Color.FromArgb(190, Color.DimGray);
            item.LightBorderColor = Color.FromArgb(0x80, Color.White);
        }

        public static void ApplyPredefinedColor(TabItem item, eTabItemColor c)
        {
            Color color;
            Color color2;
            GetPredefinedColors(c, out color, out color2);
            item.BackColor = color;
            item.BackColor2 = color2;
            item.BackColorGradientAngle = 90;
            if (c == eTabItemColor.Default)
            {
                item.TextColor = Color.Empty;
            }
            else
            {
                item.TextColor = Color.Black;
            }
        }

        private void ApplySimulatedColorScheme()
        {
            if (BarFunctions.WinXPColorScheme == eWinXPColorScheme.Undetermined)
            {
                if (!this.m_TabItemSelectedBorderDarkCustom)
                {
                    this.m_TabItemSelectedBorderDark = SystemColors.Highlight;
                }
                if (!this.m_TabItemSelectedBorderLightCustom)
                {
                    this.m_TabItemSelectedBorderLight = Color.FromArgb(0x80, SystemColors.Highlight);
                }
            }
            else
            {
                if (!this.m_TabItemSelectedBorderDarkCustom)
                {
                    this.m_TabItemSelectedBorderDark = this.GetColor("E68B2C");
                }
                if (!this.m_TabItemSelectedBorderLightCustom)
                {
                    this.m_TabItemSelectedBorderLight = this.GetColor("FFC73C");
                }
            }
            if (!this.m_TabItemHotBorderDarkCustom)
            {
                this.m_TabItemHotBorderDark = this.m_TabItemSelectedBorderDark;
            }
            if (!this.m_TabItemHotBorderLightCustom)
            {
                this.m_TabItemHotBorderLight = this.m_TabItemSelectedBorderLight;
            }
            if (!this.m_TabItemHotBorderCustom)
            {
                this.m_TabItemHotBorder = this.m_TabItemBorder;
            }
            if (!this.m_TabItemBorderLightCustom)
            {
                this.m_TabItemBorderLight = SystemColors.ControlLightLight;
            }
            if (!this.m_TabItemBorderDarkCustom)
            {
                this.m_TabItemBorderDark = SystemColors.Control;
            }
        }

        private void GenerateFlatColorScheme()
        {
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = SystemColors.ControlDark;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = Color.Empty;
            }
            if (!this.m_TabBackgroundCustom)
            {
                this.m_TabBackground = this.GetBackColorFlat();
            }
            if (!this.m_TabBackground2Custom)
            {
                this.m_TabBackground2 = Color.Empty;
            }
            if (!this.m_TabBorderCustom)
            {
                this.m_TabBorder = SystemColors.ControlDark;
            }
            if (!this.m_TabItemBorderCustom)
            {
                this.m_TabItemBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderLightCustom)
            {
                this.m_TabItemBorderLight = Color.Empty;
            }
            if (!this.m_TabItemBorderDarkCustom)
            {
                this.m_TabItemBorderDark = Color.Empty;
            }
            if (!this.m_TabItemBackgroundCustom)
            {
                this.m_TabItemBackground = Color.Empty;
            }
            if (!this.m_TabItemBackground2Custom)
            {
                this.m_TabItemBackground2 = Color.Empty;
            }
            if (!this.m_TabItemTextCustom)
            {
                this.m_TabItemText = SystemColors.ControlDark;
            }
            if (!this.m_TabItemHotBorderCustom)
            {
                this.m_TabItemHotBorder = Color.Empty;
            }
            if (!this.m_TabItemHotBorderLightCustom)
            {
                this.m_TabItemHotBorderLight = Color.Empty;
            }
            if (!this.m_TabItemHotBorderDarkCustom)
            {
                this.m_TabItemHotBorderDark = Color.Empty;
            }
            if (!this.m_TabItemHotBackgroundCustom)
            {
                this.m_TabItemHotBackground = Color.Empty;
            }
            if (!this.m_TabItemHotBackground2Custom)
            {
                this.m_TabItemHotBackground2 = Color.Empty;
            }
            if (!this.m_TabItemHotTextCustom)
            {
                this.m_TabItemHotText = Color.Empty;
            }
            if (!this.m_TabItemSelectedBorderCustom)
            {
                this.m_TabItemSelectedBorder = SystemColors.ControlText;
            }
            if (!this.m_TabItemSelectedBorderLightCustom)
            {
                this.m_TabItemSelectedBorderLight = SystemColors.ControlLightLight;
            }
            if (!this.m_TabItemSelectedBorderDarkCustom)
            {
                this.m_TabItemSelectedBorderDark = Color.Empty;
            }
            if (!this.m_TabItemSelectedBackgroundCustom)
            {
                this.m_TabItemSelectedBackground = SystemColors.Control;
            }
            if (!this.m_TabItemSelectedBackground2Custom)
            {
                this.m_TabItemSelectedBackground2 = Color.Empty;
            }
            if (!this.m_TabItemSelectedTextCustom)
            {
                this.m_TabItemSelectedText = SystemColors.ControlText;
            }
            if (!this.m_TabPanelBackgroundCustom)
            {
                this.m_TabPanelBackground = this.m_TabItemSelectedBackground;
            }
            if (!this.m_TabPanelBackground2Custom)
            {
                this.m_TabPanelBackground2 = Color.Empty;
            }
            if (!this.m_TabPanelBorderCustom)
            {
                this.m_TabPanelBorder = SystemColors.ControlDark;
            }
        }

        private void GenerateMetroColorScheme()
        {
            Office2007TabColorTable tabControl = null;
            Office2007ColorTable colorTable = null;
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
                tabControl = colorTable.TabControl;
            }
            if (tabControl == null)
            {
                this.GenerateOneNoteColorScheme();
            }
            else
            {
                if (!this.m_TabItemSeparatorCustom)
                {
                    this.m_TabItemSeparator = Color.Empty;
                }
                if (!this.m_TabItemSeparatorShadeCustom)
                {
                    this.m_TabItemSeparatorShade = Color.Empty;
                }
                if (!this.m_TabBackgroundCustom)
                {
                    this.m_TabBackground = !tabControl.TabBackground.Start.IsEmpty ? tabControl.TabBackground.Start : colorTable.Form.BackColor;
                }
                if (!this.m_TabBackground2Custom)
                {
                    this.m_TabBackground2 = tabControl.TabBackground.End;
                }
                this.m_TabBackgroundGradientAngle = tabControl.TabBackground.GradientAngle;
                if (!this.m_TabBorderCustom)
                {
                    this.m_TabBorder = tabControl.TabPanelBorder;
                }
                if (!this.m_TabItemBorderCustom)
                {
                    this.m_TabItemBorder = Color.Empty;
                }
                if (!this.m_TabItemBorderLightCustom)
                {
                    this.m_TabItemBorderLight = Color.Empty;
                }
                if (!this.m_TabItemBorderDarkCustom)
                {
                    this.m_TabItemBorderDark = Color.Empty;
                }
                if (!this.m_TabItemBackgroundCustom)
                {
                    this.m_TabItemBackground = Color.Empty;
                }
                if (!this.m_TabItemBackground2Custom)
                {
                    this.m_TabItemBackground2 = Color.Empty;
                }
                if (!this.m_TabItemTextCustom)
                {
                    this.m_TabItemText = !tabControl.TabBackground.Start.IsEmpty ? tabControl.Default.Text : colorTable.Form.TextColor;
                }
                if (!this.m_TabItemHotBorderCustom)
                {
                    this.m_TabItemHotBorder = Color.Empty;
                }
                if (!this.m_TabItemHotBorderLightCustom)
                {
                    this.m_TabItemHotBorderLight = Color.Empty;
                }
                if (!this.m_TabItemHotBorderDarkCustom)
                {
                    this.m_TabItemHotBorderDark = Color.Empty;
                }
                if (!this.m_TabItemHotBackgroundCustom)
                {
                    this.m_TabItemHotBackground = Color.Empty;
                }
                if (!this.m_TabItemHotBackground2Custom)
                {
                    this.m_TabItemHotBackground2 = Color.Empty;
                }
                if (!this.m_TabItemHotTextCustom)
                {
                    this.m_TabItemHotText = tabControl.MouseOver.Text;
                }
                if (!this.m_TabItemSelectedBorderCustom)
                {
                    this.m_TabItemSelectedBorder = !tabControl.Selected.OuterBorder.IsEmpty ? tabControl.Selected.OuterBorder : this.m_TabItemText;
                }
                if (!this.m_TabItemSelectedBorderLightCustom)
                {
                    this.m_TabItemSelectedBorderLight = Color.Empty;
                }
                if (!this.m_TabItemSelectedBorderDarkCustom)
                {
                    this.m_TabItemSelectedBorderDark = Color.Empty;
                }
                if (!this.m_TabItemSelectedBackgroundCustom)
                {
                    this.m_TabItemSelectedBackground = this.m_TabBackground;
                }
                if (!this.m_TabItemSelectedBackground2Custom)
                {
                    this.m_TabItemSelectedBackground2 = Color.Empty;
                }
                if (!this.m_TabItemSelectedTextCustom)
                {
                    this.m_TabItemSelectedText = tabControl.Selected.Text;
                }
                if (!this.m_TabPanelBackgroundCustom)
                {
                    this.m_TabPanelBackground = this.m_TabBackground;
                }
                if (!this.m_TabPanelBackground2Custom)
                {
                    this.m_TabPanelBackground2 = this.m_TabBackground2;
                }
                if (!this.m_TabPanelBorderCustom)
                {
                    this.m_TabPanelBorder = this.m_TabBorder;
                }
            }
        }

        private void GenerateMetroVS2012ColorScheme()
        {
            Office2007TabColorTable table = null;
            Office2007ColorTable colorTable = null;
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
                table = ((this._TabContext != eTabContext.DockTab) || (colorTable.DockTabStrip == null)) ? colorTable.TabControl : colorTable.DockTabStrip;
            }
            if (table == null)
            {
                this.GenerateOneNoteColorScheme();
            }
            else
            {
                if (!this.m_TabItemSeparatorCustom)
                {
                    this.m_TabItemSeparator = Color.Empty;
                }
                if (!this.m_TabItemSeparatorShadeCustom)
                {
                    this.m_TabItemSeparatorShade = Color.Empty;
                }
                if (!this.m_TabBackgroundCustom)
                {
                    this.m_TabBackground = !table.TabBackground.Start.IsEmpty ? table.TabBackground.Start : colorTable.Form.BackColor;
                }
                if (!this.m_TabBackground2Custom)
                {
                    this.m_TabBackground2 = table.TabBackground.End;
                }
                this.m_TabBackgroundGradientAngle = table.TabBackground.GradientAngle;
                if (!this.m_TabBorderCustom)
                {
                    this.m_TabBorder = table.TabPanelBorder;
                }
                if (!this.m_TabItemBorderCustom)
                {
                    this.m_TabItemBorder = Color.Empty;
                }
                if (!this.m_TabItemBorderLightCustom)
                {
                    this.m_TabItemBorderLight = Color.Empty;
                }
                if (!this.m_TabItemBorderDarkCustom)
                {
                    this.m_TabItemBorderDark = Color.Empty;
                }
                if (!this.m_TabItemBackgroundCustom)
                {
                    this.m_TabItemBackground = Color.Empty;
                }
                if (!this.m_TabItemBackground2Custom)
                {
                    this.m_TabItemBackground2 = Color.Empty;
                }
                if (!this.m_TabItemTextCustom)
                {
                    this.m_TabItemText = !table.TabBackground.Start.IsEmpty ? table.Default.Text : colorTable.Form.TextColor;
                }
                if (!this.m_TabItemHotBorderCustom)
                {
                    this.m_TabItemHotBorder = Color.Empty;
                }
                if (!this.m_TabItemHotBorderLightCustom)
                {
                    this.m_TabItemHotBorderLight = Color.Empty;
                }
                if (!this.m_TabItemHotBorderDarkCustom)
                {
                    this.m_TabItemHotBorderDark = Color.Empty;
                }
                if (!this.m_TabItemHotBackgroundCustom && (table.MouseOver.TopBackground != null))
                {
                    this.m_TabItemHotBackground = table.MouseOver.TopBackground.Start;
                }
                if (!this.m_TabItemHotBackground2Custom)
                {
                    this.m_TabItemHotBackground2 = Color.Empty;
                }
                if (!this.m_TabItemHotTextCustom)
                {
                    this.m_TabItemHotText = table.MouseOver.Text;
                }
                if (!this.m_TabItemSelectedBorderCustom)
                {
                    this.m_TabItemSelectedBorder = !table.Selected.OuterBorder.IsEmpty ? table.Selected.OuterBorder : this.m_TabItemText;
                }
                if (!this.m_TabItemSelectedBorderLightCustom)
                {
                    this.m_TabItemSelectedBorderLight = Color.Empty;
                }
                if (!this.m_TabItemSelectedBorderDarkCustom)
                {
                    this.m_TabItemSelectedBorderDark = Color.Empty;
                }
                if (!this.m_TabItemSelectedBackgroundCustom && (table.Selected.TopBackground != null))
                {
                    this.m_TabItemSelectedBackground = table.Selected.TopBackground.Start;
                }
                if (!this.m_TabItemSelectedBackground2Custom)
                {
                    this.m_TabItemSelectedBackground2 = Color.Empty;
                }
                if (!this.m_TabItemSelectedTextCustom)
                {
                    this.m_TabItemSelectedText = table.Selected.Text;
                }
                if (!this.m_TabPanelBackgroundCustom)
                {
                    this.m_TabPanelBackground = this.m_TabBackground;
                }
                if (!this.m_TabPanelBackground2Custom)
                {
                    this.m_TabPanelBackground2 = this.m_TabBackground2;
                }
                if (!this.m_TabPanelBorderCustom)
                {
                    this.m_TabPanelBorder = this.m_TabBorder;
                }
            }
        }

        private void GenerateOffice2003ColorScheme()
        {
            ColorScheme scheme = new ColorScheme {
                Style = eDotNetBarStyle.Office2003
            };
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = scheme.ItemSeparator;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = scheme.ItemSeparatorShade;
            }
            if (!this.m_TabBackgroundCustom)
            {
                this.m_TabBackground = scheme.BarBackground;
            }
            if (!this.m_TabBackground2Custom)
            {
                this.m_TabBackground2 = scheme.BarBackground2;
            }
            if (!this.m_TabBorderCustom)
            {
                this.m_TabBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderCustom)
            {
                this.m_TabItemBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderLightCustom)
            {
                this.m_TabItemBorderLight = Color.Empty;
            }
            if (!this.m_TabItemBorderDarkCustom)
            {
                this.m_TabItemBorderDark = Color.Empty;
            }
            if (!this.m_TabItemBackgroundCustom)
            {
                this.m_TabItemBackground = Color.Empty;
            }
            if (!this.m_TabItemBackground2Custom)
            {
                this.m_TabItemBackground2 = Color.Empty;
            }
            if (!this.m_TabItemTextCustom)
            {
                this.m_TabItemText = SystemColors.ControlText;
            }
            if (!this.m_TabItemHotBorderCustom)
            {
                this.m_TabItemHotBorder = Color.Empty;
            }
            if (!this.m_TabItemHotBorderLightCustom)
            {
                this.m_TabItemHotBorderLight = Color.Empty;
            }
            if (!this.m_TabItemHotBorderDarkCustom)
            {
                this.m_TabItemHotBorderDark = Color.Empty;
            }
            if (!this.m_TabItemHotBackgroundCustom)
            {
                this.m_TabItemHotBackground = Color.Empty;
            }
            if (!this.m_TabItemHotBackground2Custom)
            {
                this.m_TabItemHotBackground2 = Color.Empty;
            }
            if (!this.m_TabItemHotTextCustom)
            {
                this.m_TabItemHotText = Color.Empty;
            }
            if (!this.m_TabItemSelectedBorderCustom)
            {
                this.m_TabItemSelectedBorder = scheme.ItemPressedBorder;
            }
            if (!this.m_TabItemSelectedBorderLightCustom)
            {
                this.m_TabItemSelectedBorderLight = scheme.ItemPressedBorder;
            }
            if (!this.m_TabItemSelectedBorderDarkCustom)
            {
                this.m_TabItemSelectedBorderDark = Color.Empty;
            }
            if (!this.m_TabItemSelectedBackgroundCustom)
            {
                this.m_TabItemSelectedBackground = scheme.ItemPressedBackground;
            }
            if (!this.m_TabItemSelectedBackground2Custom)
            {
                this.m_TabItemSelectedBackground2 = scheme.ItemPressedBackground2;
            }
            if (!this.m_TabItemSelectedTextCustom)
            {
                this.m_TabItemSelectedText = scheme.ItemPressedText;
            }
            if (!this.m_TabPanelBackgroundCustom)
            {
                this.m_TabPanelBackground = this.m_TabBackground2;
            }
            if (!this.m_TabPanelBackground2Custom)
            {
                this.m_TabPanelBackground2 = this.m_TabBackground;
            }
            if (!this.m_TabPanelBorderCustom)
            {
                this.m_TabPanelBorder = this.m_TabItemSelectedBorder;
            }
        }

        private void GenerateOffice2007DocumentColorScheme()
        {
            Office2007TabColorTable tabControl = null;
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                tabControl = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.TabControl;
            }
            if (tabControl == null)
            {
                this.GenerateOneNoteColorScheme();
            }
            else
            {
                this._TabBackgroundImage = tabControl.TabBackgroundImage;
                if (!this.m_TabItemSeparatorCustom)
                {
                    this.m_TabItemSeparator = Color.Empty;
                }
                if (!this.m_TabItemSeparatorShadeCustom)
                {
                    this.m_TabItemSeparatorShade = Color.Empty;
                }
                if (!this.m_TabBackgroundCustom)
                {
                    this.m_TabBackground = tabControl.TabBackground.Start;
                }
                if (!this.m_TabBackground2Custom)
                {
                    this.m_TabBackground2 = tabControl.TabBackground.End;
                }
                if (!this.m_TabBorderCustom)
                {
                    this.m_TabBorder = Color.Empty;
                }
                if (!this.m_TabItemBorderCustom)
                {
                    this.m_TabItemBorder = tabControl.Default.OuterBorder;
                }
                if (!this.m_TabItemBorderLightCustom)
                {
                    this.m_TabItemBorderLight = tabControl.Default.InnerBorder;
                }
                if (!this.m_TabItemBorderDarkCustom)
                {
                    this.m_TabItemBorderDark = Color.Empty;
                }
                if (!this.m_TabItemBackgroundCustom)
                {
                    this.m_TabItemBackground = tabControl.Default.TopBackground.Start;
                }
                if (!this.m_TabItemBackground2Custom)
                {
                    this.m_TabItemBackground2 = tabControl.Default.BottomBackground.End;
                }
                if (!this.m_TabItemBackgroundCustom)
                {
                    this.m_TabItemBackgroundColorBlend.Clear();
                    this.m_TabItemBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Default.TopBackground.Start, 0f));
                    this.m_TabItemBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Default.TopBackground.End, 0.45f));
                    this.m_TabItemBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Default.BottomBackground.Start, 0.45f));
                    this.m_TabItemBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Default.BottomBackground.End, 1f));
                }
                if (!this.m_TabItemTextCustom)
                {
                    this.m_TabItemText = tabControl.Default.Text;
                }
                if (!this.m_TabPanelBackgroundCustom)
                {
                    this.m_TabPanelBackground = tabControl.TabPanelBackground.Start;
                }
                if (!this.m_TabPanelBackground2Custom)
                {
                    this.m_TabPanelBackground2 = tabControl.TabPanelBackground.End;
                }
                if (!this.m_TabPanelBorderCustom)
                {
                    this.m_TabPanelBorder = tabControl.TabPanelBorder;
                }
                if (!this.m_TabItemHotBorderCustom)
                {
                    this.m_TabItemHotBorder = tabControl.MouseOver.OuterBorder;
                }
                if (!this.m_TabItemHotBorderLightCustom)
                {
                    this.m_TabItemHotBorderLight = tabControl.MouseOver.InnerBorder;
                }
                if (!this.m_TabItemHotBorderDarkCustom)
                {
                    this.m_TabItemHotBorderDark = Color.Empty;
                }
                if (!this.m_TabItemHotBackgroundCustom)
                {
                    this.m_TabItemHotBackground = tabControl.MouseOver.TopBackground.Start;
                }
                if (!this.m_TabItemHotBackground2Custom)
                {
                    this.m_TabItemHotBackground2 = tabControl.MouseOver.BottomBackground.End;
                }
                if (!this.m_TabItemHotBackgroundCustom)
                {
                    this.m_TabItemHotBackgroundColorBlend.Clear();
                    this.m_TabItemHotBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.MouseOver.TopBackground.Start, 0f));
                    this.m_TabItemHotBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.MouseOver.TopBackground.End, 0.45f));
                    this.m_TabItemHotBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.MouseOver.BottomBackground.Start, 0.45f));
                    this.m_TabItemHotBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.MouseOver.BottomBackground.End, 1f));
                }
                if (!this.m_TabItemHotTextCustom)
                {
                    this.m_TabItemHotText = tabControl.MouseOver.Text;
                }
                if (!this.m_TabItemSelectedBorderCustom)
                {
                    this.m_TabItemSelectedBorder = tabControl.Selected.OuterBorder;
                }
                if (!this.m_TabItemSelectedBorderLightCustom)
                {
                    this.m_TabItemSelectedBorderLight = tabControl.Selected.InnerBorder;
                }
                if (!this.m_TabItemSelectedBorderDarkCustom)
                {
                    this.m_TabItemSelectedBorderDark = Color.Empty;
                }
                if (!this.m_TabItemSelectedBackgroundCustom)
                {
                    this.m_TabItemSelectedBackground = tabControl.Selected.TopBackground.Start;
                }
                if (!this.m_TabItemSelectedBackground2Custom)
                {
                    this.m_TabItemSelectedBackground2 = tabControl.Selected.BottomBackground.End;
                }
                if (!this.m_TabItemSelectedBackgroundCustom)
                {
                    this.m_TabItemSelectedBackgroundColorBlend.Clear();
                    this.m_TabItemSelectedBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Selected.TopBackground.Start, 0f));
                    this.m_TabItemSelectedBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Selected.TopBackground.End, 0.45f));
                    this.m_TabItemSelectedBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Selected.BottomBackground.Start, 0.45f));
                    this.m_TabItemSelectedBackgroundColorBlend.Add(new BackgroundColorBlend(tabControl.Selected.BottomBackground.End, 1f));
                }
                if (!this.m_TabItemSelectedTextCustom)
                {
                    this.m_TabItemSelectedText = tabControl.Selected.Text;
                }
                if (!this.m_TabPanelBackgroundCustom)
                {
                    this.m_TabPanelBackground = tabControl.TabPanelBackground.Start;
                }
                if (!this.m_TabPanelBackground2Custom)
                {
                    this.m_TabPanelBackground2 = tabControl.TabPanelBackground.End;
                }
                if (!this.m_TabPanelBorderCustom)
                {
                    this.m_TabPanelBorder = tabControl.TabPanelBorder;
                }
            }
        }

        private void GenerateOneNoteColorScheme()
        {
            eWinXPColorScheme winXPColorScheme = BarFunctions.WinXPColorScheme;
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = Color.Empty;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = Color.Empty;
            }
            ColorScheme scheme2 = new ColorScheme(eDotNetBarStyle.Office2003);
            switch (winXPColorScheme)
            {
                case eWinXPColorScheme.Blue:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = Color.FromArgb(0xc4, 0xda, 250);
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.FromArgb(0xfd, 0xfe, 0xff);
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = Color.Empty;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = Color.FromArgb(0, 0x35, 0x9a);
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.White;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.FromArgb(0x75, 0xa6, 0xf1);
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = Color.FromArgb(0xec, 0xf3, 0xfc);
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.FromArgb(0xbf, 0xd6, 0xf6);
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabItemBackground2;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.FromArgb(0, 0, 0x80);
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.FromArgb(0, 0, 0x80);
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.FromArgb(0, 0, 0x80);
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.FromArgb(0xff, 0xf9, 0xed);
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.FromArgb(0xff, 240, 0xc7);
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.White;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = this.m_TabItemSelectedBorderLight;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = scheme2.BarBackground;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = scheme2.BarBackground2;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                case eWinXPColorScheme.OliveGreen:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = Color.FromArgb(0xf2, 0xf1, 0xe4);
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.FromArgb(230, 0xec, 0xd1);
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = Color.Empty;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = Color.FromArgb(0x60, 0x77, 0x6b);
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.White;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.FromArgb(0xb0, 0xc2, 140);
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = Color.FromArgb(0xf4, 0xf7, 0xec);
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.FromArgb(0xdd, 0xe5, 0xc0);
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = Color.FromArgb(0xdd, 0xe5, 0xc0);
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.FromArgb(0x3f, 0x5d, 0x38);
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.FromArgb(0x3f, 0x5d, 0x38);
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.FromArgb(0x3f, 0x5d, 0x38);
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.FromArgb(0xff, 0xf9, 0xed);
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.FromArgb(0xff, 240, 0xc7);
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.White;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = this.m_TabItemSelectedBorderLight;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = scheme2.BarBackground;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = scheme2.BarBackground;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                case eWinXPColorScheme.Silver:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = Color.FromArgb(0xf3, 0xf3, 0xf7);
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.FromArgb(0xe2, 0xe2, 0xeb);
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = Color.Empty;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = Color.FromArgb(0x76, 0x74, 0x92);
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.White;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.FromArgb(0xba, 0xb9, 0xce);
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = Color.FromArgb(0xf3, 0xf3, 0xf7);
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.FromArgb(0xd7, 0xd7, 0xe4);
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = Color.FromArgb(0xd7, 0xd7, 0xe4);
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.FromArgb(0x4b, 0x4b, 0x6f);
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.FromArgb(0x4b, 0x4b, 0x6f);
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.FromArgb(0x4b, 0x4b, 0x6f);
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.FromArgb(0xff, 0xf9, 0xed);
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.FromArgb(0xff, 240, 0xc7);
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.White;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = this.m_TabItemSelectedBorderLight;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = scheme2.BarBackground;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = scheme2.BarBackground;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                default:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = scheme2.BarBackground;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = scheme2.BarBackground2;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = Color.Empty;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = SystemColors.ControlDark;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.White;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.m_TabBackground2;
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = this.m_TabBackground;
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabBackground2;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = ControlPaint.LightLight(this.m_TabBackground2);
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = scheme2.BarDockedBorder;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = scheme2.ItemHotBackground;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = scheme2.ItemHotBackground2;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = SystemColors.ControlDark;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = SystemColors.ControlLightLight;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = this.m_TabItemSelectedBorderLight;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = scheme2.ItemPressedBackground2;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = scheme2.ItemPressedBackground;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;
            }
            if (!this.m_TabPanelBackgroundCustom)
            {
                this.m_TabPanelBackground = this.m_TabItemSelectedBackground2;
            }
            if (!this.m_TabPanelBackground2Custom)
            {
                this.m_TabPanelBackground2 = this.m_TabItemSelectedBackground;
            }
            if (!this.m_TabPanelBorderCustom)
            {
                this.m_TabPanelBorder = this.m_TabItemSelectedBorder;
            }
        }

        private void GenerateRoundHeaderColorScheme()
        {
            eWinXPColorScheme winXPColorScheme = BarFunctions.WinXPColorScheme;
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = Color.Empty;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = Color.Empty;
            }
            ColorScheme scheme2 = new ColorScheme(eDotNetBarStyle.VS2005);
            switch (winXPColorScheme)
            {
                case eWinXPColorScheme.Blue:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = this.GetColor("F9F8F4");
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.GetColor("ECE9D7");
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = this.GetColor("FEFDFD");
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = Color.White;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.m_TabItemBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = this.GetColor("0266FB");
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.FromArgb(0x2d, this.m_TabItemSelectedBackground);
                    }
                    if (this.m_TabItemSelectedTextCustom)
                    {
                        break;
                    }
                    this.m_TabItemSelectedText = SystemColors.ControlText;
                    return;

                case eWinXPColorScheme.OliveGreen:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = SystemColors.Control;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.GetColor("ECE9D7");
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = this.GetColor("FEFDFD");
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = Color.White;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = SystemColors.Highlight;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.FromArgb(0x2d, this.m_TabItemSelectedBackground);
                    }
                    if (this.m_TabItemSelectedTextCustom)
                    {
                        break;
                    }
                    this.m_TabItemSelectedText = SystemColors.ControlText;
                    return;

                case eWinXPColorScheme.Silver:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = SystemColors.Control;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.GetColor("F2F2F7");
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = this.GetColor("FEFEFE");
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = Color.White;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabItemBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.m_TabItemBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = SystemColors.Highlight;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.FromArgb(0x2d, this.m_TabItemSelectedBackground);
                    }
                    if (this.m_TabItemSelectedTextCustom)
                    {
                        break;
                    }
                    this.m_TabItemSelectedText = SystemColors.ControlText;
                    return;

                default:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = SystemColors.Control;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = SystemColors.ControlDarkDark;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = ControlPaint.Light(scheme2.BarBackground2);
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = ControlPaint.Light(scheme2.BarBackground);
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = ControlPaint.LightLight(this.m_TabItemBackground);
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.m_TabItemBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = SystemColors.Highlight;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.FromArgb(0x2d, this.m_TabItemSelectedBackground);
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;
            }
        }

        private void GenerateThemedColorScheme()
        {
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = SystemColors.ControlDark;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = Color.Empty;
            }
            if (!this.m_TabBackgroundCustom)
            {
                this.m_TabBackground = Color.Empty;
            }
            if (!this.m_TabBackground2Custom)
            {
                this.m_TabBackground2 = Color.Empty;
            }
            if (!this.m_TabBorderCustom)
            {
                this.m_TabBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderCustom)
            {
                this.m_TabItemBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderLightCustom)
            {
                this.m_TabItemBorderLight = Color.Empty;
            }
            if (!this.m_TabItemBorderDarkCustom)
            {
                this.m_TabItemBorderDark = Color.Empty;
            }
            if (!this.m_TabItemBackgroundCustom)
            {
                this.m_TabItemBackground = Color.Empty;
            }
            if (!this.m_TabItemBackground2Custom)
            {
                this.m_TabItemBackground2 = Color.Empty;
            }
            if (!this.m_TabItemTextCustom)
            {
                this.m_TabItemText = SystemColors.ControlText;
            }
            if (!this.m_TabPanelBackgroundCustom)
            {
                this.m_TabPanelBackground = SystemColors.Control;
            }
            if (!this.m_TabPanelBackground2Custom)
            {
                this.m_TabPanelBackground2 = Color.Empty;
            }
            if (!this.m_TabPanelBorderCustom)
            {
                this.m_TabPanelBorder = Color.Empty;
            }
            if (!this.m_TabItemHotBorderCustom)
            {
                this.m_TabItemHotBorder = Color.Empty;
            }
            if (!this.m_TabItemHotBorderLightCustom)
            {
                this.m_TabItemHotBorderLight = Color.Empty;
            }
            if (!this.m_TabItemHotBorderDarkCustom)
            {
                this.m_TabItemHotBorderDark = Color.Empty;
            }
            if (!this.m_TabItemHotBackgroundCustom)
            {
                this.m_TabItemHotBackground = Color.Empty;
            }
            if (!this.m_TabItemHotBackground2Custom)
            {
                this.m_TabItemHotBackground2 = Color.Empty;
            }
            if (!this.m_TabItemHotTextCustom)
            {
                this.m_TabItemHotText = Color.Empty;
            }
            if (!this.m_TabItemSelectedBorderCustom)
            {
                this.m_TabItemSelectedBorder = SystemColors.ControlText;
            }
            if (!this.m_TabItemSelectedBorderLightCustom)
            {
                this.m_TabItemSelectedBorderLight = SystemColors.ControlLightLight;
            }
            if (!this.m_TabItemSelectedBorderDarkCustom)
            {
                this.m_TabItemSelectedBorderDark = Color.Empty;
            }
            if (!this.m_TabItemSelectedBackgroundCustom)
            {
                this.m_TabItemSelectedBackground = SystemColors.Control;
            }
            if (!this.m_TabItemSelectedBackground2Custom)
            {
                this.m_TabItemSelectedBackground2 = Color.Empty;
            }
            if (!this.m_TabItemSelectedTextCustom)
            {
                this.m_TabItemSelectedText = SystemColors.ControlText;
            }
        }

        private void GenerateVS2005ColorScheme(bool dockStyle)
        {
            ColorScheme scheme2 = new ColorScheme(eDotNetBarStyle.VS2005);
            switch (BarFunctions.WinXPColorScheme)
            {
                case eWinXPColorScheme.Blue:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = SystemColors.Control;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = SystemColors.Control;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = !dockStyle ? Color.Empty : this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = SystemColors.Control;
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = Color.White;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                case eWinXPColorScheme.OliveGreen:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = this.GetColor("F4F2E9");
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = !dockStyle ? Color.Empty : this.m_TabBorder;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.GetColor("F4F2E9");
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.GetColor("ACA899");
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = Color.White;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                case eWinXPColorScheme.Silver:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = this.GetColor("E7E7EF");
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = this.GetColor("9D9DA1");
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = !dockStyle ? Color.Empty : this.m_TabBorder;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.GetColor("E7E7EF");
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = Color.White;
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = this.m_TabItemBorder;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = SystemColors.ControlText;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = this.m_TabBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = Color.White;
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;

                default:
                    if (!this.m_TabBackgroundCustom)
                    {
                        this.m_TabBackground = scheme2.BarBackground;
                    }
                    if (!this.m_TabBackground2Custom)
                    {
                        this.m_TabBackground2 = Color.Empty;
                    }
                    if (!this.m_TabBorderCustom)
                    {
                        this.m_TabBorder = scheme2.BarBackground2;
                    }
                    if (!this.m_TabItemBorderCustom)
                    {
                        this.m_TabItemBorder = !dockStyle ? Color.Empty : this.m_TabBorder;
                    }
                    if (!this.m_TabItemBorderLightCustom)
                    {
                        this.m_TabItemBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemBorderDarkCustom)
                    {
                        this.m_TabItemBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemBackgroundCustom)
                    {
                        this.m_TabItemBackground = this.m_TabBackground;
                    }
                    if (!this.m_TabItemBackground2Custom)
                    {
                        this.m_TabItemBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemTextCustom)
                    {
                        this.m_TabItemText = SystemColors.ControlText;
                    }
                    if (!this.m_TabPanelBackgroundCustom)
                    {
                        this.m_TabPanelBackground = this.m_TabItemBackground;
                    }
                    if (!this.m_TabPanelBackground2Custom)
                    {
                        this.m_TabPanelBackground2 = ControlPaint.LightLight(this.m_TabItemBackground);
                    }
                    if (!this.m_TabPanelBorderCustom)
                    {
                        this.m_TabPanelBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderCustom)
                    {
                        this.m_TabItemHotBorder = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderLightCustom)
                    {
                        this.m_TabItemHotBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemHotBorderDarkCustom)
                    {
                        this.m_TabItemHotBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackgroundCustom)
                    {
                        this.m_TabItemHotBackground = Color.Empty;
                    }
                    if (!this.m_TabItemHotBackground2Custom)
                    {
                        this.m_TabItemHotBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemHotTextCustom)
                    {
                        this.m_TabItemHotText = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderCustom)
                    {
                        this.m_TabItemSelectedBorder = scheme2.BarFloatingBorder;
                    }
                    if (!this.m_TabItemSelectedBorderLightCustom)
                    {
                        this.m_TabItemSelectedBorderLight = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBorderDarkCustom)
                    {
                        this.m_TabItemSelectedBorderDark = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedBackgroundCustom)
                    {
                        this.m_TabItemSelectedBackground = ControlPaint.LightLight(scheme2.BarBackground);
                    }
                    if (!this.m_TabItemSelectedBackground2Custom)
                    {
                        this.m_TabItemSelectedBackground2 = Color.Empty;
                    }
                    if (!this.m_TabItemSelectedTextCustom)
                    {
                        this.m_TabItemSelectedText = SystemColors.ControlText;
                    }
                    break;
            }
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = this.m_TabItemSelectedBorder;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = this.m_TabItemSelectedBorderLight;
            }
        }

        private void GenerateVS2005DocumentColorScheme()
        {
            ColorScheme scheme = new ColorScheme {
                Style = eDotNetBarStyle.VS2005
            };
            if (!this.m_TabItemSeparatorCustom)
            {
                this.m_TabItemSeparator = scheme.ItemSeparator;
            }
            if (!this.m_TabItemSeparatorShadeCustom)
            {
                this.m_TabItemSeparatorShade = scheme.ItemSeparatorShade;
            }
            if (!this.m_TabBackgroundCustom)
            {
                this.m_TabBackground = scheme.BarBackground;
            }
            if (!this.m_TabBackground2Custom)
            {
                this.m_TabBackground2 = Color.Empty;
            }
            if (!this.m_TabBorderCustom)
            {
                this.m_TabBorder = Color.Empty;
            }
            if (!this.m_TabItemBorderCustom)
            {
                this.m_TabItemBorder = this.GetColor("ACA899");
            }
            if (!this.m_TabItemBorderLightCustom)
            {
                this.m_TabItemBorderLight = Color.White;
            }
            if (!this.m_TabItemBorderDarkCustom)
            {
                this.m_TabItemBorderDark = this.GetColor("ECE9D8");
            }
            if (!this.m_TabItemBackgroundCustom)
            {
                this.m_TabItemBackground = this.GetColor("FDFCFB");
            }
            if (!this.m_TabItemBackground2Custom)
            {
                this.m_TabItemBackground2 = this.GetColor("F1EFE2");
            }
            if (!this.m_TabItemTextCustom)
            {
                this.m_TabItemText = SystemColors.ControlText;
            }
            if (!this.m_TabItemHotBorderCustom)
            {
                this.m_TabItemHotBorder = Color.Empty;
            }
            if (!this.m_TabItemHotBorderLightCustom)
            {
                this.m_TabItemHotBorderLight = Color.Empty;
            }
            if (!this.m_TabItemHotBorderDarkCustom)
            {
                this.m_TabItemHotBorderDark = Color.Empty;
            }
            if (!this.m_TabItemHotBackgroundCustom)
            {
                this.m_TabItemHotBackground = Color.Empty;
            }
            if (!this.m_TabItemHotBackground2Custom)
            {
                this.m_TabItemHotBackground2 = Color.Empty;
            }
            if (!this.m_TabItemHotTextCustom)
            {
                this.m_TabItemHotText = Color.Empty;
            }
            if (!this.m_TabItemSelectedBorderCustom)
            {
                this.m_TabItemSelectedBorder = this.GetColor("7F9DB9");
            }
            if (!this.m_TabItemSelectedBorderLightCustom)
            {
                this.m_TabItemSelectedBorderLight = Color.Empty;
            }
            if (!this.m_TabItemSelectedBorderDarkCustom)
            {
                this.m_TabItemSelectedBorderDark = Color.Empty;
            }
            if (!this.m_TabItemSelectedBackgroundCustom)
            {
                this.m_TabItemSelectedBackground = Color.White;
            }
            if (!this.m_TabItemSelectedBackground2Custom)
            {
                this.m_TabItemSelectedBackground2 = Color.Empty;
            }
            if (!this.m_TabItemSelectedTextCustom)
            {
                this.m_TabItemSelectedText = SystemColors.ControlText;
            }
            if (!this.m_TabPanelBackgroundCustom)
            {
                this.m_TabPanelBackground = this.m_TabBackground2;
            }
            if (!this.m_TabPanelBackground2Custom)
            {
                this.m_TabPanelBackground2 = this.m_TabBackground;
            }
            if (!this.m_TabPanelBorderCustom)
            {
                this.m_TabPanelBorder = this.m_TabItemSelectedBorder;
            }
        }

        private Color GetBackColorFlat()
        {
            Color color = ControlPaint.Light(SystemColors.Control);
            switch (BarFunctions.WinXPColorScheme)
            {
                case eWinXPColorScheme.Blue:
                    color = Color.FromArgb(0xff, 0xfb, 0xe9);
                    break;

                case eWinXPColorScheme.OliveGreen:
                    color = Color.FromArgb(0xff, 0xfb, 0xe9);
                    break;

                case eWinXPColorScheme.Silver:
                    color = Color.FromArgb(0xfb, 250, 0xff);
                    break;

                default:
                    break;
            }
            return color;
        }

        private Color GetColor(string rgbHex) => 
            ((rgbHex == "") || (rgbHex == null)) ? Color.Empty : Color.FromArgb(Convert.ToInt32(rgbHex.Substring(0, 2), 0x10), Convert.ToInt32(rgbHex.Substring(2, 2), 0x10), Convert.ToInt32(rgbHex.Substring(4, 2), 0x10));

        public static void GetPredefinedColors(eTabItemColor c, out Color color1, out Color color2)
        {
            switch (c)
            {
                case eTabItemColor.Blue:
                    color1 = Color.FromArgb(0xdd, 230, 0xf7);
                    color2 = Color.FromArgb(0x8a, 0xa8, 0xe4);
                    return;

                case eTabItemColor.Yellow:
                    color1 = Color.FromArgb(0xff, 0xf4, 0xd5);
                    color2 = Color.FromArgb(0xff, 0xd8, 0x69);
                    return;

                case eTabItemColor.Green:
                    color1 = Color.FromArgb(0xea, 240, 0xe2);
                    color2 = Color.FromArgb(0xb7, 0xc9, 0x97);
                    return;

                case eTabItemColor.Red:
                    color1 = Color.FromArgb(0xf9, 0xe1, 0xe2);
                    color2 = Color.FromArgb(0xee, 0x95, 0x97);
                    return;

                case eTabItemColor.Purple:
                    color1 = Color.FromArgb(0xea, 0xe3, 0xf5);
                    color2 = Color.FromArgb(180, 0x9e, 0xde);
                    return;

                case eTabItemColor.Cyan:
                    color1 = Color.FromArgb(0xe3, 0xec, 0xf3);
                    color2 = Color.FromArgb(0x9b, 0xbb, 210);
                    return;

                case eTabItemColor.Orange:
                    color1 = Color.FromArgb(0xfc, 0xe9, 0xd9);
                    color2 = Color.FromArgb(0xf6, 0xb0, 120);
                    return;

                case eTabItemColor.Magenta:
                    color1 = Color.FromArgb(0xf3, 0xe5, 0xec);
                    color2 = Color.FromArgb(0xd5, 0xa4, 0xbb);
                    return;

                case eTabItemColor.BlueMist:
                    color1 = Color.FromArgb(0xe3, 0xec, 0xf3);
                    color2 = Color.FromArgb(0x9b, 0xbb, 210);
                    return;

                case eTabItemColor.PurpleMist:
                    color1 = Color.FromArgb(0xe8, 0xe3, 0xea);
                    color2 = Color.FromArgb(0xab, 0x9c, 0xb7);
                    return;

                case eTabItemColor.Tan:
                    color1 = Color.FromArgb(0xf8, 0xf2, 0xe2);
                    color2 = Color.FromArgb(0xe8, 0xd1, 0x99);
                    return;

                case eTabItemColor.Lemon:
                    color1 = Color.FromArgb(0xfc, 0xfd, 0xd7);
                    color2 = Color.FromArgb(0xf5, 0xf9, 0x6f);
                    return;

                case eTabItemColor.Apple:
                    color1 = Color.FromArgb(0xe8, 0xf8, 0xe0);
                    color2 = Color.FromArgb(0xad, 0xe7, 0x92);
                    return;

                case eTabItemColor.Teal:
                    color1 = Color.FromArgb(0xcd, 0xec, 240);
                    color2 = Color.FromArgb(0x4e, 0xbc, 0xca);
                    return;

                case eTabItemColor.Silver:
                    color1 = Color.FromArgb(0xe1, 0xe1, 0xe8);
                    color2 = Color.FromArgb(0x95, 0x95, 170);
                    return;
            }
            color1 = Color.Empty;
            color2 = Color.Empty;
        }

        protected virtual void InvokeColorChanged()
        {
            if (this.ColorChanged != null)
            {
                this.ColorChanged(this, new EventArgs());
            }
        }

        public void Refresh()
        {
            this._TabBackgroundImage = null;
            if (this.m_Themed)
            {
                this.GenerateThemedColorScheme();
            }
            else
            {
                switch (this.m_Style)
                {
                    case eTabStripStyle.Flat:
                        this.GenerateFlatColorScheme();
                        break;

                    case eTabStripStyle.Office2003:
                        this.GenerateOffice2003ColorScheme();
                        break;

                    case eTabStripStyle.VS2005:
                        this.GenerateVS2005ColorScheme(false);
                        break;

                    case eTabStripStyle.RoundHeader:
                        this.GenerateRoundHeaderColorScheme();
                        break;

                    case eTabStripStyle.VS2005Dock:
                        this.GenerateVS2005ColorScheme(true);
                        break;

                    case eTabStripStyle.VS2005Document:
                        this.GenerateVS2005DocumentColorScheme();
                        break;

                    case eTabStripStyle.SimulatedTheme:
                        this.GenerateVS2005ColorScheme(true);
                        this.ApplySimulatedColorScheme();
                        break;

                    case eTabStripStyle.Office2007Document:
                    case eTabStripStyle.Office2007Dock:
                        this.GenerateOffice2007DocumentColorScheme();
                        break;

                    case eTabStripStyle.Metro:
                        if (StyleManager.IsVisualStudio2012(StyleManager.Style))
                        {
                            this.GenerateMetroVS2012ColorScheme();
                        }
                        else
                        {
                            this.GenerateMetroColorScheme();
                        }
                        break;

                    default:
                        this.GenerateOneNoteColorScheme();
                        break;
                }
                if (!this.m_TabItemTextCustom && (!this.m_TabItemBackground.IsEmpty && (Math.Abs((float) (this.m_TabItemText.GetBrightness() - this.m_TabItemBackground.GetBrightness())) <= 0.2)))
                {
                    this.m_TabItemText = (this.m_TabItemText.GetBrightness() < 0.5) ? ControlPaint.Light(this.m_TabItemText) : ControlPaint.Dark(this.m_TabItemText);
                }
                if (!this.m_TabItemSelectedTextCustom && (!this.m_TabItemSelectedBackground.IsEmpty && (Math.Abs((float) (this.m_TabItemSelectedText.GetBrightness() - this.m_TabItemSelectedBackground.GetBrightness())) <= 0.2)))
                {
                    this.m_TabItemSelectedText = (this.m_TabItemSelectedText.GetBrightness() < 0.5) ? ControlPaint.Light(this.m_TabItemSelectedText) : ControlPaint.Dark(this.m_TabItemSelectedText);
                }
            }
        }

        public void ResetChangedFlag()
        {
            this.m_TabBackgroundCustom = false;
            this.m_TabBackground2Custom = false;
            this.m_TabBorderCustom = false;
            this.m_TabItemBackgroundCustom = false;
            this.m_TabItemBackground2Custom = false;
            this.m_TabItemBorderCustom = false;
            this.m_TabItemBorderDarkCustom = false;
            this.m_TabItemBorderLightCustom = false;
            this.m_TabItemTextCustom = false;
            this.m_TabItemHotBackgroundCustom = false;
            this.m_TabItemHotBackground2Custom = false;
            this.m_TabItemHotBorderCustom = false;
            this.m_TabItemHotBorderDarkCustom = false;
            this.m_TabItemHotBorderLightCustom = false;
            this.m_TabItemHotTextCustom = false;
            this.m_TabItemSelectedBackgroundCustom = false;
            this.m_TabItemSelectedBackground2Custom = false;
            this.m_TabItemSelectedBorderCustom = false;
            this.m_TabItemSelectedBorderDarkCustom = false;
            this.m_TabItemSelectedBorderLightCustom = false;
            this.m_TabItemSelectedTextCustom = false;
            this.m_TabItemSeparatorCustom = false;
            this.m_TabItemSeparatorShadeCustom = false;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNavigationBoxForeColor() => 
            this.m_NavigationBoxForeColorCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabBackground() => 
            this.m_TabBackgroundCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabBackground2() => 
            this.m_TabBackground2Custom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabBorder() => 
            this.m_TabBorderCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemBackground() => 
            this.m_TabItemBackgroundCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemBackground2() => 
            this.m_TabItemBackground2Custom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemBorder() => 
            this.m_TabItemBorderCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemBorderDark() => 
            this.m_TabItemBorderDarkCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemBorderLight() => 
            this.m_TabItemBorderLightCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotBackground() => 
            this.m_TabItemHotBackgroundCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotBackground2() => 
            this.m_TabItemHotBackground2Custom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotBorder() => 
            this.m_TabItemHotBorderCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotBorderDark() => 
            this.m_TabItemHotBorderDarkCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotBorderLight() => 
            this.m_TabItemHotBorderLightCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemHotText() => 
            this.m_TabItemHotTextCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedBackground() => 
            this.m_TabItemSelectedBackgroundCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedBackground2() => 
            this.m_TabItemSelectedBackground2Custom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedBorder() => 
            this.m_TabItemSelectedBorderCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedBorderDark() => 
            this.m_TabItemSelectedBorderDarkCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedBorderLight() => 
            this.m_TabItemSelectedBorderLightCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSelectedText() => 
            this.m_TabItemSelectedTextCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSeparator() => 
            this.m_TabItemSeparatorCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemSeparatorShade() => 
            this.m_TabItemSeparatorShadeCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabItemText() => 
            this.m_TabItemTextCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabPanelBackground() => 
            this.m_TabPanelBackgroundCustom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabPanelBackground2() => 
            this.m_TabPanelBackground2Custom;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabPanelBorder() => 
            this.m_TabPanelBorderCustom;

        internal eTabContext TabContext
        {
            get => 
                this._TabContext;
            set => 
                this._TabContext = value;
        }

        [DefaultValue(3), Browsable(false), Category("Appearance"), Description("Indicates style that color scheme represents."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eTabStripStyle Style
        {
            get => 
                this.m_Style;
            set
            {
                if (this.m_Style != value)
                {
                    this.m_Style = value;
                    this.Refresh();
                }
            }
        }

        internal bool Themed
        {
            get => 
                this.m_Themed;
            set
            {
                this.m_Themed = value;
                this.Refresh();
            }
        }

        [Browsable(false), DevCoBrowsable(false)]
        public bool SchemeChanged =>
            this.m_TabBackground2Custom || (this.m_TabBackgroundCustom || (this.m_TabBorderCustom || (this.m_TabItemBackground2Custom || (this.m_TabItemBackgroundCustom || (this.m_TabItemBorderCustom || (this.m_TabItemBorderDarkCustom || (this.m_TabItemBorderLightCustom || (this.m_TabItemTextCustom || (this.m_TabItemHotBackground2Custom || (this.m_TabItemHotBackgroundCustom || (this.m_TabItemHotBorderCustom || (this.m_TabItemHotBorderDarkCustom || (this.m_TabItemHotBorderLightCustom || (this.m_TabItemHotTextCustom || (this.m_TabItemSelectedBackground2Custom || (this.m_TabItemSelectedBackgroundCustom || (this.m_TabItemSelectedBorderCustom || (this.m_TabItemSelectedBorderDarkCustom || (this.m_TabItemSelectedBorderLightCustom || (this.m_TabItemSelectedTextCustom || (this.m_TabItemSeparatorCustom || (this.m_TabItemSeparatorShadeCustom || this.m_OtherCustom))))))))))))))))))))));

        [Category("Tab Control Colors"), DefaultValue((string) null), Description("Indicates tab-strip background image.")]
        public Image TabBackgroundImage
        {
            get => 
                this._TabBackgroundImage;
            set => 
                this._TabBackgroundImage = value;
        }

        [Description("Specifies the background color of the tab control."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabBackground
        {
            get => 
                this.m_TabBackground;
            set
            {
                if (this.m_TabBackground != value)
                {
                    this.m_TabBackground = value;
                    this.m_TabBackgroundCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Description("Specifies the target gradient background color of the tab control."), Browsable(true), Category("Tab Control Colors")]
        public Color TabBackground2
        {
            get => 
                this.m_TabBackground2;
            set
            {
                if (this.m_TabBackground2 != value)
                {
                    this.m_TabBackground2 = value;
                    this.m_TabBackground2Custom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DefaultValue(90), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors"), Description("Specifies the gradient angle.")]
        public int TabBackgroundGradientAngle
        {
            get => 
                this.m_TabBackgroundGradientAngle;
            set
            {
                this.m_TabBackgroundGradientAngle = value;
                this.InvokeColorChanged();
                this.m_OtherCustom = true;
            }
        }

        [Browsable(true), Description("Specifies the border color of the tab control."), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabBorder
        {
            get => 
                this.m_TabBorder;
            set
            {
                if (this.m_TabBorder != value)
                {
                    this.m_TabBorder = value;
                    this.m_TabBorderCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the background color of the tab panel."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabPanelBackground
        {
            get => 
                this.m_TabPanelBackground;
            set
            {
                if (this.m_TabPanelBackground != value)
                {
                    this.m_TabPanelBackground = value;
                    this.m_TabPanelBackgroundCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Category("Tab Control Colors"), Description("Specifies the target gradient background color of the tab panel."), Browsable(true)]
        public Color TabPanelBackground2
        {
            get => 
                this.m_TabPanelBackground2;
            set
            {
                if (this.m_TabPanelBackground2 != value)
                {
                    this.m_TabPanelBackground2 = value;
                    this.m_TabPanelBackground2Custom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Description("Specifies the gradient angle."), Browsable(true), DefaultValue(90), DevCoBrowsable(true)]
        public int TabPanelBackgroundGradientAngle
        {
            get => 
                this.m_TabPanelBackgroundGradientAngle;
            set
            {
                this.m_TabPanelBackgroundGradientAngle = value;
                this.InvokeColorChanged();
                this.m_OtherCustom = true;
            }
        }

        [Description("Specifies the border color of the tab panel."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabPanelBorder
        {
            get => 
                this.m_TabPanelBorder;
            set
            {
                if (this.m_TabPanelBorder != value)
                {
                    this.m_TabPanelBorder = value;
                    this.m_TabPanelBorderCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), Category("Tab Control Colors"), Description("Specifies the border color of the tab item.")]
        public Color TabItemBorder
        {
            get => 
                this.m_TabItemBorder;
            set
            {
                if (this.m_TabItemBorder != value)
                {
                    this.m_TabItemBorder = value;
                    this.m_TabItemBorderCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the light border color of the tab item."), Browsable(true), Category("Tab Control Colors"), DevCoBrowsable(true)]
        public Color TabItemBorderLight
        {
            get => 
                this.m_TabItemBorderLight;
            set
            {
                if (this.m_TabItemBorderLight != value)
                {
                    this.m_TabItemBorderLight = value;
                    this.m_TabItemBorderLightCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Description("Specifies the dark border color of the tab item."), Browsable(true), Category("Tab Control Colors")]
        public Color TabItemBorderDark
        {
            get => 
                this.m_TabItemBorderDark;
            set
            {
                if (this.m_TabItemBorderDark != value)
                {
                    this.m_TabItemBorderDark = value;
                    this.m_TabItemBorderDarkCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the background color of the tab item."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabItemBackground
        {
            get => 
                this.m_TabItemBackground;
            set
            {
                if (this.m_TabItemBackground != value)
                {
                    this.m_TabItemBackground = value;
                    this.m_TabItemBackgroundCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Description("Specifies the target gradient background color of the tab item."), DevCoBrowsable(true), Browsable(true)]
        public Color TabItemBackground2
        {
            get => 
                this.m_TabItemBackground2;
            set
            {
                if (this.m_TabItemBackground2 != value)
                {
                    this.m_TabItemBackground2 = value;
                    this.m_TabItemBackground2Custom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Browsable(true), DefaultValue(90), DevCoBrowsable(true), Description("Specifies the gradient angle.")]
        public int TabItemBackgroundGradientAngle
        {
            get => 
                this.m_TabItemBackgroundGradientAngle;
            set
            {
                this.m_TabItemBackgroundGradientAngle = value;
                this.InvokeColorChanged();
                this.m_OtherCustom = true;
            }
        }

        [Description("Collection that defines the multicolor gradient background."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public BackgroundColorBlendCollection TabItemBackgroundColorBlend =>
            this.m_TabItemBackgroundColorBlend;

        [Description("Specifies the text of the tab item."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabItemText
        {
            get => 
                this.m_TabItemText;
            set
            {
                if (this.m_TabItemText != value)
                {
                    this.m_TabItemText = value;
                    this.m_TabItemTextCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the border color of the tab item when mouse is over it."), Browsable(true), Category("Tab Control Colors"), DevCoBrowsable(true)]
        public Color TabItemHotBorder
        {
            get => 
                this.m_TabItemHotBorder;
            set
            {
                if (this.m_TabItemHotBorder != value)
                {
                    this.m_TabItemHotBorder = value;
                    this.m_TabItemHotBorderCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors"), Description("Specifies the light border color of the tab item when mouse is over it.")]
        public Color TabItemHotBorderLight
        {
            get => 
                this.m_TabItemHotBorderLight;
            set
            {
                if (this.m_TabItemHotBorderLight != value)
                {
                    this.m_TabItemHotBorderLight = value;
                    this.m_TabItemHotBorderLightCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the dark border color of the tab item when mouse is over it."), DevCoBrowsable(true), Browsable(true), Category("Tab Control Colors")]
        public Color TabItemHotBorderDark
        {
            get => 
                this.m_TabItemHotBorderDark;
            set
            {
                if (this.m_TabItemHotBorderDark != value)
                {
                    this.m_TabItemHotBorderDark = value;
                    this.m_TabItemHotBorderDarkCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Description("Specifies the background color of the tab item when mouse is over it."), Category("Tab Control Colors"), Browsable(true)]
        public Color TabItemHotBackground
        {
            get => 
                this.m_TabItemHotBackground;
            set
            {
                if (this.m_TabItemHotBackground != value)
                {
                    this.m_TabItemHotBackground = value;
                    this.m_TabItemHotBackgroundCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors"), Description("Specifies the target gradient background color of the tab item when mouse is over it.")]
        public Color TabItemHotBackground2
        {
            get => 
                this.m_TabItemHotBackground2;
            set
            {
                if (this.m_TabItemHotBackground2 != value)
                {
                    this.m_TabItemHotBackground2 = value;
                    this.m_TabItemHotBackground2Custom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(90), Description("Specifies the gradient angle."), Category("Tab Control Colors")]
        public int TabItemHotBackgroundGradientAngle
        {
            get => 
                this.m_TabItemHotBackgroundGradientAngle;
            set
            {
                this.m_TabItemHotBackgroundGradientAngle = value;
                this.InvokeColorChanged();
                this.m_OtherCustom = true;
            }
        }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Collection that defines the multicolor gradient background.")]
        public BackgroundColorBlendCollection TabItemHotBackgroundColorBlend =>
            this.m_TabItemHotBackgroundColorBlend;

        [DevCoBrowsable(true), Browsable(true), Category("Tab Control Colors"), Description("Specifies the text color of the tab item when mouse is over it.")]
        public Color TabItemHotText
        {
            get => 
                this.m_TabItemHotText;
            set
            {
                if (this.m_TabItemHotText != value)
                {
                    this.m_TabItemHotText = value;
                    this.m_TabItemHotTextCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the border color of the tab item when selected."), DevCoBrowsable(true), Browsable(true), Category("Tab Control Colors")]
        public Color TabItemSelectedBorder
        {
            get => 
                this.m_TabItemSelectedBorder;
            set
            {
                if (this.m_TabItemSelectedBorder != value)
                {
                    this.m_TabItemSelectedBorder = value;
                    this.m_TabItemSelectedBorderCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the light border color of the tab item when selected."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabItemSelectedBorderLight
        {
            get => 
                this.m_TabItemSelectedBorderLight;
            set
            {
                if (this.m_TabItemSelectedBorderLight != value)
                {
                    this.m_TabItemSelectedBorderLight = value;
                    this.m_TabItemSelectedBorderLightCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Description("Specifies the dark border color of the tab item when selected."), DevCoBrowsable(true), Browsable(true)]
        public Color TabItemSelectedBorderDark
        {
            get => 
                this.m_TabItemSelectedBorderDark;
            set
            {
                if (this.m_TabItemSelectedBorderDark != value)
                {
                    this.m_TabItemSelectedBorderDark = value;
                    this.m_TabItemSelectedBorderDarkCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Browsable(true), Description("Specifies the background color of the tab item when selected."), DevCoBrowsable(true)]
        public Color TabItemSelectedBackground
        {
            get => 
                this.m_TabItemSelectedBackground;
            set
            {
                if (this.m_TabItemSelectedBackground != value)
                {
                    this.m_TabItemSelectedBackground = value;
                    this.m_TabItemSelectedBackgroundCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Browsable(true), DevCoBrowsable(true), Description("Specifies the target gradient background color of the tab item when selected.")]
        public Color TabItemSelectedBackground2
        {
            get => 
                this.m_TabItemSelectedBackground2;
            set
            {
                if (this.m_TabItemSelectedBackground2 != value)
                {
                    this.m_TabItemSelectedBackground2 = value;
                    this.m_TabItemSelectedBackground2Custom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [DevCoBrowsable(true), Category("Tab Control Colors"), Description("Specifies the gradient angle."), DefaultValue(90), Browsable(true)]
        public int TabItemSelectedBackgroundGradientAngle
        {
            get => 
                this.m_TabItemSelectedBackgroundGradientAngle;
            set
            {
                this.m_TabItemSelectedBackgroundGradientAngle = value;
                this.InvokeColorChanged();
                this.m_OtherCustom = true;
            }
        }

        [Description("Collection that defines the multicolor gradient background."), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BackgroundColorBlendCollection TabItemSelectedBackgroundColorBlend =>
            this.m_TabItemSelectedBackgroundColorBlend;

        [DevCoBrowsable(true), Description("Specifies the text color of the tab item when selected."), Browsable(true), Category("Tab Control Colors")]
        public Color TabItemSelectedText
        {
            get => 
                this.m_TabItemSelectedText;
            set
            {
                if (this.m_TabItemSelectedText != value)
                {
                    this.m_TabItemSelectedText = value;
                    this.m_TabItemSelectedTextCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Description("Specifies the tab item separator color."), Browsable(true), DevCoBrowsable(true), Category("Tab Control Colors")]
        public Color TabItemSeparator
        {
            get => 
                this.m_TabItemSeparator;
            set
            {
                if (this.m_TabItemSeparator != value)
                {
                    this.m_TabItemSeparator = value;
                    this.m_TabItemSeparatorCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Browsable(true), Category("Tab Control Colors"), Description("Specifies the tab item separator shadow color."), DevCoBrowsable(true)]
        public Color TabItemSeparatorShade
        {
            get => 
                this.m_TabItemSeparatorShade;
            set
            {
                if (this.m_TabItemSeparatorShade != value)
                {
                    this.m_TabItemSeparatorShade = value;
                    this.m_TabItemSeparatorShadeCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }

        [Category("Tab Control Colors"), Description("Specifies foreground color of tab-strip navigation box."), Browsable(true), DevCoBrowsable(true)]
        public Color NavigationBoxForeColor
        {
            get => 
                this.m_NavigationBoxForeColor;
            set
            {
                if (this.m_NavigationBoxForeColor != value)
                {
                    this.m_NavigationBoxForeColor = value;
                    this.m_NavigationBoxForeColorCustom = true;
                    this.InvokeColorChanged();
                }
            }
        }
    }
}

