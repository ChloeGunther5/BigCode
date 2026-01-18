namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class TextOutline : Component
    {
        private bool EyM2dRAmhts = false;
        private System.Drawing.Color xl62dCn1Ipq = System.Drawing.Color.Black;
        private float fP22djLfieX = 1f;
        private bool NFi2dEu6pPF = false;
        private DashStyle zkG2dUCMACV = DashStyle.Solid;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(TextOutline src)
        {
            this.EyM2dRAmhts = src.Enabled;
            this.NFi2dEu6pPF = src.DrawBehind;
            this.xl62dCn1Ipq = src.Color;
            this.fP22djLfieX = src.Width;
            this.zkG2dUCMACV = src.Style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer, string prefix, TextOutline diff)
        {
            if (this.EyM2dRAmhts != diff.Enabled)
            {
                writer.WriteBool(prefix + ".Enabled", this.EyM2dRAmhts);
            }
            if (this.NFi2dEu6pPF != diff.DrawBehind)
            {
                writer.WriteBool(prefix + ".DrawBehind", this.NFi2dEu6pPF);
            }
            if (this.xl62dCn1Ipq != diff.Color)
            {
                writer.WriteValue(prefix + ".Color", this.xl62dCn1Ipq);
            }
            if (this.fP22djLfieX != diff.Width)
            {
                writer.WriteFloat(prefix + ".Width", this.fP22djLfieX);
            }
            if (this.zkG2dUCMACV != diff.Style)
            {
                writer.WriteValue(prefix + ".Style", this.zkG2dUCMACV);
            }
        }

        [Browsable(true), DefaultValue(false)]
        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EyM2dRAmhts;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EyM2dRAmhts = value;
        }

        [Browsable(true), DefaultValue(false)]
        public bool DrawBehind
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NFi2dEu6pPF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NFi2dEu6pPF = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xl62dCn1Ipq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xl62dCn1Ipq = value;
        }

        [DefaultValue((float) 1f), Browsable(true)]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fP22djLfieX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fP22djLfieX = value;
        }

        [DefaultValue(0), Browsable(true)]
        public DashStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zkG2dUCMACV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zkG2dUCMACV = value;
        }
    }
}

