namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.CheckBoxItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false), DesignTimeVisible(false), DefaultEvent("Click")]
    public class CheckBoxItem : BaseItem
    {
        private bool m_Checked;
        private eCheckBoxStyle m_CheckBoxStyle;
        private Size m_CheckSignSize;
        private eCheckBoxPosition m_CheckBoxPosition;
        private int m_CheckTextSpacing;
        private int m_VerticalPadding;
        private bool m_MouseDown;
        private bool m_MouseOver;
        private bool m_TextVisible;
        private Color m_TextColor;
        private bool m_ThreeState;
        private System.Windows.Forms.CheckState m_CheckState;
        private CheckBoxChangeEventHandler CheckedChanging;
        private CheckBoxChangeEventHandler CheckedChanged;
        private EventHandler CheckStateChanged;
        private EventHandler CheckedBindableChanged;
        private bool _AutoCheck;
        private Size _TextSize;
        private bool _EnableMarkup;
        private Image _CheckBoxImageChecked;
        private Image _CheckBoxImageUnChecked;
        private Image _CheckBoxImageIndeterminate;

        public event EventHandler CheckedBindableChanged;

        public event CheckBoxChangeEventHandler CheckedChanged;

        public event CheckBoxChangeEventHandler CheckedChanging;

        public event EventHandler CheckStateChanged;

        public CheckBoxItem();
        public CheckBoxItem(string sItemName);
        public CheckBoxItem(string sItemName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        internal Size GetCheckSignSize();
        internal void InternalCopyToItem(CheckBoxItem copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseEnter();
        public override void InternalMouseLeave();
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected virtual void InvokeCheckedChanged(CheckBoxChangeEventArgs e);
        protected virtual void InvokeCheckedChanging(CheckBoxChangeEventArgs e);
        private void OnAutoCheckChanged(bool oldValue, bool newValue);
        private void OnCheckBoxImageChanged();
        protected virtual void OnCheckedBindableChanged(EventArgs eventArgs);
        protected virtual void OnCheckedChanged(eEventSource source);
        protected virtual void OnCheckStateChanged(EventArgs eventArgs);
        protected override void OnCommandChanged();
        public override void Paint(ItemPaintArgs p);
        public override void RaiseClick(eEventSource source);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCheckSignSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        public virtual void SetChecked(bool newValue, eEventSource source);
        public virtual void SetChecked(System.Windows.Forms.CheckState newValue, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCheckSignSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();

        [DefaultValue(true), Description("Indicates whether the Checked values and the item appearance are automatically changed when the Check-Box is clicked."), Category("Behavior")]
        public bool AutoCheck { get; set; }

        internal int CheckTextSpacing { get; }

        internal int VerticalPadding { get; set; }

        [Description("Indicates size of the check or radio sign. Default value is 13x13."), Category("Appearance")]
        public Size CheckSignSize { get; set; }

        internal Size TextSize { get; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DefaultValue(""), Category("Appearance"), Description("The text contained in the item."), Localizable(true)]
        public override string Text { get; set; }

        protected override bool IsMarkupSupported { get; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup { get; set; }

        [Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates whether text assigned to the check box is visible.")]
        public bool TextVisible { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates text color.")]
        public Color TextColor { get; set; }

        [Browsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates appearance style of the item. Default value is CheckBox. Item can also assume the style of radio-button.")]
        public eCheckBoxStyle CheckBoxStyle { get; set; }

        [Description("Indicates the check box position relative to the text."), Browsable(true), DefaultValue(0), Category("Appearance")]
        public eCheckBoxPosition CheckBoxPosition { get; set; }

        [Browsable(false)]
        public bool IsMouseOver { get; internal set; }

        [Browsable(false)]
        public bool IsMouseDown { get; internal set; }

        [DefaultValue(false), Browsable(true), RefreshProperties(RefreshProperties.All), Category("Appearance"), Description("Indicates whether item is checked or not."), Bindable(false)]
        public virtual bool Checked { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false), Bindable(true), Category("Appearance"), Description("Indicates whether item is checked or not."), RefreshProperties(RefreshProperties.All)]
        public virtual bool CheckedBindable { get; set; }

        [Description("Indicates whether the CheckBox will allow three check states rather than two."), Browsable(true), Category("Behavior"), DefaultValue(false)]
        public bool ThreeState { get; set; }

        [Category("Behavior"), Bindable(true), Browsable(true), DefaultValue(0), RefreshProperties(RefreshProperties.All), Description("Specifies the state of a control, such as a check box, that can be checked, unchecked, or set to an indeterminate state")]
        public System.Windows.Forms.CheckState CheckState { get; set; }

        [DefaultValue((string) null), Description("Indicates custom image that is displayed instead default check box representation when check box is checked"), Category("CheckBox Images")]
        public Image CheckBoxImageChecked { get; set; }

        [DefaultValue((string) null), Description("Indicates custom image that is displayed instead default check box representation when check box is unchecked"), Category("CheckBox Images")]
        public Image CheckBoxImageUnChecked { get; set; }

        [Description("Indicates custom image that is displayed instead default check box representation when check box is in indeterminate state"), DefaultValue((string) null), Category("CheckBox Images")]
        public Image CheckBoxImageIndeterminate { get; set; }
    }
}

