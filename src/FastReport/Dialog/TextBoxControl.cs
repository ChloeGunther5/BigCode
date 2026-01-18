namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class TextBoxControl : DataFilterBaseControl
    {
        private System.Windows.Forms.TextBox YCKgVsfcmdk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextBoxControl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnLeave(EventArgs e);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeCursor();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor();

        [Browsable(false)]
        public System.Windows.Forms.TextBox TextBox { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Category("Behavior"), DefaultValue(false)]
        public bool AcceptsReturn { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), Category("Behavior")]
        public bool AcceptsTab { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(0)]
        public System.Windows.Forms.CharacterCasing CharacterCasing { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(0x7fff)]
        public int MaxLength { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(false)]
        public bool Multiline { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), Category("Behavior")]
        public bool ReadOnly { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance"), DefaultValue(0)]
        public System.Windows.Forms.ScrollBars ScrollBars { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance"), DefaultValue(0)]
        public HorizontalAlignment TextAlign { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), Category("Behavior")]
        public bool UseSystemPasswordChar { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(true)]
        public bool WordWrap { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

