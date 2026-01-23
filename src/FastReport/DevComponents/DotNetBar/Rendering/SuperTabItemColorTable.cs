namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;

    [TypeConverter(typeof(SuperTabItemColorTableConvertor))]
    public class SuperTabItemColorTable : ICloneable, IDisposable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private SuperTabColorStates _Default;
        private SuperTabColorStates _Left;
        private SuperTabColorStates _Bottom;
        private SuperTabColorStates _Right;

        [Description("Event raised when the SuperTabItemColorTable is changed")]
        public event EventHandler<EventArgs> ColorTableChanged;

        public SuperTabItemColorTable();
        public object Clone();
        public void Dispose();
        private void OnColorTableChanged();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBottom();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetDefault();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetLeft();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetRight();
        private void SctColorTableChanged(object sender, EventArgs e);
        private void SetNewColorTable(ref SuperTabColorStates sct, SuperTabColorStates newSct);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBottom();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDefault();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeLeft();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRight();

        [NotifyParentProperty(true), Browsable(true), Description("Indicates the Default tab color settings.")]
        public SuperTabColorStates Default { get; set; }

        [Description("Indicates the Left Aligned tab color settings."), Browsable(true), NotifyParentProperty(true)]
        public SuperTabColorStates Left { get; set; }

        [Description("Indicates the Bottom Aligned tab color settings."), Browsable(true), NotifyParentProperty(true)]
        public SuperTabColorStates Bottom { get; set; }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the Right Aligned tab color settings.")]
        public SuperTabColorStates Right { get; set; }

        [Browsable(false)]
        public bool IsEmpty { get; }
    }
}

