namespace FastReport.Controls
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class PopupCancelEventArgs : EventArgs
    {
        private bool L1QIZ4dJuqD;
        private Point VhGIZ1Doevx;
        private Form XB3IZOuD6MI;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PopupCancelEventArgs(Form popup, Point location)
        {
            this.XB3IZOuD6MI = popup;
            this.VhGIZ1Doevx = location;
            this.L1QIZ4dJuqD = false;
        }

        public Form Popup =>
            this.XB3IZOuD6MI;

        public Point CursorLocation =>
            this.VhGIZ1Doevx;

        public bool Cancel
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.L1QIZ4dJuqD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.L1QIZ4dJuqD = value;
        }
    }
}

