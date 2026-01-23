namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public interface INonClientControl
    {
        void AdjustBorderRectangle(ref Rectangle r);
        void AdjustClientRectangle(ref Rectangle r);
        void BaseWndProc(ref Message m);
        ItemPaintArgs GetItemPaintArgs(Graphics g);
        void PaintBackground(PaintEventArgs e);
        Point PointToScreen(Point client);
        void RenderNonClient(Graphics g);

        ElementStyle BorderStyle { get; }

        IntPtr Handle { get; }

        int Width { get; }

        int Height { get; }

        bool IsHandleCreated { get; }

        Color BackColor { get; }

        Color DisabledBackColor { get; }

        bool Enabled { get; set; }
    }
}

