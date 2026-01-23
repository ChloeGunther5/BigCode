namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), DesignTimeVisible(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class AdvPropertyGridAppearance : Component, INotifyPropertyChanged
    {
        private Color _ErrorHighlightColor;
        private Color _SuccessHighlightColor;
        private ElementStyle _DefaultPropertyStyle;
        private ElementStyle _ReadOnlyPropertyStyle;
        private ElementStyle _ValueChangedPropertyStyle;
        private ElementStyle _DefaultEditCellStyle;
        private ElementStyle _CategoryStyle;
        private Image _PropertyValueErrorImage;
        private PropertyChangedEventHandler PropertyChanged;

        public event PropertyChangedEventHandler PropertyChanged;

        public AdvPropertyGridAppearance();
        private void CategoryStyleChanged(object sender, EventArgs e);
        private void DefaultEditCellStyleChanged(object sender, EventArgs e);
        private void DefaultPropertyStyleChanged(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void OnPropertyChanged(PropertyChangedEventArgs e);
        private void ReadOnlyPropertyStyleChanged(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetErrorHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSuccessHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeErrorHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSuccessHighlightColor();
        private void ValueChangedPropertyStyleChanged(object sender, EventArgs e);

        [Category("Colors"), Description("Indicates color of the node highlight when error has occurred while setting property value.")]
        public Color ErrorHighlightColor { get; set; }

        [Category("Colors"), Description("Indicates color of node highlight when property update was successful.")]
        public Color SuccessHighlightColor { get; set; }

        [Description("Gets or sets default style for property node."), DefaultValue((string) null)]
        public ElementStyle DefaultPropertyStyle { get; set; }

        [DefaultValue((string) null), Description("Gets or sets style for property node when in read-only state.")]
        public ElementStyle ReadOnlyPropertyStyle { get; set; }

        [DefaultValue((string) null), Description("Gets or sets style for property node when in read-only state.")]
        public ElementStyle ValueChangedPropertyStyle { get; set; }

        [DefaultValue((string) null), Description("Indicates style for property node edit cell when displaying unchanged property value.")]
        public ElementStyle DefaultEditCellStyle { get; set; }

        [DefaultValue((string) null), Description("Gets or sets style for property node when in read-only state.")]
        public ElementStyle CategoryStyle { get; set; }

        [Category("Appearance"), Description("Indicates image that is displayed in property name cell when property value has failed the validation."), DefaultValue((string) null)]
        public Image PropertyValueErrorImage { get; set; }
    }
}

