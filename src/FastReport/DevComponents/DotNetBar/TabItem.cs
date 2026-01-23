namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.TabItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false), ComVisible(false), DesignTimeVisible(false)]
    public class TabItem : Component, IBlock, ISimpleTab
    {
        private int m_ImageIndex;
        private System.Drawing.Image m_Image;
        private System.Drawing.Icon m_Icon;
        private string m_Text;
        private TabStrip m_Parent;
        private bool m_Visible;
        private Rectangle m_DisplayRectangle;
        private BaseItem m_DotNetBarItem;
        private Control m_BoundControl;
        private object m_ItemData;
        private Color m_BackColor;
        private Color m_BackColor2;
        private int m_BackColorGradientAngle;
        private Color m_LightBorderColor;
        private Color m_DarkBorderColor;
        private Color m_BorderColor;
        private Color m_TextColor;
        private string m_Name;
        private eTabItemColor m_PredefinedColor;
        private object m_Tag;
        private string m_Tooltip;
        private Rectangle m_CloseButtonBounds;
        private bool m_CloseButtonMouseOver;
        private bool m_CloseButtonVisible;
        private MouseEventHandler MouseDown;
        private MouseEventHandler MouseUp;
        private EventHandler MouseHover;
        private EventHandler MouseEnter;
        private EventHandler MouseLeave;
        private MouseEventHandler MouseMove;
        private EventHandler Click;
        private TabItemAccessibleObject _ItemAccessibleObject;
        private Padding _Margin;

        public event EventHandler Click;

        public event MouseEventHandler MouseDown;

        public event EventHandler MouseEnter;

        public event EventHandler MouseHover;

        public event EventHandler MouseLeave;

        public event MouseEventHandler MouseMove;

        public event MouseEventHandler MouseUp;

        public TabItem();
        public TabItem(IContainer container);
        protected virtual System.Windows.Forms.AccessibleObject CreateAccessibilityInstance();
        internal System.Drawing.Image GetImage();
        public Font GetTabFont();
        internal void InvokeClick(EventArgs e);
        internal void InvokeMouseDown(MouseEventArgs e);
        internal void InvokeMouseEnter(EventArgs e);
        internal void InvokeMouseHover(EventArgs e);
        internal void InvokeMouseLeave(EventArgs e);
        internal void InvokeMouseMove(MouseEventArgs e);
        internal void InvokeMouseUp(MouseEventArgs e);
        private void OnImageChanged();
        private void OnTextChanged();
        public void PerformClick();
        private void Refresh();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDarkBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false)]
        public void ResetIcon();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false)]
        public void ResetImage();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false)]
        public void ResetImageIndex();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLightBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        internal void SetParent(TabStrip tabstrip);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackColor2();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeDarkBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeLightBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        public override string ToString();

        [DevCoBrowsable(false), Browsable(false)]
        public virtual System.Windows.Forms.AccessibleObject AccessibleObject { get; }

        [DevCoBrowsable(true), Browsable(true), Description("Indicates the tab image index"), TypeConverter(typeof(ImageIndexConverter)), Category("Appearance"), DefaultValue(-1), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public int ImageIndex { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [Browsable(true), Description("Indicates the tab image."), DevCoBrowsable(true), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image { get; set; }

        [Description("Indicates the tab icon. Icon has same functionality as Image except that it support Alpha blending."), Browsable(true), DevCoBrowsable(true), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Icon Icon { get; set; }

        [Description("Indicates the text displayed on the tab."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Localizable(true)]
        public string Text { get; set; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Indicates whether the tab is visible.")]
        public bool Visible { get; set; }

        [DevCoBrowsable(false), Browsable(false)]
        public Rectangle DisplayRectangle { get; }

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle CloseButtonBounds { get; set; }

        internal Rectangle _DisplayRectangle { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BaseItem AttachedItem { get; set; }

        [Browsable(false)]
        internal bool CloseButtonMouseOver { get; set; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue((string) null), Description("Indicates the control that is attached to this tab.")]
        public Control AttachedControl { get; set; }

        public TabStrip Parent { get; }

        [DefaultValue((string) null), DevCoBrowsable(true), Browsable(false)]
        public object ItemData { get; set; }

        internal Size IconSize { get; }

        [Description("Indicates the inactive tab background color."), Browsable(true), Category("Style")]
        public Color BackColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab target gradient background color."), Category("Style")]
        public Color BackColor2 { get; set; }

        [Description("Indicates the gradient angle."), Browsable(true), Category("Style"), DefaultValue(90)]
        public int BackColorGradientAngle { get; set; }

        [Browsable(true), Description("Indicates the inactive tab light border color."), Category("Style")]
        public Color LightBorderColor { get; set; }

        [Description("Indicates the inactive tab dark border color."), Browsable(true), Category("Style")]
        public Color DarkBorderColor { get; set; }

        [Description("Indicates the inactive tab border color."), Browsable(true), Category("Style")]
        public Color BorderColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab text color."), Category("Style")]
        public Color TextColor { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Design"), Description("Indicates the name used to identify item.")]
        public string Name { get; set; }

        [Browsable(true), DefaultValue(0), Category("Style"), Description("Applies predefined color to tab.")]
        public eTabItemColor PredefinedColor { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public object Tag { get; set; }

        [DefaultValue(""), DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("Indicates the text that is displayed when mouse hovers over the tab."), Localizable(true)]
        public string Tooltip { get; set; }

        [Browsable(false)]
        public bool IsSelected { get; }

        [Browsable(false)]
        public eTabStripAlignment TabAlignment { get; }

        [Browsable(false)]
        public bool IsMouseOver { get; }

        [Category("Appearance"), Browsable(true), Description("Indicates whether Close button on the tab is visible when TabStrip.CloseButtonOnTabsVisible property is set to true."), DefaultValue(true)]
        public bool CloseButtonVisible { get; set; }

        Rectangle IBlock.Bounds { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        Padding IBlock.Margin { get; set; }
    }
}

