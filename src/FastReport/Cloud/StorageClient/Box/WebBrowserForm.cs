namespace FastReport.Cloud.StorageClient.Box
{
    using FastReport.Forms;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;

    public class WebBrowserForm : BaseDialogForm
    {
        private IContainer RLRM63v32w;
        private WebBrowser IT6MB3fEV4;
        private string ycvMy30DIr;
        private string HeDMuGuZEl;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserForm(string url)
        {
            this.sRyMxUywej();
            this.ycvMy30DIr = url;
            this.HeDMuGuZEl = "";
            this.IT6MB3fEV4.Navigated += new WebBrowserNavigatedEventHandler(this.YjVMdIFmLq);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.RLRM63v32w != null))
            {
                this.RLRM63v32w.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rdmMf0ugtC(object  , EventArgs  )
        {
            this.IT6MB3fEV4.Navigate(this.ycvMy30DIr);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sOeMQSYaOM(object  , EventArgs  )
        {
            this.HeDMuGuZEl = Regex.Split(Regex.Split(this.IT6MB3fEV4.Url.AbsoluteUri, "code=")[1], "<")[0];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sRyMxUywej()
        {
            this.IT6MB3fEV4 = new WebBrowser();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x129, 0xf7);
            base.btnOk.Click += new EventHandler(this.sOeMQSYaOM);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x179, 0xf7);
            this.IT6MB3fEV4.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.IT6MB3fEV4.Location = new Point(0, 0);
            this.IT6MB3fEV4.MinimumSize = new Size(20, 20);
            this.IT6MB3fEV4.Name = "wbBrowser";
            this.IT6MB3fEV4.ScriptErrorsSuppressed = true;
            this.IT6MB3fEV4.Size = new Size(0x1d0, 0xf1);
            this.IT6MB3fEV4.TabIndex = 0;
            this.IT6MB3fEV4.Navigated += new WebBrowserNavigatedEventHandler(this.YjVMdIFmLq);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1d0, 0x11a);
            base.Controls.Add(this.IT6MB3fEV4);
            base.Margin = new Padding(0x30, 0x16, 0x30, 0x16);
            base.Name = "WebBrowserForm";
            this.Text = "Web Browser";
            base.WindowState = FormWindowState.Maximized;
            base.Shown += new EventHandler(this.rdmMf0ugtC);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.IT6MB3fEV4, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YjVMdIFmLq(object  , WebBrowserNavigatedEventArgs  )
        {
        }

        public string AuthCode =>
            this.HeDMuGuZEl;
    }
}

