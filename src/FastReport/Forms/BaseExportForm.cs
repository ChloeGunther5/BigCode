namespace FastReport.Forms
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Export;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class BaseExportForm : BaseDialogForm
    {
        private IContainer nTllJH8U0g;
        protected GroupBox gbPageRange;
        protected Label lblHint;
        protected TextBox tbNumbers;
        protected RadioButton rbNumbers;
        protected RadioButton rbCurrent;
        protected RadioButton rbAll;
        protected PageControl pcPages;
        protected PageControlPage panPages;
        protected CheckBox cbOpenAfter;
        private ExportBase znLlzLhh5H;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BaseExportForm()
        {
            this.HLHluGlXiW();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.nTllJH8U0g != null))
            {
                this.nTllJH8U0g.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void Done()
        {
            this.Export.PageRange = !this.rbAll.Checked ? (!this.rbCurrent.Checked ? PageRange.PageNumbers : PageRange.Current) : PageRange.All;
            this.Export.PageNumbers = this.tbNumbers.Text;
            this.Export.OpenAfterExport = this.cbOpenAfter.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hDxlr5tPF0(object  , KeyPressEventArgs  )
        {
            this.rbNumbers.Checked = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HLHluGlXiW()
        {
            this.pcPages = new PageControl();
            this.panPages = new PageControlPage();
            this.gbPageRange = new GroupBox();
            this.lblHint = new Label();
            this.tbNumbers = new TextBox();
            this.rbNumbers = new RadioButton();
            this.rbCurrent = new RadioButton();
            this.rbAll = new RadioButton();
            this.cbOpenAfter = new CheckBox();
            this.pcPages.SuspendLayout();
            this.panPages.SuspendLayout();
            this.gbPageRange.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x98, 0xe8);
            base.btnCancel.Location = new Point(0xe8, 0xe8);
            this.pcPages.Controls.Add(this.panPages);
            this.pcPages.Location = new Point(12, 0x10);
            this.pcPages.Name = "pcPages";
            this.pcPages.Size = new Size(0x11c, 0x94);
            this.pcPages.TabIndex = 1;
            this.pcPages.Text = "pageControl1";
            this.panPages.Controls.Add(this.gbPageRange);
            this.panPages.Dock = DockStyle.Fill;
            this.panPages.Location = new Point(0, 0);
            this.panPages.Name = "panPages";
            this.panPages.Size = new Size(0x11c, 0x94);
            this.panPages.TabIndex = 0;
            this.gbPageRange.Controls.Add(this.lblHint);
            this.gbPageRange.Controls.Add(this.tbNumbers);
            this.gbPageRange.Controls.Add(this.rbNumbers);
            this.gbPageRange.Controls.Add(this.rbCurrent);
            this.gbPageRange.Controls.Add(this.rbAll);
            this.gbPageRange.Location = new Point(8, 8);
            this.gbPageRange.Name = "gbPageRange";
            this.gbPageRange.Size = new Size(260, 0x80);
            this.gbPageRange.TabIndex = 3;
            this.gbPageRange.TabStop = false;
            this.gbPageRange.Text = "Page range";
            this.lblHint.Location = new Point(12, 0x58);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(0xec, 0x1c);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "Enter page numbers and/or page ranges, separated by commas. For example, 1,3,5-12";
            this.tbNumbers.Location = new Point(0x68, 60);
            this.tbNumbers.Name = "tbNumbers";
            this.tbNumbers.Size = new Size(0x90, 20);
            this.tbNumbers.TabIndex = 3;
            this.tbNumbers.KeyPress += new KeyPressEventHandler(this.hDxlr5tPF0);
            this.rbNumbers.AutoSize = true;
            this.rbNumbers.Location = new Point(12, 60);
            this.rbNumbers.Name = "rbNumbers";
            this.rbNumbers.Size = new Size(0x47, 0x11);
            this.rbNumbers.TabIndex = 2;
            this.rbNumbers.TabStop = true;
            this.rbNumbers.Text = "Numbers:";
            this.rbNumbers.UseVisualStyleBackColor = true;
            this.rbCurrent.AutoSize = true;
            this.rbCurrent.Location = new Point(12, 40);
            this.rbCurrent.Name = "rbCurrent";
            this.rbCurrent.Size = new Size(0x3e, 0x11);
            this.rbCurrent.TabIndex = 1;
            this.rbCurrent.TabStop = true;
            this.rbCurrent.Text = "Current";
            this.rbCurrent.UseVisualStyleBackColor = true;
            this.rbCurrent.CheckedChanged += new EventHandler(this.pbBlcmg5gD);
            this.rbAll.AutoSize = true;
            this.rbAll.Location = new Point(12, 20);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new Size(0x24, 0x11);
            this.rbAll.TabIndex = 0;
            this.rbAll.TabStop = true;
            this.rbAll.Text = "All";
            this.rbAll.UseVisualStyleBackColor = true;
            this.rbAll.CheckedChanged += new EventHandler(this.pbBlcmg5gD);
            this.cbOpenAfter.AutoSize = true;
            this.cbOpenAfter.Checked = true;
            this.cbOpenAfter.CheckState = CheckState.Checked;
            this.cbOpenAfter.Location = new Point(12, 0xcc);
            this.cbOpenAfter.Name = "cbOpenAfter";
            this.cbOpenAfter.Size = new Size(0x72, 0x11);
            this.cbOpenAfter.TabIndex = 5;
            this.cbOpenAfter.Text = "Open after export";
            this.cbOpenAfter.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x13f, 0x10a);
            base.Controls.Add(this.cbOpenAfter);
            base.Controls.Add(this.pcPages);
            base.Name = "BaseExportForm";
            this.Text = "BaseExportForm";
            base.Controls.SetChildIndex(this.pcPages, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.cbOpenAfter, 0);
            this.pcPages.ResumeLayout(false);
            this.panPages.ResumeLayout(false);
            this.gbPageRange.ResumeLayout(false);
            this.gbPageRange.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Init(ExportBase export)
        {
            this.znLlzLhh5H = export;
            this.Localize();
            this.rbAll.Checked = this.Export.PageRange == PageRange.All;
            this.rbCurrent.Checked = this.Export.PageRange == PageRange.Current;
            this.rbNumbers.Checked = this.Export.PageRange == PageRange.PageNumbers;
            this.tbNumbers.Text = this.Export.PageNumbers;
            this.cbOpenAfter.Checked = this.Export.OpenAfterExport;
            this.cbOpenAfter.Enabled = export.AllowOpenAfter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,PrinterSetup");
            this.gbPageRange.Text = res.Get("PageRange");
            this.rbAll.Text = res.Get("All");
            this.rbCurrent.Text = res.Get("Current");
            this.rbNumbers.Text = res.Get("Numbers");
            this.lblHint.Text = res.Get("Hint");
            this.cbOpenAfter.Text = Res.Get("Export,Misc,OpenAfterExport");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (base.DialogResult == DialogResult.OK)
            {
                this.Done();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (base.DialogResult == DialogResult.OK)
            {
                foreach (char ch in this.tbNumbers.Text)
                {
                    if ((ch != ' ') && ((ch != ',') && ((ch != '-') && ((ch < '0') || (ch > '9')))))
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Forms,PrinterSetup,Error") + "\r\n" + Res.Get("Forms,PrinterSetup,Hint"));
                        this.tbNumbers.Focus();
                        e.Cancel = true;
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.lblHint.Width = this.tbNumbers.Right - this.lblHint.Left;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pbBlcmg5gD(object  , EventArgs  )
        {
            if ((  as RadioButton).Checked)
            {
                this.tbNumbers.Text = "";
            }
        }

        protected ExportBase Export =>
            this.znLlzLhh5H;
    }
}

