namespace cYBSJAJLPSCq0gywuX
{
    using BdPXLOJys4fw7CSHTMk;
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class rQvc6VF4gaqwG99uMA : BaseDialogForm
    {
        private IContainer zcvI9xwW4Z;
        private GroupBox EZkIGFnFi3;
        private CheckBox I9rI3h9OSS;
        private Button xouIWfPnrL;
        private GroupBox C2MIel0AxF;
        private Label CVXIbRn7rZ;
        private TextBox r9GIwdPiQg;
        private RadioButton cSCIhnAbVx;
        private RadioButton QxVIF2pcIP;
        private RadioButton jETIDQnp04;
        private GroupBox APiIqcMg4C;
        private CheckBox vLlIKEpE7A;
        private NumericUpDown OpPIaXisF0;
        private Label rgAImtCFej;
        private ComboBox eQdI0Djp5J;
        private GroupBox QhjIP5QDQl;
        private Label JDjIHQs9v2;
        private ComboBox iWrIxIwNUN;
        private ComboBox MvAIfws4aU;
        private Label xeEIQG7ivm;
        private ComboBox aEsIdyqsm8;
        private Label rpiI6mCgvQ;
        private GroupBox J8IIBsE2Oh;
        private Label KoVIyjdo2X;
        private ComboBox PyZIua1mYt;
        private ComboBox RbCIrHiEtx;
        private Label GJgIcAinkp;
        private ComboBox T5eIJwuNta;
        private Label l8XIzEENZf;
        private ComboBox KNqgZIUjBQ;
        private Button QA0g25T3pj;
        private CheckBox faTgIesKNR;
        private Panel w46ggF0MrO;
        private FastReport.Report T3rgVtXU8y;
        private bool yVbgoBg5YZ;
        private bool dhvgphYtiG;
        private PrinterSettings kPDgYUNtsU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public rQvc6VF4gaqwG99uMA()
        {
            this.QrKIVqxH7x();
            this.Localize();
            this.unKINcaSxm(true);
            this.kPDgYUNtsU = new PrinterSettings();
            this.I9rI3h9OSS.Enabled = Config.PreviewSettings.AllowPrintToFile;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cAgIYNIuRV()
        {
            MyRes res = new MyRes("Forms,PrinterSetup");
            string printerName = this.kPDgYUNtsU.PrinterName;
            this.kPDgYUNtsU.PrinterName = this.Report.PrintSettings.Printer;
            if (!this.kPDgYUNtsU.IsValid)
            {
                this.kPDgYUNtsU.PrinterName = printerName;
            }
            foreach (string str2 in PrinterSettings.InstalledPrinters)
            {
                this.eQdI0Djp5J.Items.Add(str2);
            }
            this.eQdI0Djp5J.SelectedItem = this.kPDgYUNtsU.PrinterName;
            this.faTgIesKNR.Checked = this.Report.PrintSettings.SavePrinterWithReport;
            this.I9rI3h9OSS.Checked = this.Report.PrintSettings.PrintToFile;
            this.jETIDQnp04.Checked = this.Report.PrintSettings.PageRange == PageRange.All;
            this.QxVIF2pcIP.Checked = this.Report.PrintSettings.PageRange == PageRange.Current;
            this.cSCIhnAbVx.Checked = this.Report.PrintSettings.PageRange == PageRange.PageNumbers;
            this.r9GIwdPiQg.Text = this.Report.PrintSettings.PageNumbers;
            this.OpPIaXisF0.Value = this.Report.PrintSettings.Copies;
            this.vLlIKEpE7A.Checked = this.Report.PrintSettings.Collate;
            this.aEsIdyqsm8.Items.Add(res.Get("AllPages"));
            this.aEsIdyqsm8.Items.Add(res.Get("OddPages"));
            this.aEsIdyqsm8.Items.Add(res.Get("EvenPages"));
            this.aEsIdyqsm8.SelectedIndex = (int) this.Report.PrintSettings.PrintPages;
            this.MvAIfws4aU.Items.Add(res.Get("OrderDirect"));
            this.MvAIfws4aU.Items.Add(res.Get("OrderReverse"));
            this.MvAIfws4aU.SelectedIndex = this.Report.PrintSettings.Reverse ? 1 : 0;
            this.iWrIxIwNUN.Items.Add(Res.Get("Forms,PageSetup,DupDefault"));
            this.iWrIxIwNUN.Items.Add(Res.Get("Forms,PageSetup,DupSimplex"));
            this.iWrIxIwNUN.Items.Add(Res.Get("Forms,PageSetup,DupVertical"));
            this.iWrIxIwNUN.Items.Add(Res.Get("Forms,PageSetup,DupHorizontal"));
            this.iWrIxIwNUN.SelectedIndex = (this.Report.PrintSettings.Duplex == Duplex.Default) ? 0 : ((int) this.Report.PrintSettings.Duplex);
            this.RbCIrHiEtx.Items.Add(res.Get("PrintModeDefault"));
            this.RbCIrHiEtx.Items.Add(res.Get("PrintModeSplit"));
            this.RbCIrHiEtx.Items.Add(res.Get("PrintModeScale"));
            this.RbCIrHiEtx.SelectedIndex = (int) this.Report.PrintSettings.PrintMode;
            this.KNqgZIUjBQ.Items.Add(res.Get("PagesOnSheet1"));
            this.KNqgZIUjBQ.Items.Add(res.Get("PagesOnSheet2"));
            this.KNqgZIUjBQ.Items.Add(res.Get("PagesOnSheet4"));
            this.KNqgZIUjBQ.Items.Add(res.Get("PagesOnSheet8"));
            this.KNqgZIUjBQ.SelectedIndex = (int) this.Report.PrintSettings.PagesOnSheet;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dbIIEMMM7B(PrinterSettings  )
        {
            this.kPDgYUNtsU =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DILI8qwVUr(object  , EventArgs  )
        {
            AaTj8FJGGUW2dP0fAXQ.PYpI736kBCL(this.kPDgYUNtsU);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.zcvI9xwW4Z != null))
            {
                this.zcvI9xwW4Z.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void en7I1EQbNn(object  , FormClosingEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                foreach (char ch in this.r9GIwdPiQg.Text)
                {
                    if ((ch != ' ') && ((ch != ',') && ((ch != '-') && ((ch < '0') || (ch > '9')))))
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Forms,PrinterSetup,Error") + "\r\n" + Res.Get("Forms,PrinterSetup,Hint"));
                        this.r9GIwdPiQg.Focus();
                         .Cancel = true;
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f5WInrBeuM(object  , EventArgs  )
        {
            this.w46ggF0MrO.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PrinterSettings gJkIjgSPbL() => 
            this.kPDgYUNtsU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void i4iIR275tO(bool  )
        {
            this.yVbgoBg5YZ =  ;
            if ( )
            {
                MyRes res = new MyRes("Forms,PrinterSetup");
                this.Text = res.Get("");
                this.faTgIesKNR.Visible = false;
                this.QxVIF2pcIP.Enabled = true;
                base.btnOk.Text = res.Get("Print");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IH7I4FGdtB(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.RDxIA2vc8j();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void j87I7PCHf4(object  , EventArgs  )
        {
            if ((  as RadioButton).Checked)
            {
                this.r9GIwdPiQg.Text = "";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void klcI52L8Ex(object  , PaintEventArgs  )
        {
            using (Bitmap bitmap = ResourceLoader.GetBitmap(this.vLlIKEpE7A.Checked ? "collate1.png" : "collate2.png"))
            {
                 .Graphics.DrawImage(bitmap, 0, 0);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,PrinterSetup");
            this.Text = res.Get("PrinterSetup");
            this.EZkIGFnFi3.Text = res.Get("Printer");
            this.faTgIesKNR.Text = res.Get("SavePrinter");
            this.xouIWfPnrL.Text = res.Get("Settings");
            this.I9rI3h9OSS.Text = res.Get("PrintToFile");
            this.C2MIel0AxF.Text = res.Get("PageRange");
            this.jETIDQnp04.Text = res.Get("All");
            this.QxVIF2pcIP.Text = res.Get("Current");
            this.cSCIhnAbVx.Text = res.Get("Numbers");
            this.CVXIbRn7rZ.Text = res.Get("Hint");
            this.APiIqcMg4C.Text = res.Get("Copies");
            this.rgAImtCFej.Text = res.Get("Count");
            this.vLlIKEpE7A.Text = res.Get("Collate");
            this.QhjIP5QDQl.Text = res.Get("Other");
            this.rpiI6mCgvQ.Text = res.Get("OddEven");
            this.xeEIQG7ivm.Text = res.Get("Order");
            this.JDjIHQs9v2.Text = res.Get("Duplex");
            this.GJgIcAinkp.Text = res.Get("Source");
            this.J8IIBsE2Oh.Text = res.Get("PrintMode");
            this.KoVIyjdo2X.Text = res.Get("PrintOnSheet");
            this.l8XIzEENZf.Text = res.Get("PagesOnSheet");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool lXeIp14xuX(PaperSize  , float  , float  , int  )
        {
            float num = (((float)  .Width) / 100f) * 25.4f;
            float num2 = (((float)  .Height) / 100f) * 25.4f;
            bool flag = (!this.pR2IoNvXan(num,  ) || !this.pR2IoNvXan(num2,  )) ? (this.pR2IoNvXan(num,  ) && this.pR2IoNvXan(num2,  )) : true;
            return ((  != 0) ? (flag && ( .RawKind ==  )) : flag);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m0sIOfDvFH(object  , EventArgs  )
        {
            this.CVXIbRn7rZ.Width = this.r9GIwdPiQg.Right - this.CVXIbRn7rZ.Left;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OMQIMkNqr4(object  , EventArgs  )
        {
            this.kPDgYUNtsU.PrinterName = (string) this.eQdI0Djp5J.SelectedItem;
            int num = -1;
            try
            {
                PaperSize paperSize = this.kPDgYUNtsU.DefaultPageSettings.PaperSize;
                this.PyZIua1mYt.Items.Clear();
                foreach (PaperSize size2 in this.kPDgYUNtsU.PaperSizes)
                {
                    this.PyZIua1mYt.Items.Add(size2.PaperName);
                    if (ReferenceEquals(size2, paperSize))
                    {
                        num = this.PyZIua1mYt.Items.Count - 1;
                    }
                }
                if (this.Report.PrintSettings.PrintOnSheetRawPaperSize != 0)
                {
                    foreach (PaperSize size3 in this.kPDgYUNtsU.PaperSizes)
                    {
                        if ((this.PyZIua1mYt.SelectedIndex == -1) && this.lXeIp14xuX(size3, this.Report.PrintSettings.PrintOnSheetWidth, this.Report.PrintSettings.PrintOnSheetHeight, this.Report.PrintSettings.PrintOnSheetRawPaperSize))
                        {
                            this.PyZIua1mYt.SelectedIndex = this.PyZIua1mYt.Items.IndexOf(size3.PaperName);
                        }
                    }
                }
                if (this.PyZIua1mYt.SelectedIndex == -1)
                {
                    foreach (PaperSize size4 in this.kPDgYUNtsU.PaperSizes)
                    {
                        if ((this.PyZIua1mYt.SelectedIndex == -1) && this.lXeIp14xuX(size4, this.Report.PrintSettings.PrintOnSheetWidth, this.Report.PrintSettings.PrintOnSheetHeight, 0))
                        {
                            this.PyZIua1mYt.SelectedIndex = this.PyZIua1mYt.Items.IndexOf(size4.PaperName);
                        }
                    }
                }
                if ((this.PyZIua1mYt.SelectedIndex == -1) && (num < this.PyZIua1mYt.Items.Count))
                {
                    this.PyZIua1mYt.SelectedIndex = num;
                }
                this.T5eIJwuNta.Items.Clear();
                int num2 = -1;
                foreach (PaperSource source in this.kPDgYUNtsU.PaperSources)
                {
                    this.T5eIJwuNta.Items.Add(source.SourceName);
                    if (source.Kind == PaperSourceKind.AutomaticFeed)
                    {
                        num2 = this.T5eIJwuNta.Items.Count - 1;
                    }
                    if (this.Report.PrintSettings.PaperSource == source.RawKind)
                    {
                        this.T5eIJwuNta.SelectedIndex = this.T5eIJwuNta.Items.Count - 1;
                    }
                }
                if ((this.T5eIJwuNta.SelectedIndex == -1) && (num2 < this.T5eIJwuNta.Items.Count))
                {
                    this.T5eIJwuNta.SelectedIndex = num2;
                }
            }
            catch
            {
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool oxbIv7CUZS() => 
            this.dhvgphYtiG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pLmIXj9uLK(object  , DrawItemEventArgs  )
        {
            if ( .Index >= 0)
            {
                 .DrawBackground();
                Graphics graphics =  .Graphics;
                string[] strArray2 = new string[] { "defaultmode.png", "splitmode.png", "scalemode.png" };
                using (Bitmap bitmap = ResourceLoader.GetBitmap(strArray2[ .Index]))
                {
                    graphics.DrawImage(bitmap, (int) ( .Bounds.X + 3), (int) ( .Bounds.Y + 3));
                }
                SizeF ef = FNF0rwJJ4ldsuMELpeu.dbIISTBLakE("Wg");
                graphics.DrawString((string) this.RbCIrHiEtx.Items[ .Index], this.RbCIrHiEtx.Font, SystemBrushes.WindowText, (float) ( .Bounds.X + 70),  .Bounds.Y + (( .Bounds.Height - ef.Height) / 2f));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool pR2IoNvXan(float  , float  ) => 
            Math.Abs((float) (  -  )) < 2f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool qLmItMu51d() => 
            this.yVbgoBg5YZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QrKIVqxH7x()
        {
            this.EZkIGFnFi3 = new GroupBox();
            this.eQdI0Djp5J = new ComboBox();
            this.faTgIesKNR = new CheckBox();
            this.I9rI3h9OSS = new CheckBox();
            this.xouIWfPnrL = new Button();
            this.C2MIel0AxF = new GroupBox();
            this.CVXIbRn7rZ = new Label();
            this.r9GIwdPiQg = new TextBox();
            this.cSCIhnAbVx = new RadioButton();
            this.QxVIF2pcIP = new RadioButton();
            this.jETIDQnp04 = new RadioButton();
            this.APiIqcMg4C = new GroupBox();
            this.w46ggF0MrO = new Panel();
            this.vLlIKEpE7A = new CheckBox();
            this.OpPIaXisF0 = new NumericUpDown();
            this.rgAImtCFej = new Label();
            this.QhjIP5QDQl = new GroupBox();
            this.GJgIcAinkp = new Label();
            this.JDjIHQs9v2 = new Label();
            this.T5eIJwuNta = new ComboBox();
            this.iWrIxIwNUN = new ComboBox();
            this.MvAIfws4aU = new ComboBox();
            this.xeEIQG7ivm = new Label();
            this.aEsIdyqsm8 = new ComboBox();
            this.rpiI6mCgvQ = new Label();
            this.J8IIBsE2Oh = new GroupBox();
            this.RbCIrHiEtx = new ComboBox();
            this.l8XIzEENZf = new Label();
            this.KoVIyjdo2X = new Label();
            this.KNqgZIUjBQ = new ComboBox();
            this.PyZIua1mYt = new ComboBox();
            this.QA0g25T3pj = new Button();
            this.EZkIGFnFi3.SuspendLayout();
            this.C2MIel0AxF.SuspendLayout();
            this.APiIqcMg4C.SuspendLayout();
            this.OpPIaXisF0.BeginInit();
            this.QhjIP5QDQl.SuspendLayout();
            this.J8IIBsE2Oh.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x178, 0x164);
            base.btnCancel.Location = new Point(0x1c8, 0x164);
            base.btnCancel.TabIndex = 1;
            this.EZkIGFnFi3.Controls.Add(this.eQdI0Djp5J);
            this.EZkIGFnFi3.Controls.Add(this.faTgIesKNR);
            this.EZkIGFnFi3.Controls.Add(this.I9rI3h9OSS);
            this.EZkIGFnFi3.Controls.Add(this.xouIWfPnrL);
            this.EZkIGFnFi3.Location = new Point(8, 4);
            this.EZkIGFnFi3.Name = "gbPrinter";
            this.EZkIGFnFi3.Size = new Size(0x20c, 0x4c);
            this.EZkIGFnFi3.TabIndex = 1;
            this.EZkIGFnFi3.TabStop = false;
            this.EZkIGFnFi3.Text = "Printer";
            this.eQdI0Djp5J.DrawMode = DrawMode.OwnerDrawFixed;
            this.eQdI0Djp5J.DropDownStyle = ComboBoxStyle.DropDownList;
            this.eQdI0Djp5J.FormattingEnabled = true;
            this.eQdI0Djp5J.Location = new Point(12, 20);
            this.eQdI0Djp5J.Name = "cbxPrinter";
            this.eQdI0Djp5J.Size = new Size(340, 0x15);
            this.eQdI0Djp5J.TabIndex = 2;
            this.eQdI0Djp5J.DrawItem += new DrawItemEventHandler(this.SXSIl5xPkS);
            this.eQdI0Djp5J.SelectedIndexChanged += new EventHandler(this.OMQIMkNqr4);
            this.faTgIesKNR.AutoSize = true;
            this.faTgIesKNR.Location = new Point(12, 0x30);
            this.faTgIesKNR.Name = "cbSavePrinter";
            this.faTgIesKNR.Size = new Size(0xb9, 0x11);
            this.faTgIesKNR.TabIndex = 1;
            this.faTgIesKNR.Text = "Save this printer in the report file";
            this.faTgIesKNR.UseVisualStyleBackColor = true;
            this.I9rI3h9OSS.AutoSize = true;
            this.I9rI3h9OSS.Location = new Point(0x18c, 0x31);
            this.I9rI3h9OSS.Name = "cbPrintToFile";
            this.I9rI3h9OSS.Size = new Size(0x4e, 0x11);
            this.I9rI3h9OSS.TabIndex = 1;
            this.I9rI3h9OSS.Text = "Print to file";
            this.I9rI3h9OSS.UseVisualStyleBackColor = true;
            this.xouIWfPnrL.Location = new Point(0x18c, 20);
            this.xouIWfPnrL.Name = "btnSettings";
            this.xouIWfPnrL.Size = new Size(0x74, 0x17);
            this.xouIWfPnrL.TabIndex = 0;
            this.xouIWfPnrL.Text = "Settings...";
            this.xouIWfPnrL.UseVisualStyleBackColor = true;
            this.xouIWfPnrL.Click += new EventHandler(this.DILI8qwVUr);
            this.C2MIel0AxF.Controls.Add(this.CVXIbRn7rZ);
            this.C2MIel0AxF.Controls.Add(this.r9GIwdPiQg);
            this.C2MIel0AxF.Controls.Add(this.cSCIhnAbVx);
            this.C2MIel0AxF.Controls.Add(this.QxVIF2pcIP);
            this.C2MIel0AxF.Controls.Add(this.jETIDQnp04);
            this.C2MIel0AxF.Location = new Point(8, 0x54);
            this.C2MIel0AxF.Name = "gbPageRange";
            this.C2MIel0AxF.Size = new Size(0x108, 0x80);
            this.C2MIel0AxF.TabIndex = 2;
            this.C2MIel0AxF.TabStop = false;
            this.C2MIel0AxF.Text = "Page range";
            this.CVXIbRn7rZ.Location = new Point(12, 0x58);
            this.CVXIbRn7rZ.Name = "lblHint";
            this.CVXIbRn7rZ.Size = new Size(240, 0x1c);
            this.CVXIbRn7rZ.TabIndex = 4;
            this.CVXIbRn7rZ.Text = "Enter page numbers and/or page ranges, separated by commas. For example, 1,3,5-12";
            this.r9GIwdPiQg.Location = new Point(0x6c, 60);
            this.r9GIwdPiQg.Name = "tbNumbers";
            this.r9GIwdPiQg.Size = new Size(0x91, 20);
            this.r9GIwdPiQg.TabIndex = 3;
            this.r9GIwdPiQg.KeyPress += new KeyPressEventHandler(this.WQHISSKfPd);
            this.cSCIhnAbVx.AutoSize = true;
            this.cSCIhnAbVx.Location = new Point(12, 60);
            this.cSCIhnAbVx.Name = "rbNumbers";
            this.cSCIhnAbVx.Size = new Size(0x47, 0x11);
            this.cSCIhnAbVx.TabIndex = 2;
            this.cSCIhnAbVx.TabStop = true;
            this.cSCIhnAbVx.Text = "Numbers:";
            this.cSCIhnAbVx.UseVisualStyleBackColor = true;
            this.QxVIF2pcIP.AutoSize = true;
            this.QxVIF2pcIP.Enabled = false;
            this.QxVIF2pcIP.Location = new Point(12, 40);
            this.QxVIF2pcIP.Name = "rbCurrent";
            this.QxVIF2pcIP.Size = new Size(0x3e, 0x11);
            this.QxVIF2pcIP.TabIndex = 1;
            this.QxVIF2pcIP.TabStop = true;
            this.QxVIF2pcIP.Text = "Current";
            this.QxVIF2pcIP.UseVisualStyleBackColor = true;
            this.QxVIF2pcIP.CheckedChanged += new EventHandler(this.j87I7PCHf4);
            this.jETIDQnp04.AutoSize = true;
            this.jETIDQnp04.Location = new Point(12, 20);
            this.jETIDQnp04.Name = "rbAll";
            this.jETIDQnp04.Size = new Size(0x24, 0x11);
            this.jETIDQnp04.TabIndex = 0;
            this.jETIDQnp04.TabStop = true;
            this.jETIDQnp04.Text = "All";
            this.jETIDQnp04.UseVisualStyleBackColor = true;
            this.jETIDQnp04.CheckedChanged += new EventHandler(this.j87I7PCHf4);
            this.APiIqcMg4C.Controls.Add(this.w46ggF0MrO);
            this.APiIqcMg4C.Controls.Add(this.vLlIKEpE7A);
            this.APiIqcMg4C.Controls.Add(this.OpPIaXisF0);
            this.APiIqcMg4C.Controls.Add(this.rgAImtCFej);
            this.APiIqcMg4C.Location = new Point(280, 0x54);
            this.APiIqcMg4C.Name = "gbCopies";
            this.APiIqcMg4C.Size = new Size(0xfc, 0x80);
            this.APiIqcMg4C.TabIndex = 3;
            this.APiIqcMg4C.TabStop = false;
            this.APiIqcMg4C.Text = "Copies";
            this.w46ggF0MrO.Location = new Point(0x10, 0x34);
            this.w46ggF0MrO.Name = "pnCollate";
            this.w46ggF0MrO.Size = new Size(0x5c, 60);
            this.w46ggF0MrO.TabIndex = 3;
            this.w46ggF0MrO.Paint += new PaintEventHandler(this.klcI52L8Ex);
            this.vLlIKEpE7A.Location = new Point(0x7c, 0x30);
            this.vLlIKEpE7A.Name = "cbCollate";
            this.vLlIKEpE7A.Size = new Size(100, 40);
            this.vLlIKEpE7A.TabIndex = 2;
            this.vLlIKEpE7A.Text = "Collate";
            this.vLlIKEpE7A.UseVisualStyleBackColor = true;
            this.vLlIKEpE7A.CheckedChanged += new EventHandler(this.f5WInrBeuM);
            this.OpPIaXisF0.Location = new Point(0x7c, 20);
            this.OpPIaXisF0.Maximum = new decimal(new int[] { 0xf4240 });
            this.OpPIaXisF0.Minimum = new decimal(new int[] { 1 });
            this.OpPIaXisF0.Name = "udCount";
            this.OpPIaXisF0.Size = new Size(0x74, 20);
            this.OpPIaXisF0.TabIndex = 1;
            this.OpPIaXisF0.Value = new decimal(new int[] { 1 });
            this.rgAImtCFej.AutoSize = true;
            this.rgAImtCFej.Location = new Point(12, 0x18);
            this.rgAImtCFej.Name = "lblCount";
            this.rgAImtCFej.Size = new Size(40, 13);
            this.rgAImtCFej.TabIndex = 0;
            this.rgAImtCFej.Text = "Count:";
            this.QhjIP5QDQl.Controls.Add(this.GJgIcAinkp);
            this.QhjIP5QDQl.Controls.Add(this.JDjIHQs9v2);
            this.QhjIP5QDQl.Controls.Add(this.T5eIJwuNta);
            this.QhjIP5QDQl.Controls.Add(this.iWrIxIwNUN);
            this.QhjIP5QDQl.Controls.Add(this.MvAIfws4aU);
            this.QhjIP5QDQl.Controls.Add(this.xeEIQG7ivm);
            this.QhjIP5QDQl.Controls.Add(this.aEsIdyqsm8);
            this.QhjIP5QDQl.Controls.Add(this.rpiI6mCgvQ);
            this.QhjIP5QDQl.Location = new Point(8, 0xd8);
            this.QhjIP5QDQl.Name = "gbOther";
            this.QhjIP5QDQl.Size = new Size(0x108, 0x7c);
            this.QhjIP5QDQl.TabIndex = 4;
            this.QhjIP5QDQl.TabStop = false;
            this.QhjIP5QDQl.Text = "Other";
            this.GJgIcAinkp.AutoSize = true;
            this.GJgIcAinkp.Location = new Point(12, 0x60);
            this.GJgIcAinkp.Name = "lblSource";
            this.GJgIcAinkp.Size = new Size(40, 13);
            this.GJgIcAinkp.TabIndex = 5;
            this.GJgIcAinkp.Text = "Source";
            this.JDjIHQs9v2.AutoSize = true;
            this.JDjIHQs9v2.Location = new Point(12, 0x48);
            this.JDjIHQs9v2.Name = "lblDuplex";
            this.JDjIHQs9v2.Size = new Size(40, 13);
            this.JDjIHQs9v2.TabIndex = 5;
            this.JDjIHQs9v2.Text = "Duplex";
            this.T5eIJwuNta.DropDownStyle = ComboBoxStyle.DropDownList;
            this.T5eIJwuNta.FormattingEnabled = true;
            this.T5eIJwuNta.Location = new Point(0x6c, 0x5c);
            this.T5eIJwuNta.Name = "cbxSource";
            this.T5eIJwuNta.Size = new Size(0x91, 0x15);
            this.T5eIJwuNta.TabIndex = 4;
            this.iWrIxIwNUN.DropDownStyle = ComboBoxStyle.DropDownList;
            this.iWrIxIwNUN.FormattingEnabled = true;
            this.iWrIxIwNUN.Location = new Point(0x6c, 0x44);
            this.iWrIxIwNUN.Name = "cbxDuplex";
            this.iWrIxIwNUN.Size = new Size(0x91, 0x15);
            this.iWrIxIwNUN.TabIndex = 4;
            this.MvAIfws4aU.DropDownStyle = ComboBoxStyle.DropDownList;
            this.MvAIfws4aU.FormattingEnabled = true;
            this.MvAIfws4aU.Location = new Point(0x6c, 0x2c);
            this.MvAIfws4aU.Name = "cbxOrder";
            this.MvAIfws4aU.Size = new Size(0x91, 0x15);
            this.MvAIfws4aU.TabIndex = 3;
            this.xeEIQG7ivm.AutoSize = true;
            this.xeEIQG7ivm.Location = new Point(12, 0x30);
            this.xeEIQG7ivm.Name = "lblOrder";
            this.xeEIQG7ivm.Size = new Size(0x23, 13);
            this.xeEIQG7ivm.TabIndex = 2;
            this.xeEIQG7ivm.Text = "Order";
            this.aEsIdyqsm8.DropDownStyle = ComboBoxStyle.DropDownList;
            this.aEsIdyqsm8.FormattingEnabled = true;
            this.aEsIdyqsm8.Location = new Point(0x6c, 20);
            this.aEsIdyqsm8.Name = "cbxOddEven";
            this.aEsIdyqsm8.Size = new Size(0x91, 0x15);
            this.aEsIdyqsm8.TabIndex = 1;
            this.rpiI6mCgvQ.AutoSize = true;
            this.rpiI6mCgvQ.Location = new Point(12, 0x18);
            this.rpiI6mCgvQ.Name = "lblOddEven";
            this.rpiI6mCgvQ.Size = new Size(0x1d, 13);
            this.rpiI6mCgvQ.TabIndex = 0;
            this.rpiI6mCgvQ.Text = "Print";
            this.J8IIBsE2Oh.Controls.Add(this.RbCIrHiEtx);
            this.J8IIBsE2Oh.Controls.Add(this.l8XIzEENZf);
            this.J8IIBsE2Oh.Controls.Add(this.KoVIyjdo2X);
            this.J8IIBsE2Oh.Controls.Add(this.KNqgZIUjBQ);
            this.J8IIBsE2Oh.Controls.Add(this.PyZIua1mYt);
            this.J8IIBsE2Oh.Location = new Point(280, 0xd8);
            this.J8IIBsE2Oh.Name = "gbPrintMode";
            this.J8IIBsE2Oh.Size = new Size(0xfc, 0x7c);
            this.J8IIBsE2Oh.TabIndex = 5;
            this.J8IIBsE2Oh.TabStop = false;
            this.J8IIBsE2Oh.Text = "Print mode";
            this.RbCIrHiEtx.DrawMode = DrawMode.OwnerDrawFixed;
            this.RbCIrHiEtx.DropDownStyle = ComboBoxStyle.DropDownList;
            this.RbCIrHiEtx.FormattingEnabled = true;
            this.RbCIrHiEtx.ItemHeight = 0x27;
            this.RbCIrHiEtx.Location = new Point(12, 20);
            this.RbCIrHiEtx.Name = "cbxPrintMode";
            this.RbCIrHiEtx.Size = new Size(0xe4, 0x2d);
            this.RbCIrHiEtx.TabIndex = 2;
            this.RbCIrHiEtx.DrawItem += new DrawItemEventHandler(this.pLmIXj9uLK);
            this.RbCIrHiEtx.SelectedIndexChanged += new EventHandler(this.YSJIiGdUpR);
            this.l8XIzEENZf.AutoSize = true;
            this.l8XIzEENZf.Location = new Point(12, 0x60);
            this.l8XIzEENZf.Name = "lblPagesOnSheet";
            this.l8XIzEENZf.Size = new Size(0x51, 13);
            this.l8XIzEENZf.TabIndex = 1;
            this.l8XIzEENZf.Text = "Pages on sheet";
            this.KoVIyjdo2X.AutoSize = true;
            this.KoVIyjdo2X.Location = new Point(12, 0x48);
            this.KoVIyjdo2X.Name = "lblPrintOnSheet";
            this.KoVIyjdo2X.Size = new Size(0x4a, 13);
            this.KoVIyjdo2X.TabIndex = 1;
            this.KoVIyjdo2X.Text = "Print on sheet";
            this.KNqgZIUjBQ.DropDownStyle = ComboBoxStyle.DropDownList;
            this.KNqgZIUjBQ.FormattingEnabled = true;
            this.KNqgZIUjBQ.Location = new Point(0x7c, 0x5c);
            this.KNqgZIUjBQ.Name = "cbxPagesOnSheet";
            this.KNqgZIUjBQ.Size = new Size(0x74, 0x15);
            this.KNqgZIUjBQ.TabIndex = 0;
            this.PyZIua1mYt.DropDownStyle = ComboBoxStyle.DropDownList;
            this.PyZIua1mYt.FormattingEnabled = true;
            this.PyZIua1mYt.Location = new Point(0x7c, 0x44);
            this.PyZIua1mYt.Name = "cbxPrintOnSheet";
            this.PyZIua1mYt.Size = new Size(0x74, 0x15);
            this.PyZIua1mYt.TabIndex = 0;
            this.QA0g25T3pj.Location = new Point(8, 0x164);
            this.QA0g25T3pj.Name = "btnMoreOptions";
            this.QA0g25T3pj.Size = new Size(0x65, 0x17);
            this.QA0g25T3pj.TabIndex = 1;
            this.QA0g25T3pj.Text = "More options";
            this.QA0g25T3pj.UseVisualStyleBackColor = true;
            this.QA0g25T3pj.Click += new EventHandler(this.ySlIkTl7ed);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x21d, 0x188);
            base.Controls.Add(this.J8IIBsE2Oh);
            base.Controls.Add(this.QhjIP5QDQl);
            base.Controls.Add(this.QA0g25T3pj);
            base.Controls.Add(this.EZkIGFnFi3);
            base.Controls.Add(this.C2MIel0AxF);
            base.Controls.Add(this.APiIqcMg4C);
            base.Name = "PrinterSetupForm";
            this.Text = "Print";
            base.Shown += new EventHandler(this.m0sIOfDvFH);
            base.FormClosed += new FormClosedEventHandler(this.IH7I4FGdtB);
            base.FormClosing += new FormClosingEventHandler(this.en7I1EQbNn);
            base.Controls.SetChildIndex(this.APiIqcMg4C, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.C2MIel0AxF, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.EZkIGFnFi3, 0);
            base.Controls.SetChildIndex(this.QA0g25T3pj, 0);
            base.Controls.SetChildIndex(this.QhjIP5QDQl, 0);
            base.Controls.SetChildIndex(this.J8IIBsE2Oh, 0);
            this.EZkIGFnFi3.ResumeLayout(false);
            this.EZkIGFnFi3.PerformLayout();
            this.C2MIel0AxF.ResumeLayout(false);
            this.C2MIel0AxF.PerformLayout();
            this.APiIqcMg4C.ResumeLayout(false);
            this.APiIqcMg4C.PerformLayout();
            this.OpPIaXisF0.EndInit();
            this.QhjIP5QDQl.ResumeLayout(false);
            this.QhjIP5QDQl.PerformLayout();
            this.J8IIBsE2Oh.ResumeLayout(false);
            this.J8IIBsE2Oh.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RDxIA2vc8j()
        {
            PrintSettings printSettings = this.Report.PrintSettings;
            printSettings.Printer = (string) this.eQdI0Djp5J.SelectedItem;
            if (this.faTgIesKNR.Visible)
            {
                printSettings.SavePrinterWithReport = this.faTgIesKNR.Checked;
            }
            printSettings.PrintToFile = this.I9rI3h9OSS.Checked && Config.PreviewSettings.AllowPrintToFile;
            if (this.qLmItMu51d() && printSettings.PrintToFile)
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = Res.Get("FileFilters,PrnFile");
                    dialog.DefaultExt = "prn";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        printSettings.PrintToFileName = dialog.FileName;
                    }
                    else
                    {
                        base.DialogResult = DialogResult.Cancel;
                    }
                }
            }
            printSettings.PageRange = !this.jETIDQnp04.Checked ? (!this.QxVIF2pcIP.Checked ? PageRange.PageNumbers : PageRange.Current) : PageRange.All;
            printSettings.PageNumbers = this.r9GIwdPiQg.Text;
            printSettings.Copies = (int) this.OpPIaXisF0.Value;
            printSettings.Collate = this.vLlIKEpE7A.Checked;
            printSettings.PrintPages = (PrintPages) this.aEsIdyqsm8.SelectedIndex;
            printSettings.Reverse = this.MvAIfws4aU.SelectedIndex == 1;
            printSettings.Duplex = (this.iWrIxIwNUN.SelectedIndex == 0) ? Duplex.Default : ((Duplex) this.iWrIxIwNUN.SelectedIndex);
            if (this.T5eIJwuNta.SelectedIndex != -1)
            {
                printSettings.PaperSource = this.kPDgYUNtsU.PaperSources[this.T5eIJwuNta.SelectedIndex].RawKind;
            }
            printSettings.PrintMode = (PrintMode) this.RbCIrHiEtx.SelectedIndex;
            if (printSettings.PrintMode == PrintMode.Default)
            {
                printSettings.PrintOnSheetWidth = 210f;
                printSettings.PrintOnSheetHeight = 297f;
                printSettings.PrintOnSheetRawPaperSize = 0;
                printSettings.PagesOnSheet = PagesOnSheet.One;
            }
            else
            {
                PaperSize size = this.kPDgYUNtsU.PaperSizes[this.PyZIua1mYt.SelectedIndex];
                printSettings.PrintOnSheetWidth = (((float) size.Width) / 100f) * 25.4f;
                printSettings.PrintOnSheetHeight = (((float) size.Height) / 100f) * 25.4f;
                printSettings.PrintOnSheetRawPaperSize = size.RawKind;
                printSettings.PagesOnSheet = (printSettings.PrintMode == PrintMode.Scale) ? ((PagesOnSheet) this.KNqgZIUjBQ.SelectedIndex) : PagesOnSheet.One;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SXSIl5xPkS(object  , DrawItemEventArgs  )
        {
            if ( .Index >= 0)
            {
                 .DrawBackground();
                Graphics dc =  .Graphics;
                dc.DrawImage(Res.GetImage(0x58),  .Bounds.X + 4,  .Bounds.Y);
                TextRenderer.DrawText(dc, (string) this.eQdI0Djp5J.Items[ .Index],  .Font, new Point( .Bounds.X + 30,  .Bounds.Y),  .ForeColor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void unKINcaSxm(bool  )
        {
            this.dhvgphYtiG =  ;
            if ( )
            {
                this.QhjIP5QDQl.Visible = false;
                this.J8IIBsE2Oh.Visible = false;
                this.QA0g25T3pj.Text = Res.Get("Buttons,MoreOptions");
                base.btnOk.Top = this.C2MIel0AxF.Bottom + 15;
                base.btnCancel.Top = base.btnOk.Top;
                this.QA0g25T3pj.Top = base.btnOk.Top;
            }
            else
            {
                this.QhjIP5QDQl.Visible = true;
                this.J8IIBsE2Oh.Visible = true;
                this.QA0g25T3pj.Text = Res.Get("Buttons,LessOptions");
                base.btnOk.Top = this.QhjIP5QDQl.Bottom + 15;
                base.btnCancel.Top = base.btnOk.Top;
                this.QA0g25T3pj.Top = base.btnOk.Top;
            }
            base.ClientSize = new Size(base.ClientSize.Width, base.btnOk.Bottom + 10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WQHISSKfPd(object  , KeyPressEventArgs  )
        {
            this.cSCIhnAbVx.Checked = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YSJIiGdUpR(object  , EventArgs  )
        {
            bool flag = this.RbCIrHiEtx.SelectedIndex != 0;
            bool flag2 = this.RbCIrHiEtx.SelectedIndex == 2;
            this.KoVIyjdo2X.Enabled = flag;
            this.PyZIua1mYt.Enabled = flag;
            this.l8XIzEENZf.Enabled = flag2;
            this.KNqgZIUjBQ.Enabled = flag2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ySlIkTl7ed(object  , EventArgs  )
        {
            this.unKINcaSxm(!this.oxbIv7CUZS());
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.T3rgVtXU8y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.T3rgVtXU8y = value;
                this.cAgIYNIuRV();
            }
        }
    }
}

