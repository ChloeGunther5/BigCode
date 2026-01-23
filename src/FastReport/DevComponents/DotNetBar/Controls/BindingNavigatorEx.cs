namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DefaultProperty("BindingSource"), ClassInterface(ClassInterfaceType.AutoDispatch), Designer("FastReport.DevComponents.DotNetBar.Design.BindingNavigatorExDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(BindingNavigatorEx), "Controls.BindingNavigatorEx.ico"), ToolboxItem(true), DefaultEvent("RefreshItems"), Description("DotNetBar Binding Navigator Control")]
    public class BindingNavigatorEx : Bar, ISupportInitialize
    {
        private ButtonItem _AddNewButton;
        private bool _AddNewItemUserEnabled;
        private System.Windows.Forms.BindingSource _BindingSource;
        private LabelItem _CountLabel;
        private string _CountLabelFormat;
        private ButtonItem _DeleteButton;
        private bool _DeleteButtonUserEnabled;
        private bool _Initializing;
        private ButtonItem _MoveFirstButton;
        private ButtonItem _MoveLastButton;
        private ButtonItem _MoveNextButton;
        private ButtonItem _MovePreviousButton;
        private TextBoxItem _PositionTextBox;
        private bool _IsDisposing;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public BindingNavigatorEx();
        public BindingNavigatorEx(bool addStandardItems);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public BindingNavigatorEx(IContainer container);
        public BindingNavigatorEx(System.Windows.Forms.BindingSource bindingSource);
        private void AcceptNewPosition();
        public virtual void AddDefaultItems();
        private void CancelNewPosition();
        protected override void Dispose(bool disposing);
        private void OnAddNew(object sender, EventArgs e);
        private void OnAddNewItemEnabledChanged(object sender, EventArgs e);
        private void OnBindingSourceListChanged(object sender, ListChangedEventArgs e);
        private void OnBindingSourceStateChanged(object sender, EventArgs e);
        private void OnDelete(object sender, EventArgs e);
        private void OnDeleteItemEnabledChanged(object sender, EventArgs e);
        private void OnMoveFirst(object sender, EventArgs e);
        private void OnMoveLast(object sender, EventArgs e);
        private void OnMoveNext(object sender, EventArgs e);
        private void OnMovePrevious(object sender, EventArgs e);
        private void OnPositionKey(object sender, KeyEventArgs e);
        private void OnPositionLostFocus(object sender, EventArgs e);
        protected virtual void OnRefreshState();
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        protected virtual void RefreshState();
        private void RefreshStateInternal();
        void ISupportInitialize.BeginInit();
        void ISupportInitialize.EndInit();
        public bool Validate();
        private void WireUpBindingSource(ref System.Windows.Forms.BindingSource oldBindingSource, System.Windows.Forms.BindingSource newBindingSource);
        private void WireUpButton(ref ButtonItem oldButton, ButtonItem newButton, EventHandler clickHandler);
        private void WireUpLabel(ref LabelItem oldLabel, LabelItem newLabel);
        private void WireUpTextBox(ref TextBoxItem oldTextBox, TextBoxItem newTextBox, KeyEventHandler keyUpHandler, EventHandler lostFocusHandler);

        [Category("Items"), DefaultValue((string) null), TypeConverter(typeof(ReferenceConverter)), Description("BindingNavigatorAddNewItemPropDescr")]
        public ButtonItem AddNewRecordButton { get; set; }

        [DefaultValue((string) null), Category("Data"), TypeConverter(typeof(ReferenceConverter)), Description("Gets or sets the binding source for the navigator.")]
        public System.Windows.Forms.BindingSource BindingSource { get; set; }

        [Description("Indicates label which represents the items count."), Category("Items"), TypeConverter(typeof(ReferenceConverter))]
        public LabelItem CountLabel { get; set; }

        [Description("Indicates the format string for the label which displays the number of items bound."), Category("Appearance")]
        public string CountLabelFormat { get; set; }

        [Description("Indicates item which deletes current record."), Category("Items"), DefaultValue((string) null), TypeConverter(typeof(ReferenceConverter))]
        public ButtonItem DeleteButton { get; set; }

        [TypeConverter(typeof(ReferenceConverter)), DefaultValue((string) null), Description("Indicates item which moves to first record."), Category("Items")]
        public ButtonItem MoveFirstButton { get; set; }

        [DefaultValue((string) null), TypeConverter(typeof(ReferenceConverter)), Category("Items"), Description("Indicates item which moves to last record.")]
        public ButtonItem MoveLastButton { get; set; }

        [TypeConverter(typeof(ReferenceConverter)), DefaultValue((string) null), Category("Items"), Description("Indicates item which moves to next record")]
        public ButtonItem MoveNextButton { get; set; }

        [Category("Items"), DefaultValue((string) null), Description("Indicates item which moves to previous record"), TypeConverter(typeof(ReferenceConverter))]
        public ButtonItem MovePreviousButton { get; set; }

        [Category("Items"), Description("Indicates text-box which shows current position."), TypeConverter(typeof(ReferenceConverter)), DefaultValue((string) null)]
        public TextBoxItem PositionTextBox { get; set; }
    }
}

