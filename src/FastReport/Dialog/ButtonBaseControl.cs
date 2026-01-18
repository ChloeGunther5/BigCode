namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ButtonBaseControl : DataFilterBaseControl
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool dKe2vgXadlO() => 
            !ReferenceEquals(this.Image, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ButtonBaseControl diffObject = writer.DiffObject as ButtonBaseControl;
            base.Serialize(writer);
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
            if (!writer.AreEqual(this.Image, diffObject.Image))
            {
                writer.WriteValue("Image", this.Image);
            }
            if (this.ImageAlign != diffObject.ImageAlign)
            {
                writer.WriteValue("ImageAlign", this.ImageAlign);
            }
            if (this.TextAlign != diffObject.TextAlign)
            {
                writer.WriteValue("TextAlign", this.TextAlign);
            }
            if (this.TextImageRelation != diffObject.TextImageRelation)
            {
                writer.WriteValue("TextImageRelation", this.TextImageRelation);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ButtonBase VJY2vVGbL2q() => 
            base.Control as ButtonBase;

        [Category("Behavior"), DefaultValue(true)]
        public virtual bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VJY2vVGbL2q().AutoSize;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VJY2vVGbL2q().AutoSize = value;
        }

        [Category("Appearance")]
        public System.Drawing.Image Image
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VJY2vVGbL2q().Image;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VJY2vVGbL2q().Image = value;
        }

        [Category("Appearance"), DefaultValue(0x20)]
        public ContentAlignment ImageAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VJY2vVGbL2q().ImageAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VJY2vVGbL2q().ImageAlign = value;
        }

        [Category("Appearance"), DefaultValue(0x10)]
        public virtual ContentAlignment TextAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VJY2vVGbL2q().TextAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VJY2vVGbL2q().TextAlign = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public System.Windows.Forms.TextImageRelation TextImageRelation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VJY2vVGbL2q().TextImageRelation;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VJY2vVGbL2q().TextImageRelation = value;
        }

        [Browsable(false)]
        public bool AutoFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoFill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoFill = value;
        }
    }
}

