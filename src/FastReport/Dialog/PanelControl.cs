namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class PanelControl : ParentControl
    {
        private System.Windows.Forms.Panel kL529PMTRdM = new System.Windows.Forms.Panel();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PanelControl()
        {
            base.Control = this.kL529PMTRdM;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            Pen pen = e.Cache.GetPen(Color.Gray, 1f, DashStyle.Dash);
            e.Graphics.DrawRectangle(pen, this.AbsLeft, this.AbsTop, this.Width - 1f, this.Height - 1f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            PanelControl diffObject = writer.DiffObject as PanelControl;
            base.Serialize(writer);
            if (this.BorderStyle != diffObject.BorderStyle)
            {
                writer.WriteValue("BorderStyle", this.BorderStyle);
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.Panel Panel =>
            this.kL529PMTRdM;

        [DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Panel.BorderStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Panel.BorderStyle = value;
        }

        [Browsable(false)]
        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Text = value;
        }
    }
}

