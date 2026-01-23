namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Windows.Forms;

    internal interface IActiveMarkupElement
    {
        void Click(Control parent);
        bool HitTest(int x, int y);
        void MouseDown(Control parent, MouseEventArgs e);
        void MouseEnter(Control parent);
        void MouseLeave(Control parent);
        void MouseUp(Control parent, MouseEventArgs e);
    }
}

