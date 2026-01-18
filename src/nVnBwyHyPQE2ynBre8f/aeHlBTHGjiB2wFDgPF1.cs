namespace nVnBwyHyPQE2ynBre8f
{
    using FastReport.Export.Text;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aeHlBTHGjiB2wFDgPF1 : BaseDialogForm
    {
        private IContainer ADWybZU075;
        protected GroupBox lmLywMwhKB;
        protected Label LkyyhGCZFk;
        protected TextBox KjgyFloQih;
        protected RadioButton Dh2yDnfYYI;
        protected RadioButton a7byqjQIYo;
        protected RadioButton VlXyKjhDai;
        private GroupBox EiZyaDBmfB;
        private CheckedListBox kbdym4U8P4;
        private Label gJvy0w08eQ;
        private ComboBox zieyPIerbI;
        private Label YCDyHLmYGY;
        private GroupBox VORyxRZxPk;
        private ComboBox xxgyfjq8R2;
        private GroupBox UT8yQwQWqp;
        private NumericUpDown oqaydor1S1;
        private Label pvuy6iZMNg;
        private PrinterSettings MS7yBCm4ZA = new PrinterSettings();
        private TextExport kAMyyfE3BK;
        private string PUwyuMbQiC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aeHlBTHGjiB2wFDgPF1(TextExport  )
        {
            this.ov5ysYRVns();
            this.Localize();
            this.kAMyyfE3BK =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CO1yW3yUr6(string  )
        {
            this.PUwyuMbQiC =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.ADWybZU075 != null))
            {
                this.ADWybZU075.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dn1yUd26un(object  , EventArgs  )
        {
            this.MS7yBCm4ZA.PrinterName = this.kAMyyfE3BK.PrinterName;
            string printerName = this.MS7yBCm4ZA.PrinterName;
            if (!this.MS7yBCm4ZA.IsValid)
            {
                this.MS7yBCm4ZA.PrinterName = printerName;
            }
            foreach (string str2 in PrinterSettings.InstalledPrinters)
            {
                this.xxgyfjq8R2.Items.Add(str2);
            }
            if (this.xxgyfjq8R2.Items.Count > 0)
            {
                this.xxgyfjq8R2.SelectedItem = this.MS7yBCm4ZA.PrinterName;
            }
            foreach (TextExportPrinterType type in this.kAMyyfE3BK.PrinterTypes)
            {
                this.zieyPIerbI.Items.Add(type.Name);
            }
            if ((this.kAMyyfE3BK.PrinterType >= 0) && (this.kAMyyfE3BK.PrinterType < this.kAMyyfE3BK.PrinterTypes.Count))
            {
                this.zieyPIerbI.SelectedIndex = this.kAMyyfE3BK.PrinterType;
            }
            this.oqaydor1S1.Value = this.kAMyyfE3BK.Copies;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eZOy9RZKRI(object  , EventArgs  )
        {
            this.kAMyyfE3BK.PrinterName = this.xxgyfjq8R2.Text;
            this.kAMyyfE3BK.Copies = (int) this.oqaydor1S1.Value;
            this.kAMyyfE3BK.PrinterType = this.zieyPIerbI.SelectedIndex;
            if (this.a7byqjQIYo.Checked)
            {
                this.kAMyyfE3BK.PageNumbers = this.PUwyuMbQiC;
            }
            else if (this.Dh2yDnfYYI.Checked)
            {
                this.kAMyyfE3BK.PageNumbers = this.KjgyFloQih.Text;
            }
            base.DialogResult = DialogResult.OK;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GGFyGXKiTo(object  , DrawItemEventArgs  )
        {
            if ( .Index >= 0)
            {
                 .DrawBackground();
                Graphics graphics =  .Graphics;
                graphics.DrawImage(Res.GetImage(0x58),  .Bounds.X + 4,  .Bounds.Y);
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                    graphics.DrawString((string) this.xxgyfjq8R2.Items[ .Index],  .Font, brush, (float) ( .Bounds.X + 30), (float)  .Bounds.Y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HIqytfFC9M(object  , EventArgs  )
        {
            this.Dh2yDnfYYI.Checked = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hj1yji4jRZ(object  , EventArgs  )
        {
            this.kbdym4U8P4.Items.Clear();
            if ((this.zieyPIerbI.SelectedIndex >= 0) && (this.zieyPIerbI.SelectedIndex < this.kAMyyfE3BK.PrinterTypes.Count))
            {
                foreach (TextExportPrinterCommand command in this.kAMyyfE3BK.PrinterTypes[this.zieyPIerbI.SelectedIndex].Commands)
                {
                    this.kbdym4U8P4.Items.Add(command.Name, command.Active);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IxpyCtpYhx(object  , FormClosingEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                foreach (char ch in this.KjgyFloQih.Text)
                {
                    if ((ch != ' ') && ((ch != ',') && ((ch != '-') && ((ch < '0') || (ch > '9')))))
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Forms,PrinterSetup,Error") + "\r\n" + Res.Get("Forms,PrinterSetup,Hint"));
                        this.KjgyFloQih.Focus();
                         .Cancel = true;
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K3byRF1kjy(object  , EventArgs  )
        {
            if ((  as RadioButton).Checked)
            {
                this.KjgyFloQih.Text = "";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string KWCy36vS9j() => 
            this.PUwyuMbQiC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,PrinterSetup");
            this.Text = res.Get("");
            this.lmLywMwhKB.Text = res.Get("PageRange");
            this.VlXyKjhDai.Text = res.Get("All");
            this.a7byqjQIYo.Text = res.Get("Current");
            this.Dh2yDnfYYI.Text = res.Get("Numbers");
            this.LkyyhGCZFk.Text = res.Get("Hint");
            base.btnOk.Text = res.Get("Print");
            this.VORyxRZxPk.Text = res.Get("Printer");
            this.UT8yQwQWqp.Text = res.Get("Copies");
            this.pvuy6iZMNg.Text = res.Get("Count");
            this.EiZyaDBmfB.Text = res.Get("Other");
            res = new MyRes("Export,Text");
            this.YCDyHLmYGY.Text = res.Get("PrinterType");
            this.gJvy0w08eQ.Text = res.Get("Commands");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ov5ysYRVns()
        {
            this.lmLywMwhKB = new GroupBox();
            this.LkyyhGCZFk = new Label();
            this.KjgyFloQih = new TextBox();
            this.Dh2yDnfYYI = new RadioButton();
            this.a7byqjQIYo = new RadioButton();
            this.VlXyKjhDai = new RadioButton();
            this.EiZyaDBmfB = new GroupBox();
            this.kbdym4U8P4 = new CheckedListBox();
            this.gJvy0w08eQ = new Label();
            this.zieyPIerbI = new ComboBox();
            this.YCDyHLmYGY = new Label();
            this.VORyxRZxPk = new GroupBox();
            this.xxgyfjq8R2 = new ComboBox();
            this.UT8yQwQWqp = new GroupBox();
            this.oqaydor1S1 = new NumericUpDown();
            this.pvuy6iZMNg = new Label();
            this.lmLywMwhKB.SuspendLayout();
            this.EiZyaDBmfB.SuspendLayout();
            this.VORyxRZxPk.SuspendLayout();
            this.UT8yQwQWqp.SuspendLayout();
            this.oqaydor1S1.BeginInit();
            base.SuspendLayout();
            base.btnOk.Location = new Point(380, 260);
            base.btnOk.TabIndex = 10;
            base.btnOk.Click += new EventHandler(this.eZOy9RZKRI);
            base.btnCancel.Location = new Point(460, 260);
            base.btnCancel.TabIndex = 11;
            this.lmLywMwhKB.Controls.Add(this.LkyyhGCZFk);
            this.lmLywMwhKB.Controls.Add(this.KjgyFloQih);
            this.lmLywMwhKB.Controls.Add(this.Dh2yDnfYYI);
            this.lmLywMwhKB.Controls.Add(this.a7byqjQIYo);
            this.lmLywMwhKB.Controls.Add(this.VlXyKjhDai);
            this.lmLywMwhKB.Location = new Point(8, 120);
            this.lmLywMwhKB.Name = "gbPageRange";
            this.lmLywMwhKB.Size = new Size(260, 0x80);
            this.lmLywMwhKB.TabIndex = 4;
            this.lmLywMwhKB.TabStop = false;
            this.lmLywMwhKB.Text = "Page range";
            this.LkyyhGCZFk.Location = new Point(12, 0x58);
            this.LkyyhGCZFk.Name = "lblHint";
            this.LkyyhGCZFk.Size = new Size(0xec, 0x1c);
            this.LkyyhGCZFk.TabIndex = 4;
            this.LkyyhGCZFk.Text = "Enter page numbers and/or page ranges, separated by commas. For example, 1,3,5-12";
            this.KjgyFloQih.Location = new Point(0x68, 60);
            this.KjgyFloQih.Name = "tbNumbers";
            this.KjgyFloQih.Size = new Size(0x90, 20);
            this.KjgyFloQih.TabIndex = 6;
            this.KjgyFloQih.TextChanged += new EventHandler(this.HIqytfFC9M);
            this.Dh2yDnfYYI.AutoSize = true;
            this.Dh2yDnfYYI.Location = new Point(12, 60);
            this.Dh2yDnfYYI.Name = "rbNumbers";
            this.Dh2yDnfYYI.Size = new Size(0x47, 0x11);
            this.Dh2yDnfYYI.TabIndex = 5;
            this.Dh2yDnfYYI.TabStop = true;
            this.Dh2yDnfYYI.Text = "Numbers:";
            this.Dh2yDnfYYI.UseVisualStyleBackColor = true;
            this.a7byqjQIYo.AutoSize = true;
            this.a7byqjQIYo.Location = new Point(12, 40);
            this.a7byqjQIYo.Name = "rbCurrent";
            this.a7byqjQIYo.Size = new Size(0x3e, 0x11);
            this.a7byqjQIYo.TabIndex = 4;
            this.a7byqjQIYo.TabStop = true;
            this.a7byqjQIYo.Text = "Current";
            this.a7byqjQIYo.UseVisualStyleBackColor = true;
            this.a7byqjQIYo.CheckedChanged += new EventHandler(this.K3byRF1kjy);
            this.VlXyKjhDai.AutoSize = true;
            this.VlXyKjhDai.Checked = true;
            this.VlXyKjhDai.Location = new Point(12, 20);
            this.VlXyKjhDai.Name = "rbAll";
            this.VlXyKjhDai.Size = new Size(0x24, 0x11);
            this.VlXyKjhDai.TabIndex = 3;
            this.VlXyKjhDai.TabStop = true;
            this.VlXyKjhDai.Text = "All";
            this.VlXyKjhDai.UseVisualStyleBackColor = true;
            this.VlXyKjhDai.CheckedChanged += new EventHandler(this.K3byRF1kjy);
            this.EiZyaDBmfB.Controls.Add(this.kbdym4U8P4);
            this.EiZyaDBmfB.Controls.Add(this.gJvy0w08eQ);
            this.EiZyaDBmfB.Controls.Add(this.zieyPIerbI);
            this.EiZyaDBmfB.Controls.Add(this.YCDyHLmYGY);
            this.EiZyaDBmfB.Location = new Point(0x114, 60);
            this.EiZyaDBmfB.Name = "gbOther";
            this.EiZyaDBmfB.Size = new Size(260, 0xbc);
            this.EiZyaDBmfB.TabIndex = 7;
            this.EiZyaDBmfB.TabStop = false;
            this.EiZyaDBmfB.Text = "Other";
            this.kbdym4U8P4.CheckOnClick = true;
            this.kbdym4U8P4.FormattingEnabled = true;
            object[] items = new object[] { "1", "2", "3" };
            this.kbdym4U8P4.Items.AddRange(items);
            this.kbdym4U8P4.Location = new Point(0x5c, 0x34);
            this.kbdym4U8P4.Name = "cbcbbCommands";
            this.kbdym4U8P4.Size = new Size(0x9c, 0x7c);
            this.kbdym4U8P4.TabIndex = 8;
            this.kbdym4U8P4.ItemCheck += new ItemCheckEventHandler(this.PJsyEJUW3N);
            this.gJvy0w08eQ.AutoSize = true;
            this.gJvy0w08eQ.Location = new Point(12, 0x34);
            this.gJvy0w08eQ.Name = "lblCommands";
            this.gJvy0w08eQ.Size = new Size(0x3b, 13);
            this.gJvy0w08eQ.TabIndex = 6;
            this.gJvy0w08eQ.Text = "Commands";
            this.zieyPIerbI.DropDownStyle = ComboBoxStyle.DropDownList;
            this.zieyPIerbI.FormattingEnabled = true;
            this.zieyPIerbI.Location = new Point(0x5c, 20);
            this.zieyPIerbI.Name = "cbxPrinterTypes";
            this.zieyPIerbI.Size = new Size(0x9c, 0x15);
            this.zieyPIerbI.TabIndex = 7;
            this.zieyPIerbI.SelectedIndexChanged += new EventHandler(this.Hj1yji4jRZ);
            this.YCDyHLmYGY.AutoSize = true;
            this.YCDyHLmYGY.Location = new Point(12, 0x18);
            this.YCDyHLmYGY.Name = "lblPrinterType";
            this.YCDyHLmYGY.Size = new Size(0x40, 13);
            this.YCDyHLmYGY.TabIndex = 4;
            this.YCDyHLmYGY.Text = "Printer type";
            this.VORyxRZxPk.Controls.Add(this.xxgyfjq8R2);
            this.VORyxRZxPk.Location = new Point(8, 4);
            this.VORyxRZxPk.Name = "gbPrinter";
            this.VORyxRZxPk.Size = new Size(0x210, 0x34);
            this.VORyxRZxPk.TabIndex = 8;
            this.VORyxRZxPk.TabStop = false;
            this.VORyxRZxPk.Text = "Printer";
            this.xxgyfjq8R2.DrawMode = DrawMode.OwnerDrawFixed;
            this.xxgyfjq8R2.DropDownStyle = ComboBoxStyle.DropDownList;
            this.xxgyfjq8R2.FormattingEnabled = true;
            this.xxgyfjq8R2.Location = new Point(12, 20);
            this.xxgyfjq8R2.Name = "cbxPrinter";
            this.xxgyfjq8R2.Size = new Size(0x1f8, 0x15);
            this.xxgyfjq8R2.TabIndex = 1;
            this.xxgyfjq8R2.DrawItem += new DrawItemEventHandler(this.GGFyGXKiTo);
            this.UT8yQwQWqp.Controls.Add(this.oqaydor1S1);
            this.UT8yQwQWqp.Controls.Add(this.pvuy6iZMNg);
            this.UT8yQwQWqp.Location = new Point(8, 60);
            this.UT8yQwQWqp.Name = "gbCopies";
            this.UT8yQwQWqp.Size = new Size(260, 0x38);
            this.UT8yQwQWqp.TabIndex = 9;
            this.UT8yQwQWqp.TabStop = false;
            this.UT8yQwQWqp.Text = "Copies";
            this.oqaydor1S1.Location = new Point(140, 20);
            this.oqaydor1S1.Minimum = new decimal(new int[] { 1 });
            this.oqaydor1S1.Name = "udCount";
            this.oqaydor1S1.Size = new Size(0x6c, 20);
            this.oqaydor1S1.TabIndex = 2;
            this.oqaydor1S1.Value = new decimal(new int[] { 1 });
            this.pvuy6iZMNg.AutoSize = true;
            this.pvuy6iZMNg.Location = new Point(12, 0x18);
            this.pvuy6iZMNg.Name = "lblCount";
            this.pvuy6iZMNg.Size = new Size(40, 13);
            this.pvuy6iZMNg.TabIndex = 0;
            this.pvuy6iZMNg.Text = "Count:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x221, 0x126);
            base.Controls.Add(this.VORyxRZxPk);
            base.Controls.Add(this.UT8yQwQWqp);
            base.Controls.Add(this.EiZyaDBmfB);
            base.Controls.Add(this.lmLywMwhKB);
            base.Name = "TextExportPrintForm";
            this.Text = "Print";
            base.Shown += new EventHandler(this.dn1yUd26un);
            base.FormClosing += new FormClosingEventHandler(this.IxpyCtpYhx);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.lmLywMwhKB, 0);
            base.Controls.SetChildIndex(this.EiZyaDBmfB, 0);
            base.Controls.SetChildIndex(this.UT8yQwQWqp, 0);
            base.Controls.SetChildIndex(this.VORyxRZxPk, 0);
            this.lmLywMwhKB.ResumeLayout(false);
            this.lmLywMwhKB.PerformLayout();
            this.EiZyaDBmfB.ResumeLayout(false);
            this.EiZyaDBmfB.PerformLayout();
            this.VORyxRZxPk.ResumeLayout(false);
            this.UT8yQwQWqp.ResumeLayout(false);
            this.UT8yQwQWqp.PerformLayout();
            this.oqaydor1S1.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PJsyEJUW3N(object  , ItemCheckEventArgs  )
        {
            this.kAMyyfE3BK.PrinterTypes[this.zieyPIerbI.SelectedIndex].Commands[ .Index].Active = !this.kAMyyfE3BK.PrinterTypes[this.zieyPIerbI.SelectedIndex].Commands[ .Index].Active;
        }
    }
}

