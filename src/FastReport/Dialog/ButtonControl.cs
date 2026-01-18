namespace FastReport.Dialog
{
    using FastReport.Data;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ButtonControl : ButtonBaseControl
    {
        private System.Windows.Forms.Button gMLIthNm5CZ = new System.Windows.Forms.Button();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonControl()
        {
            base.Control = this.gMLIthNm5CZ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ButtonControl diffObject = writer.DiffObject as ButtonControl;
            base.Serialize(writer);
            if (this.DialogResult != diffObject.DialogResult)
            {
                writer.WriteValue("DialogResult", this.DialogResult);
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.Button Button =>
            this.gMLIthNm5CZ;

        [DefaultValue(0), Category("Behavior")]
        public System.Windows.Forms.DialogResult DialogResult
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Button.DialogResult;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Button.DialogResult = value;
        }

        [DefaultValue(false)]
        public override bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoSize;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoSize = value;
        }

        [DefaultValue(0x20)]
        public override ContentAlignment TextAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.TextAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.TextAlign = value;
        }

        [Browsable(false)]
        public bool AutoFilter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoFilter;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoFilter = value;
        }

        [Browsable(false)]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.DataColumn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.DataColumn = value;
        }

        public string ReportParameter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ReportParameter;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ReportParameter = value;
        }

        [Browsable(false)]
        public FastReport.Data.FilterOperation FilterOperation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.FilterOperation;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.FilterOperation = value;
        }
    }
}

