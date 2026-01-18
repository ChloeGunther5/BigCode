namespace FastReport.Cloud.StorageClient
{
    using FastReport.Forms;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class WebBrowserFormBase : BaseDialogForm
    {
        private string liQemHifD4;
        private IContainer YF6e02HoHE;
        public WebBrowser wbBrowser;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserFormBase()
        {
            this.liQemHifD4 = "";
            this.Fc2eaWkKaj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserFormBase(string url)
        {
            this.liQemHifD4 = url;
            this.Fc2eaWkKaj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.YF6e02HoHE != null))
            {
                this.YF6e02HoHE.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fc2eaWkKaj()
        {
            this.wbBrowser = new WebBrowser();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x128, 0xf7);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x179, 0xf7);
            this.wbBrowser.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.wbBrowser.Location = new Point(0, 0);
            this.wbBrowser.MinimumSize = new Size(20, 20);
            this.wbBrowser.Name = "wbBrowser";
            this.wbBrowser.ScriptErrorsSuppressed = true;
            this.wbBrowser.Size = new Size(0x1d0, 0xf1);
            this.wbBrowser.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d0, 0x11a);
            base.Controls.Add(this.wbBrowser);
            base.Name = "WebBrowserFormBase";
            this.Text = "Web Browser";
            base.WindowState = FormWindowState.Maximized;
            base.Shown += new EventHandler(this.WebBrowserFormBase_Shown);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.wbBrowser, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void WebBrowserFormBase_Shown(object sender, EventArgs e)
        {
            this.wbBrowser.Navigate(this.liQemHifD4);
        }

        public string Url
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.liQemHifD4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.liQemHifD4 = value;
        }
    }
}

