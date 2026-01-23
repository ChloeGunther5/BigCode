namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.AdvTree.Layout;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using FastReport.DevComponents.DotNetBar.Touch;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [Designer("FastReport.DevComponents.AdvTree.Design.AdvTreeDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(ToolboxIconResFinder), "AdvTree.ico"), ToolboxItem(true), DefaultEvent("Click"), ComVisible(false)]
    public class AdvTree : ScrollableControl, INodeNotify, ISupportInitialize
    {
        private bool _DisposeNodes;
        private ElementStyleCollection m_Styles;
        private ColumnHeaderCollection m_Columns;
        private NodeCollection m_Nodes;
        private Container components;
        private ElementStyle m_CellStyleDefault;
        private ElementStyle m_CellStyleMouseDown;
        private ElementStyle m_CellStyleMouseOver;
        private ElementStyle m_CellStyleSelected;
        private ElementStyle m_CellStyleDisabled;
        private ElementStyle m_NodeStyleExpanded;
        private ElementStyle m_NodeStyle;
        private ElementStyle m_NodeStyleSelected;
        private ElementStyle m_NodeStyleMouseOver;
        private ElementStyle m_ColumnStyleNormal;
        private ElementStyle m_ColumnStyleMouseOver;
        private ElementStyle m_ColumnStyleMouseDown;
        private FastReport.DevComponents.AdvTree.Layout.NodeLayout m_NodeLayout;
        private FastReport.DevComponents.AdvTree.Display.NodeDisplay m_NodeDisplay;
        private HeadersCollection m_Headers;
        private string m_PathSeparator;
        private int m_UpdateSuspended;
        private bool m_PendingLayout;
        private bool m_SuspendPaint;
        private Node m_SelectedNode;
        private SelectedNodesCollection m_SelectedNodes;
        private Node m_MouseOverNode;
        private Cell m_MouseOverCell;
        private int m_CellMouseDownCounter;
        private System.Windows.Forms.ImageList m_ImageList;
        private int m_ImageIndex;
        private bool m_AntiAlias;
        private NodeConnector m_NodesConnector;
        private NodeConnector m_LinkConnector;
        private NodeConnector m_SelectedPathConnector;
        private eCellLayout m_CellLayout;
        private eCellPartLayout m_CellPartLayout;
        private Cursor m_OriginalCursor;
        private Cursor m_DefaultCellCursor;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_CenterContent;
        private bool m_SelectionBox;
        private int m_SelectionBoxSize;
        private Size m_DefaultExpandPartSize;
        private Size m_ExpandButtonSize;
        private Color m_ExpandBorderColor;
        private eColorSchemePart m_ExpandBorderColorSchemePart;
        private Color m_ExpandBackColor;
        private eColorSchemePart m_ExpandBackColorSchemePart;
        private Color m_ExpandBackColor2;
        private eColorSchemePart m_ExpandBackColor2SchemePart;
        private int m_ExpandBackColorGradientAngle;
        private Color m_ExpandLineColor;
        private eColorSchemePart m_ExpandLineColorSchemePart;
        private Image m_ExpandImage;
        private Image m_ExpandImageCollapse;
        private eExpandButtonType m_ExpandButtonType;
        private Node m_DisplayRootNode;
        private int m_CommandWidth;
        private Color m_CommandBackColor;
        private eColorSchemePart m_CommandBackColorSchemePart;
        private Color m_CommandBackColor2;
        private eColorSchemePart m_CommandBackColor2SchemePart;
        private Color m_CommandForeColor;
        private eColorSchemePart m_CommandForeColorSchemePart;
        private int m_CommandBackColorGradientAngle;
        private Color m_CommandMouseOverBackColor;
        private eColorSchemePart m_CommandMouseOverBackColorSchemePart;
        private Color m_CommandMouseOverBackColor2;
        private eColorSchemePart m_CommandMouseOverBackColor2SchemePart;
        private Color m_CommandMouseOverForeColor;
        private eColorSchemePart m_CommandMouseOverForeColorSchemePart;
        private int m_CommandMouseOverBackColorGradientAngle;
        private bool m_CellEdit;
        private bool m_CellEditing;
        private Cell m_EditedCell;
        private TextBoxEx m_EditTextBox;
        private bool m_DragDropEnabled;
        private Node m_DragNode;
        private Point m_MouseDownLocation;
        private eNodeLayout m_Layout;
        private int m_NodeHorizontalSpacing;
        private int m_NodeVerticalSpacing;
        private eDiagramFlow m_DiagramLayoutFlow;
        private eMapFlow m_MapLayoutFlow;
        private ElementStyle m_BackgroundStyle;
        private eNodeRenderMode m_RenderMode;
        private TreeRenderer m_NodeRenderer;
        private ArrayList m_HostedControlCells;
        private float m_ZoomFactor;
        private object m_DotNetBarManager;
        private VScrollBarAdv _VScrollBar;
        private HScrollBarAdv _HScrollBar;
        private Control _Thumb;
        private FastReport.DevComponents.AdvTree.ColumnHeaderControl _ColumnHeader;
        private ArrayList _FullRowBackgroundNodes;
        private LayoutSettings _LayoutSettings;
        private PrepareCellEditorEventHandler PrepareCellEditorControl;
        private MouseEventHandler ColumnHeaderMouseDown;
        private MouseEventHandler ColumnHeaderMouseUp;
        private AdvTreeCellEventHandler AfterCheck;
        private AdvTreeCellBeforeCheckEventHandler BeforeCheck;
        private AdvTreeNodeEventHandler AfterCollapse;
        private AdvTreeNodeCancelEventHandler BeforeCollapse;
        private AdvTreeNodeEventHandler AfterExpand;
        private AdvTreeNodeCancelEventHandler BeforeExpand;
        private CommandButtonEventHandler CommandButtonClick;
        private CellEditEventHandler BeforeCellEdit;
        private CellEditEventHandler CellEditEnding;
        private CellEditEventHandler AfterCellEdit;
        private CellEditEventHandler AfterCellEditComplete;
        private EventHandler SelectionChanged;
        private AdvTreeNodeCancelEventHandler BeforeNodeSelect;
        private AdvTreeNodeEventHandler AfterNodeSelect;
        private AdvTreeNodeEventHandler AfterNodeDeselect;
        private TreeNodeCollectionEventHandler BeforeNodeRemove;
        private TreeNodeCollectionEventHandler AfterNodeRemove;
        private TreeNodeCollectionEventHandler BeforeNodeInsert;
        private TreeNodeCollectionEventHandler AfterNodeInsert;
        private EventHandler NodeDragStart;
        private AdvTreeNodeCancelEventHandler BeforeNodeDragStart;
        private TreeDragDropEventHandler BeforeNodeDrop;
        private TreeDragFeedbackEventHander NodeDragFeedback;
        private TreeDragDropEventHandler AfterNodeDrop;
        private TreeNodeMouseEventHandler NodeMouseDown;
        private TreeNodeMouseEventHandler NodeMouseUp;
        private TreeNodeMouseEventHandler NodeMouseMove;
        private TreeNodeMouseEventHandler NodeMouseEnter;
        private TreeNodeMouseEventHandler NodeMouseLeave;
        private TreeNodeMouseEventHandler NodeMouseHover;
        private TreeNodeMouseEventHandler NodeClick;
        private TreeNodeMouseEventHandler NodeDoubleClick;
        private SerializeNodeEventHandler SerializeNode;
        private SerializeNodeEventHandler DeserializeNode;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private CustomCellEditorEventHandler ProvideCustomCellEditor;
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
        private EventHandler ColumnResized;
        private EventHandler ColumnResizing;
        private AdvTreeCellEventHandler CellSelected;
        private AdvTreeCellEventHandler CellUnselected;
        private ColumnMovedHandler ColumnMoved;
        private AdvTreeRenderEventHandler Render;
        private bool _Disposed;
        private bool _DeepSort;
        private bool _ShowToolTips;
        private eScrollBarAppearance _ScrollBarAppearance;
        private Size _TileSize;
        private bool _HideSelection;
        private bool _IsKeyboardFocusWithin;
        private bool _EndCellEditingOnLostFocus;
        private FastReport.DevComponents.DotNetBar.ContextMenuBar _ContextMenuBar;
        private bool _AllowUserToResizeColumns;
        private bool _AllowUserToReorderColumns;
        private bool _ColumnsVisible;
        private ColumnHeader _ColumnReorder;
        private Cursor _OldCursor;
        private int _ColumnMoveMarkerIndex;
        private ColumnHeader _ColumnResize;
        private int _NodeSpacing;
        private bool _GridRowLines;
        private bool _GridColumnLineResizeEnabled;
        private bool _GridLines;
        private Color _GridLinesColor;
        private Color _AlternateRowColor;
        private ElementStyle _NodesColumnsBackgroundStyle;
        private ElementStyle _ColumnsBackgroundStyle;
        private bool _MultiSelect;
        private eMultiSelectRule _MultiSelectRule;
        private Image _CheckBoxImageChecked;
        private Image _CheckBoxImageUnChecked;
        private Image _CheckBoxImageIndeterminate;
        private bool _SelectionPerCell;
        private bool _SelectionFocusAware;
        private eSelectionStyle _SelectionBoxStyle;
        private bool _FullRowSelect;
        private int _ExpandWidth;
        private bool _AccessibleObjectCreated;
        private int _IsLayoutOrResize;
        private bool _KeyboardSearchEnabled;
        private Timer _SearchBufferExpireTimer;
        private int _SearchBufferExpireTimeout;
        private bool _SearchBufferAutoClearNotFound;
        private string _SearchBuffer;
        private ColumnHeader _MouseDownColumnHeader;
        private DateTime _LastMouseUpTime;
        private DateTime _IgnoreDoubleClickTime;
        private bool _MovingColumn;
        private bool _DoubleClickTogglesNode;
        private ColumnHeader _MouseOverColumnHeader;
        private ColumnHeaderCollection _MouseOverColumsHeaderCollection;
        private static readonly string DotNetBarPrefix;
        private bool _SelectOnMouseUp;
        private bool _HotTracking;
        private ICellEditControl _CellEditControl;
        private bool _CellEditEnding;
        private eView _View;
        private static readonly Color DefaultTileGroupLineColor;
        private Color _TileGroupLineColor;
        private bool _ProcessingSortRequests;
        private List<Node> _SortRequestNodes;
        private bool _TopLevelSortRequest;
        private bool _FirstLayout;
        private bool _ClipHostedControls;
        private bool _IsRepositioningControls;
        private PanelControl _ControlBorderPanel;
        private bool _InvalidControlBorder;
        private bool _IsUpdateControlBorderPanelPending;
        private bool _VScrollBarVisible;
        private bool _HScrollBarVisible;
        private bool _AutoScroll;
        private Size _AutoScrollMinSize;
        private Point _AutoScrollPositionChange;
        private Point _AutoScrollPosition;
        private bool _IsUpdateScrollBarsPending;
        private Timer _DragScrollTimer;
        private int _DropAsChildOffset;
        private bool _DragDropNodeCopyEnabled;
        private bool _AllowExternalDrop;
        private NodeDragInfo _DragInfo;
        internal static readonly int DragInsertMarkSize;
        private int _Indent;
        private bool _PaintDragDropInsertMarker;
        private bool _MultiNodeDragCountVisible;
        private bool _MultiNodeDragDropAllowed;
        private string m_LicenseKey;
        private bool m_DialogDisplayed;
        private bool _ResetAutoScrollPositionOnClearedNodes;
        private List<BindingMemberInfo> _DisplayMembers;
        private object _DataSource;
        private bool _FormattingEnabled;
        private string _FormatString;
        private IFormatProvider _FormatInfo;
        private bool _InSetDataConnection;
        private Hashtable _Converters;
        private bool _LoadingDataSource;
        private string _ParentFieldNames;
        private string _GroupingMembers;
        private ElementStyle _GroupNodeStyle;
        private CurrencyManager _DataManager;
        private bool _IsDataSourceInitEventHooked;
        private bool _IsDataSourceInitialized;
        private static TypeConverter stringTypeConverter;
        private Dictionary<string, PropertyDescriptor> _DescriptorsCache;
        private BindingMemberInfo _ValueMember;
        private bool _EnableDataPositionChange;
        private TouchHandler _TouchHandler;
        private bool _TouchEnabled;
        private bool _TouchDrag;
        private Point _TouchStartLocation;
        private Point _TouchStartScrollPosition;
        private Rectangle _TouchInnerBounds;

        public event CellEditEventHandler AfterCellEdit;

        public event CellEditEventHandler AfterCellEditComplete;

        public event AdvTreeCellEventHandler AfterCheck;

        public event AdvTreeNodeEventHandler AfterCollapse;

        public event AdvTreeNodeEventHandler AfterExpand;

        public event AdvTreeNodeEventHandler AfterNodeDeselect;

        public event TreeDragDropEventHandler AfterNodeDrop;

        public event TreeNodeCollectionEventHandler AfterNodeInsert;

        public event TreeNodeCollectionEventHandler AfterNodeRemove;

        public event AdvTreeNodeEventHandler AfterNodeSelect;

        public event CellEditEventHandler BeforeCellEdit;

        public event AdvTreeCellBeforeCheckEventHandler BeforeCheck;

        public event AdvTreeNodeCancelEventHandler BeforeCollapse;

        public event AdvTreeNodeCancelEventHandler BeforeExpand;

        public event AdvTreeNodeCancelEventHandler BeforeNodeDragStart;

        public event TreeDragDropEventHandler BeforeNodeDrop;

        public event TreeNodeCollectionEventHandler BeforeNodeInsert;

        public event TreeNodeCollectionEventHandler BeforeNodeRemove;

        public event AdvTreeNodeCancelEventHandler BeforeNodeSelect;

        public event CellEditEventHandler CellEditEnding;

        [Description("Occurs after cell has been selected.")]
        public event AdvTreeCellEventHandler CellSelected;

        [Description("Occurs after cell has been unselected.")]
        public event AdvTreeCellEventHandler CellUnselected;

        public event MouseEventHandler ColumnHeaderMouseDown;

        public event MouseEventHandler ColumnHeaderMouseUp;

        [Description("Occurs after users has moved the column.")]
        public event ColumnMovedHandler ColumnMoved;

        [Description("Occurs after column has been resized by end-user")]
        public event EventHandler ColumnResized;

        [Description("Occurs while column is being resized by end-user.")]
        public event EventHandler ColumnResizing;

        public event CommandButtonEventHandler CommandButtonClick;

        [Description("Occurs when ColumnHeader is automatically created by control as result of data binding and provides you with opportunity to modify it.")]
        public event DataColumnEventHandler DataColumnCreated;

        [Description("Occurs when a Node for an data-bound object item has been created and provides you with opportunity to modify the node")]
        public event DataNodeEventHandler DataNodeCreated;

        [Description("Occurs when the DataSource changes.")]
        public event EventHandler DataSourceChanged;

        public event SerializeNodeEventHandler DeserializeNode;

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

        public event MarkupLinkClickEventHandler MarkupLinkClick;

        public event TreeNodeMouseEventHandler NodeClick;

        public event TreeNodeMouseEventHandler NodeDoubleClick;

        public event TreeDragFeedbackEventHander NodeDragFeedback;

        public event EventHandler NodeDragStart;

        public event TreeNodeMouseEventHandler NodeMouseDown;

        public event TreeNodeMouseEventHandler NodeMouseEnter;

        public event TreeNodeMouseEventHandler NodeMouseHover;

        public event TreeNodeMouseEventHandler NodeMouseLeave;

        public event TreeNodeMouseEventHandler NodeMouseMove;

        public event TreeNodeMouseEventHandler NodeMouseUp;

        [Description(" Occurs just before cell editor is released for editing. It allows you to customize any properties on edit control.")]
        public event PrepareCellEditorEventHandler PrepareCellEditorControl;

        public event CustomCellEditorEventHandler ProvideCustomCellEditor;

        [Description("Occurs while tree control is being rendered.")]
        public event AdvTreeRenderEventHandler Render;

        [Description("Occurs when value of SelectedValue property has changed.")]
        public event EventHandler SelectedIndexChanged;

        [Description("Occurs when value of SelectedValue property has changed.")]
        public event EventHandler SelectedValueChanged;

        public event EventHandler SelectionChanged;

        public event SerializeNodeEventHandler SerializeNode;

        [Description("Occurs when value of ValueMember property has changed.")]
        public event EventHandler ValueMemberChanged;

        static AdvTree();
        public AdvTree();
        public void BeginInit();
        public void BeginUpdate();
        private bool BindingMemberInfoInDataManager(BindingMemberInfo bindingMemberInfo);
        internal void CancelCellEdit(eTreeAction action);
        internal bool CanResizeColumnAt(int x, int y);
        public void ClearAndDisposeAllNodes();
        public void ClearDescriptorsCache();
        public void CollapseAll();
        private void ConnectorAppearanceChanged(object sender, EventArgs e);
        protected override AccessibleObject CreateAccessibilityInstance();
        private void CreateDragNode(DragEventArgs e);
        private void CreateDragNode(Node[] nodes);
        public Graphics CreateGraphics();
        private Node CreateGroupNode(NodeCollection parentCollection, string text);
        private Node CreateNode(NodeCollection parentCollection, object item, int itemIndex, List<string> fieldNames);
        private void DataManager_ItemChanged(object sender, ItemChangedEventArgs e);
        private void DataManager_PositionChanged(object sender, EventArgs e);
        private void DataSourceDisposed(object sender, EventArgs e);
        private void DataSourceInitialized(object sender, EventArgs e);
        private void DelayedInvokeTimerTick(object sender, EventArgs e);
        public void DeselectNode(Node node, eTreeAction action);
        private void DestroyDragScrollTimer();
        protected override void Dispose(bool disposing);
        private void DragScrollTimerTick(object sender, EventArgs e);
        internal void EditCell(Cell cell, eTreeAction action);
        internal void EditCell(Cell cell, eTreeAction action, string initialText);
        private void EditControlCancelEdit(object sender, EventArgs e);
        private void EditControlEndEdit(object sender, EventArgs e);
        internal bool EditSelectedCell(eTreeAction actionSource);
        private void ElementStyleChanged(object sender, EventArgs e);
        internal bool EndCellEditing(eTreeAction action);
        internal bool EndCellEditing(eTreeAction action, bool cancelEdit);
        public void EndInit();
        private void EndTouchPan();
        public void EndUpdate();
        public void EndUpdate(bool performLayoutAndRefresh);
        public void ExpandAll();
        void INodeNotify.ExpandedChanged(Node node);
        void INodeNotify.OnAfterCollapse(AdvTreeNodeEventArgs e);
        void INodeNotify.OnAfterExpand(AdvTreeNodeEventArgs e);
        void INodeNotify.OnBeforeCollapse(AdvTreeNodeCancelEventArgs e);
        void INodeNotify.OnBeforeExpand(AdvTreeNodeCancelEventArgs e);
        public Node FindNodeByBindingIndex(int bindingIndex);
        public Node FindNodeByCellText(string text);
        public Node FindNodeByCellText(string text, bool ignoreCase);
        public Node FindNodeByCellText(string text, Node startFromNode, bool ignoreCase);
        public Node FindNodeByDataKey(object key);
        public Node FindNodeByName(string name);
        public Node FindNodeByText(string text);
        public Node FindNodeByText(string text, bool ignoreCase);
        public Node FindNodeByText(string text, Node startFromNode, bool ignoreCase);
        internal Point GetAutoScrollPositionOffset();
        public Cell GetCellAt(Point p);
        public Cell GetCellAt(int x, int y);
        public Cell GetCellAt(int x, int y, bool displayedOnly);
        private Cell GetCellAt(Node node, int x, int y, Point offset);
        private ICellEditControl GetCellEditor(Cell cell);
        private void GetClientAndControlRectangles(ref Rectangle clientArea, ref Rectangle controlRect);
        internal Color GetColor(Color color, eColorSchemePart p);
        internal ColumnHeader GetColumnAt(int x, int y, ColumnHeaderCollection columns);
        private ColumnHeader GetColumnForResizeAt(int x, int y, ColumnHeaderCollection columns, bool ignoreY);
        private ColumnHeader GetColumnForResizeAt(int x, int y, ColumnHeaderCollection columns, bool ignoreY, bool ignoreLastColumn);
        private Size GetDefaultExpandButtonSize();
        internal Node GetDisplayRootNode();
        private Node GetDragInfoReferenceNode(NodeDragInfo dragInfo);
        internal Rectangle GetDragInsertionBounds(NodeDragInfo dragInfo);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Node GetDragNode();
        private TypeConverter GetFieldConverter(string fieldName);
        internal Rectangle GetInnerRectangle();
        public string GetItemText(object item, string fieldName);
        public virtual Point GetLayoutPosition(Point mousePosition);
        protected virtual Point GetLayoutPosition(MouseEventArgs e);
        public virtual Point GetLayoutPosition(int x, int y);
        public virtual Rectangle GetLayoutRectangle(Rectangle r);
        public Node GetNodeAt(Point p);
        public Node GetNodeAt(int y);
        public Node GetNodeAt(int x, int y);
        public Node GetNodeAt(int x, int y, bool displayedOnly);
        public Node GetNodeByFlatIndex(int index);
        internal NodeDragInfo GetNodeDragInfo();
        public int GetNodeFlatIndex(Node node);
        private bool GetNodesContain(Node[] nodes, Node nodeToLookFor);
        internal Rectangle GetPaintRectangle();
        protected object GetPropertyValue(object item, string fieldName);
        public TreeRenderer GetRenderer();
        public virtual Rectangle GetScreenRectangle(Rectangle r);
        public virtual Size GetScreenSize(Size s);
        private static void GetSelectedNodes(List<Node> items, NodeCollection itemsCollection);
        private TextBoxEx GetTextBoxEditor();
        public Matrix GetTranslationMatrix();
        private Matrix GetTranslationMatrix(float zoom);
        private void HScrollBarScroll(object sender, ScrollEventArgs e);
        private void ImageListDisposed(object sender, EventArgs e);
        private void InitializeComponent();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalDragDrop(DragEventArgs drgevent);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalDragLeave();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalDragOver(DragEventArgs drgevent);
        internal void InternalInvokeNodeClick(TreeNodeMouseEventArgs e);
        private void InvalidateDragInfo(NodeDragInfo dragInfo);
        internal void InvalidateNode(Node[] nodes);
        internal void InvalidateNode(Node node);
        public void InvalidateNodeSize(Node node);
        public void InvalidateNodesSize();
        private void InvokeAfterCellEdit(CellEditEventArgs e);
        internal void InvokeAfterCheck(AdvTreeCellEventArgs e);
        protected virtual void InvokeAfterNodeDrop(TreeDragDropEventArgs e);
        protected internal virtual void InvokeAfterNodeInsert(eTreeAction action, Node node, Node parentNode);
        protected internal virtual void InvokeAfterNodeRemove(eTreeAction action, Node node, Node parentNode);
        internal void InvokeBeforeCheck(AdvTreeCellBeforeCheckEventArgs e);
        protected virtual void InvokeBeforeNodeDrop(TreeDragDropEventArgs e);
        protected internal virtual void InvokeBeforeNodeInsert(eTreeAction action, Node node, Node parentNode);
        protected internal virtual void InvokeBeforeNodeRemove(eTreeAction action, Node node, Node parentNode);
        private void InvokeCellEditEnding(CellEditEventArgs e);
        internal void InvokeCellSelected(AdvTreeCellEventArgs e);
        internal void InvokeCellUnselected(AdvTreeCellEventArgs e);
        internal void InvokeColumnHeaderMouseDown(object sender, MouseEventArgs e);
        internal void InvokeColumnHeaderMouseUp(object sender, MouseEventArgs e);
        internal void InvokeCommandButtonClick(Node node, CommandButtonEventArgs e);
        private void InvokeDelayed(MethodInvoker method);
        internal void InvokeDeserializeNode(SerializeNodeEventArgs e);
        internal void InvokeMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        protected virtual void InvokeNodeClick(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeDoubleClick(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseDown(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseEnter(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseHover(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseLeave(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseMove(TreeNodeMouseEventArgs e);
        protected virtual void InvokeNodeMouseUp(TreeNodeMouseEventArgs e);
        internal void InvokeOnAfterNodeDeselect(AdvTreeNodeEventArgs args);
        internal void InvokeOnAfterNodeSelect(AdvTreeNodeEventArgs args);
        internal void InvokeOnBeforeNodeSelect(AdvTreeNodeCancelEventArgs args);
        internal void InvokeRenderEvent(AdvTreeRenderEventArgs e);
        internal void InvokeSelectionChanged(EventArgs e);
        internal void InvokeSerializeNode(SerializeNodeEventArgs e);
        private static bool IsCriticalException(Exception ex);
        private bool IsExternalTreeDrop(DragEventArgs e);
        protected override bool IsInputChar(char charCode);
        private bool IsSimpleType(object current);
        public void Load(Stream inStream);
        public void Load(TextReader reader);
        public void Load(string fileName);
        public void Load(XmlDocument document);
        public void Load(XmlReader reader);
        internal static eDotNetBarStyle MapStyle(eColorSchemeStyle style);
        internal static eColorSchemeStyle MapStyle(eDotNetBarStyle style);
        protected internal virtual void NodeRemoved(eTreeAction action, Node node, Node parentNode, int indexOfRemovedNode);
        protected virtual void OnAfterCellEditComplete(CellEditEventArgs e);
        protected virtual void OnAfterCheck(AdvTreeCellEventArgs e);
        protected virtual void OnAfterNodeDeselect(AdvTreeNodeEventArgs args);
        protected virtual void OnAfterNodeSelect(AdvTreeNodeEventArgs args);
        protected virtual void OnBeforeCellEdit(CellEditEventArgs e);
        protected virtual void OnBeforeCheck(AdvTreeCellBeforeCheckEventArgs e);
        protected virtual void OnBeforeNodeDragStart(AdvTreeNodeCancelEventArgs e);
        protected virtual void OnBeforeNodeSelect(AdvTreeNodeCancelEventArgs args);
        protected virtual void OnCellSelected(AdvTreeCellEventArgs e);
        private void OnCellStyleChanged();
        protected virtual void OnCellUnselected(AdvTreeCellEventArgs e);
        private void OnCheckBoxImageChanged();
        protected override void OnClick(EventArgs e);
        protected virtual void OnColumnHeaderMouseDown(object sender, MouseEventArgs e);
        protected virtual void OnColumnHeaderMouseUp(object sender, MouseEventArgs e);
        protected virtual void OnColumnMoved(ColumnMovedEventArgs e);
        protected virtual void OnColumnResized(ColumnHeader header, EventArgs e);
        protected virtual void OnColumnResizing(ColumnHeader column, EventArgs e);
        private void OnCommandButtonChanged();
        protected virtual void OnDataColumnCreated(DataColumnEventArgs args);
        protected virtual void OnDataNodeCreated(DataNodeEventArgs dataNodeEventArgs);
        protected virtual void OnDataSourceChanged(EventArgs e);
        protected virtual void OnDeserializeNode(SerializeNodeEventArgs e);
        private void OnDisplayChanged();
        protected virtual void OnDisplayMembersChanged(EventArgs e);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnDragDrop(DragEventArgs drgevent);
        protected override void OnDragEnter(DragEventArgs drgevent);
        protected override void OnDragLeave(EventArgs e);
        protected override void OnDragOver(DragEventArgs drgevent);
        protected override void OnEnter(EventArgs e);
        private void OnExpandButtonChanged();
        protected override void OnFontChanged(EventArgs e);
        protected virtual void OnFormat(TreeConvertEventArgs e);
        protected virtual void OnFormatInfoChanged(EventArgs e);
        protected virtual void OnFormatStringChanged(EventArgs e);
        protected virtual void OnFormattingEnabledChanged(EventArgs e);
        protected virtual void OnGroupingMembersChanged();
        protected virtual void OnGroupNodeCreated(DataNodeEventArgs dataNodeEventArgs);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected virtual void OnIsKeyboardFocusWithinChanged();
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnKeyPress(KeyPressEventArgs e);
        protected override void OnLayout(LayoutEventArgs levent);
        private void OnLayoutChanged();
        protected override void OnLeave(EventArgs e);
        protected virtual void OnMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnMouseWheel(MouseEventArgs e);
        protected virtual void OnNodeDragFeedback(TreeDragFeedbackEventArgs e);
        protected virtual void OnNodeDragStart(object sender, EventArgs e);
        private void OnNodeMouseClick(EventArgs e);
        private void OnNodeMouseDown(Node node, MouseEventArgs e, Point offset);
        private bool OnNodeMouseMove(Node node, MouseEventArgs e, Point offset);
        private void OnNodeMouseUp(MouseEventArgs e);
        internal void OnNodesCleared();
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnParentFieldNamesChanged();
        protected virtual void OnPrepareCellEditorControl(PrepareCellEditorEventArgs e);
        protected virtual void OnProvideCustomCellEditor(CustomCellEditorEventArgs e);
        protected virtual void OnRender(AdvTreeRenderEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnRightToLeftChanged(EventArgs e);
        private void OnScrollBarAppearanceChanged();
        protected virtual void OnSelectedIndexChanged(EventArgs e);
        protected virtual void OnSelectedValueChanged(EventArgs e);
        private void OnSelectionBoxChanged();
        protected virtual void OnSelectionChanged(EventArgs e);
        protected virtual void OnSerializeNode(SerializeNodeEventArgs e);
        private void OnTileSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnTouchEnabledChanged(bool oldValue, bool newValue);
        protected virtual void OnValueMemberChanged(EventArgs e);
        private void OnViewChanged(eView oldValue, eView newValue);
        private void PaintStyleBackground(Graphics g);
        public void PaintTo(Graphics g, bool background);
        public void PaintTo(Graphics g, bool background, Rectangle clipRectangle);
        private void PaintTree(Graphics g, Rectangle clipRectangle, Point offset, bool setOffset, float zoomFactor);
        protected virtual void PrepareCellEditor(Cell cell, ICellEditControl editControl);
        private void PrepareDragNodeElementStyle(Node dragNode, Node originalNode);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        public virtual bool ProcessKeyboardCharacter(char p);
        private void ProcessSortRequests();
        internal void PushSortRequest();
        internal void PushSortRequest(Node parentNode);
        public void RecalcLayout();
        internal void RecalcLayoutInternal();
        public override void Refresh();
        public virtual void RefreshItems();
        private void ReleaseDragNode(bool drop);
        private void ReleaseMouseOverColumnHeader();
        private void RemoveControlBorderPanel();
        private void RemoveHScrollBar();
        private void RemoveVScrollBar();
        private void RepositionColumnHeader();
        private void RepositionHostedControls(bool performLayout);
        private void RepositionScrollBars();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAlternateRowColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandMouseOverBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandMouseOverBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal void ResetCommandMouseOverForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTileGroupLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTileSize();
        public void Save(Stream outStream);
        public void Save(TextWriter writer);
        public void Save(string fileName);
        public void Save(XmlDocument document);
        public void Save(XmlWriter writer);
        private void SearchBufferExpireTimerTick(object sender, EventArgs e);
        private bool SelectFirstNode(eTreeAction action);
        public void SelectNode(Node node, eTreeAction action);
        internal void SetColumnHeaderControlVisibility(bool visible);
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll", SetLastError=true)]
        private static extern bool SetCursorPos(int X, int Y);
        private void SetDataConnection(object newDataSource, List<BindingMemberInfo> newDisplayMembers, bool force);
        protected virtual void SetItemCore(int index, object value);
        protected virtual void SetItemsCore(IList items);
        private bool SetMouseOverCell(Cell mouseOverCell);
        private bool SetMouseOverNode(Node mouseOverNode);
        private void SetNodeData(Node node, object item, List<string> fieldNames, int bindingIndex);
        internal void SetPendingLayout();
        private void SetSelectedIndex(int value);
        private void SetSizeChanged(Node node);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAlternateRowColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandMouseOverBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandMouseOverBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        internal bool ShouldSerializeCommandMouseOverForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeGridLinesColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTileGroupLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTileSize();
        private Node[] SortNodesByFlatIndex(Node[] dragNodes);
        internal void StartColumnReorder(int x, int y);
        private void StartColumnReorder(int x, int y, ColumnHeaderCollection columns);
        internal void StartColumnResize(int x, int y);
        private void StartColumnResize(int x, int y, ColumnHeaderCollection columns);
        private bool StartDragDrop();
        private bool StartDragDrop(Node[] nodes);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool StartDragDrop(Node node);
        private void TouchHandlerPan(object sender, GestureEventArgs e);
        private void TouchHandlerPanBegin(object sender, GestureEventArgs e);
        private void TouchHandlerPanEnd(object sender, GestureEventArgs e);
        private void UnwireDataSource();
        private void UpdateControlBorderPanel();
        private void UpdateScrollBars();
        private void UpdateScrollState();
        private void UpdateScrollState(Rectangle clientArea, Rectangle controlRect);
        private string UpdateSearchBuffer(string s);
        private void UpdateTreeCursor();
        private bool ValidateDisplayMembers(List<BindingMemberInfo> members);
        internal void ValidateSelectedNode();
        private void VScrollBarScroll(object sender, ScrollEventArgs e);
        private void WireDataSource();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DisposeNodes { get; set; }

        [DefaultValue(false), Browsable(false), Category("Behavior"), Description("Indicates whether sorting of node collection sorts child nodes as well. Default value is false.")]
        public bool DeepSort { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether tooltips are shown when mouse is over the cell when Tooltip property is set.")]
        public bool ShowToolTips { get; set; }

        internal FastReport.DevComponents.AdvTree.ColumnHeaderControl ColumnHeaderControl { get; }

        [Category("Appearance"), DefaultValue(0), Description("Gets or sets the scroll-bar visual style.")]
        public eScrollBarAppearance ScrollBarAppearance { get; set; }

        [Category("Appearance"), Description("Indicates size of the tile in Tile view.")]
        public Size TileSize { get; set; }

        [Description("Indicates whether the selected tree node remains highlighted even when the tree control has lost the focus."), Category("Selection"), DefaultValue(false)]
        public bool HideSelection { get; set; }

        [Browsable(false)]
        public bool IsKeyboardFocusWithin { get; internal set; }

        [Category("Editing"), DefaultValue(true), Description("Indicates whether cell editing is completed when control loses input focus. Default value is true.")]
        public bool EndCellEditingOnLostFocus { get; set; }

        internal ArrayList FullRowBackgroundNodes { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), DefaultValue((string) null), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.ContextMenuBar ContextMenuBar { get; set; }

        [Category("Layout"), DefaultValue((float) 1f), Browsable(false), Description("Indicates zoom factor for the control.")]
        public float Zoom { get; set; }

        [Browsable(false)]
        public Size TreeSize { get; }

        [Category("Style"), Browsable(false), DefaultValue((string) null), Description("Indicates render mode used to render the node.")]
        internal TreeRenderer NodeRenderer { get; set; }

        [Browsable(true), Category("Style"), DefaultValue(0), Description("Indicates render mode used to render the node.")]
        internal eNodeRenderMode RenderMode { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("Gets the style for the background of the control."), Browsable(true)]
        public ElementStyle BackgroundStyle { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Advanced)]
        public int CellHorizontalSpacing { get; set; }

        [Description("Indicates whether automatic drag and drop is enabled."), Category("Behavior"), DefaultValue(true), Browsable(true)]
        public bool DragDropEnabled { get; set; }

        [Category("Appearance"), Browsable(true), Description("Gets or sets whether anti-aliasing is used while painting the tree."), DefaultValue(true)]
        public bool AntiAlias { get; set; }

        [DefaultValue(@"\"), Description("Indicates the delimiter string that the tree node path uses."), Browsable(false)]
        public string PathSeparator { get; set; }

        [Category("Columns"), Description("Indicates whether user can resize the columns."), DefaultValue(true)]
        public bool AllowUserToResizeColumns { get; set; }

        [Category("Columns"), Description("Indicates whether user can reorder the columns."), DefaultValue(false)]
        public bool AllowUserToReorderColumns { get; set; }

        [Description("Gets collection of column headers that appear in the tree."), Category("Columns"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ColumnHeaderCollection Columns { get; }

        [Description("Indicates whether column headers are visible if they are defined through Columns collection."), Category("Columns"), DefaultValue(true)]
        public bool ColumnsVisible { get; set; }

        private int ColumnMoveMarkerIndex { get; set; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyleCollection Styles { get; }

        [Category("Node Style"), Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates default style for the node cell."), DefaultValue((string) null)]
        public ElementStyle CellStyleDefault { get; set; }

        [Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Node Style"), Browsable(true), Description("Indicates default style for the node cell when mouse is pressed."), DefaultValue((string) null)]
        public ElementStyle CellStyleMouseDown { get; set; }

        [Category("Node Style"), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates default style for the node cell when mouse is over the cell."), Browsable(true)]
        public ElementStyle CellStyleMouseOver { get; set; }

        [Category("Node Style"), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates default style for the node cell when cell is selected."), Browsable(true)]
        public ElementStyle CellStyleSelected { get; set; }

        [Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Node Style"), Browsable(true), Description("Indicates default style for the node cell when cell is disabled."), DefaultValue((string) null)]
        public ElementStyle CellStyleDisabled { get; set; }

        [Category("Node Style"), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Gets or sets default style for the node cell when node that cell belongs to is expanded."), Browsable(true)]
        public ElementStyle NodeStyleExpanded { get; set; }

        [Category("Node Style"), Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Gets or sets default style for the node."), DefaultValue((string) null)]
        public ElementStyle NodeStyle { get; set; }

        [Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Node Style"), Browsable(true), Description("Gets or sets style of the node when node is selected."), DefaultValue((string) null)]
        public ElementStyle NodeStyleSelected { get; set; }

        [Category("Node Style"), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Gets or sets style of the node when mouse is over node."), Browsable(true)]
        public ElementStyle NodeStyleMouseOver { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Gets the collection of tree nodes that are assigned to the tree control.")]
        public NodeCollection Nodes { get; }

        [Description("Indicates vertical spacing between nodes in pixels."), Category("Layout"), DefaultValue(3)]
        public int NodeSpacing { get; set; }

        [Description("Indicates horizontal spacing between nodes in pixels when control is in Tile layout."), DefaultValue(4), Category("Layout")]
        public int NodeHorizontalSpacing { get; set; }

        [Category("Columns"), Description(""), DefaultValue(false)]
        public bool GridRowLines { get; set; }

        [Description("Indicates whether column can be resized when mouse is over the column grid line and outside of the column header."), DefaultValue(false), Category("Columns")]
        public bool GridColumnLineResizeEnabled { get; set; }

        [Description("Indicates whether grid lines are displayed when columns are defined."), Category("Columns"), DefaultValue(true)]
        public bool GridColumnLines { get; set; }

        [Category("Columns"), Description("Indicates grid lines color.")]
        public Color GridLinesColor { get; set; }

        [Category("Columns"), Description("Indicates alternate row color applied to every other row.")]
        public Color AlternateRowColor { get; set; }

        [Browsable(true), Category("Column Header Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the style class assigned to the child nodes columns."), DefaultValue((string) null)]
        public ElementStyle NodesColumnsBackgroundStyle { get; set; }

        [Description("Indicates the style class assigned to the column."), Category("Column Header Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DefaultValue((string) null)]
        public ElementStyle ColumnsBackgroundStyle { get; set; }

        [Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null), Browsable(true), Description("Indicates the style class assigned to the column."), Category("Column Header Style")]
        public ElementStyle ColumnStyleNormal { get; set; }

        [DefaultValue((string) null), Category("Column Header Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the style class assigned to the column when mouse is down."), Browsable(true)]
        public ElementStyle ColumnStyleMouseDown { get; set; }

        [Category("Column Header Style"), Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the style class assigned to the cell when mouse is over the column."), DefaultValue((string) null)]
        public ElementStyle ColumnStyleMouseOver { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Collection that holds definition of column headers associated with nodes.")]
        internal HeadersCollection Headers { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Node SelectedNode { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NodeCollection SelectedNodes { get; }

        [Category("Selection"), Description("Indicates whether multi-node selection is enabled."), DefaultValue(false)]
        public bool MultiSelect { get; set; }

        [DefaultValue(0), Description("Indicates rule that governs the multiple node selection."), Category("Selection")]
        public eMultiSelectRule MultiSelectRule { get; set; }

        internal FastReport.DevComponents.AdvTree.Layout.NodeLayout NodeLayout { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public FastReport.DevComponents.AdvTree.Display.NodeDisplay NodeDisplay { get; }

        [Browsable(false)]
        public bool IsUpdateSuspended { get; }

        [Browsable(false)]
        public bool IsLayoutPending { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SuspendPaint { get; set; }

        [Description("Indicates the ImageList that contains the Image objects used by the tree nodes."), DefaultValue((string) null), Browsable(true), Category("Images")]
        public System.Windows.Forms.ImageList ImageList { get; set; }

        [Description("Indicates the image-list index value of the default image that is displayed by the tree nodes."), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), Category("Images")]
        public int ImageIndex { get; set; }

        [DefaultValue((string) null), Description("Indicates custom image that is displayed instead default check box representation when check box in cell is checked"), Category("CheckBox Images")]
        public Image CheckBoxImageChecked { get; set; }

        [Category("CheckBox Images"), Description("Indicates custom image that is displayed instead default check box representation when check box in cell is unchecked"), DefaultValue((string) null)]
        public Image CheckBoxImageUnChecked { get; set; }

        [Description("Indicates custom image that is displayed instead default check box representation when check box in cell is in indeterminate state"), Category("CheckBox Images"), DefaultValue((string) null)]
        public Image CheckBoxImageIndeterminate { get; set; }

        [DefaultValue((string) null), Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.NodeConnectorTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the nested nodes connector."), Category("Connectors")]
        public NodeConnector NodesConnector { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Category("Connectors"), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.NodeConnectorTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the linked nodes connector."), Browsable(false)]
        public NodeConnector SelectedPathConnector { get; set; }

        [Category("Appearance"), DefaultValue(0), Description("Indicates layout of the cells inside the node."), Browsable(true)]
        public eCellLayout CellLayout { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates layout of the cells inside the node."), Browsable(true)]
        public eCellPartLayout CellPartLayout { get; set; }

        [DefaultValue(2), Category("Appearance"), Description("Indicates the color scheme style."), Browsable(true)]
        public eColorSchemeStyle ColorSchemeStyle { get; set; }

        internal FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; }

        [DefaultValue(true), Description("Indicates whether the content of the control is centered within the bounds of control."), Category("Layout"), Browsable(true)]
        internal bool CenterContent { get; set; }

        [DefaultValue(false), Category("Selection"), Description("Indicates whether selection is drawn for selected cell only instead of all cells inside of node")]
        public bool SelectionPerCell { get; set; }

        [Category("Selection"), Description("Indicates whether selection appearance changes depending on whether control has input focus."), DefaultValue(true)]
        public bool SelectionFocusAware { get; set; }

        [Category("Selection"), Description("Indicates node selection box style."), DefaultValue(1)]
        public eSelectionStyle SelectionBoxStyle { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether selection box is drawn around selected node."), Category("Selection")]
        public bool SelectionBox { get; set; }

        [Browsable(true), Description("Indicates the size in pixels of the selection box drawn around selected node."), DefaultValue(4), Category("Selection")]
        internal int SelectionBoxSize { get; set; }

        [Description("Indicates whether node is selected when mouse is pressed anywhere within node vertical bounds."), DefaultValue(true), Category("Selection")]
        public bool FullRowSelect { get; set; }

        [DefaultValue(0x18), Category("Expand Button"), Description("Indicates total node expand area width in pixels.")]
        public int ExpandWidth { get; set; }

        [Category("Expand Button"), Browsable(true), Description("Indicates size of the expand button that is used to expand/collapse node.")]
        public Size ExpandButtonSize { get; set; }

        [Category("Expand Button"), Browsable(true), Description("Indicates expand button border color.")]
        public Color ExpandBorderColor { get; set; }

        [Description("Indicates expand button border color."), Browsable(true), Category("Expand Button"), DefaultValue(0x3e)]
        public eColorSchemePart ExpandBorderColorSchemePart { get; set; }

        [Browsable(true), Description("Indicates expand button back color."), Category("Expand Button")]
        public Color ExpandBackColor { get; set; }

        [Category("Expand Button"), Browsable(true), Description("Indicates expand button back color."), DefaultValue(0x3e)]
        public eColorSchemePart ExpandBackColorSchemePart { get; set; }

        [Description("Indicates expand button target gradient back color."), Browsable(true), Category("Expand Button")]
        public Color ExpandBackColor2 { get; set; }

        [Description("Indicates expand button target gradient back color."), Browsable(true), Category("Expand Button"), DefaultValue(0x3e)]
        public eColorSchemePart ExpandBackColor2SchemePart { get; set; }

        [Browsable(true), Category("Expand Button"), Description("Indicates expand button line color.")]
        public Color ExpandLineColor { get; set; }

        [Category("Expand Button"), Browsable(true), DefaultValue(0x3e), Description("Indicates expand button line color.")]
        public eColorSchemePart ExpandLineColorSchemePart { get; set; }

        [Category("Expand Button"), Browsable(true), Description("Indicates expand button background gradient angle."), DefaultValue(0)]
        public int ExpandBackColorGradientAngle { get; set; }

        [Browsable(true), Category("Expand Button"), DefaultValue((string) null), Description("Indicates expand button image which is used to indicate that node will be expanded.")]
        public Image ExpandImage { get; set; }

        [Browsable(true), Category("Expand Button"), DefaultValue((string) null), Description("Indicates expand button image which is used to indicate that node will be collapsed.")]
        public Image ExpandImageCollapse { get; set; }

        [DefaultValue(1), Browsable(true), Description("Indicates type of the expand button used to expand/collapse nodes."), Category("Expand Button")]
        public eExpandButtonType ExpandButtonType { get; set; }

        [Browsable(true), Description("Indicates display root node."), DefaultValue((string) null), Category("Appearance")]
        public Node DisplayRootNode { get; set; }

        [Browsable(true), Description("Indicates width of the command button."), Category("Command Button"), DefaultValue(10)]
        internal int CommandWidth { get; set; }

        [Description("Indicates command button back color."), Browsable(true), Category("Command Button")]
        internal Color CommandBackColor { get; set; }

        [Category("Command Button"), Browsable(true), Description("Indicates command button back color."), DefaultValue(13)]
        internal eColorSchemePart CommandBackColorSchemePart { get; set; }

        [Description("Indicates command button target gradient back color."), Browsable(true), Category("Command Button")]
        internal Color CommandBackColor2 { get; set; }

        [DefaultValue(14), Browsable(true), Category("Command Button"), Description("Indicates command button target gradient back color.")]
        internal eColorSchemePart CommandBackColor2SchemePart { get; set; }

        [Browsable(true), Category("Command Button"), Description("Indicates command button fore color.")]
        internal Color CommandForeColor { get; set; }

        [Browsable(true), Category("Command Button"), DefaultValue(15), Description("Indicates command button foreground color.")]
        internal eColorSchemePart CommandForeColorSchemePart { get; set; }

        [Browsable(true), Category("Expand Button"), DefaultValue(0), Description("Indicates command button background gradient angle.")]
        internal int CommandBackColorGradientAngle { get; set; }

        [Browsable(true), Description("Indicates command button mouse over back color."), Category("Command Button")]
        internal Color CommandMouseOverBackColor { get; set; }

        [Browsable(true), Description("Indicates command button mouse over back color."), Category("Command Button"), DefaultValue(30)]
        internal eColorSchemePart CommandMouseOverBackColorSchemePart { get; set; }

        [Browsable(true), Description("Indicates command button mouse over target gradient back color."), Category("Command Button")]
        internal Color CommandMouseOverBackColor2 { get; set; }

        [Category("Command Button"), Browsable(true), Description("Indicates command button mouse over target gradient back color."), DefaultValue(0x23)]
        internal eColorSchemePart CommandMouseOverBackColor2SchemePart { get; set; }

        [Description("Indicates command button mouse over fore color."), Browsable(true), Category("Command Button")]
        internal Color CommandMouseOverForeColor { get; set; }

        [Description("Indicates command button mouse over foreground color."), Browsable(true), Category("Command Button"), DefaultValue(0x21)]
        internal eColorSchemePart CommandMouseOverForeColorSchemePart { get; set; }

        [DefaultValue(0), Category("Expand Button"), Browsable(true), Description("Indicates command button mouse over background gradient angle.")]
        internal int CommandMouseOverBackColorGradientAngle { get; set; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether the label text of the node cells can be edited."), Category("Editing")]
        public bool CellEdit { get; set; }

        [Browsable(false)]
        public bool IsCellEditing { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether keyboard incremental search is enabled.")]
        public bool KeyboardSearchEnabled { get; set; }

        [DefaultValue(0x3e8), Category("Behavior"), Description("Indicates keyboard search buffer expiration timeout.")]
        public int SearchBufferExpireTimeout { get; set; }

        [Description("Indicates whether search buffer is auto-cleared regardless of the expiration timeout if node is not found using current buffer content."), Category("Behavior"), DefaultValue(true)]
        public bool SearchBufferAutoClearNotFound { get; set; }

        [Description("Indicates whether double-clicking the node will toggle its expanded state."), Category("Behavior"), DefaultValue(true)]
        public bool DoubleClickTogglesNode { get; set; }

        [DefaultValue(false), Category("Appearance"), Description("Indicates whether node is highlighted when mouse enters the node.")]
        public bool HotTracking { get; set; }

        [Browsable(false)]
        public bool IsMovingColumn { get; }

        private bool FireHoverEvent { get; }

        [Category("Appearance"), DefaultValue(0), Description("Indicates how control positions the items.")]
        public eView View { get; set; }

        [Category("Columns"), Description("Indicates color of the group divider line when in tile view.")]
        public Color TileGroupLineColor { get; set; }

        [Browsable(false)]
        public Node MouseOverNode { get; }

        [Browsable(true), DefaultValue((string) null), Category("Appearance"), Description("Specifies the default mouse cursor displayed when mouse is over the cell.")]
        public Cursor DefaultCellCursor { get; set; }

        internal ArrayList HostedControlCells { get; }

        [Browsable(false), DefaultValue(true)]
        public bool ClipHostedControls { get; set; }

        internal bool IsRepositioningControls { get; }

        internal bool InvalidControlBorder { get; set; }

        [Browsable(false)]
        public VScrollBarAdv VScrollBar { get; }

        [Description("Indicates whether Vertical Scroll-bar is shown if needed because content of the control exceeds available height."), Category("Appearance"), DefaultValue(true)]
        public bool VScrollBarVisible { get; set; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether Vertical Scroll-bar is shown if needed because content of the control exceeds available height.")]
        public bool HScrollBarVisible { get; set; }

        [Browsable(false)]
        public HScrollBarAdv HScrollBar { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size AutoScrollMargin { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AutoScroll { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size AutoScrollMinSize { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Description("Indicates location of the auto-scroll position.")]
        public Point AutoScrollPosition { get; set; }

        internal int ColumnHeaderHeight { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Node> CheckedNodes { get; }

        internal bool HasSerializeNodeHandlers { get; }

        internal bool HasDeserializeNodeHandlers { get; }

        [DefaultValue(0x18), Description("Indicates offset in pixels from node's X position that is used during drag &amp; drop operation to indicate that dragged node is dropped as child node of the parent's node."), Category("Behavior")]
        public int DropAsChildOffset { get; set; }

        [Description("Indicates whether drag &amp; drop internal implementation allows the copying of the node being dragged when CTRL key is pressed."), DefaultValue(true), Category("Behavior")]
        public bool DragDropNodeCopyEnabled { get; set; }

        [DefaultValue(true), Description("Indicates whether control accepts the dragged nodes from other AdvTree controls."), Category("Behavior")]
        public bool AllowExternalDrop { get; set; }

        [Category("Appearance"), DefaultValue(0x10), Description("Indicates distance to indent each of the child tree node levels.")]
        public int Indent { get; set; }

        [Description("Indicates whether drop marker is displayed during drag-drop operation."), DefaultValue(true), Category("Behavior")]
        public bool PaintDragDropInsertMarker { get; set; }

        [Browsable(false)]
        public bool IsDragDropInProgress { get; }

        [DefaultValue(true), Category("Selection"), Description("Indicates whether number of nodes being dragged is displayed on drag node preview.")]
        public bool MultiNodeDragCountVisible { get; set; }

        [Category("Selection"), DefaultValue(true), Description("Indicates whether multiple nodes drag &amp; drop is enabled.")]
        public bool MultiNodeDragDropAllowed { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Browsable(false)]
        public override Image BackgroundImage { get; set; }

        [Browsable(false)]
        public override ImageLayout BackgroundImageLayout { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }

        [Browsable(false), DefaultValue(true)]
        public bool ResetAutoScrollPositionOnClearedNodes { get; set; }

        [DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.DataMembersSelector, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data"), Description("Indicates comma separated list of property or column names to display on popup tree control")]
        public string DisplayMembers { get; set; }

        [Category("Data"), AttributeProvider(typeof(IListSource)), Description("Indicates data source for the ComboTree."), DefaultValue((string) null), RefreshProperties(RefreshProperties.Repaint)]
        public object DataSource { get; set; }

        [DefaultValue(false), Description("Indicates whether formatting is applied to the DisplayMembers property of the control.")]
        public bool FormattingEnabled { get; set; }

        [Description("Indicates format-specifier characters that indicate how a value is to be displayed."), MergableProperty(false), Editor("System.Windows.Forms.Design.FormatStringEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), DefaultValue("")]
        public string FormatString { get; set; }

        [EditorBrowsable(EditorBrowsableState.Advanced), DefaultValue((string) null), Browsable(false)]
        public IFormatProvider FormatInfo { get; set; }

        [Description("Indicates comma separated field or property names that holds the value that is used to identify node and parent node. Format expected is: FieldNodeId,ParentNodeFieldId. For example if your table represents departments, you have DepartmentId field which uniquely identifies a department and ParentDepartmentId field which identifies parent of the department if any you would set this property to DepartmentId,ParentDepartmentId."), DefaultValue(""), Category("Data")]
        public string ParentFieldNames { get; set; }

        [Category("Data"), DefaultValue(""), Description("Indicates comma separated list of field or property names that are used for grouping when data-binding is used")]
        public string GroupingMembers { get; set; }

        [Category("Node Style"), Browsable(true), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null), Description("Gets or sets default style for the node.")]
        public ElementStyle GroupNodeStyle { get; set; }

        private bool AllowSelection { get; }

        protected CurrencyManager DataManager { get; }

        [Description("Gets or sets the index specifying the currently selected item."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex { get; set; }

        [DefaultValue(""), Description("property to use as the actual value for the items in the control. Applies to data-binding scenarios. SelectedValue property will return the value of selected node as indicated by this property."), Category("Data"), Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public string ValueMember { get; set; }

        [DefaultValue((string) null), Browsable(false), Category("Data"), Bindable(true), Description("Indicates value of the member property specified by the ValueMember property."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedValue { get; set; }

        [DefaultValue(true), Browsable(false)]
        public bool EnableDataPositionChange { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether touch support for scrolling is enabled.")]
        public bool TouchEnabled { get; set; }

        private int TriggerPageChangeOffset { get; }

        private int MaximumReversePageOffset { get; }

        public class AdvTreeAccessibleObject : Control.ControlAccessibleObject
        {
            private FastReport.DevComponents.AdvTree.AdvTree _Owner;

            public AdvTreeAccessibleObject(FastReport.DevComponents.AdvTree.AdvTree owner);
            internal void GenerateEvent(Node sender, AccessibleEvents e);
            public override AccessibleObject GetChild(int iIndex);
            public override int GetChildCount();

            public override AccessibleRole Role { get; }

            public override AccessibleObject Parent { get; }

            public override Rectangle Bounds { get; }

            public override AccessibleStates State { get; }
        }

        private delegate void NoArgumentsDelegate();
    }
}

