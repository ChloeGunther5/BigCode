namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;

    [ToolboxItem(false), DesignTimeVisible(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class InputButtonSettings : IComparable
    {
        private IInputButtonControl _Parent;
        private bool _Visible;
        private bool _Enabled;
        private int _DisplayPosition;
        private System.Drawing.Image _Image;
        private string _Text;
        private bool _Checked;
        private VisualItem _ItemReference;
        private eShortcut _Shortcut;
        private string _Tooltip;
        private string _Symbol;
        private Color _SymbolColor;

        public InputButtonSettings();
        public InputButtonSettings(IInputButtonControl parent);
        internal void CopyToItem(InputButtonSettings copy);
        private void NotifyParent();
        private void OnCheckedChanged();
        private void OnDisplayPositionChanged();
        private void OnImageChanged();
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        private void OnTextChanged();
        private void OnVisibleChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor();
        int IComparable.CompareTo(object obj);

        [Description("Indicates whether button is visible."), DefaultValue(false)]
        public bool Visible { get; set; }

        [DefaultValue(true), Description("Indicates whether button is enabled.")]
        public bool Enabled { get; set; }

        [Description("Indicates display position index of the button."), DefaultValue(0), Localizable(true)]
        public int DisplayPosition { get; set; }

        [DefaultValue((string) null), Localizable(true), Description("Indicates image displayed on the face of the button.")]
        public System.Drawing.Image Image { get; set; }

        [Localizable(true), DefaultValue(""), Description("Input text displayed on the input button face.")]
        public string Text { get; set; }

        [Description("Gets or sets whether button is checked."), DefaultValue(false)]
        public bool Checked { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VisualItem ItemReference { get; set; }

        [Description("Indicates shortcut key which when pressed triggers button click event or its default function."), DefaultValue(0)]
        public eShortcut Shortcut { get; set; }

        [Category("Appearance"), DefaultValue(""), Description("Indicates tooltip displayed for the button when mouse hovers over it."), Localizable(true)]
        public string Tooltip { get; set; }

        [DefaultValue(""), Category("Appearance"), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Symbol { get; set; }

        [Description("Indicates color of the Symbol."), Category("Appearance")]
        public Color SymbolColor { get; set; }
    }
}

