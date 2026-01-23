namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class RadialMenuColorTable : Component, INotifyPropertyChanged
    {
        private Color _RadialMenuButtonBackground;
        private Color _RadialMenuButtonBorder;
        private Color _RadialMenuBackground;
        private Color _RadialMenuBorder;
        private Color _RadialMenuMouseOverBorder;
        private Color _RadialMenuInactiveBorder;
        private Color _RadialMenuExpandForeground;
        private Color _RadialMenuItemForeground;
        private Color _RadialMenuItemMouseOverBackground;
        private Color _RadialMenuItemMouseOverForeground;
        private Color _CircularBackColor;
        private Color _CircularForeColor;
        private Color _CircularBorderColor;
        private PropertyChangedEventHandler PropertyChanged;

        public event PropertyChangedEventHandler PropertyChanged;

        public RadialMenuColorTable();
        public void Apply(RadialMenuColorTable table);
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        private void OnPropertyChanged(string propertyName);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCircularForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuButtonBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuButtonBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuExpandForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuInactiveBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuItemForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuItemMouseOverBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuItemMouseOverForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRadialMenuMouseOverBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCircularForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuButtonBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuButtonBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuExpandForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuInactiveBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuItemForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuItemMouseOverBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuItemMouseOverForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRadialMenuMouseOverBorder();

        [Category("Appearance"), Description("Indicates color of Radial Menu button background.")]
        public Color RadialMenuButtonBackground { get; set; }

        [Category("Appearance"), Description("Indicates color of Radial Menu Button border.")]
        public Color RadialMenuButtonBorder { get; set; }

        [Description("Indicates color of Radial Menu background."), Category("Appearance")]
        public Color RadialMenuBackground { get; set; }

        [Description("Indicates color of Radial Menu border."), Category("Appearance")]
        public Color RadialMenuBorder { get; set; }

        [Description("Indicates color of border for mouse over state for the radial menu items expand part."), Category("Appearance")]
        public Color RadialMenuMouseOverBorder { get; set; }

        [Category("Appearance"), Description("Indicates color of radial menu border for parts where items do not have sub-items, i.e. non-active area of the border..")]
        public Color RadialMenuInactiveBorder { get; set; }

        [Description("Indicates color of expand sign which shows menu item sub-items.."), Category("Appearance")]
        public Color RadialMenuExpandForeground { get; set; }

        [Description("Indicates color of radial menu item text."), Category("Appearance")]
        public Color RadialMenuItemForeground { get; set; }

        [Description("Indicates color of radial menu item mouse over background."), Category("Appearance")]
        public Color RadialMenuItemMouseOverBackground { get; set; }

        [Category("Appearance"), Description("Indicates color of radial menu item mouse over foreground.")]
        public Color RadialMenuItemMouseOverForeground { get; set; }

        [Category("Appearance"), Description("Indicates background color of the circular menu item type.")]
        public Color CircularBackColor { get; set; }

        [Category("Appearance"), Description("Indicates text color of the circular menu item type.")]
        public Color CircularForeColor { get; set; }

        [Description("Indicates border color of the circular menu item type."), Category("Appearance")]
        public Color CircularBorderColor { get; set; }
    }
}

