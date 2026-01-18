namespace FastReport.Cloud.StorageClient.Dropbox
{
    using FastReport.Forms;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class WebBrowserForm : BaseDialogForm
    {
        private IContainer ynsIHxDktUK;
        private WebBrowser t6TIHfwwLQ5;
        private string fQmIHQenb6o;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserForm(string url)
        {
            this.rcpIHPk3jBb();
            this.fQmIHQenb6o = url;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.ynsIHxDktUK != null))
            {
                this.ynsIHxDktUK.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JKXIHHwlwVH(object  , EventArgs  )
        {
            this.t6TIHfwwLQ5.Navigate(this.fQmIHQenb6o);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rcpIHPk3jBb()
        {
            this.t6TIHfwwLQ5 = new WebBrowser();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x128, 0xf7);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x179, 0xf7);
            this.t6TIHfwwLQ5.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.t6TIHfwwLQ5.Location = new Point(0, 0);
            this.t6TIHfwwLQ5.MinimumSize = new Size(20, 20);
            this.t6TIHfwwLQ5.Name = "wbBrowser";
            this.t6TIHfwwLQ5.ScriptErrorsSuppressed = true;
            this.t6TIHfwwLQ5.Size = new Size(0x1d0, 0xf1);
            this.t6TIHfwwLQ5.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d0, 0x11a);
            base.Controls.Add(this.t6TIHfwwLQ5);
            base.Name = "WebBrowserForm";
            this.Text = "Web Browser";
            base.WindowState = FormWindowState.Maximized;
            base.Shown += new EventHandler(this.JKXIHHwlwVH);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.t6TIHfwwLQ5, 0);
            base.ResumeLayout(false);
        }
    }
}

