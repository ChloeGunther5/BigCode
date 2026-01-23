namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(true), ToolboxBitmap(typeof(AdvPropertyGrid), "AdvPropertyGrid.ico")]
    public class AdvPropertyGrid : ContainerControl, INotifyPropertyChanged, IPropertyGridLocalizer, IPropertyElementStyleProvider, ISupportInitialize
    {
        private const string STR_DefaultNodeStyle = "DefaultNodeStyle";
        private Bar _Toolbar;
        private FastReport.DevComponents.AdvTree.AdvTree _PropertyTree;
        private ExpandableSplitter _ExpandableSplitter;
        private PanelControl _HelpPanel;
        private FastReport.DevComponents.DotNetBar.SuperTooltip _SuperTooltip;
        private ElementStyle _CategoryStyle;
        private ElementStyle _ReadOnlyStyle;
        private ElementStyle _ValueChangedStyle;
        private ElementStyle _DefaultEditCellStyle;
        private AdvPropertyGridLocalization _SystemText;
        private TextBoxItem _SearchTextBox;
        private ButtonItem _CategoryToolbarButton;
        private ButtonItem _SortToolbarButton;
        private bool _IsFiltered;
        private List<Node> _HiddenNodes;
        private PropertyNode _EditedNode;
        private LocalizeEventHandler Localize;
        private PropertyErrorTooltipEventHandler PrepareErrorSuperTooltip;
        private ConvertValueEventHandler ConvertPropertyValueToString;
        private ConvertValueEventHandler ConvertFromStringToPropertyValue;
        private PropertyValueListEventHandler ProvidePropertyValueList;
        private ProvideUITypeEditorEventHandler ProvideUITypeEditor;
        private PropertyChangedEventHandler PropertyValueChanged;
        private PropertyValueChangingEventHandler PropertyValueChanging;
        private ValidatePropertyValueEventHandler ValidatePropertyValue;
        private EventHandler PropertiesLoaded;
        private object[] _SelectedObjects;
        private AttributeCollection _BrowsableAttributes;
        private bool _ReloadPending;
        private static bool _HighlightPropertyOnUpdate;
        private string[] _IgnoredProperties;
        private string[] _IgnoredCategories;
        private AdvPropertyGridAppearance _Appearance;
        private PropertySettingsCollection _PropertySettings;
        private ePropertySort _PropertySort;
        private ePropertyGridHelpType _HelpType;
        private bool _ToolbarVisible;
        private bool _SearchBoxVisible;
        private bool _TabKeyNavigation;
        private static char _PasswordChar;
        private ePropertySort _SubPropertiesDefaultSort;
        private PropertyChangedEventHandler PropertyChanged;
        private bool _IsInitializing;

        [Description("Occurs when text entered by user is being converted to typed property value to be assigned to the property.")]
        public event ConvertValueEventHandler ConvertFromStringToPropertyValue;

        [Description("Occurs when property value is being converted to text representation for display.")]
        public event ConvertValueEventHandler ConvertPropertyValueToString;

        [Description("Occurs when property grid needs property names translated for UI.")]
        public event LocalizeEventHandler Localize;

        [Description("Occurs when Super Tooltip that is displayed for the error that occurred when property is being set is being assigned to a property node.")]
        public event PropertyErrorTooltipEventHandler PrepareErrorSuperTooltip;

        [Description("Occurs after properties have been loaded into the property grid.")]
        public event EventHandler PropertiesLoaded;

        public event PropertyChangedEventHandler PropertyChanged;

        [Description("Occurs when user changes the value of the property in property grid.")]
        public event PropertyChangedEventHandler PropertyValueChanged;

        [Description("Occurs before property value entered by the user is set on the property. You can cancel internal assignment by property grid by setting Handled=true on event arguments.")]
        public event PropertyValueChangingEventHandler PropertyValueChanging;

        [Description("Occurs when property looks for the list of valid values for the property to show on either drop-down or use in auto-complete list.")]
        public event PropertyValueListEventHandler ProvidePropertyValueList;

        [Description("Occurs when property node needs the UITypeEditor for the property. You can handle this event and provide your own UITypeEditor to be used instead of the one specified on the property.")]
        public event ProvideUITypeEditorEventHandler ProvideUITypeEditor;

        [Description("Occurs when users changes the property value and attempts to commit the changes. This even allows you to validate the value and show error message if value is invalid and cancel its application.")]
        public event ValidatePropertyValueEventHandler ValidatePropertyValue;

        static AdvPropertyGrid();
        public AdvPropertyGrid();
        private void AppearancePropertyChanged(object sender, PropertyChangedEventArgs e);
        public void BeginInit();
        internal static void ClearPropertyNode(Node node, AdvPropertyGrid propertyGrid);
        private void ClearPropertyTree();
        public void CollapseAllGridItems();
        public bool CommitEdit();
        private ExpandableSplitter CreateExpandableSplitter();
        private PanelControl CreateHelpPanel();
        private FastReport.DevComponents.AdvTree.AdvTree CreatePropertyTree();
        private FastReport.DevComponents.DotNetBar.SuperTooltip CreateSuperTooltip();
        private Bar CreateToolbar();
        protected override void Dispose(bool disposing);
        private void DisposeStyleFont(ElementStyle style);
        public void EndInit();
        public void ExpandAllGridItems();
        string IPropertyGridLocalizer.GetCategoryName(string categoryName);
        string IPropertyGridLocalizer.GetErrorTooltipMessage(string message);
        string IPropertyGridLocalizer.GetPropertyName(string propertyName);
        private void FilterNodes(NodeCollection nodeCollection, List<Node> hiddenNodes, string searchText);
        private static Node FindPropertyNodeByText(FastReport.DevComponents.AdvTree.AdvTree advTree, string text, Node startFromNode, bool ignoreCase);
        private Node GetNextPropertyNode();
        private Node GetPreviousPropertyNode();
        public PropertyNode GetPropertyNode(string propertyName);
        internal PropertyNodeFactory GetPropertyNodeFactory();
        private PropertyParser GetPropertyParser(object selectedObject);
        private PropertyParser GetPropertyParser(object[] selectedObjects);
        internal void InvokeConvertFromStringToPropertyValue(ConvertValueEventArgs e);
        internal void InvokeConvertPropertyValueToString(ConvertValueEventArgs e);
        internal void InvokePrepareErrorSuperTooltip(SuperTooltipInfo info, string propertyName, Exception exception, object value);
        public void InvokePropertyValueChanged(string propertyName, object newValue, object oldValue);
        internal bool InvokePropertyValueChanging(string propertyName, object newValue, PropertyDescriptor propertyDesc, string propertyPath);
        internal void InvokeProvidePropertyValueList(PropertyValueListEventArgs e);
        internal void InvokeProvideUITypeEditor(ProvideUITypeEditorEventArgs e);
        internal void InvokeValidatePropertyValue(ValidatePropertyValueEventArgs args);
        protected virtual void OnConvertFromStringToPropertyValue(ConvertValueEventArgs e);
        protected virtual void OnConvertPropertyValueToString(ConvertValueEventArgs e);
        protected override void OnFontChanged(EventArgs e);
        private void OnHelpTypeChanged(ePropertyGridHelpType oldValue, ePropertyGridHelpType newValue);
        protected virtual void OnPrepareErrorSuperTooltip(PropertyErrorTooltipEventArgs e);
        protected virtual void OnPropertiesLoaded(EventArgs e);
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        internal void OnPropertyIsEditingChanged(PropertyNode node);
        private void OnPropertySortChanged(ePropertySort oldValue, ePropertySort newValue);
        protected virtual void OnPropertyValueChanged(string propertyName);
        protected virtual void OnPropertyValueChanging(PropertyValueChangingEventArgs e);
        protected virtual void OnProvidePropertyValueList(PropertyValueListEventArgs e);
        protected virtual void OnProvideUITypeEditor(ProvideUITypeEditorEventArgs e);
        private void OnSearchBoxVisibleChanged(bool oldValue, bool newValue);
        private void OnSelectedObjectsChanged(object[] oldValue, object[] newValue);
        protected virtual void OnSubPropertiesDefaultSortChanged(ePropertySort oldValue, ePropertySort newValue);
        private void OnToolbarVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnValidatePropertyValue(ValidatePropertyValueEventArgs e);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        private void PropertySettingChanged(object sender, PropertyChangedEventArgs e);
        internal void PropertySettingsItemAdded(FastReport.DevComponents.DotNetBar.PropertySettings item);
        internal void PropertySettingsItemRemoved(FastReport.DevComponents.DotNetBar.PropertySettings item);
        private void PropertyTreeBeforeNodeSelect(object sender, AdvTreeNodeCancelEventArgs e);
        private void PropertyTreeColumnResized(object sender, EventArgs e);
        private void PropertyTreeDoubleClick(object sender, EventArgs e);
        private void PropertyTreeKeyPress(object sender, KeyPressEventArgs e);
        private void PropertyTreeLeave(object sender, EventArgs e);
        public void RefreshProperties();
        public void RefreshPropertyValues();
        internal void RefreshPropertyValues(Node parentNode);
        private void Reload(bool selectedObjectChanged);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetIgnoredCategories();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetIgnoredProperties();
        private void SearchTextBoxGotFocus(object sender, EventArgs e);
        private void SearchTextChanged(object sender);
        private void SelectedObjectPropertyChanged(object sender, PropertyChangedEventArgs e);
        public void SetPropertyColumnWidth(int columnIndex, int width);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeIgnoredCategories();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeIgnoredProperties();
        private void SortToolbarButtonOptionGroupChanging(object sender, OptionGroupChangingEventArgs e);
        private void SystemTextPropertyChanged(object sender, PropertyChangedEventArgs e);
        public void UpdatePropertyValue(string propertyName);
        private void UpdatePropertyValue(Node item, string propertyName);
        private void UpdateRelativeTreeColumnWidth();

        internal bool HasValidatePropertyValueHandlers { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public object[] SelectedObjects { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public object SelectedObject { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Advanced)]
        public AttributeCollection BrowsableAttributes { get; set; }

        public static bool HighlightPropertyOnUpdate { get; set; }

        [Category("Behavior"), Description("List of property names that are not loaded into property grid regardless of their Browsable attribute setting.")]
        public string[] IgnoredProperties { get; set; }

        [Description("List of category names properties below to that are not loaded into property grid regardless of the property Browsable attribute setting."), Category("Behavior")]
        public string[] IgnoredCategories { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.DotNetBar.SuperTooltip SuperTooltip { get; internal set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("Defines appearance of the control.")]
        public AdvPropertyGridAppearance Appearance { get; }

        internal bool HasConvertPropertyValueToStringHandler { get; }

        internal bool HasConvertFromStringToPropertyValueHandler { get; }

        internal bool HasProvidePropertyValueListHandler { get; }

        internal bool HasProvideUITypeEditorHandler { get; }

        public PropertySettingsCollection PropertySettings { get; }

        [Category("Appearance"), DefaultValue(3), Description("Indicates property sorting inside of the grid.")]
        public ePropertySort PropertySort { get; set; }

        [DefaultValue(1), Category("Appearance"), Description("Indicates help type that is provided by the control.")]
        public ePropertyGridHelpType HelpType { get; set; }

        [Browsable(false)]
        public PanelControl HelpPanel { get; }

        [Browsable(false)]
        public ExpandableSplitter HelpExpandableSplitter { get; }

        [Browsable(false)]
        public FastReport.DevComponents.AdvTree.AdvTree PropertyTree { get; }

        [Category("Appearance"), Description("Indicates grid lines color.")]
        public Color GridLinesColor { get; set; }

        [Browsable(false)]
        public Bar Toolbar { get; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether toolbar is visible.")]
        public bool ToolbarVisible { get; set; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether search text box that allows property filtering is visible")]
        public bool SearchBoxVisible { get; set; }

        [Browsable(false)]
        public TextBoxItem SearchTextBoxItem { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Category("Localization"), Description("Gets system text used by the component."), Browsable(true)]
        public AdvPropertyGridLocalization SystemText { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether Tab key navigates between property nodes.")]
        public bool TabKeyNavigation { get; set; }

        public static char PasswordChar { get; set; }

        [DefaultValue(1), Category("Behavior"), Description("Indicates sub property default sorting.")]
        public ePropertySort SubPropertiesDefaultSort { get; set; }

        ElementStyle IPropertyElementStyleProvider.ReadOnlyStyle { get; }

        ElementStyle IPropertyElementStyleProvider.ValueChangedStyle { get; }

        ElementStyle IPropertyElementStyleProvider.DefaultEditCellStyle { get; }

        ElementStyle IPropertyElementStyleProvider.CategoryStyle { get; }
    }
}

