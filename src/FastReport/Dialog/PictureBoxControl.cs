namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class PictureBoxControl : DialogControl
    {
        private System.Windows.Forms.PictureBox VuWgiz2JlAC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PictureBoxControl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool BxygiJwA668();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer);

        [Browsable(false)]
        public System.Windows.Forms.PictureBox PictureBox { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Category("Appearance"), DefaultValue(0)]
        public System.Windows.Forms.BorderStyle BorderStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance")]
        public System.Drawing.Image Image { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(0)]
        public PictureBoxSizeMode SizeMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public string Text { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

