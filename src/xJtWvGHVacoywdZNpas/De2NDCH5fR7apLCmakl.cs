namespace xJtWvGHVacoywdZNpas
{
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class De2NDCH5fR7apLCmakl : BaseDialogForm
    {
        private IList AwM2p6cHH1x;
        private IContainer IFh2pBUKjgi;
        public TextBox esY2pyD2GsW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public De2NDCH5fR7apLCmakl()
        {
            this.pXX2p0UdB4P();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void abv2pm9hitE(object  , EventArgs  )
        {
            this.esY2pyD2GsW.Width = base.ClientSize.Width - (this.esY2pyD2GsW.Left * 2);
            this.esY2pyD2GsW.Height = base.btnOk.Top - (this.esY2pyD2GsW.Top * 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.IFh2pBUKjgi != null))
            {
                this.IFh2pBUKjgi.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hPW2paPZgF3(object  , FormClosedEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && (this.AwM2p6cHH1x != null))
            {
                Converter.StringToIList(this.esY2pyD2GsW.Text, this.AwM2p6cHH1x);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string J2i2pfuFHud() => 
            this.esY2pyD2GsW.Text;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void J322pQWJDln(string  )
        {
            this.esY2pyD2GsW.Text =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kcM2pH0CQ7g(IList  )
        {
            this.AwM2p6cHH1x =  ;
            this.esY2pyD2GsW.Text = Converter.IListToString(this.AwM2p6cHH1x);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = Res.Get("Forms,StringCollectionEditor");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pXX2p0UdB4P()
        {
            this.esY2pyD2GsW = new TextBox();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0xfb, 0xfc);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x14b, 0xfc);
            this.esY2pyD2GsW.AcceptsReturn = true;
            this.esY2pyD2GsW.AcceptsTab = true;
            this.esY2pyD2GsW.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.esY2pyD2GsW.Location = new Point(8, 8);
            this.esY2pyD2GsW.Multiline = true;
            this.esY2pyD2GsW.Name = "tbLines";
            this.esY2pyD2GsW.ScrollBars = ScrollBars.Both;
            this.esY2pyD2GsW.Size = new Size(0x18f, 0xe8);
            this.esY2pyD2GsW.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x19f, 0x11e);
            base.Controls.Add(this.esY2pyD2GsW);
            base.Name = "StringCollectionEditorForm";
            base.Shown += new EventHandler(this.abv2pm9hitE);
            base.FormClosed += new FormClosedEventHandler(this.hPW2paPZgF3);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.esY2pyD2GsW, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IList q6r2pPfMQRe() => 
            this.AwM2p6cHH1x;
    }
}

