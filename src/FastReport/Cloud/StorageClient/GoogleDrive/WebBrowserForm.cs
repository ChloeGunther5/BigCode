namespace FastReport.Cloud.StorageClient.GoogleDrive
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
        private string OEL2Hc2t5vH;
        private string mDl2HJwtYCr;
        private IContainer My92Hz0e1ud;
        private WebBrowser NbM2xZR1Q0u;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WebBrowserForm(string url)
        {
            this.Ihj2HrteSit();
            this.OEL2Hc2t5vH = url;
            this.mDl2HJwtYCr = "";
            this.NbM2xZR1Q0u.Navigated += new WebBrowserNavigatedEventHandler(this.Dp62HuUr8TT);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.My92Hz0e1ud != null))
            {
                this.My92Hz0e1ud.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dp62HuUr8TT(object  , WebBrowserNavigatedEventArgs  )
        {
            if (this.NbM2xZR1Q0u.DocumentText.Contains("code="))
            {
                this.mDl2HJwtYCr = Regex.Split(Regex.Split(this.NbM2xZR1Q0u.DocumentText, "code=")[1], "<")[0];
                base.Close();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ihj2HrteSit()
        {
            this.NbM2xZR1Q0u = new WebBrowser();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x128, 0xf7);
            base.btnOk.Click += new EventHandler(this.tkZ2HyAxRSQ);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x179, 0xf7);
            this.NbM2xZR1Q0u.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.NbM2xZR1Q0u.Location = new Point(0, 0);
            this.NbM2xZR1Q0u.MinimumSize = new Size(20, 20);
            this.NbM2xZR1Q0u.Name = "wbBrowser";
            this.NbM2xZR1Q0u.ScriptErrorsSuppressed = true;
            this.NbM2xZR1Q0u.Size = new Size(0x1d0, 0xf1);
            this.NbM2xZR1Q0u.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d0, 0x11a);
            base.Controls.Add(this.NbM2xZR1Q0u);
            base.Name = "WebBrowserForm";
            this.Text = "Web Browser";
            base.WindowState = FormWindowState.Maximized;
            base.Shown += new EventHandler(this.jX62HBS1eik);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.NbM2xZR1Q0u, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jX62HBS1eik(object  , EventArgs  )
        {
            this.NbM2xZR1Q0u.Navigate(this.OEL2Hc2t5vH);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tkZ2HyAxRSQ(object  , EventArgs  )
        {
            this.mDl2HJwtYCr = Regex.Split(Regex.Split(this.NbM2xZR1Q0u.DocumentText, "code=")[1], "<")[0];
        }

        public string AuthCode =>
            this.mDl2HJwtYCr;
    }
}

