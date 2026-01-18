namespace IyyavA6u6XjCU4YdWCm
{
    using DdRGmDy1TIwgp4PT61u;
    using FastReport.Forms;
    using FastReport.Utils;
    using RRXYovRvd6gPcO3FmLn;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class lYLS5C6QKHDCC23fLfe : DesignerOptionsPage
    {
        private xrZu6LynThogyDBA4el xim2XKK8kui;
        private IContainer lW92XaRWeHe;
        private NumericUpDown ApN2XmLZ1Zk;
        private CheckBox HoR2X0Taiud;
        private CheckBox Krm2XPBHNB0;
        private Label HrM2XHomeUN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public lYLS5C6QKHDCC23fLfe(xrZu6LynThogyDBA4el  )
        {
            this.xim2XKK8kui =  ;
            this.vF62XquO3kL();
            this.GQj2XD24yaX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.lW92XaRWeHe != null))
            {
                this.lW92XaRWeHe.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Done(DialogResult  )
        {
            if (  == DialogResult.OK)
            {
                N8W5hGR7X4Yn3Csc22U.H3YIKEGmjGK = this.Krm2XPBHNB0.Checked;
                N8W5hGR7X4Yn3Csc22U.SGwIKUuH2q9 = this.HoR2X0Taiud.Checked;
                N8W5hGR7X4Yn3Csc22U.ltwIKjWxvvH.SnapSize = (int) this.ApN2XmLZ1Zk.Value;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GQj2XD24yaX()
        {
            base.tab1.Text = Res.Get("Forms,DialogPageOptions");
            MyRes res = new MyRes("Forms,ReportPageOptions");
            this.Krm2XPBHNB0.Text = res.Get("ShowGrid");
            this.HoR2X0Taiud.Text = res.Get("SnapToGrid");
            this.HrM2XHomeUN.Text = res.Get("Size");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init()
        {
            this.Krm2XPBHNB0.Checked = N8W5hGR7X4Yn3Csc22U.H3YIKEGmjGK;
            this.HoR2X0Taiud.Checked = N8W5hGR7X4Yn3Csc22U.SGwIKUuH2q9;
            this.ApN2XmLZ1Zk.Value = N8W5hGR7X4Yn3Csc22U.ltwIKjWxvvH.SnapSize;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vF62XquO3kL()
        {
            this.ApN2XmLZ1Zk = new NumericUpDown();
            this.HoR2X0Taiud = new CheckBox();
            this.Krm2XPBHNB0 = new CheckBox();
            this.HrM2XHomeUN = new Label();
            base.tc1.SuspendLayout();
            base.tab1.SuspendLayout();
            this.ApN2XmLZ1Zk.BeginInit();
            base.SuspendLayout();
            base.tab1.Controls.Add(this.ApN2XmLZ1Zk);
            base.tab1.Controls.Add(this.Krm2XPBHNB0);
            base.tab1.Controls.Add(this.HoR2X0Taiud);
            base.tab1.Controls.Add(this.HrM2XHomeUN);
            this.ApN2XmLZ1Zk.Location = new Point(120, 60);
            this.ApN2XmLZ1Zk.Name = "udSnapSize";
            this.ApN2XmLZ1Zk.Size = new Size(0x38, 0x15);
            this.ApN2XmLZ1Zk.TabIndex = 12;
            this.HoR2X0Taiud.AutoSize = true;
            this.HoR2X0Taiud.Location = new Point(0x10, 40);
            this.HoR2X0Taiud.Name = "cbSnapToGrid";
            this.HoR2X0Taiud.Size = new Size(0x54, 0x11);
            this.HoR2X0Taiud.TabIndex = 10;
            this.HoR2X0Taiud.Text = "Snap to grid";
            this.HoR2X0Taiud.UseVisualStyleBackColor = true;
            this.Krm2XPBHNB0.AutoSize = true;
            this.Krm2XPBHNB0.Location = new Point(0x10, 0x10);
            this.Krm2XPBHNB0.Name = "cbShowGrid";
            this.Krm2XPBHNB0.Size = new Size(0x49, 0x11);
            this.Krm2XPBHNB0.TabIndex = 9;
            this.Krm2XPBHNB0.Text = "Show grid";
            this.Krm2XPBHNB0.UseVisualStyleBackColor = true;
            this.HrM2XHomeUN.AutoSize = true;
            this.HrM2XHomeUN.Location = new Point(0x10, 0x40);
            this.HrM2XHomeUN.Name = "lblSnapSize";
            this.HrM2XHomeUN.Size = new Size(0x38, 13);
            this.HrM2XHomeUN.TabIndex = 11;
            this.HrM2XHomeUN.Text = "Snap size:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(390, 0x13b);
            base.Name = "DialogPageOptions";
            base.tc1.ResumeLayout(false);
            base.tab1.ResumeLayout(false);
            base.tab1.PerformLayout();
            this.ApN2XmLZ1Zk.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

