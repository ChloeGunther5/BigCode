namespace W8ghEbFIOQHnqMeZ2fa
{
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using PVTuSjPY8hRbBB7Blxb;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class CHxyQEFKZ498KFRlOBQ : BaseDialogForm
    {
        private IContainer nS0I51Af0fY;
        private GroupBox LJmI5OW9hWD;
        private TextBox DtCI5vapWLN;
        private TextBox hVyI5N1bOJ2;
        private Label CSHI5LPYIbj;
        private Label TtTI5TrS2NM;
        private ComboBox lbTI5spQZ51;
        private GroupBox kfrI5teXxqw;
        private Panel nE8I5RjyaRn;
        private RadioButton yZHI5CCUhkA;
        private RadioButton TykI5j9vpYg;
        private GroupBox oPiI5EDyqnd;
        private TextBox hgRI5U7eieX;
        private Label nRjI59aoAIt;
        private TextBox LmPI5G8L5a9;
        private Label G5VI53lbEJD;
        private TextBox DaZI5WkNA5r;
        private Label RLiI5eyRVtN;
        private TextBox wIcI5b8Fqt4;
        private Label X6SI5wL9NaP;
        private CheckBox YYhI5hCEDHl;
        private PrinterSettings XwtI5FixTQ5;
        private ReportPage KVfI5DAbAnD;
        private bool KcEI5qXCgu5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CHxyQEFKZ498KFRlOBQ()
        {
            this.nlaI5g8tYKm();
            this.Localize();
            this.XwtI5FixTQ5 = new PrinterSettings();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BJhI5l9LKDG(object  , EventArgs  )
        {
            if (!this.KcEI5qXCgu5)
            {
                foreach (PaperSize size in this.XwtI5FixTQ5.PaperSizes)
                {
                    if (size.PaperName == ((string) this.lbTI5spQZ51.SelectedItem))
                    {
                        float num = (((float) size.Width) / 100f) * 25.4f;
                        float num2 = (((float) size.Height) / 100f) * 25.4f;
                        if (size.Kind == PaperKind.A4)
                        {
                            num = 210f;
                            num2 = 297f;
                        }
                        if (this.yZHI5CCUhkA.Checked)
                        {
                            this.pv7I5pDhagG(ref num, ref num2);
                        }
                        this.KcEI5qXCgu5 = true;
                        this.hVyI5N1bOJ2.Text = Converter.ToString(num, typeof(OuLRV9PODtloBJEc3Kr));
                        this.DtCI5vapWLN.Text = Converter.ToString(num2, typeof(OuLRV9PODtloBJEc3Kr));
                        this.KcEI5qXCgu5 = false;
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DelI5nD5HhM(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.DplI5Aw5FOg();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.nS0I51Af0fY != null))
            {
                this.nS0I51Af0fY.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DplI5Aw5FOg()
        {
            this.Page.Landscape = this.yZHI5CCUhkA.Checked;
            this.Page.PaperWidth = (float) Converter.FromString(this.hVyI5N1bOJ2.Text, typeof(OuLRV9PODtloBJEc3Kr));
            this.Page.PaperHeight = (float) Converter.FromString(this.DtCI5vapWLN.Text, typeof(OuLRV9PODtloBJEc3Kr));
            this.Page.LeftMargin = (float) Converter.FromString(this.wIcI5b8Fqt4.Text, typeof(OuLRV9PODtloBJEc3Kr));
            this.Page.RightMargin = (float) Converter.FromString(this.LmPI5G8L5a9.Text, typeof(OuLRV9PODtloBJEc3Kr));
            this.Page.TopMargin = (float) Converter.FromString(this.DaZI5WkNA5r.Text, typeof(OuLRV9PODtloBJEc3Kr));
            this.Page.BottomMargin = (float) Converter.FromString(this.hgRI5U7eieX.Text, typeof(OuLRV9PODtloBJEc3Kr));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,PageSetup");
            this.Text = res.Get("");
            this.LJmI5OW9hWD.Text = res.Get("Paper");
            this.TtTI5TrS2NM.Text = res.Get("Width");
            this.CSHI5LPYIbj.Text = res.Get("Height");
            this.kfrI5teXxqw.Text = res.Get("Orientation");
            this.TykI5j9vpYg.Text = res.Get("Portrait");
            this.yZHI5CCUhkA.Text = res.Get("Landscape");
            this.oPiI5EDyqnd.Text = res.Get("Margins");
            this.X6SI5wL9NaP.Text = res.Get("Left");
            this.G5VI53lbEJD.Text = res.Get("Right");
            this.RLiI5eyRVtN.Text = res.Get("Top");
            this.nRjI59aoAIt.Text = res.Get("Bottom");
            this.YYhI5hCEDHl.Text = Res.Get("Forms,PreviewPageSetup,Apply");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nlaI5g8tYKm()
        {
            this.LJmI5OW9hWD = new GroupBox();
            this.DtCI5vapWLN = new TextBox();
            this.hVyI5N1bOJ2 = new TextBox();
            this.CSHI5LPYIbj = new Label();
            this.TtTI5TrS2NM = new Label();
            this.lbTI5spQZ51 = new ComboBox();
            this.kfrI5teXxqw = new GroupBox();
            this.nE8I5RjyaRn = new Panel();
            this.yZHI5CCUhkA = new RadioButton();
            this.TykI5j9vpYg = new RadioButton();
            this.oPiI5EDyqnd = new GroupBox();
            this.hgRI5U7eieX = new TextBox();
            this.nRjI59aoAIt = new Label();
            this.LmPI5G8L5a9 = new TextBox();
            this.G5VI53lbEJD = new Label();
            this.DaZI5WkNA5r = new TextBox();
            this.RLiI5eyRVtN = new Label();
            this.wIcI5b8Fqt4 = new TextBox();
            this.X6SI5wL9NaP = new Label();
            this.YYhI5hCEDHl = new CheckBox();
            this.LJmI5OW9hWD.SuspendLayout();
            this.kfrI5teXxqw.SuspendLayout();
            this.oPiI5EDyqnd.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x9c, 300);
            base.btnCancel.Location = new Point(0xec, 300);
            this.LJmI5OW9hWD.Controls.Add(this.DtCI5vapWLN);
            this.LJmI5OW9hWD.Controls.Add(this.hVyI5N1bOJ2);
            this.LJmI5OW9hWD.Controls.Add(this.CSHI5LPYIbj);
            this.LJmI5OW9hWD.Controls.Add(this.TtTI5TrS2NM);
            this.LJmI5OW9hWD.Controls.Add(this.lbTI5spQZ51);
            this.LJmI5OW9hWD.Location = new Point(8, 4);
            this.LJmI5OW9hWD.Name = "gbPaper";
            this.LJmI5OW9hWD.Size = new Size(0x130, 0x68);
            this.LJmI5OW9hWD.TabIndex = 7;
            this.LJmI5OW9hWD.TabStop = false;
            this.LJmI5OW9hWD.Text = "Paper";
            this.DtCI5vapWLN.Location = new Point(80, 0x48);
            this.DtCI5vapWLN.Name = "tbHeight";
            this.DtCI5vapWLN.Size = new Size(60, 20);
            this.DtCI5vapWLN.TabIndex = 4;
            this.DtCI5vapWLN.TextChanged += new EventHandler(this.RJ8I5kE4Miu);
            this.hVyI5N1bOJ2.Location = new Point(80, 0x30);
            this.hVyI5N1bOJ2.Name = "tbWidth";
            this.hVyI5N1bOJ2.Size = new Size(60, 20);
            this.hVyI5N1bOJ2.TabIndex = 3;
            this.hVyI5N1bOJ2.TextChanged += new EventHandler(this.RJ8I5kE4Miu);
            this.CSHI5LPYIbj.AutoSize = true;
            this.CSHI5LPYIbj.Location = new Point(8, 0x4c);
            this.CSHI5LPYIbj.Name = "lblHeight";
            this.CSHI5LPYIbj.Size = new Size(0x26, 13);
            this.CSHI5LPYIbj.TabIndex = 2;
            this.CSHI5LPYIbj.Text = "Height";
            this.TtTI5TrS2NM.AutoSize = true;
            this.TtTI5TrS2NM.Location = new Point(8, 0x34);
            this.TtTI5TrS2NM.Name = "lblWidth";
            this.TtTI5TrS2NM.Size = new Size(0x23, 13);
            this.TtTI5TrS2NM.TabIndex = 1;
            this.TtTI5TrS2NM.Text = "Width";
            this.lbTI5spQZ51.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lbTI5spQZ51.FormattingEnabled = true;
            this.lbTI5spQZ51.Location = new Point(12, 20);
            this.lbTI5spQZ51.Name = "cbxPaper";
            this.lbTI5spQZ51.Size = new Size(280, 0x15);
            this.lbTI5spQZ51.TabIndex = 0;
            this.lbTI5spQZ51.SelectedIndexChanged += new EventHandler(this.BJhI5l9LKDG);
            this.kfrI5teXxqw.Controls.Add(this.nE8I5RjyaRn);
            this.kfrI5teXxqw.Controls.Add(this.yZHI5CCUhkA);
            this.kfrI5teXxqw.Controls.Add(this.TykI5j9vpYg);
            this.kfrI5teXxqw.Location = new Point(8, 0x70);
            this.kfrI5teXxqw.Name = "gbOrientation";
            this.kfrI5teXxqw.Size = new Size(0x130, 0x48);
            this.kfrI5teXxqw.TabIndex = 8;
            this.kfrI5teXxqw.TabStop = false;
            this.kfrI5teXxqw.Text = "Orientation";
            this.nE8I5RjyaRn.Location = new Point(0xe8, 0x10);
            this.nE8I5RjyaRn.Name = "pnOrientation";
            this.nE8I5RjyaRn.Size = new Size(0x30, 0x30);
            this.nE8I5RjyaRn.TabIndex = 1;
            this.nE8I5RjyaRn.Paint += new PaintEventHandler(this.vTpI55dtPOC);
            this.yZHI5CCUhkA.AutoSize = true;
            this.yZHI5CCUhkA.Location = new Point(12, 0x2c);
            this.yZHI5CCUhkA.Name = "rbLandscape";
            this.yZHI5CCUhkA.Size = new Size(0x4c, 0x11);
            this.yZHI5CCUhkA.TabIndex = 0;
            this.yZHI5CCUhkA.TabStop = true;
            this.yZHI5CCUhkA.Text = "Landscape";
            this.yZHI5CCUhkA.UseVisualStyleBackColor = true;
            this.yZHI5CCUhkA.CheckedChanged += new EventHandler(this.oIjI582NYvy);
            this.TykI5j9vpYg.AutoSize = true;
            this.TykI5j9vpYg.Location = new Point(12, 20);
            this.TykI5j9vpYg.Name = "rbPortrait";
            this.TykI5j9vpYg.Size = new Size(0x3d, 0x11);
            this.TykI5j9vpYg.TabIndex = 0;
            this.TykI5j9vpYg.TabStop = true;
            this.TykI5j9vpYg.Text = "Portrait";
            this.TykI5j9vpYg.UseVisualStyleBackColor = true;
            this.TykI5j9vpYg.CheckedChanged += new EventHandler(this.oIjI582NYvy);
            this.oPiI5EDyqnd.Controls.Add(this.hgRI5U7eieX);
            this.oPiI5EDyqnd.Controls.Add(this.nRjI59aoAIt);
            this.oPiI5EDyqnd.Controls.Add(this.LmPI5G8L5a9);
            this.oPiI5EDyqnd.Controls.Add(this.G5VI53lbEJD);
            this.oPiI5EDyqnd.Controls.Add(this.DaZI5WkNA5r);
            this.oPiI5EDyqnd.Controls.Add(this.RLiI5eyRVtN);
            this.oPiI5EDyqnd.Controls.Add(this.wIcI5b8Fqt4);
            this.oPiI5EDyqnd.Controls.Add(this.X6SI5wL9NaP);
            this.oPiI5EDyqnd.Location = new Point(8, 0xbc);
            this.oPiI5EDyqnd.Name = "gbMargins";
            this.oPiI5EDyqnd.Size = new Size(0x130, 0x4c);
            this.oPiI5EDyqnd.TabIndex = 9;
            this.oPiI5EDyqnd.TabStop = false;
            this.oPiI5EDyqnd.Text = "Margins";
            this.hgRI5U7eieX.Location = new Point(0xe8, 0x2c);
            this.hgRI5U7eieX.Name = "tbBottom";
            this.hgRI5U7eieX.Size = new Size(60, 20);
            this.hgRI5U7eieX.TabIndex = 7;
            this.nRjI59aoAIt.AutoSize = true;
            this.nRjI59aoAIt.Location = new Point(160, 0x30);
            this.nRjI59aoAIt.Name = "lblBottom";
            this.nRjI59aoAIt.Size = new Size(0x29, 13);
            this.nRjI59aoAIt.TabIndex = 6;
            this.nRjI59aoAIt.Text = "Bottom";
            this.LmPI5G8L5a9.Location = new Point(0xe8, 20);
            this.LmPI5G8L5a9.Name = "tbRight";
            this.LmPI5G8L5a9.Size = new Size(60, 20);
            this.LmPI5G8L5a9.TabIndex = 5;
            this.G5VI53lbEJD.AutoSize = true;
            this.G5VI53lbEJD.Location = new Point(160, 0x18);
            this.G5VI53lbEJD.Name = "lblRight";
            this.G5VI53lbEJD.Size = new Size(0x20, 13);
            this.G5VI53lbEJD.TabIndex = 4;
            this.G5VI53lbEJD.Text = "Right";
            this.DaZI5WkNA5r.Location = new Point(80, 0x2c);
            this.DaZI5WkNA5r.Name = "tbTop";
            this.DaZI5WkNA5r.Size = new Size(60, 20);
            this.DaZI5WkNA5r.TabIndex = 3;
            this.RLiI5eyRVtN.AutoSize = true;
            this.RLiI5eyRVtN.Location = new Point(8, 0x30);
            this.RLiI5eyRVtN.Name = "lblTop";
            this.RLiI5eyRVtN.Size = new Size(0x19, 13);
            this.RLiI5eyRVtN.TabIndex = 2;
            this.RLiI5eyRVtN.Text = "Top";
            this.wIcI5b8Fqt4.Location = new Point(80, 20);
            this.wIcI5b8Fqt4.Name = "tbLeft";
            this.wIcI5b8Fqt4.Size = new Size(60, 20);
            this.wIcI5b8Fqt4.TabIndex = 1;
            this.X6SI5wL9NaP.AutoSize = true;
            this.X6SI5wL9NaP.Location = new Point(8, 0x18);
            this.X6SI5wL9NaP.Name = "lblLeft";
            this.X6SI5wL9NaP.Size = new Size(0x1a, 13);
            this.X6SI5wL9NaP.TabIndex = 0;
            this.X6SI5wL9NaP.Text = "Left";
            this.YYhI5hCEDHl.AutoSize = true;
            this.YYhI5hCEDHl.CheckAlign = ContentAlignment.TopLeft;
            this.YYhI5hCEDHl.Checked = true;
            this.YYhI5hCEDHl.CheckState = CheckState.Checked;
            this.YYhI5hCEDHl.Location = new Point(8, 0x110);
            this.YYhI5hCEDHl.Name = "cbApply";
            this.YYhI5hCEDHl.Size = new Size(200, 0x11);
            this.YYhI5hCEDHl.TabIndex = 10;
            this.YYhI5hCEDHl.Text = "Apply to all pages and rebuild report";
            this.YYhI5hCEDHl.TextAlign = ContentAlignment.TopLeft;
            this.YYhI5hCEDHl.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(320, 0x14c);
            base.Controls.Add(this.YYhI5hCEDHl);
            base.Controls.Add(this.oPiI5EDyqnd);
            base.Controls.Add(this.LJmI5OW9hWD);
            base.Controls.Add(this.kfrI5teXxqw);
            base.Name = "PreviewPageSetupForm";
            this.Text = "Page Setup";
            base.FormClosed += new FormClosedEventHandler(this.DelI5nD5HhM);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.kfrI5teXxqw, 0);
            base.Controls.SetChildIndex(this.LJmI5OW9hWD, 0);
            base.Controls.SetChildIndex(this.oPiI5EDyqnd, 0);
            base.Controls.SetChildIndex(this.YYhI5hCEDHl, 0);
            this.LJmI5OW9hWD.ResumeLayout(false);
            this.LJmI5OW9hWD.PerformLayout();
            this.kfrI5teXxqw.ResumeLayout(false);
            this.kfrI5teXxqw.PerformLayout();
            this.oPiI5EDyqnd.ResumeLayout(false);
            this.oPiI5EDyqnd.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oIjI582NYvy(object  , EventArgs  )
        {
            if (!this.KcEI5qXCgu5 && (  as RadioButton).Checked)
            {
                string text = this.wIcI5b8Fqt4.Text;
                string str2 = this.LmPI5G8L5a9.Text;
                string str3 = this.DaZI5WkNA5r.Text;
                string str4 = this.hgRI5U7eieX.Text;
                string str5 = this.hVyI5N1bOJ2.Text;
                string str6 = this.DtCI5vapWLN.Text;
                this.KcEI5qXCgu5 = true;
                this.hVyI5N1bOJ2.Text = str6;
                this.DtCI5vapWLN.Text = str5;
                if (this.yZHI5CCUhkA.Checked)
                {
                    this.wIcI5b8Fqt4.Text = str3;
                    this.LmPI5G8L5a9.Text = str4;
                    this.DaZI5WkNA5r.Text = str2;
                    this.hgRI5U7eieX.Text = text;
                }
                else
                {
                    this.wIcI5b8Fqt4.Text = str4;
                    this.LmPI5G8L5a9.Text = str3;
                    this.DaZI5WkNA5r.Text = text;
                    this.hgRI5U7eieX.Text = str2;
                }
                this.KcEI5qXCgu5 = false;
                this.nE8I5RjyaRn.Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool OjCI5oMo4bu(PaperSize  , float  , float  )
        {
            float num = (((float)  .Width) / 100f) * 25.4f;
            float num2 = (((float)  .Height) / 100f) * 25.4f;
            return ((!this.XRUI5VTSk37(num,  ) || !this.XRUI5VTSk37(num2,  )) ? (this.XRUI5VTSk37(num,  ) && this.XRUI5VTSk37(num2,  )) : true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool PPiI5ScUtl4() => 
            this.YYhI5hCEDHl.Enabled;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pv7I5pDhagG(ref float  , ref float  )
        {
            float num =  ;
              =  ;
              = num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RJ8I5kE4Miu(object  , EventArgs  )
        {
            if (!this.KcEI5qXCgu5)
            {
                this.lbTI5spQZ51.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void t7hI57sNbjC(bool  )
        {
            this.YYhI5hCEDHl.Enabled =  ;
            if (! )
            {
                this.YYhI5hCEDHl.Checked = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vTpI55dtPOC(object  , PaintEventArgs  )
        {
            using (Bitmap bitmap = ResourceLoader.GetBitmap(this.TykI5j9vpYg.Checked ? "portrait.png" : "landscape.png"))
            {
                 .Graphics.DrawImage(bitmap, (int) ((this.nE8I5RjyaRn.Width - bitmap.Width) / 2), (int) ((this.nE8I5RjyaRn.Height - bitmap.Height) / 2));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WQFI5Y33QgA()
        {
            this.KcEI5qXCgu5 = true;
            MyRes res = new MyRes("Forms,PageSetup");
            string printerName = this.XwtI5FixTQ5.PrinterName;
            this.XwtI5FixTQ5.PrinterName = this.Page.Report.PrintSettings.Printer;
            if (!this.XwtI5FixTQ5.IsValid)
            {
                this.XwtI5FixTQ5.PrinterName = printerName;
            }
            this.lbTI5spQZ51.Items.Add(res.Get("Custom"));
            foreach (PaperSize size in this.XwtI5FixTQ5.PaperSizes)
            {
                this.lbTI5spQZ51.Items.Add(size.PaperName);
                if ((this.lbTI5spQZ51.SelectedIndex == -1) && this.OjCI5oMo4bu(size, this.Page.PaperWidth, this.Page.PaperHeight))
                {
                    this.lbTI5spQZ51.SelectedIndex = this.lbTI5spQZ51.Items.Count - 1;
                }
            }
            if (this.lbTI5spQZ51.SelectedIndex == -1)
            {
                this.lbTI5spQZ51.SelectedIndex = 0;
            }
            this.hVyI5N1bOJ2.Text = Converter.ToString(this.Page.PaperWidth, typeof(OuLRV9PODtloBJEc3Kr));
            this.DtCI5vapWLN.Text = Converter.ToString(this.Page.PaperHeight, typeof(OuLRV9PODtloBJEc3Kr));
            this.TykI5j9vpYg.Checked = !this.Page.Landscape;
            this.yZHI5CCUhkA.Checked = this.Page.Landscape;
            this.wIcI5b8Fqt4.Text = Converter.ToString(this.Page.LeftMargin, typeof(OuLRV9PODtloBJEc3Kr));
            this.LmPI5G8L5a9.Text = Converter.ToString(this.Page.RightMargin, typeof(OuLRV9PODtloBJEc3Kr));
            this.DaZI5WkNA5r.Text = Converter.ToString(this.Page.TopMargin, typeof(OuLRV9PODtloBJEc3Kr));
            this.hgRI5U7eieX.Text = Converter.ToString(this.Page.BottomMargin, typeof(OuLRV9PODtloBJEc3Kr));
            this.KcEI5qXCgu5 = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool XRUI5VTSk37(float  , float  ) => 
            Math.Abs((float) (  -  )) < 2f;

        public ReportPage Page
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KVfI5DAbAnD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.KVfI5DAbAnD = value;
                this.WQFI5Y33QgA();
            }
        }

        public bool ApplyToAll =>
            this.YYhI5hCEDHl.Checked;
    }
}

