namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DefaultEvent("TextChanged"), ToolboxItem(true), DefaultProperty("Text"), ToolboxBitmap(typeof(ComboTree), "Controls.ComboTree.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.ComboTreeDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultBindingProperty("Text")]
    public class ComboTree : PopupItemControl, IInputButtonControl, ICommandSource
    {
        private FastReport.DevComponents.AdvTree.AdvTree _AdvTree;
        private ButtonItem _PopupItem;
        private static string _DropDownItemContainerName;
        private static string _DropDownControlContainerName;
        private Color _FocusHighlightColor;
        private bool _FocusHighlightEnabled;
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private EventHandler TextAlignChanged;
        private AdvTreeNodeCancelEventHandler SelectionChanging;
        private AdvTreeNodeEventHandler SelectionChanged;
        private EventHandler DataSourceChanged;
        private EventHandler DisplayMembersChanged;
        private TreeConvertEventHandler Format;
        private EventHandler FormattingEnabledChanged;
        private EventHandler FormatStringChanged;
        private EventHandler FormatInfoChanged;
        private DataNodeEventHandler DataNodeCreated;
        private DataNodeEventHandler GroupNodeCreated;
        private EventHandler ValueMemberChanged;
        private EventHandler SelectedValueChanged;
        private EventHandler SelectedIndexChanged;
        private DataColumnEventHandler DataColumnCreated;
        private bool _SelectionClosesPopup;
        private string _SelectedDisplayMember;
        private List<BindingMemberInfo> _DisplayMembers;
        private object _DataSource;
        private bool _FormattingEnabled;
        private string _FormatString;
        private IFormatProvider _FormatInfo;
        private bool _InSetDataConnection;
        private Hashtable _Converters;
        private string _ParentFieldNames;
        private string _GroupingMembers;
        private ElementStyle _GroupNodeStyle;
        private CurrencyManager _DataManager;
        private bool _IsDataSourceInitEventHooked;
        private bool _IsDataSourceInitialized;
        private static TypeConverter stringTypeConverter;
        private BindingMemberInfo _ValueMember;
        private Font _WatermarkFont;
        private Color _WatermarkColor;
        private bool _WatermarkEnabled;
        private string _WatermarkText;
        private eTextAlignment _WatermarkAlignment;
        private ElementStyle _BackgroundStyle;
        private InputButtonSettings _ButtonDropDown;
        private InputButtonSettings _ButtonClear;
        private InputButtonSettings _ButtonCustom;
        private InputButtonSettings _ButtonCustom2;
        private VisualGroup _ButtonGroup;
        private bool _MouseOver;
        private bool _EnterKeyTogglesPopup;
        private bool _KeyboardSearchEnabled;
        private bool _KeyboardSearchNoSelectionAllowed;
        private Timer _SearchBufferExpireTimer;
        private int _SearchBufferExpireTimeout;
        private string _SearchBuffer;
        private bool _InternalSizeUpdate;
        private Control _PreviousDropDownControlParent;
        private bool _ShowingPopup;
        private DateTime _CloseTime;
        private Point? _PopupLocation;
        private Control _DropDownControl;
        private int _DropDownHeight;
        private int _DropDownWidth;
        private Color _DisabledBackColor;
        private ICommand _Command;
        private object _CommandParameter;
        private string _LicenseKey;

        public event CancelEventHandler ButtonClearClick;

        public event EventHandler ButtonCustom2Click;

        public event EventHandler ButtonCustomClick;

        public event CancelEventHandler ButtonDropDownClick;

        [Description("Occurs when ColumnHeader is automatically created by control as result of data binding and provides you with opportunity to modify it.")]
        public event DataColumnEventHandler DataColumnCreated;

        [Description("Occurs when a Node for an data-bound object item has been created and provides you with opportunity to modify the node")]
        public event DataNodeEventHandler DataNodeCreated;

        [Description("Occurs when the DataSource changes.")]
        public event EventHandler DataSourceChanged;

        [Description("Occurs when the DisplayMembers property changes")]
        public event EventHandler DisplayMembersChanged;

        [Description("Occurs when the control is bound to a data value that need to be converted.")]
        public event TreeConvertEventHandler Format;

        [Description("Occurs when FormatInfo property has changed.")]
        public event EventHandler FormatInfoChanged;

        [Description("Occurs when FormatString property changes.")]
        public event EventHandler FormatStringChanged;

        [Description("Occurs when FormattingEnabled property changes.")]
        public event EventHandler FormattingEnabledChanged;

        [Description("Occurs when a group Node is created as result of GroupingMembers property setting and provides you with opportunity to modify the node")]
        public event DataNodeEventHandler GroupNodeCreated;

        [Description("Occurs when value of SelectedValue property has changed.")]
        public event EventHandler SelectedIndexChanged;

        [Description("Occurs when value of SelectedValue property has changed.")]
        public event EventHandler SelectedValueChanged;

        public event AdvTreeNodeEventHandler SelectionChanged;

        public event AdvTreeNodeCancelEventHandler SelectionChanging;

        [Description("Occurs when the text alignment in text box has changed.")]
        public event EventHandler TextAlignChanged;

        [Description("Occurs when value of ValueMember property has changed.")]
        public event EventHandler ValueMemberChanged;

        static ComboTree();
        public ComboTree();
        protected virtual void ApplyButtonSettings(InputButtonSettings buttonSettings, VisualButton button);
        private bool BindingMemberInfoInDataManager(BindingMemberInfo bindingMemberInfo);
        private void ButtonGroupArrangeInvalid(object sender, EventArgs e);
        private void ButtonGroupRenderInvalid(object sender, EventArgs e);
        private void ButtonGroupRenderMouseHover(object sender, EventArgs e);
        private void ClearButtonClick(object sender, EventArgs e);
        private void ClearButtonKeyClick(object sender, EventArgs e);
        public void CloseDropDown();
        protected virtual VisualItem CreateButton(InputButtonSettings buttonSettings);
        private void CreateButtonGroup();
        private Node CreateGroupNode(NodeCollection parentCollection, string text);
        private Node CreateNode(NodeCollection parentCollection, object item, int itemIndex, List<string> fieldNames);
        private VisualItem[] CreateOrderedButtonList();
        private PaintInfo CreatePaintInfo(Graphics g);
        protected override PopupItem CreatePopupItem();
        protected virtual SortedList CreateSortedButtonList();
        private void CustomButton2Click(object sender, MouseEventArgs e);
        private void CustomButton2KeyClick(object sender, EventArgs e);
        private void CustomButtonClick(object sender, MouseEventArgs e);
        private void CustomButtonKeyClick(object sender, EventArgs e);
        private void DataManager_ItemChanged(object sender, ItemChangedEventArgs e);
        private void DataManager_PositionChanged(object sender, EventArgs e);
        private void DataSourceDisposed(object sender, EventArgs e);
        private void DataSourceInitialized(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void DrawWatermark(Graphics g, Rectangle r);
        private void DropDownButtonKeyClick(object sender, EventArgs e);
        private void DropDownButtonMouseDown(object sender, MouseEventArgs e);
        private void DropDownPopupClose(object sender, EventArgs e);
        protected virtual void ExecuteCommand();
        void IInputButtonControl.InputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        private ElementStyle GetBackgroundStyle(out bool disposeStyle);
        private Rectangle GetButtonsRenderBounds(ElementStyle style);
        private TypeConverter GetFieldConverter(string fieldName);
        public string GetItemText(object item, string fieldName);
        protected object GetPropertyValue(object item, string fieldName);
        protected string GetSelectedDisplayMemberText(Node node);
        private Rectangle GetSelectionRectangle(ElementStyle style, Rectangle clientRect);
        private void InitControl();
        protected override void InvalidateAutoSize();
        private static bool IsCriticalException(Exception ex);
        protected override bool IsInputChar(char charCode);
        private bool IsSimpleType(object current);
        protected override void OnBackColorChanged(EventArgs e);
        protected virtual void OnButtonClearClick(CancelEventArgs e);
        protected virtual void OnButtonCustom2Click(EventArgs e);
        protected virtual void OnButtonCustomClick(EventArgs e);
        protected virtual void OnButtonDropDownClick(CancelEventArgs e);
        protected virtual void OnCommandChanged();
        protected virtual void OnDataColumnCreated(DataColumnEventArgs args);
        protected virtual void OnDataNodeCreated(DataNodeEventArgs dataNodeEventArgs);
        protected virtual void OnDataSourceChanged(EventArgs e);
        protected virtual void OnDisplayMembersChanged(EventArgs e);
        private void OnDropDownSizeChanged();
        protected override void OnEnter(EventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected virtual void OnFormat(TreeConvertEventArgs e);
        protected virtual void OnFormatInfoChanged(EventArgs e);
        protected virtual void OnFormatStringChanged(EventArgs e);
        protected virtual void OnFormattingEnabledChanged(EventArgs e);
        protected virtual void OnGroupingMembersChanged();
        protected virtual void OnGroupNodeCreated(DataNodeEventArgs dataNodeEventArgs);
        protected virtual void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void OnKeyPress(KeyPressEventArgs e);
        protected override void OnKeyUp(KeyEventArgs e);
        protected override void OnLeave(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected virtual void OnParentFieldNamesChanged();
        protected virtual void OnPopupLocationChanged(Point? oldValue, Point? newValue);
        protected override void OnResize(EventArgs e);
        protected override void OnRightToLeftChanged(EventArgs e);
        protected virtual void OnSelectedIndexChanged(EventArgs e);
        protected virtual void OnSelectedValueChanged(EventArgs e);
        protected virtual void OnValueMemberChanged(EventArgs e);
        protected virtual void OnVisualPropertyChanged();
        private Rectangle PaintButtons(Graphics g);
        protected virtual void PaintSelection(Graphics g, Rectangle bounds);
        public override void PerformClick();
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        private bool ProcessKeyboardCharacter(char p);
        protected override bool ProcessMnemonic(char charCode);
        protected override void RecalcSize();
        protected virtual void RecreateButtons();
        public virtual void RefreshItems();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        private void SearchBufferExpireTimerTick(object sender, EventArgs e);
        private void SelectNextNode(eTreeAction action);
        private void SelectNode(Node node, eTreeAction action);
        private void SelectPreviousNode(eTreeAction action);
        private void SetDataConnection(object newDataSource, List<BindingMemberInfo> newDisplayMembers, bool force);
        protected virtual void SetItemCore(int index, object value);
        protected virtual void SetItemsCore(IList items);
        private void SetNodeData(Node node, object item, List<string> fieldNames, int bindingIndex);
        private void SetSelectedIndex(int value);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledBackColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public void ShowDropDown();
        private void TreeAfterNodeSelect(object sender, AdvTreeNodeEventArgs e);
        private void TreeBeforeNodeSelect(object sender, AdvTreeNodeCancelEventArgs e);
        private void TreeNodeMouseDown(object sender, TreeNodeMouseEventArgs e);
        private void UnwireDataSource();
        private void UpdateButtons();
        private void UpdateLayout();
        private void UpdateLayout(PaintInfo p);
        private string UpdateSearchBuffer(string s);
        public void UpdateTreeSize();
        private bool ValidateDisplayMembers(List<BindingMemberInfo> members);
        private void VisualPropertyChanged(object sender, EventArgs e);
        private void WireDataSource();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Node SelectedNode { get; set; }

        [Description("Indicates whether selection change on popup tree closes the popup."), DefaultValue(true), Category("Behavior")]
        public bool SelectionClosesPopup { get; set; }

        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("Indicates field name that holds the text that will be displayed in the control for selected item. When not set all items set in DisplayMembers will be displayed in control."), DefaultValue(""), Category("Data")]
        public string SelectedDisplayMember { get; set; }

        [Obsolete("This property name was misspelled. Use SelectedDisplayMember instead."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public string SelectedDisplayMemeber { get; set; }

        [Category("Data"), Editor("FastReport.DevComponents.DotNetBar.Design.DataMembersSelector, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates comma separated list of property or column names to display on popup tree control"), DefaultValue("")]
        public string DisplayMembers { get; set; }

        [AttributeProvider(typeof(IListSource)), Description("Indicates data source for the ComboTree."), Category("Data"), DefaultValue((string) null), RefreshProperties(RefreshProperties.Repaint)]
        public object DataSource { get; set; }

        [Description("Indicates whether formatting is applied to the DisplayMembers property of the control."), DefaultValue(false)]
        public bool FormattingEnabled { get; set; }

        [Description("Indicates format-specifier characters that indicate how a value is to be displayed."), MergableProperty(false), Editor("System.Windows.Forms.Design.FormatStringEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), DefaultValue("")]
        public string FormatString { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Advanced), DefaultValue((string) null)]
        public IFormatProvider FormatInfo { get; set; }

        [DefaultValue(""), Description("Indicates comma separated field or property names that holds the value that is used to identify node and parent node. Format expected is: FieldNodeId,ParentNodeFieldId. For example if your table represents departments, you have DepartmentId field which uniquely identifies a department and ParentDepartmentId field which identifies parent of the department if any you would set this property to DepartmentId,ParentDepartmentId."), Category("Data")]
        public string ParentFieldNames { get; set; }

        [Description("Indicates comma separated list of field or property names that are used for grouping when data-binding is used"), DefaultValue(""), Category("Data")]
        public string GroupingMembers { get; set; }

        [Category("Node Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Gets or sets default style for the node."), DefaultValue((string) null), Browsable(true)]
        public ElementStyle GroupNodeStyle { get; set; }

        private bool AllowSelection { get; }

        protected CurrencyManager DataManager { get; }

        [Description("Gets or sets the index specifying the currently selected item."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex { get; set; }

        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("property to use as the actual value for the items in the control. Applies to data-binding scenarios. SelectedValue property will return the value of selected node as indicated by this property."), Category("Data"), DefaultValue("")]
        public string ValueMember { get; set; }

        [Bindable(true), Description("Indicates value of the member property specified by the ValueMember property."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Data"), Browsable(false), DefaultValue((string) null)]
        public object SelectedValue { get; set; }

        [DefaultValue((string) null), Browsable(true), Category("Appearance"), Description("Indicates watermark font.")]
        public virtual Font WatermarkFont { get; set; }

        [Browsable(true), Description("Indicates watermark text color."), Category("Appearance")]
        public virtual Color WatermarkColor { get; set; }

        [Description("Indicates whether watermark text is displayed if set for the input items."), DefaultValue(true)]
        public virtual bool WatermarkEnabled { get; set; }

        [DefaultValue(""), Localizable(true), Description("Indicates watermark text displayed on the input control when control is empty."), Category("Watermark")]
        public string WatermarkText { get; set; }

        [Category("Watermark"), Browsable(true), DefaultValue(0), Description("Indicates watermark text alignment.")]
        public eTextAlignment WatermarkAlignment { get; set; }

        [Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus."), DefaultValue(false), Browsable(true)]
        public bool FocusHighlightEnabled { get; set; }

        [Category("Appearance"), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled."), Browsable(true)]
        public Color FocusHighlightColor { get; set; }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets control background style.")]
        public ElementStyle BackgroundStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the button that shows drop-down when clicked."), Category("Buttons")]
        public InputButtonSettings ButtonDropDown { get; }

        [Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom { get; }

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 { get; }

        protected virtual bool IsWatermarkRendered { get; }

        [Description("Indicates whether Enter key when pressed while control has input focus toggles the popup."), DefaultValue(true), Category("Behavior")]
        public bool EnterKeyTogglesPopup { get; set; }

        [Description("Indicates whether keyboard incremental search is enabled."), DefaultValue(true), Category("Behavior")]
        public bool KeyboardSearchEnabled { get; set; }

        [Description("Indicates whether during keyboard search selected node can be set to nothing/null if there is no match found."), DefaultValue(true), Category("Behavior")]
        public bool KeyboardSearchNoSelectionAllowed { get; set; }

        [Category("Behavior"), DefaultValue(0x3e8), Description("Indicates keyboard search buffer expiration timeout.")]
        public int SearchBufferExpireTimeout { get; set; }

        [Category("Behavior"), DefaultValue((string) null), Browsable(false), Description("Indicates the custom popup location for the ComboTree popup"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point? PopupLocation { get; set; }

        [DefaultValue((string) null), Description("Indicates reference of the control that will be displayed on popup that is shown when drop-down button is clicked.")]
        internal Control DropDownControl { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SubItemsCollection DropDownItems { get; }

        private bool RenderButtons { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.AdvTree.AdvTree AdvTree { get; }

        [Description("Indicates height in pixels of the drop-down portion of the ComboTreeBox control."), Category("Behavior"), DefaultValue(0)]
        public int DropDownHeight { get; set; }

        [Category("Behavior"), DefaultValue(0), Description("Indicates width in pixels of the drop-down portion of the ComboTreeBox control.")]
        public int DropDownWidth { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPopupOpen { get; set; }

        [Description("Gets the collection of tree nodes that are assigned to the tree control."), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public NodeCollection Nodes { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Columns"), Description("Gets collection of column headers that appear in the popup tree.")]
        public ColumnHeaderCollection Columns { get; }

        [Description("Indicates whether column headers are visible if they are defined through Columns collection."), DefaultValue(true), Category("Columns")]
        public bool ColumnsVisible { get; set; }

        [DefaultValue(true), Category("Columns"), Description("Indicates whether grid lines are displayed when columns are defined.")]
        public bool GridColumnLines { get; set; }

        [Description("Indicates grid lines color."), Category("Columns")]
        public Color GridLinesColor { get; set; }

        [Category("Columns"), Description(""), DefaultValue(false)]
        public bool GridRowLines { get; set; }

        [Description("Indicates whether node is highlighted when mouse enters the node."), DefaultValue(true), Category("Appearance")]
        public bool HotTracking { get; set; }

        [Description("Indicates node selection box style of popup tree control."), DefaultValue(1), Category("Selection")]
        public eSelectionStyle SelectionBoxStyle { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Images"), Description("Indicates the ImageList that contains the Image objects used by the tree nodes.")]
        public System.Windows.Forms.ImageList ImageList { get; set; }

        [Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the image-list index value of the default image that is displayed by the tree nodes."), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), Category("Images")]
        public int ImageIndex { get; set; }

        [Description("Indicates control background color when control is disabled"), Category("Appearance")]
        public Color DisabledBackColor { get; set; }

        [DefaultValue((string) null), Description("Indicates the command assigned to the item."), Category("Commands")]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        ICommand ICommandSource.Command { get; set; }

        [Description("Indicates user defined data value that can be passed to the command when it is executed."), Localizable(true), DefaultValue((string) null), Category("Commands"), TypeConverter(typeof(StringConverter)), Browsable(true)]
        public object CommandParameter { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }
    }
}

