namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;

    [TypeConverter(typeof(SuperTabItemColorTableConvertor))]
    public class SuperTabColorStates
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private SuperTabItemStateColorTable _Normal;
        private SuperTabItemStateColorTable _Selected;
        private SuperTabItemStateColorTable _MouseOver;
        private SuperTabItemStateColorTable _SelectedMouseOver;
        private SuperTabItemStateColorTable _Disabled;

        [Description("Event raised when the SuperTabColorStates is changed")]
        public event EventHandler<EventArgs> ColorTableChanged;

        public SuperTabColorStates();
        public object Clone();
        public void Dispose();
        private void OnColorTableChanged();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabled();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetMouseOver();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNormal();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetSelected();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetSelectedMouseOver();
        private void SctColorTableChanged(object sender, EventArgs e);
        private void SetNewColorTable(ref SuperTabItemStateColorTable sct, SuperTabItemStateColorTable newSct);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabled();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeMouseOver();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeNormal();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelected();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectedMouseOver();

        [Description("Indicates the tab colors when the tab is not selected, and the mouse is not over it."), NotifyParentProperty(true), Browsable(true)]
        public SuperTabItemStateColorTable Normal { get; set; }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the tab colors when the tab is selected, but the mouse is not over the it.")]
        public SuperTabItemStateColorTable Selected { get; set; }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the tab colors when the tab is not selected, but the mouse is over it.")]
        public SuperTabItemStateColorTable MouseOver { get; set; }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the tab colors when the tab is selected, and the mouse is over it.")]
        public SuperTabItemStateColorTable SelectedMouseOver { get; set; }

        [Browsable(true), Description("Indicates the tab colors when the tab is disabled, is not selected, and the mouse is not over it."), NotifyParentProperty(true)]
        public SuperTabItemStateColorTable Disabled { get; set; }

        [Browsable(false)]
        public bool IsEmpty { get; }
    }
}

