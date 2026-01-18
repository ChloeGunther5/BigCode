namespace fTkqshAbDs9MnYgTLJt
{
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class VQrghhAjhfPWJqKcQSD : DesignerOptionsPage
    {
        private IContainer hRI2hjQVYVE;
        private NumericUpDown TBb2hE036uN;
        private CheckBox nx62hUYR2Tl;
        private Designer PdC2h9wwpx9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public VQrghhAjhfPWJqKcQSD(Designer  )
        {
            this.q6b2hRmiqyf();
            this.C1m2hCalbN1();
            this.PdC2h9wwpx9 =  ;
            this.TBb2hE036uN.Left = this.nx62hUYR2Tl.Right;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C1m2hCalbN1()
        {
            MyRes res = new MyRes("Forms,SavingPageOptions");
            base.tab1.Text = res.Get("");
            this.nx62hUYR2Tl.Text = res.Get("EnableAutoSave");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.hRI2hjQVYVE != null))
            {
                this.hRI2hjQVYVE.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Done(DialogResult  )
        {
            if (  == DialogResult.OK)
            {
                this.PdC2h9wwpx9.rqi27s3QPOf().Enabled = this.nx62hUYR2Tl.Checked;
                this.PdC2h9wwpx9.rqi27s3QPOf().Interval = ((int) this.TBb2hE036uN.Value) * 0xea60;
                XmlItem item = Config.Root.FindItem("Designer").FindItem("Saving");
                item.SetProp("EnableAutoSave", this.nx62hUYR2Tl.Checked ? "1" : "0");
                item.SetProp("AutoSaveMinutes", this.TBb2hE036uN.Value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem("Saving");
            int result = 0;
            if (!int.TryParse(item.GetProp("AutoSaveMinutes"), out result))
            {
                result = 5;
            }
            this.TBb2hE036uN.Value = result;
            this.nx62hUYR2Tl.Checked = item.GetProp("EnableAutoSave") != "0";
            this.nx62hUYR2Tl.Enabled = !this.PdC2h9wwpx9.IsPreviewPageDesigner;
            this.TBb2hE036uN.Enabled = !this.PdC2h9wwpx9.IsPreviewPageDesigner;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q6b2hRmiqyf()
        {
            this.nx62hUYR2Tl = new CheckBox();
            this.TBb2hE036uN = new NumericUpDown();
            base.tc1.SuspendLayout();
            base.tab1.SuspendLayout();
            this.TBb2hE036uN.BeginInit();
            base.SuspendLayout();
            base.tab1.Controls.Add(this.TBb2hE036uN);
            base.tab1.Controls.Add(this.nx62hUYR2Tl);
            this.nx62hUYR2Tl.AutoSize = true;
            this.nx62hUYR2Tl.Location = new Point(0x10, 0x10);
            this.nx62hUYR2Tl.Name = "cbAutoSave";
            this.nx62hUYR2Tl.Size = new Size(0xbc, 0x11);
            this.nx62hUYR2Tl.TabIndex = 5;
            this.nx62hUYR2Tl.Text = "Enable auto save every (minutes)";
            this.nx62hUYR2Tl.UseVisualStyleBackColor = true;
            this.TBb2hE036uN.Location = new Point(210, 14);
            this.TBb2hE036uN.Minimum = new decimal(new int[] { 1 });
            this.TBb2hE036uN.Name = "nudMinutes";
            this.TBb2hE036uN.Size = new Size(0x2b, 0x15);
            this.TBb2hE036uN.TabIndex = 6;
            this.TBb2hE036uN.Value = new decimal(new int[] { 1 });
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x195, 0x14b);
            base.Name = "SavingPageOptions";
            base.tc1.ResumeLayout(false);
            base.tab1.ResumeLayout(false);
            base.tab1.PerformLayout();
            this.TBb2hE036uN.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

