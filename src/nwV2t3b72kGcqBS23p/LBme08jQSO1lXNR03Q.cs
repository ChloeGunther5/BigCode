namespace nwV2t3b72kGcqBS23p
{
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class LBme08jQSO1lXNR03Q : BaseDialogForm
    {
        private IContainer AhXAsULSV4;
        public Panel NCBAt3fSMb;
        public Label CDIARtlQ7T;
        public PictureBox J7BACWRMg1;
        public Panel xkFAjmZNWu;
        public Button uPUAEXNtQA;
        public Button gGBAUeluIe;
        public Button f5QA9vD80B;
        public Button QUvAGJNhEE;
        public PageControl PofA3nfX37;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LBme08jQSO1lXNR03Q()
        {
            this.KmIATYva48();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.AhXAsULSV4 != null))
            {
                this.AhXAsULSV4.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DpRAvvds6L(object  , EventArgs  )
        {
            this.VisiblePanelIndex++;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KmIATYva48()
        {
            this.NCBAt3fSMb = new Panel();
            this.CDIARtlQ7T = new Label();
            this.J7BACWRMg1 = new PictureBox();
            this.xkFAjmZNWu = new Panel();
            this.uPUAEXNtQA = new Button();
            this.gGBAUeluIe = new Button();
            this.f5QA9vD80B = new Button();
            this.QUvAGJNhEE = new Button();
            this.PofA3nfX37 = new PageControl();
            this.NCBAt3fSMb.SuspendLayout();
            ((ISupportInitialize) this.J7BACWRMg1).BeginInit();
            this.xkFAjmZNWu.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(8, 360);
            base.btnOk.Visible = false;
            base.btnCancel.Location = new Point(0x58, 360);
            base.btnCancel.Visible = false;
            this.NCBAt3fSMb.BackColor = Color.White;
            this.NCBAt3fSMb.Controls.Add(this.CDIARtlQ7T);
            this.NCBAt3fSMb.Controls.Add(this.J7BACWRMg1);
            this.NCBAt3fSMb.Dock = DockStyle.Top;
            this.NCBAt3fSMb.Location = new Point(0, 0);
            this.NCBAt3fSMb.Name = "pnTop";
            this.NCBAt3fSMb.Size = new Size(0x1cf, 0x44);
            this.NCBAt3fSMb.TabIndex = 2;
            this.NCBAt3fSMb.Paint += new PaintEventHandler(this.n6HANYJlpI);
            this.CDIARtlQ7T.AutoSize = true;
            this.CDIARtlQ7T.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.CDIARtlQ7T.Location = new Point(0x10, 0x18);
            this.CDIARtlQ7T.Name = "lblCaption";
            this.CDIARtlQ7T.Size = new Size(0x3e, 0x11);
            this.CDIARtlQ7T.TabIndex = 4;
            this.CDIARtlQ7T.Text = "Caption";
            this.J7BACWRMg1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.J7BACWRMg1.Location = new Point(0x194, 8);
            this.J7BACWRMg1.Name = "picIcon";
            this.J7BACWRMg1.Size = new Size(0x30, 0x30);
            this.J7BACWRMg1.SizeMode = PictureBoxSizeMode.AutoSize;
            this.J7BACWRMg1.TabIndex = 3;
            this.J7BACWRMg1.TabStop = false;
            this.xkFAjmZNWu.Controls.Add(this.uPUAEXNtQA);
            this.xkFAjmZNWu.Controls.Add(this.gGBAUeluIe);
            this.xkFAjmZNWu.Controls.Add(this.f5QA9vD80B);
            this.xkFAjmZNWu.Controls.Add(this.QUvAGJNhEE);
            this.xkFAjmZNWu.Dock = DockStyle.Bottom;
            this.xkFAjmZNWu.Location = new Point(0, 0x198);
            this.xkFAjmZNWu.Name = "pnBottom";
            this.xkFAjmZNWu.Size = new Size(0x1cf, 0x2d);
            this.xkFAjmZNWu.TabIndex = 4;
            this.xkFAjmZNWu.Paint += new PaintEventHandler(this.uVBALMLUnl);
            this.uPUAEXNtQA.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.uPUAEXNtQA.DialogResult = DialogResult.Cancel;
            this.uPUAEXNtQA.Location = new Point(0x179, 12);
            this.uPUAEXNtQA.Name = "btnCancel1";
            this.uPUAEXNtQA.Size = new Size(0x4b, 0x17);
            this.uPUAEXNtQA.TabIndex = 0;
            this.uPUAEXNtQA.Text = "Cancel";
            this.uPUAEXNtQA.UseVisualStyleBackColor = true;
            this.gGBAUeluIe.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.gGBAUeluIe.DialogResult = DialogResult.OK;
            this.gGBAUeluIe.Location = new Point(0x125, 12);
            this.gGBAUeluIe.Name = "btnFinish";
            this.gGBAUeluIe.Size = new Size(0x4b, 0x17);
            this.gGBAUeluIe.TabIndex = 0;
            this.gGBAUeluIe.Text = "Finish";
            this.gGBAUeluIe.UseVisualStyleBackColor = true;
            this.f5QA9vD80B.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.f5QA9vD80B.Location = new Point(0xd1, 12);
            this.f5QA9vD80B.Name = "btnNext";
            this.f5QA9vD80B.Size = new Size(0x4b, 0x17);
            this.f5QA9vD80B.TabIndex = 0;
            this.f5QA9vD80B.Text = "Next >";
            this.f5QA9vD80B.UseVisualStyleBackColor = true;
            this.f5QA9vD80B.Click += new EventHandler(this.DpRAvvds6L);
            this.QUvAGJNhEE.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.QUvAGJNhEE.Location = new Point(0x7d, 12);
            this.QUvAGJNhEE.Name = "btnPrevious";
            this.QUvAGJNhEE.Size = new Size(0x4b, 0x17);
            this.QUvAGJNhEE.TabIndex = 0;
            this.QUvAGJNhEE.Text = "< Previous";
            this.QUvAGJNhEE.UseVisualStyleBackColor = true;
            this.QUvAGJNhEE.Click += new EventHandler(this.zLpAO8bmS4);
            this.PofA3nfX37.Dock = DockStyle.Fill;
            this.PofA3nfX37.Location = new Point(0, 0x44);
            this.PofA3nfX37.Name = "pcPages";
            this.PofA3nfX37.Size = new Size(0x1cf, 340);
            this.PofA3nfX37.TabIndex = 6;
            this.PofA3nfX37.Text = "pageControl1";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1cf, 0x1c5);
            base.Controls.Add(this.PofA3nfX37);
            base.Controls.Add(this.xkFAjmZNWu);
            base.Controls.Add(this.NCBAt3fSMb);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(400, 400);
            base.Name = "BaseWizardForm";
            base.ShowIcon = false;
            this.Text = "Wizard";
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.NCBAt3fSMb, 0);
            base.Controls.SetChildIndex(this.xkFAjmZNWu, 0);
            base.Controls.SetChildIndex(this.PofA3nfX37, 0);
            this.NCBAt3fSMb.ResumeLayout(false);
            this.NCBAt3fSMb.PerformLayout();
            ((ISupportInitialize) this.J7BACWRMg1).EndInit();
            this.xkFAjmZNWu.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.QUvAGJNhEE.Text = Res.Get("Buttons,Previous");
            this.f5QA9vD80B.Text = Res.Get("Buttons,Next");
            this.gGBAUeluIe.Text = Res.Get("Buttons,Finish");
            this.uPUAEXNtQA.Text = Res.Get("Buttons,Cancel");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n6HANYJlpI(object  , PaintEventArgs  )
        {
             .Graphics.DrawLine(Pens.Silver, 0, this.NCBAt3fSMb.Height - 1, this.NCBAt3fSMb.Width, this.NCBAt3fSMb.Height - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uVBALMLUnl(object  , PaintEventArgs  )
        {
             .Graphics.DrawLine(Pens.Silver, 0, 0, this.xkFAjmZNWu.Width, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zLpAO8bmS4(object  , EventArgs  )
        {
            this.VisiblePanelIndex--;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual int VisiblePanelIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PofA3nfX37.ActivePageIndex;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.PofA3nfX37.ActivePageIndex = value;
                this.QUvAGJNhEE.Enabled = value > 0;
                this.f5QA9vD80B.Enabled = value < (this.PofA3nfX37.Pages.Count - 1);
                this.gGBAUeluIe.Enabled = value == (this.PofA3nfX37.Pages.Count - 1);
                this.CDIARtlQ7T.Text = this.PofA3nfX37.Pages[value].Text;
            }
        }
    }
}

