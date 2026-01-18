namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class RichTextBoxControl : DialogControl
    {
        private System.Windows.Forms.RichTextBox W8oImnDfQcB = new System.Windows.Forms.RichTextBox();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RichTextBoxControl()
        {
            base.Control = this.W8oImnDfQcB;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadFile(string path)
        {
            this.RichTextBox.LoadFile(path);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadFile(Stream data, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.LoadFile(data, fileType);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadFile(string path, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.LoadFile(path, fileType);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            RichTextBoxControl diffObject = writer.DiffObject as RichTextBoxControl;
            base.Serialize(writer);
            if (this.Rtf != diffObject.Rtf)
            {
                writer.WriteStr("Rtf", this.Rtf);
            }
            if (this.ScrollBars != diffObject.ScrollBars)
            {
                writer.WriteValue("ScrollBars", this.ScrollBars);
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.RichTextBox RichTextBox =>
            this.W8oImnDfQcB;

        [Category("Appearance")]
        public string Rtf
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RichTextBox.Rtf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RichTextBox.Rtf = value;
        }

        [Category("Appearance"), DefaultValue(3)]
        public RichTextBoxScrollBars ScrollBars
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RichTextBox.ScrollBars;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RichTextBox.ScrollBars = value;
        }
    }
}

