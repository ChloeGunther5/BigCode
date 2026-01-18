namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class LabelControl : DialogControl
    {
        private System.Windows.Forms.Label x0G2aTvftmY = new System.Windows.Forms.Label();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LabelControl()
        {
            base.Control = this.x0G2aTvftmY;
            this.Label.AutoSize = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (!this.Label.AutoSize)
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop - 2f, SizingPoint.None) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            LabelControl diffObject = writer.DiffObject as LabelControl;
            base.Serialize(writer);
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
            if (this.TextAlign != diffObject.TextAlign)
            {
                writer.WriteValue("TextAlign", this.TextAlign);
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.Label Label =>
            this.x0G2aTvftmY;

        [DefaultValue(true), Category("Layout")]
        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Label.AutoSize;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Label.AutoSize = value;
        }

        [Category("Appearance"), DefaultValue(1)]
        public ContentAlignment TextAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Label.TextAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Label.TextAlign = value;
        }
    }
}

