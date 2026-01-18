namespace PPBPa4PtXDhJRYX2xO7
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class PvGildPC2f9L75CKWRx : ToolStripComboBox
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public PvGildPC2f9L75CKWRx()
        {
            base.AutoSize = false;
            base.ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            base.ComboBox.ItemHeight = 13;
            base.ComboBox.DrawItem += new DrawItemEventHandler(this.dF72U6fHRG0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dF72U6fHRG0(object  , DrawItemEventArgs  )
        {
            if ( .Index >= 0)
            {
                 .DrawBackground();
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                     .Graphics.DrawString((string) base.Items[ .Index],  .Font, brush, (float)  .Bounds.X, (float)  .Bounds.Y);
                }
            }
        }
    }
}

