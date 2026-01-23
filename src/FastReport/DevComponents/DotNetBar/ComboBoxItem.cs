namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DefaultEvent("Click"), DesignTimeVisible(false), ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.ComboBoxItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class ComboBoxItem : ImageItem, IPersonalizedMenuItem
    {
        private FastReport.DevComponents.DotNetBar.Controls.ComboBoxEx m_ComboBox;
        private int m_ComboWidth;
        private bool m_MouseOver;
        private bool m_AlwaysShowCaption;
        private bool m_FontCombo;
        private eMenuVisibility m_MenuVisibility;
        private bool m_RecentlyUsed;
        internal bool _CopyInProgress;
        private bool m_PreventEnterBeep;
        private EventHandler ComboBoxTextChanged;
        private EventHandler SelectedIndexChanged;
        private Color _LabelForeColor;
        private bool _SettingText;
        private string _Caption;

        public event EventHandler ComboBoxTextChanged;

        public event EventHandler SelectedIndexChanged;

        public ComboBoxItem();
        public ComboBoxItem(string sName);
        public ComboBoxItem(string sName, string ItemText);
        private void ComboBoxVisibleChanged(object sender, EventArgs e);
        private void ComboDropDownChange(object sender, bool bExpanded);
        private void ComboGotFocus(object sender, EventArgs e);
        private void ComboKeyDown(object sender, KeyEventArgs e);
        private void ComboLostFocus(object sender, EventArgs e);
        private void ComboMouseEnter(object sender, EventArgs e);
        private void ComboMouseHover(object sender, EventArgs e);
        private void ComboMouseLeave(object sender, EventArgs e);
        private void ComboSelChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override AccessibleObject CreateAccessibilityInstance();
        private void CreateComboBox();
        private void CustomizeChanged();
        public override void Deserialize(ItemSerializationContext context);
        protected override void Dispose(bool disposing);
        protected virtual Font GetFont();
        private Size GetMaxImageSize();
        private eTextFormat GetStringFormat();
        private void InternalComboTextChanged(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseEnter();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave();
        protected internal override bool IsAnyOnHandle(IntPtr iHandle);
        protected internal override void OnAfterItemRemoved(BaseItem item);
        protected virtual void OnComboBoxTextChanged(EventArgs e);
        protected internal override void OnContainerChanged(object objOldContainer);
        protected override void OnDesignModeChanged();
        protected override void OnDisplayedChanged();
        protected override void OnEnabledChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void OnGotFocus();
        protected override void OnIsOnCustomizeDialogChanged();
        protected override void OnIsOnCustomizeMenuChanged();
        protected override void OnStyleChanged();
        protected override void OnTextChanged();
        protected internal override void OnVisibleChanged(bool newValue);
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        public override void ReleaseFocus();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLabelForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        protected internal override void Serialize(ItemSerializationContext context);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDropDownWidth();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLabelForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public override string ToString();
        private void UpdateControlLocation();

        [Category("Accessibility"), Browsable(true), Description("Gets or sets the accessible role of the item."), DefaultValue(0x2e)]
        public override System.Windows.Forms.AccessibleRole AccessibleRole { get; set; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), Description("Indicates whether combo box generates the audible alert when Enter key is pressed."), DefaultValue(false)]
        public bool PreventEnterBeep { get; set; }

        [Category("Columns"), Description("Indicates color of combo box label.")]
        public Color LabelForeColor { get; set; }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Rectangle Bounds { get; set; }

        [Category("Layout"), Browsable(true), Description("Indicates width of the of the drop-down portion of a combo box.")]
        public int DropDownWidth { get; set; }

        [DefaultValue(0), Category("Layout"), Browsable(true), Description("Indicates height of the of the drop-down portion of a combo box.")]
        public int DropDownHeight { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates the Width of the combo box part of the item."), DefaultValue(0x40)]
        public int ComboWidth { get; set; }

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Controls.ComboBoxEx ComboBoxEx { get; }

        [Description("Indicates whether item caption is always shown."), Browsable(true), DevCoBrowsable(true), Category("Behavior"), DefaultValue(false)]
        public bool AlwaysShowCaption { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ComboItemsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Data"), DevCoBrowsable(true), Browsable(true)]
        public ComboBox.ObjectCollection Items { get; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue(2), Description("Gets or sets a value specifying the style of the combo box.")]
        public ComboBoxStyle DropDownStyle { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(0)]
        public int SelectionStart { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(0)]
        public int SelectionLength { get; set; }

        [DefaultValue(""), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedText { get; set; }

        [Browsable(false), DefaultValue((string) null), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedItem { get; set; }

        [DefaultValue(-1), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Behavior"), Description("Automatically loads all the fonts available into the combo box."), DefaultValue(false)]
        public bool FontCombo { get; set; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue(15), Description("Indicates the height of an item in the combo box.")]
        public int ItemHeight { get; set; }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), Description("Indicates item's visiblity when on pop-up menu."), DefaultValue(0)]
        public eMenuVisibility MenuVisibility { get; set; }

        [Browsable(false), DefaultValue(false)]
        public bool RecentlyUsed { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Obsolete("Please use Text property instead to access ComboBox text.")]
        public virtual string ControlText { get; set; }

        [Category("Appearance"), Browsable(true), Description("The text contained in the underlining Control portion of the item."), DefaultValue("")]
        public override string Text { get; set; }

        [DefaultValue(""), Category("Appearance"), Description("Indicates the item Caption displayed next to the combo box."), Localizable(true)]
        public string Caption { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Data"), Description("Indicates string that specifies the property of the data source whose contents you want to display."), DefaultValue("")]
        public virtual string DisplayMember { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies whether combo box is drawn using themes when running on OS that supports themes like Windows XP.")]
        public override bool ThemeAware { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool IsWindowed { get; }

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates watermark font."), Browsable(true)]
        public Font WatermarkFont { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates watermark text color.")]
        public Color WatermarkColor { get; set; }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled { get; set; }

        [Localizable(true), DefaultValue(""), Browsable(true), Category("Appearance"), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText { get; set; }

        [Description("Indicates watermark hiding behaviour."), Category("Behavior"), DefaultValue(0)]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [ParenthesizePropertyName(true), RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ControlBindingsCollection DataBindings { get; }

        [Browsable(true), DefaultValue(false), Category("Appearance"), Description("Indicates the appearance of the control.")]
        public bool IsStandalone { get; set; }
    }
}

