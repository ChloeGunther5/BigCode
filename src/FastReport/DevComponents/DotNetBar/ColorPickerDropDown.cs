namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.ColorPickerItem;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [DefaultEvent("SelectedColorChanged")]
    public class ColorPickerDropDown : ButtonItem
    {
        private EventHandler SelectedColorChanged;
        private ColorPreviewEventHandler ColorPreview;
        private CancelObjectValueEventHandler BeforeColorDialog;
        private bool m_ColorsInitialized;
        private bool m_DisplayThemeColors;
        private bool m_DisplayStandardColors;
        private bool m_DisplayMoreColors;
        private bool m_Localized;
        private string m_ThemeColorsLabel;
        private string m_StandardColorsLabel;
        private string m_MoreColorsLabel;
        private Color m_SelectedColor;
        private Rectangle m_SelectedColorRectangle;
        private bool m_SelectedImageCreated;
        private IWin32Window _OwnerWindow;
        private ColorItem[][] _CustomThemeColors;
        private ColorItem[][] _CustomStandardColors;

        public event CancelObjectValueEventHandler BeforeColorDialog;

        [Description("Occurs when mouse is moving over the colors presented by the color picker")]
        public event ColorPreviewEventHandler ColorPreview;

        [Description("Occurs when color is chosen from drop-down color picker or from Custom Colors dialog box.")]
        public event EventHandler SelectedColorChanged;

        public ColorPickerDropDown();
        public ColorPickerDropDown(string sItemName);
        public ColorPickerDropDown(string sItemName, string ItemText);
        private void AddColors(ArrayList colors);
        private void ColorItemClick(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem c);
        public DialogResult DisplayMoreColorsDialog();
        private ColorItem GetColorItem(string color);
        private ColorItem GetColorItemBottom(string color);
        private ColorItem GetColorItemMiddle(string color);
        private ColorItem GetColorItemTop(string color);
        protected virtual ArrayList GetStandardColors();
        protected virtual ArrayList GetThemeColors();
        private void InitializeColorDropDown();
        public void InvokeColorPreview(ColorPreviewEventArgs e);
        private void LoadResources();
        private void LocalizeDialog(CustomColorDialog d);
        private void LocalizeDialog(CustomColorDialogMetro d);
        private void MoreColorsButtonClick(object sender, EventArgs e);
        protected virtual void OnBeforeColorDialog(CancelObjectValueEventArgs e);
        protected virtual void OnColorPreview(ColorPreviewEventArgs e);
        protected override void OnCommandChanged();
        protected override void OnPopupOpen(PopupOpenEventArgs e);
        protected virtual void OnSelectedColorChanged(EventArgs e);
        protected override void OnStyleChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedColorImageRectangle();
        private void SetSelectedColor(Color c);
        private void SetSelectedColor(Color c, bool raiseClick);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectedColorImageRectangle();
        protected override bool ShouldSerializeSubItems();
        public void UpdateSelectedColorImage();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false)]
        public Color SelectedColor { get; set; }

        [DevCoSerialize, Browsable(true), Category("Appearance"), Description("Indicates whether theme colors are displayed on drop-down."), DefaultValue(true), DevCoBrowsable(true)]
        public bool DisplayThemeColors { get; set; }

        [Browsable(true), DevCoSerialize, Category("Appearance"), Description("Indicates whether standard colors are displayed on drop-down."), DefaultValue(true), DevCoBrowsable(true)]
        public bool DisplayStandardColors { get; set; }

        [DevCoSerialize, Description("Indicates more colors menu item is visible which allows user to open Custom Colors dialog box."), DefaultValue(true), DevCoBrowsable(true), Browsable(true), Category("Appearance")]
        public bool DisplayMoreColors { get; set; }

        [Browsable(true), Description("Indicates rectangle in Image coordinates where selected color will be painted. Property will have effect only if Image property is used to set the image."), Category("Behaviour")]
        public Rectangle SelectedColorImageRectangle { get; set; }

        [Browsable(false)]
        public bool ColorsInitialized { get; }

        [DefaultValue((string) null), Browsable(false)]
        public IWin32Window OwnerWindow { get; set; }

        [Description("Array of ColorItem objects that will be used as theme colors instead of built-in color palette."), DefaultValue((string) null), Category("Colors")]
        public ColorItem[][] CustomThemeColors { get; set; }

        [Category("Colors"), Description("Array of ColorItem objects that will be used as standard colors instead of built-in color palette."), DefaultValue((string) null)]
        public ColorItem[][] CustomStandardColors { get; set; }

        protected override bool ShouldAutoExpandOnClick { get; }
    }
}

