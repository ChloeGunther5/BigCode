namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class MaskedTextBoxControl : DataFilterBaseControl
    {
        private System.Windows.Forms.MaskedTextBox TBJ2OxseWUp = new System.Windows.Forms.MaskedTextBox();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MaskedTextBoxControl()
        {
            base.Control = this.TBJ2OxseWUp;
            base.BindableProperty = base.GetType().GetProperty("Text");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            this.Text;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            base.OnFilterChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MaskedTextBoxControl diffObject = writer.DiffObject as MaskedTextBoxControl;
            base.Serialize(writer);
            if (this.Mask != diffObject.Mask)
            {
                writer.WriteStr("Mask", this.Mask);
            }
            if (this.SkipLiterals != diffObject.SkipLiterals)
            {
                writer.WriteBool("SkipLiterals", this.SkipLiterals);
            }
            if (this.TextAlign != diffObject.TextAlign)
            {
                writer.WriteValue("TextAlign", this.TextAlign);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeCursor() => 
            base.Cursor != Cursors.IBeam;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [Browsable(false)]
        public System.Windows.Forms.MaskedTextBox MaskedTextBox =>
            this.TBJ2OxseWUp;

        [Category("Data")]
        public string Mask
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MaskedTextBox.Mask;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MaskedTextBox.Mask = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool SkipLiterals
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MaskedTextBox.SkipLiterals;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MaskedTextBox.SkipLiterals = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public HorizontalAlignment TextAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MaskedTextBox.TextAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MaskedTextBox.TextAlign = value;
        }
    }
}

