namespace FastReport.Cloud.StorageClient.SkyDrive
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
        private string ACxefilSIW;
        private string dnjeQdEwKR;
        private IContainer lWred8LbP7;
        private WebBrowser rwDe6qKGgx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserForm(string url)
        {
            this.NYfextdKjZ();
            this.ACxefilSIW = url;
            this.dnjeQdEwKR = "";
            this.rwDe6qKGgx.Navigated += new WebBrowserNavigatedEventHandler(this.NbMeHs6cWn);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C7heP9UMWO(object  , EventArgs  )
        {
            this.rwDe6qKGgx.Navigate(this.ACxefilSIW);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.lWred8LbP7 != null))
            {
                this.lWred8LbP7.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NbMeHs6cWn(object  , WebBrowserNavigatedEventArgs  )
        {
            if ( .Url.AbsoluteUri.Contains("code="))
            {
                this.dnjeQdEwKR = Regex.Split(Regex.Split( .Url.AbsoluteUri, "code=")[1], "&")[0];
                base.Close();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NYfextdKjZ()
        {
            this.rwDe6qKGgx = new WebBrowser();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x128, 0xf7);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x179, 0xf7);
            this.rwDe6qKGgx.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.rwDe6qKGgx.Location = new Point(0, 0);
            this.rwDe6qKGgx.MinimumSize = new Size(20, 20);
            this.rwDe6qKGgx.Name = "wbBrowser";
            this.rwDe6qKGgx.ScriptErrorsSuppressed = true;
            this.rwDe6qKGgx.Size = new Size(0x1d0, 0xf1);
            this.rwDe6qKGgx.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d0, 0x11a);
            base.Controls.Add(this.rwDe6qKGgx);
            base.Name = "WebBrowserForm";
            this.Text = "Web Browser";
            base.WindowState = FormWindowState.Maximized;
            base.Shown += new EventHandler(this.C7heP9UMWO);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.rwDe6qKGgx, 0);
            base.ResumeLayout(false);
        }

        public string AuthCode =>
            this.dnjeQdEwKR;
    }
}

