namespace FastReport.DevComponents.DotNetBar.Validator
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ProvideProperty("HighlightColor", typeof(Control)), Designer("FastReport.DevComponents.DotNetBar.Design.HighlighterDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ProvideProperty("HighlightOnFocus", typeof(Control)), ToolboxBitmap(typeof(Highlighter), "Validator.Highlighter.ico")]
    public class Highlighter : Component, IExtenderProvider, IErrorProvider
    {
        private Dictionary<Control, eHighlightColor> _Highlights;
        private Dictionary<Control, bool> _HighlightOnFocus;
        private Dictionary<TabControl, int> _TabControl1;
        private Dictionary<SuperTabControl, int> _SuperTabControl1;
        private Dictionary<TabControl, int> _TabControl2;
        private Dictionary<Panel, int> _ParentPanel;
        private eHighlightColor _FocusHighlightColor;
        private HighlightPanel _HighlightPanel;
        private Control _ContainerControl;
        private Timer _DelayTimer;
        private Color[] _CustomHighlightColors;
        private string _LicenseKey;

        public Highlighter();
        private void AddHighlight(Dictionary<Control, eHighlightColor> highlights, Control c, eHighlightColor highlightColor);
        private void AddHighlightOnFocus(Dictionary<Control, bool> highlightOnFocus, Control c);
        private void AddTabControlHandlers(Control c);
        public bool CanExtend(object extendee);
        private void ContainerControlHandleCreated(object sender, EventArgs e);
        private void ContainerControlSizeChanged(object sender, EventArgs e);
        private void ControlHighlightEnter(object sender, EventArgs e);
        private void ControlHighlightLeave(object sender, EventArgs e);
        private void ControlHighlightVisibleChanged(object sender, EventArgs e);
        private void ControlLocationChanged(object sender, EventArgs e);
        private void ControlParentChanged(object sender, EventArgs e);
        private void ControlSizeChanged(object sender, EventArgs e);
        private void ControlVisibleChanged(object sender, EventArgs e);
        private void DelayTimerTick(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        void IErrorProvider.ClearError(Control control);
        void IErrorProvider.SetError(Control control, string value);
        [DefaultValue(0), Description("Indicates the highlight color that is applied to the control."), Localizable(true)]
        public eHighlightColor GetHighlightColor(Control c);
        [Description("Indicates whether control is highlighted when it receives input focus."), Localizable(true), DefaultValue(false)]
        public bool GetHighlightOnFocus(Control c);
        private Control GetParentControl(Control c, Type parentType);
        private void ParentPanelLocationChanged(object sender, EventArgs e);
        private void ParentPanelResized(object sender, EventArgs e);
        private void RemoveHighlight(Dictionary<Control, eHighlightColor> highlights, Control c);
        private void RemoveHighlightOnFocus(Dictionary<Control, bool> highlightOnFocus, Control c);
        public void SetHighlightColor(Control c, eHighlightColor highlightColor);
        public void SetHighlightOnFocus(Control c, bool highlight);
        private void SuperTabControl1SelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e);
        private void TabControl1SelectedTabChanged(object sender, TabStripTabChangedEventArgs e);
        private void UpdateHighlighterRegion();
        private void UpdateHighlightPanelBounds();
        public void UpdateHighlights();
        private void WinFormsTabSelectedIndexChanged(object sender, EventArgs e);

        internal Dictionary<Control, eHighlightColor> Highlights { get; }

        [DefaultValue(2), Localizable(true), Category("Appearance"), Description("Indicates the highlight focus color.")]
        public eHighlightColor FocusHighlightColor { get; set; }

        [DefaultValue((string) null), Category("Behavior"), Description("Indicates container control highlighter is bound to. Should be set to parent form.")]
        public Control ContainerControl { get; set; }

        [Category("Appearance"), Description("Array of colors used to render custom highlight color. Control expects 3 colors in array to be specified which define the highlight border."), DefaultValue((string) null)]
        public Color[] CustomHighlightColors { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }
    }
}

