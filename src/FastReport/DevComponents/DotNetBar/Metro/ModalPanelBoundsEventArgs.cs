namespace FastReport.DevComponents.DotNetBar.Metro
{
    using System;
    using System.Drawing;

    public class ModalPanelBoundsEventArgs : EventArgs
    {
        public Rectangle ModalPanelBounds = Rectangle.Empty;

        public ModalPanelBoundsEventArgs(Rectangle modalPanelBounds)
        {
            this.ModalPanelBounds = modalPanelBounds;
        }
    }
}

