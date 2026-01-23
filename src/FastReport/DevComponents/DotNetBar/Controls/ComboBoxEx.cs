namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.ComboBoxExDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(ComboBoxEx), "Controls.ComboBoxEx.ico")]
    public class ComboBoxEx : ComboBox, ICommandSource
    {
        private const uint GW_CHILD = 5;
        private const uint CBN_DROPDOWN = 7;
        private const uint CBN_CLOSEUP = 8;
        private ComboBoxEx.OnDropDownChangeEventHandler DropDownChange;
        private eDotNetBarStyle m_Style;
        private bool m_DefaultStyle;
        private bool m_MouseOver;
        private bool m_MouseOverThumb;
        private bool _DroppedDown;
        private bool m_WindowsXPAware;
        private bool m_DisableInternalDrawing;
        private ImageList m_ImageList;
        private int m_DropDownHeight;
        private IntPtr m_LastFocusWindow;
        private IntPtr m_DropDownHandle;
        private ComboBoxEx.ComboTextBoxMsgHandler m_TextWindowMsgHandler;
        private bool m_PreventEnterBeep;
        private string m_WatermarkText;
        private bool m_Focused;
        private Font m_WatermarkFont;
        private Color m_WatermarkColor;
        private bool m_IsStandalone;
        private Timer m_MouseOverTimer;
        private Rectangle m_ThumbRect;
        private bool _FocusHighlightEnabled;
        private static Color _DefaultHighlightColor;
        private Color _FocusHighlightColor;
        private bool _FocusCuesEnabled;
        private bool _WatermarkEnabled;
        private eWatermarkBehavior _WatermarkBehavior;
        private BodyElement m_TextMarkup;
        private bool m_UseCustomBackColor;
        internal BaseItem ParentItem;
        private Timer m_DropDownTrackTimer;
        private ComboBoxEx.ComboBoxPopupMsgHandler _PopupMsgHandler;
        private bool _RenderThumb;
        private bool _RenderBorder;
        private int m_SelectedIndexInternal;
        private bool _InSelectedIndexChanged;
        private bool _AutoItemHeight;
        private Color _DisabledForeColor;
        private Color _DisabledBackColor;
        private string _DropDownColumns;
        private FastReport.DevComponents.AdvTree.AdvTree _MultiColumnDisplay;
        private string _DropDownColumnsHeaders;
        private string[] _ColumnsHeaders;
        private CancelEventHandler BeforeMultiColumnPopupOpen;
        private ComboBoxEx.eDataChange _DataChangeType;
        private DateTime _MultiDropDownOpenedAtTime;
        private DateTime _MultiDropDownClosedAtTime;
        private PopupHostController _PopupController;
        private bool _DisconnectedPopupDataSource;
        private DataColumnEventHandler DataColumnCreated;
        private AdvTreeNodeCancelEventHandler SelectionChanging;
        private bool _SelectionClosesPopup;
        private bool _PreservePopupSize;
        private bool _EnablePopupResize;
        private bool _PopupCloseButtonVisible;
        private ICommand _Command;
        private object _CommandParameter;

        [Description("Occurs before the multi-column popup is opened and it allows canceling of popup by setting CancelEventArgs.Cancel=true.")]
        public event CancelEventHandler BeforeMultiColumnPopupOpen;

        [Description("Occurs when ColumnHeader is automatically created by control as result of data binding for multi-column drop down and provides you with opportunity to modify it.")]
        public event DataColumnEventHandler DataColumnCreated;

        public event ComboBoxEx.OnDropDownChangeEventHandler DropDownChange;

        [Description("Occurs before selection on multi-column drop-down has changed and allows canceling of the change.")]
        public event AdvTreeNodeCancelEventHandler SelectionChanging;

        static ComboBoxEx();
        public ComboBoxEx();
        private void CloseMultiColumnDropDown();
        private FastReport.DevComponents.AdvTree.AdvTree CreateMultiColumnDisplayControl();
        private void CreatePopupHandler(IntPtr handle);
        protected override void Dispose(bool disposing);
        private void DrawArrow(Rectangle r, Graphics g, Brush b);
        protected virtual void DrawComboItem(DrawItemEventArgs e);
        private void DrawFocusRectangle(DrawItemEventArgs e);
        private void DrawFontItem(DrawItemEventArgs e);
        protected virtual void DrawObjectItem(DrawItemEventArgs e);
        private void DrawWatermark(Graphics g);
        private void DropDownTrackTimerTick(object sender, EventArgs e);
        protected virtual void ExecuteCommand();
        private ComboBoxEx.InternalComboColors GetComboColors();
        protected virtual Size GetComboItemSize(ComboItem item);
        protected virtual Size GetComboItemSize(ComboItem item, Graphics g);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int GetFontHeight();
        private MarkupDrawContext GetMarkupDrawContext(Graphics g);
        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTable();
        internal Rectangle GetThumbRect(Rectangle r);
        private Rectangle GetWatermarkBounds();
        [DllImport("user32", CharSet=CharSet.Auto, SetLastError=true)]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
        private void InternalDrawItem(DrawItemEventArgs e);
        private bool IsDataChange(ComboBoxEx.eDataChange changeType);
        public void LoadFonts();
        private void MarkupTextChanged();
        private void MeasureFontItem(MeasureItemEventArgs e);
        private void MouseOverTimerTick(object sender, EventArgs e);
        protected virtual void OnBeforeMultiColumnPopupOpen(CancelEventArgs e);
        protected override void OnBindingContextChanged(EventArgs e);
        protected virtual void OnCommandChanged();
        protected virtual void OnDataColumnCreated(DataColumnEventArgs e);
        protected override void OnDataSourceChanged(EventArgs e);
        protected override void OnDrawItem(DrawItemEventArgs e);
        protected override void OnDropDown(EventArgs e);
        protected override void OnDropDownClosed(EventArgs e);
        protected virtual void OnDropDownColumnsChanged(string oldValue, string newValue);
        protected virtual void OnDropDownColumnsHeadersChanged(string oldValue, string newValue);
        protected override void OnDropDownStyleChanged(EventArgs e);
        protected override void OnEnabledChanged(EventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLeave(EventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnMeasureItem(MeasureItemEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnSelectedIndexChanged(EventArgs e);
        protected virtual void OnSelectionChanging(AdvTreeNodeCancelEventArgs e);
        protected override void OnTextChanged(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        private void OpenMultiColumnDropDown();
        private void PaintComboBackground(Graphics g, Rectangle controlBounds, ComboBoxEx.InternalComboColors colors);
        private void PaintComboBorder(Graphics g, Rectangle controlBounds, ComboBoxEx.InternalComboColors colors);
        private void PaintComboBox(Graphics g, Rectangle r);
        private Rectangle PaintComboThumb(Graphics g, Rectangle r, ComboBoxEx.InternalComboColors colors);
        private void PopupControllerClosed(object sender, ToolStripDropDownClosedEventArgs e);
        public override bool PreProcessMessage(ref Message m);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        protected override bool ProcessDialogKey(Keys keyData);
        public void ReleaseFocus();
        private void ReleasePopupHandler();
        private void RemoveTheme(IntPtr handle);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledBackColor();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public void ResetDisabledForeColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        private void ResizeMarkup();
        private void SetMouseOverTimerEnabled(bool value);
        private void SetupTextBoxMessageHandler();
        [DllImport("user32", CharSet=CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] string pszSubAppName, [MarshalAs(UnmanagedType.LPWStr)] string pszSubIdList);
        private bool ShouldDrawWatermark();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledBackColor();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShouldSerializeDisabledForeColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        private void StartDropDownTrackTimer();
        private void StopDropDownTrackTimer();
        private void TextBoxMouseLeave(object sender, EventArgs e);
        private void TextBoxPaint(object sender, PaintEventArgs e);
        private void TreeAfterNodeSelect(object sender, AdvTreeNodeEventArgs e);
        private void TreeBeforeNodeSelect(object sender, AdvTreeNodeCancelEventArgs e);
        private void TreeDataColumnCreated(object sender, DataColumnEventArgs e);
        private void TreeKeyDown(object sender, KeyEventArgs e);
        private void TreeNodeClick(object sender, TreeNodeMouseEventArgs e);
        private void TreeNodeMouseDown(object sender, TreeNodeMouseEventArgs e);
        private void UpdateBackColor();
        private void UpdateItemHeight();
        [DllImport("user32")]
        private static extern bool ValidateRect(IntPtr hWnd, ref NativeFunctions.RECT pRect);
        protected override void WndProc(ref Message m);

        [Description("Indicates whether control displays focus cues when focused."), Category("Behavior"), DefaultValue(true)]
        public virtual bool FocusCuesEnabled { get; set; }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates the appearance of the control.")]
        public bool IsStandalone { get; set; }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled { get; set; }

        [Category("Appearance"), Localizable(true), Browsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus.")]
        public string WatermarkText { get; set; }

        [Description("Indicates watermark hiding behaviour."), DefaultValue(0), Category("Behavior")]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Appearance"), Description("Indicates watermark font.")]
        public Font WatermarkFont { get; set; }

        [Browsable(true), Description("Indicates watermark text color."), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor { get; set; }

        [DefaultValue(false), Browsable(false)]
        public bool UseCustomBackColor { get; set; }

        [Category("Behavior"), DefaultValue(false), Browsable(false), Description("Makes Combo box appear the same as built-in Combo box.")]
        public bool DefaultStyle { get; set; }

        [DefaultValue(false), Browsable(false), Category("Behavior"), Description("When running on WindowsXP draws control using the Windows XP Themes if theme manager is enabled.")]
        public bool ThemeAware { get; set; }

        [DefaultValue(false), Description("Disables internal drawing support for the List-box portion of Combo-box."), Browsable(true), Category("Behavior")]
        public bool DisableInternalDrawing { get; set; }

        [Description("Indicates whether combo box generates the audible alert when Enter key is pressed."), DefaultValue(false), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public bool PreventEnterBeep { get; set; }

        [Browsable(true), DefaultValue((string) null), Description("The ImageList control used by Combo box to draw images."), Category("Behavior")]
        public ImageList Images { get; set; }

        [Browsable(true), Description("Determines the display of the item when shown."), Category("Appearance"), DefaultValue(4)]
        public eDotNetBarStyle Style { get; set; }

        private bool MouseOverThumb { get; set; }

        private bool DroppedDownInternal { get; set; }

        [Browsable(false)]
        public bool IsToolbarStyle { get; }

        internal bool RenderThumb { get; set; }

        internal bool RenderBorder { get; set; }

        public override string Text { get; set; }

        [Description("Indicates whether ItemHeight property is set automatically based on the current font when DrawMode=OwnerDrawFixed"), DefaultValue(true), Category("Behavior")]
        public bool AutoItemHeight { get; set; }

        [Description("Indicates text color for the text in combo-box when control Enabled property is set to false. Setting this property is effective only for DropDownList ComboBox style."), Category("Appearance")]
        public Color DisabledForeColor { get; set; }

        [Description("Indicates control background color when control is disabled"), Category("Appearance")]
        public Color DisabledBackColor { get; set; }

        [Browsable(false)]
        public IntPtr DropDownHandle { get; }

        internal bool MouseOver { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ComboItemsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Localizable(true)]
        public ComboBox.ObjectCollection Items { get; }

        [Category("Appearance"), Browsable(true), DefaultValue(false), Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus.")]
        public virtual bool FocusHighlightEnabled { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled.")]
        public virtual Color FocusHighlightColor { get; set; }

        [DefaultValue(""), Category("Multi-Column"), Description("Indicates comma separated list of field names that are displayed on drop down. When set it activates ComboBoxEx multi-column drop-down mode."), Editor("FastReport.DevComponents.DotNetBar.Design.DataMembersSelector, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string DropDownColumns { get; set; }

        [Description("Indicates custom column names with each column separated by new line, i.e. \r\n escape sequence."), Category("Multi-Column"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.ColumnNamesEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColumnNamesConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
        public string DropDownColumnsHeaders { get; set; }

        private bool IsMultiColumnDropDown { get; }

        protected bool DisconnectedPopupDataSource { get; set; }

        [DefaultValue(true), Category("Multi-Column"), Description("Indicates whether selection change on multi-column drop-down closes the popup. Default value is true. Applies to multi-column drop-down only.")]
        public bool SelectionClosesPopup { get; set; }

        [Description("Indicates whether multi-column popup size is preserved between popup displays if popup is resized by end-user. Applies to multi-column drop-down only."), Category("Multi-Column"), DefaultValue(true)]
        public bool PreservePopupSize { get; set; }

        [DefaultValue(true), Category("Multi-Column"), Description("Indicates whether multi-column popup can be resized by end user. Applies to multi-column drop-down only.")]
        public bool EnablePopupResize { get; set; }

        [DefaultValue(true), Category("Multi-Column"), Description("Indicates whether multi-column popup close button is visible.")]
        public bool PopupCloseButtonVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPopupOpen { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.AdvTree.AdvTree MultiColumnDisplayControl { get; }

        [DefaultValue((string) null), Category("Commands"), Description("Indicates the command assigned to the item.")]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        ICommand ICommandSource.Command { get; set; }

        [Localizable(true), Description("Indicates user defined data value that can be passed to the command when it is executed."), Browsable(true), DefaultValue((string) null), Category("Commands"), TypeConverter(typeof(StringConverter))]
        public object CommandParameter { get; set; }

        private class ComboBoxPopupMsgHandler : NativeWindow
        {
            protected override void WndProc(ref Message m);
        }

        private class ComboTextBoxMsgHandler : NativeWindow
        {
            private const int WM_MOUSELEAVE = 0x2a3;
            private const int WM_MOUSEMOVE = 0x200;
            private const int TME_LEAVE = 2;
            private EventHandler MouseLeave;
            private PaintEventHandler Paint;
            private bool m_MouseTracking;

            public event EventHandler MouseLeave;

            public event PaintEventHandler Paint;

            [DllImport("user32", CharSet=CharSet.Auto, SetLastError=true)]
            private static extern bool TrackMouseEvent(ref ComboBoxEx.ComboTextBoxMsgHandler.TRACKMOUSEEVENT lpEventTrack);
            protected override void WndProc(ref Message m);

            [StructLayout(LayoutKind.Sequential)]
            private struct TRACKMOUSEEVENT
            {
                public int cbSize;
                public int dwFlags;
                public IntPtr hwndTrack;
                public int dwHoverTime;
            }
        }

        [Flags]
        private enum eDataChange
        {
            public const ComboBoxEx.eDataChange None = ComboBoxEx.eDataChange.None;,
            public const ComboBoxEx.eDataChange DataSourceChanged = ComboBoxEx.eDataChange.DataSourceChanged;,
            public const ComboBoxEx.eDataChange DropDownColumnsChanged = ComboBoxEx.eDataChange.DropDownColumnsChanged;,
            public const ComboBoxEx.eDataChange BindingContextChanged = ComboBoxEx.eDataChange.BindingContextChanged;,
            public const ComboBoxEx.eDataChange All = ComboBoxEx.eDataChange.All;
        }

        private class InternalComboColors
        {
            public Color Background;
            public Color Border;
            public LinearGradientColorTable ThumbBackground;
            public Color ThumbText;
            public LinearGradientColorTable ThumbBorderOuter;
            public LinearGradientColorTable ThumbBorderInner;

            public InternalComboColors();
        }

        public delegate void OnDropDownChangeEventHandler(object sender, bool Expanded);
    }
}

