namespace FastReport.Controls
{
    using jK4kqOayGYFT01pJARp;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using X1r4pCa74JV5KtselWH;

    public class PopupWindow : Form
    {
        private Form Xt0hrlvOVB;
        private fQAHkyaTIxnYJW2Rusd cfohcf4HHk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PopupWindow(Form ownerForm)
        {
            this.Xt0hrlvOVB = ownerForm;
            this.cfohcf4HHk = new fQAHkyaTIxnYJW2Rusd();
            this.cfohcf4HHk.AssignHandle(ownerForm.Handle);
            this.cfohcf4HHk.GdXIZUojLwL(new MiigmwaGDPqNvClUgpJ(this.PopupCancel));
            base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            base.ControlBox = false;
            base.StartPosition = FormStartPosition.Manual;
            base.ShowInTaskbar = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void PopupCancel(object sender, PopupCancelEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(Point pt)
        {
            Rectangle workingArea = Screen.GetWorkingArea(pt);
            if ((pt.X + base.Width) > workingArea.Right)
            {
                pt.X = workingArea.Right - base.Width;
            }
            if ((pt.Y + base.Height) > workingArea.Bottom)
            {
                pt.Y = workingArea.Bottom - base.Height;
            }
            this.cfohcf4HHk.YS4IZTENMkf(this.Xt0hrlvOVB, this, pt);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(Control ctl, Point pt)
        {
            this.Show(ctl.PointToScreen(pt));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(Control ctl, int x, int y)
        {
            this.Show(ctl, new Point(x, y));
        }
    }
}

