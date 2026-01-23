namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class Cell : Component
    {
        private ElementStyle m_StyleNormal;
        private ElementStyle m_StyleDisabled;
        private ElementStyle m_StyleMouseDown;
        private ElementStyle m_StyleMouseOver;
        private ElementStyle m_StyleSelected;
        private bool m_Enabled;
        private CellImages m_Images;
        private Rectangle m_Bounds;
        private Rectangle m_TextBounds;
        private Rectangle m_TextContentBounds;
        private Rectangle m_ImageBounds;
        private Rectangle m_CheckBoxBounds;
        private object m_Tag;
        private string m_Text;
        private eCellPartAlignment m_ImageAlignment;
        private eCellPartAlignment m_CheckBoxAlignment;
        private bool m_CheckBoxVisible;
        private bool m_Checked;
        private bool m_MouseDown;
        private bool m_MouseOver;
        private bool m_Selected;
        private Node m_Parent;
        private bool m_Visible;
        private eTreeAction m_ActionSource;
        private eCellPartLayout m_Layout;
        private System.Windows.Forms.Cursor m_Cursor;
        private bool m_WordWrap;
        private string m_Name;
        private Control m_HostedControl;
        private Size m_HostedControlSize;
        private bool m_IgnoreHostedControlSizeChange;
        private string _Tooltip;
        private ToolTip _ToolTipWnd;
        private EventHandler ToolTipVisibleChanged;
        private bool _ShowToolTips;
        private bool _Editable;
        private BaseItem _HostedItem;
        private string _TextDisplayFormat;
        private string _DisplayText;
        private bool _ThreeState;
        private System.Windows.Forms.CheckState _CheckState;
        private eCheckBoxStyle _CheckBoxStyle;
        private eCellEditorType _EditorType;
        private bool _HostedItemAdded;
        private bool _HostedControlAdded;
        private bool _Selectable;
        private BodyElement m_TextMarkup;
        private bool _TextMarkupEnabled;
        private bool _HostedItemMouseEntered;
        private bool _HostedItemMouseDown;

        [Description("Occurs when item's tooltip visibility has changed.")]
        public event EventHandler ToolTipVisibleChanged;

        public Cell();
        public Cell(string text);
        public Cell(string text, ElementStyle styleNormal);
        public Cell(string text, string styleNormalName);
        internal void AddHostedControlToTree();
        private void AddHostedItemToTree();
        public virtual Cell Copy();
        protected override void Dispose(bool disposing);
        public void EnsureVisible();
        internal eCellEditorType GetEffectiveEditorType();
        internal bool GetEnabled();
        private bool GetVisible();
        protected internal void HideToolTip();
        private void HostedControlEnter(object sender, EventArgs e);
        private void HostedControlSizedChanged(object sender, EventArgs e);
        protected virtual void InvokeAfterCheck(eTreeAction actionSource);
        protected virtual void InvokeBeforeCheck(AdvTreeCellBeforeCheckEventArgs e);
        protected internal virtual void InvokeNodeClick(object sender, EventArgs e);
        protected internal virtual void InvokeNodeMouseDown(object sender, MouseEventArgs e);
        protected internal virtual void InvokeNodeMouseHover(object sender, EventArgs e);
        protected internal virtual void InvokeNodeMouseLeave(object sender, EventArgs e);
        protected internal virtual void InvokeNodeMouseMove(object sender, MouseEventArgs e);
        protected internal virtual void InvokeNodeMouseUp(object sender, MouseEventArgs e);
        private void MarkupTextChanged();
        private void OnAppearanceChanged();
        internal void OnImageChanged();
        internal void OnLayoutCell();
        internal void OnParentExpandedChanged(bool expanded);
        private void OnSizeChanged();
        protected virtual void OnTextChanged();
        protected virtual void OnTooltip(bool isShown);
        protected virtual void OnTooltipChanged();
        private void OnToolTipVisibleChanged(EventArgs eventArgs);
        internal void OnVisibleChanged();
        internal void RemoveHostedControlFromTree();
        private void RemoveHostedItemFromTree();
        internal void SetBounds(Rectangle bounds);
        internal void SetCellImages(CellImages ci);
        internal void SetCheckBoxBounds(Rectangle bounds);
        public void SetChecked(bool value, eTreeAction actionSource);
        public void SetChecked(System.Windows.Forms.CheckState value, eTreeAction actionSource);
        private void SetHostedControl(Control value);
        private void SetHostedItem(BaseItem value);
        internal void SetImageBounds(Rectangle bounds);
        internal void SetMouseDown(bool over);
        internal void SetMouseOver(bool over);
        internal void SetParent(Node parent);
        internal void SetSelected(bool selected, eTreeAction actionSource);
        internal void SetVisible(bool visible);
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeImages();
        public virtual void ShowToolTip();
        protected virtual void TextMarkupLinkClick(object sender, EventArgs e);
        private void UpdateDisplayText();

        [Localizable(true), Browsable(true), DefaultValue(""), Category("Appearance"), Description("Indicates the text that is displayed when mouse hovers over the cell.")]
        public string Tooltip { get; set; }

        protected internal bool ToolTipVisible { get; }

        private Rectangle ScreenRectangle { get; }

        [Category("Behavior"), Description("Indicates whether tooltips are shown when mouse is over the cell when Tooltip property is set."), DefaultValue(true)]
        public bool ShowToolTips { get; set; }

        [Description("Indicates whether cell content is editable when cell editing is enabled on tree control."), DefaultValue(true), Category("Behavior")]
        public bool Editable { get; set; }

        [Browsable(false)]
        public bool IsEditable { get; }

        [Editor("FastReport.DevComponents.AdvTree.Design.HostedItemTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null), Category("Appearance"), Description("Indicates item hosted inside of the cell. Only items that do not generate popups are supported. Note that cell can only host either HostedItem or HostedControl but not both.")]
        public BaseItem HostedItem { get; set; }

        [DefaultValue((string) null), Browsable(true), Category("Behavior"), Description("Indicates control hosted inside of the cell.")]
        public Control HostedControl { get; set; }

        internal bool IgnoreHostedControlSizeChange { get; set; }

        internal Size HostedControlSize { get; set; }

        [Category("Design"), Description("Indicates the name used to identify cell."), Browsable(false)]
        public string Name { get; set; }

        [Browsable(false)]
        internal Rectangle BoundsRelative { get; }

        [Browsable(false)]
        public Rectangle Bounds { get; }

        internal Rectangle TextContentBounds { get; set; }

        [Browsable(false)]
        public Rectangle TextBounds { get; }

        [Browsable(false)]
        internal Rectangle ImageBoundsRelative { get; }

        [Browsable(false)]
        public Rectangle ImageBounds { get; }

        [Browsable(false)]
        internal Rectangle CheckBoxBoundsRelative { get; }

        [Browsable(false)]
        public Rectangle CheckBoxBounds { get; }

        [Browsable(false)]
        public bool IsEditing { get; }

        [Browsable(false)]
        public bool IsSelected { get; }

        [Browsable(false)]
        public bool IsVisible { get; }

        [Browsable(false)]
        public Node Parent { get; }

        [DefaultValue((string) null), Category("Data"), Description("Indicates text that contains data about the cell."), Browsable(false)]
        public object Tag { get; set; }

        [Category("Data"), Browsable(true), DefaultValue(""), DevCoSerialize, Description("Indicates text that contains data about the cell.")]
        public string TagString { get; set; }

        [Browsable(true), Description("Indicates format that is applied to the value of Text property for display purposes."), DefaultValue(""), Category("Appearance")]
        public string TextDisplayFormat { get; set; }

        internal string DisplayText { get; }

        [Description("Indicates text displayed in the cell."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DevCoSerialize, DefaultValue(""), Browsable(true), Category("Appearance"), Localizable(true)]
        public string Text { get; set; }

        [Browsable(false)]
        public FastReport.DevComponents.AdvTree.AdvTree TreeControl { get; }

        [Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the style class assigned to the cell."), Browsable(true), DefaultValue((string) null), Category("Style")]
        public ElementStyle StyleNormal { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoSerialize, Browsable(false), DefaultValue(""), EditorBrowsable(EditorBrowsableState.Never)]
        public string StyleNormalName { get; set; }

        [Browsable(true), Category("Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the style class assigned to the cell."), DefaultValue((string) null)]
        public ElementStyle StyleSelected { get; set; }

        [DevCoSerialize, Browsable(false), DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public string StyleSelectedName { get; set; }

        [Category("Style"), Description("Indicates the disabled style class assigned to the cell."), Browsable(true), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ElementStyle StyleDisabled { get; set; }

        [DefaultValue(""), EditorBrowsable(EditorBrowsableState.Never), DevCoSerialize, DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string StyleDisabledName { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Style"), Description("Indicates the style class assigned to the cell when mouse is down."), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ElementStyle StyleMouseDown { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(""), DevCoSerialize, EditorBrowsable(EditorBrowsableState.Never)]
        public string StyleMouseDownName { get; set; }

        [Description("Indicates the style class assigned to the cell when mouse is over the cell."), Browsable(true), DefaultValue(""), Category("Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ElementStyle StyleMouseOver { get; set; }

        [Browsable(false), DevCoSerialize, DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public string StyleMouseOverName { get; set; }

        [DefaultValue(true), DevCoSerialize, Browsable(true), Category("Behavior"), Description("Gets or sets whether cell is enabled or not.")]
        public bool Enabled { get; set; }

        [Browsable(true), Description("Gets the reference to images associated with this cell."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Images")]
        public CellImages Images { get; }

        [Description("Gets or sets the image alignment in relation to the text displayed by cell."), DevCoSerialize, DefaultValue(8), Browsable(true), Category("Image Properties")]
        public eCellPartAlignment ImageAlignment { get; set; }

        [Description("Indicates checkbox alignment in relation to the text displayed by cell."), Browsable(true), Category("Check-box Properties"), DefaultValue(8)]
        public eCellPartAlignment CheckBoxAlignment { get; set; }

        [Description("Indicates whether check box is visible inside the cell."), DefaultValue(false), DevCoSerialize, Browsable(true), Category("Check-box Properties")]
        public bool CheckBoxVisible { get; set; }

        [DevCoSerialize, DefaultValue(false), Description("Indicates whether the check box is in the checked state."), Browsable(true), Category("Check-box Properties")]
        public bool Checked { get; set; }

        [DefaultValue(false), Category("Check-box Properties"), Description("Indicates whether the CheckBox will allow three check states rather than two."), Browsable(true)]
        public bool CheckBoxThreeState { get; set; }

        [RefreshProperties(RefreshProperties.All), Category("Check-box Properties"), DefaultValue(0), Description("Specifies the state of a control, such as a check box, that can be checked, unchecked, or set to an indeterminate state"), Browsable(true)]
        public System.Windows.Forms.CheckState CheckState { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates appearance style of the item. Default value is CheckBox. Item can also assume the style of radio-button."), Category("Check-box Properties")]
        public eCheckBoxStyle CheckBoxStyle { get; set; }

        [Browsable(false)]
        public bool IsMouseOver { get; }

        [Browsable(false)]
        public bool IsMouseDown { get; }

        [Description("Indicates the layout of the cell parts like check box, image and text."), DevCoSerialize, Category("Cells"), Browsable(true), DefaultValue(0)]
        public eCellPartLayout Layout { get; set; }

        [DefaultValue((string) null), Description("Specifies the mouse cursor displayed when mouse is over the cell."), Browsable(true), Category("Appearance")]
        public System.Windows.Forms.Cursor Cursor { get; set; }

        internal bool WordWrap { get; set; }

        [Category("Behavior"), DefaultValue(0), Description("Indicates editor type used to edit the cell.")]
        public eCellEditorType EditorType { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether cell can be selected by user by clicking it with the mouse or using keyboard.")]
        public bool Selectable { get; set; }

        [Browsable(false)]
        public bool CanSelect { get; }

        internal BodyElement TextMarkupBody { get; }

        [Category("Behavior"), DefaultValue(true), Description("Gets or sets whether cell supports and renders text markup.")]
        public bool TextMarkupEnabled { get; set; }

        protected virtual bool IsMarkupSupported { get; }
    }
}

