namespace x1jdgraLLetYcoBEfqs
{
    using AArxQqJQnH8NlhHfLTi;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class QvWJLFawjMjZcKYOGFC : BaseDialogForm
    {
        private IContainer nG6II4YvjY7;
        private Label vJuII1GR6nC;
        private ComboBox dGCIIOlsKCX;
        private GroupBox r3RIIv7Lkie;
        private CheckBox YN6IINtxSpB;
        private CheckBox uv3IILaiv7L;
        private hcMVmmJBpyXeaqwvuhv cyXIITZUFfA;
        private bool xUbIIsbfVgM;
        private static string[] j7PIItj58mV;
        private static bool h2eIIRr41dS;
        private static bool o4QIICs8HIG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public QvWJLFawjMjZcKYOGFC()
        {
            this.PGxIIlvgsCC();
            this.Localize();
            this.L32IIXNSgZf();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void af4IISiynmW(hcMVmmJBpyXeaqwvuhv  )
        {
            this.cyXIITZUFfA =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AO3IIknl394(object  , EventArgs  )
        {
            this.xUbIIsbfVgM = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BCAIInUM5Yl(object  , FormClosedEventArgs  )
        {
            this.q3YIIMUfLTV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.nG6II4YvjY7 != null))
            {
                this.nG6II4YvjY7.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L32IIXNSgZf()
        {
            if (j7PIItj58mV != null)
            {
                foreach (string str in j7PIItj58mV)
                {
                    this.dGCIIOlsKCX.Items.Add(str);
                }
            }
            this.uv3IILaiv7L.Checked = h2eIIRr41dS;
            this.YN6IINtxSpB.Checked = o4QIICs8HIG;
            this.xUbIIsbfVgM = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,SearchReplace");
            this.Text = Res.Get("Forms,PreviewSearch");
            this.vJuII1GR6nC.Text = res.Get("Find");
            this.r3RIIv7Lkie.Text = res.Get("Options");
            this.uv3IILaiv7L.Text = res.Get("MatchCase");
            this.YN6IINtxSpB.Text = res.Get("MatchWholeWord");
            base.btnOk.Text = res.Get("FindNext");
            base.btnCancel.Text = Res.Get("Buttons,Close");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MYLII544SkQ(object  , EventArgs  )
        {
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PGxIIlvgsCC()
        {
            this.vJuII1GR6nC = new Label();
            this.dGCIIOlsKCX = new ComboBox();
            this.r3RIIv7Lkie = new GroupBox();
            this.YN6IINtxSpB = new CheckBox();
            this.uv3IILaiv7L = new CheckBox();
            this.r3RIIv7Lkie.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(8, 0x88);
            base.btnOk.Size = new Size(0x7b, 0x17);
            base.btnOk.TabIndex = 2;
            base.btnOk.Text = "Find Next";
            base.btnOk.Click += new EventHandler(this.QWVII8pueRt);
            base.btnCancel.Location = new Point(0x88, 0x88);
            base.btnCancel.TabIndex = 3;
            base.btnCancel.Click += new EventHandler(this.MYLII544SkQ);
            this.vJuII1GR6nC.AutoSize = true;
            this.vJuII1GR6nC.Location = new Point(8, 6);
            this.vJuII1GR6nC.Name = "lblFind";
            this.vJuII1GR6nC.Size = new Size(0x3a, 13);
            this.vJuII1GR6nC.TabIndex = 1;
            this.vJuII1GR6nC.Text = "Find what:";
            this.dGCIIOlsKCX.FormattingEnabled = true;
            this.dGCIIOlsKCX.Location = new Point(8, 0x18);
            this.dGCIIOlsKCX.Name = "cbxFind";
            this.dGCIIOlsKCX.Size = new Size(0xcc, 0x15);
            this.dGCIIOlsKCX.TabIndex = 0;
            this.dGCIIOlsKCX.TextChanged += new EventHandler(this.AO3IIknl394);
            this.r3RIIv7Lkie.Controls.Add(this.YN6IINtxSpB);
            this.r3RIIv7Lkie.Controls.Add(this.uv3IILaiv7L);
            this.r3RIIv7Lkie.Location = new Point(8, 0x34);
            this.r3RIIv7Lkie.Name = "gbOptions";
            this.r3RIIv7Lkie.Size = new Size(0xcc, 0x48);
            this.r3RIIv7Lkie.TabIndex = 1;
            this.r3RIIv7Lkie.TabStop = false;
            this.r3RIIv7Lkie.Text = "Find options";
            this.YN6IINtxSpB.AutoSize = true;
            this.YN6IINtxSpB.Location = new Point(12, 0x2c);
            this.YN6IINtxSpB.Name = "cbMatchWholeWord";
            this.YN6IINtxSpB.Size = new Size(0x71, 0x11);
            this.YN6IINtxSpB.TabIndex = 1;
            this.YN6IINtxSpB.Text = "Match whole word";
            this.YN6IINtxSpB.UseVisualStyleBackColor = true;
            this.uv3IILaiv7L.AutoSize = true;
            this.uv3IILaiv7L.Location = new Point(12, 20);
            this.uv3IILaiv7L.Name = "cbMatchCase";
            this.uv3IILaiv7L.Size = new Size(80, 0x11);
            this.uv3IILaiv7L.TabIndex = 0;
            this.uv3IILaiv7L.Text = "Match case";
            this.uv3IILaiv7L.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0xdd, 170);
            base.Controls.Add(this.vJuII1GR6nC);
            base.Controls.Add(this.dGCIIOlsKCX);
            base.Controls.Add(this.r3RIIv7Lkie);
            base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            base.Name = "PreviewSearchForm";
            this.Text = "Find";
            base.FormClosed += new FormClosedEventHandler(this.BCAIInUM5Yl);
            base.Controls.SetChildIndex(this.r3RIIv7Lkie, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.dGCIIOlsKCX, 0);
            base.Controls.SetChildIndex(this.vJuII1GR6nC, 0);
            this.r3RIIv7Lkie.ResumeLayout(false);
            this.r3RIIv7Lkie.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q3YIIMUfLTV()
        {
            List<string> list = new List<string>();
            foreach (object obj2 in this.dGCIIOlsKCX.Items)
            {
                list.Add(obj2.ToString());
            }
            if (list.IndexOf(this.dGCIIOlsKCX.Text) == -1)
            {
                list.Add(this.dGCIIOlsKCX.Text);
            }
            j7PIItj58mV = list.ToArray();
            h2eIIRr41dS = this.uv3IILaiv7L.Checked;
            o4QIICs8HIG = this.YN6IINtxSpB.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QWVII8pueRt(object  , EventArgs  )
        {
            if (this.dGCIIOlsKCX.Text != "")
            {
                base.btnOk.Enabled = false;
                base.btnCancel.Enabled = false;
                if (!this.xUbIIsbfVgM)
                {
                    if (!this.ygoIIipWElX().OklI4dXrFse(this.dGCIIOlsKCX.Text, this.uv3IILaiv7L.Checked, this.YN6IINtxSpB.Checked))
                    {
                        Dyta3Wx934djXSeCRgt.aejS9l8u7M(Res.Get("Forms,SearchReplace,NoMoreFound"));
                        this.xUbIIsbfVgM = true;
                    }
                }
                else if (!this.ygoIIipWElX().VayI4QZlLf2(this.dGCIIOlsKCX.Text, this.uv3IILaiv7L.Checked, this.YN6IINtxSpB.Checked))
                {
                    Dyta3Wx934djXSeCRgt.aejS9l8u7M(Res.Get("Forms,SearchReplace,NotFound"));
                }
                else
                {
                    this.xUbIIsbfVgM = false;
                }
                base.btnOk.Enabled = true;
                base.btnCancel.Enabled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public hcMVmmJBpyXeaqwvuhv ygoIIipWElX() => 
            this.cyXIITZUFfA;
    }
}

