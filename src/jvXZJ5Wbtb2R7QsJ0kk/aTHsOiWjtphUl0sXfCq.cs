namespace jvXZJ5Wbtb2R7QsJ0kk
{
    using FastReport;
    using FastReport.Export;
    using FastReport.Export.Text;
    using FastReport.Forms;
    using FastReport.Utils;
    using nVnBwyHyPQE2ynBre8f;
    using OtXNUS6Bm2E8Gonbpyf;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    internal class aTHsOiWjtphUl0sXfCq : BaseExportForm
    {
        private IContainer mnPIBunndCU;
        private GroupBox WZoIBrY7tIg;
        private CheckBox r3rIBccKeLy;
        private CheckBox gGWIBJclqxw;
        private ComboBox jNMIBzvVxAW;
        private Label TmOIyZCtWDK;
        private CheckBox q88Iy2psq9m;
        private Label y4rIyIKIIaY;
        private TextBox dRVIygd9nkW;
        private StatusStrip X65IyVtuHgB;
        private ToolStripStatusLabel ppAIyoZw37n;
        private ToolStripStatusLabel JOxIypudkXU;
        private ToolStripStatusLabel VmPIyYA2Ij6;
        private ToolStripStatusLabel zTNIyA1LvQ3;
        private ToolStripStatusLabel IrXIyld1eAR;
        private ToolStripStatusLabel CrSIykExBcU;
        private ToolStrip dZ3Iy8EdarC;
        private ToolStripButton lHGIy5O3dwc;
        private ToolStripButton lLDIynPIvBU;
        private ToolStripSeparator kTAIyXV75RH;
        private ToolStripButton tmpIyMHGVVy;
        private ToolStripComboBox Fx8Iyi9WWjC;
        private ToolStripButton WaoIySUC6KP;
        private ToolStripSeparator wkTIy7Fo5fX;
        private ToolStripButton OaGIy4VuEgd;
        private ToolStripButton wG6Iy1ptwij;
        private ToolStripTextBox UohIyOul9Ma;
        private ToolStripLabel YKSIyvqvl4W;
        private ToolStripButton fyUIyNaUkBr;
        private ToolStripButton iOqIyLEV2cY;
        private ToolStripSeparator PGDIyTiuejv;
        private ToolStripButton k7fIys7i242;
        private Label k43IytLPdvF;
        private ComboBox S1XIyReROUn;
        private PictureBox n2oIyCDFtFW;
        private GroupBox oaSIyjFh2vW;
        private NumericUpDown TVsIyEjuEOv;
        private Label lS4IyUZaxCO;
        private Button QOsIy9RZNO8;
        private NumericUpDown nRmIyGhh05N;
        private Label fPqIy3ALd78;
        private TextExport g6aIyWD8jf1;
        private Report HnmIyeNicag;
        private int YMuIybjlSk6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aTHsOiWjtphUl0sXfCq()
        {
            this.K0nIBUjX7N2();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CbcIBdhSuGG(object  , EventArgs  )
        {
            this.YgKIB9Ewtaq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cH6IByqHCx4(object  , FormClosingEventArgs  )
        {
            TextExport export = base.Export as TextExport;
            export.PageBreaks = this.r3rIBccKeLy.Checked;
            export.EmptyLines = this.gGWIBJclqxw.Checked;
            export.Frames = this.S1XIyReROUn.SelectedIndex != 0;
            export.TextFrames = this.S1XIyReROUn.SelectedIndex == 1;
            export.DataOnly = this.q88Iy2psq9m.Checked;
            if (this.jNMIBzvVxAW.SelectedIndex == 0)
            {
                export.Encoding = Encoding.Default;
            }
            else if (this.jNMIBzvVxAW.SelectedIndex == 1)
            {
                export.Encoding = Encoding.UTF8;
            }
            else if (this.jNMIBzvVxAW.SelectedIndex == 2)
            {
                export.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            export.ScaleX = (float) this.TVsIyEjuEOv.Value;
            export.ScaleY = (float) this.nRmIyGhh05N.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.mnPIBunndCU != null))
            {
                this.mnPIBunndCU.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eoiIB04UTI6(object  , EventArgs  )
        {
            ExportBase base1 = base.Export;
            TextExport export = new TextExport {
                PageBreaks = this.r3rIBccKeLy.Checked,
                EmptyLines = this.gGWIBJclqxw.Checked,
                Frames = this.S1XIyReROUn.SelectedIndex != 0,
                TextFrames = this.S1XIyReROUn.SelectedIndex == 1,
                DataOnly = this.q88Iy2psq9m.Checked
            };
            if (this.jNMIBzvVxAW.SelectedIndex == 0)
            {
                export.Encoding = Encoding.Default;
            }
            else if (this.jNMIBzvVxAW.SelectedIndex == 1)
            {
                export.Encoding = Encoding.UTF8;
            }
            else if (this.jNMIBzvVxAW.SelectedIndex == 2)
            {
                export.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            export.ScaleX = (float) this.TVsIyEjuEOv.Value;
            export.ScaleY = (float) this.nRmIyGhh05N.Value;
            export.OpenAfterExport = false;
            export.AvoidDataLoss = false;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.FileName = Path.GetFileNameWithoutExtension(Path.GetFileName(this.HnmIyeNicag.FileName));
                dialog.Filter = export.FileFilter;
                dialog.DefaultExt = Path.GetExtension(dialog.Filter.Split(new char[] { '|' })[1]);
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Application.DoEvents();
                    export.Export(this.HnmIyeNicag, dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void evCIBQjv38r(object  , EventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FWjIBqy3ja6(object  , EventArgs  )
        {
            this.UohIyOul9Ma.Text = this.HnmIyeNicag.PreparedPages.Count.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gqWIB3aryiT(object  , EventArgs  )
        {
            this.iM9IBGFDg6N();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HagIB6CAB2i(object  , EventArgs  )
        {
            TextExport export = base.Export as TextExport;
            TextExport export2 = new TextExport();
            using (aeHlBTHGjiB2wFDgPF1 gpf = new aeHlBTHGjiB2wFDgPF1(export2))
            {
                export2.PrinterTypes = export.PrinterTypes;
                export2.Copies = export.Copies;
                gpf.CO1yW3yUr6(this.UohIyOul9Ma.Text);
                if (gpf.ShowDialog() == DialogResult.OK)
                {
                    if (this.jNMIBzvVxAW.SelectedIndex == 1)
                    {
                        this.jNMIBzvVxAW.SelectedIndex = 2;
                    }
                    export2.PageBreaks = this.r3rIBccKeLy.Checked;
                    export2.EmptyLines = this.gGWIBJclqxw.Checked;
                    export2.Frames = this.S1XIyReROUn.SelectedIndex != 0;
                    export2.TextFrames = this.S1XIyReROUn.SelectedIndex == 1;
                    export2.DataOnly = this.q88Iy2psq9m.Checked;
                    if (this.jNMIBzvVxAW.SelectedIndex == 0)
                    {
                        export2.Encoding = Encoding.Default;
                    }
                    else if (this.jNMIBzvVxAW.SelectedIndex == 2)
                    {
                        export2.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                    }
                    export2.ScaleX = (float) this.TVsIyEjuEOv.Value;
                    export2.ScaleY = (float) this.nRmIyGhh05N.Value;
                    export2.PrintAfterExport = true;
                    export2.OpenAfterExport = false;
                    export2.AvoidDataLoss = false;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        export2.Export(this.HnmIyeNicag, stream);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i7RIBKXeDP1(object  , EventArgs  )
        {
            this.dRVIygd9nkW.Font = new Font(this.dRVIygd9nkW.Font.FontFamily, (float) int.Parse(this.Fx8Iyi9WWjC.Text));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iM9IBGFDg6N()
        {
            if (this.g6aIyWD8jf1 != null)
            {
                ReportPage page = (base.Export as TextExport).Report.PreparedPages.GetPage(int.Parse(this.UohIyOul9Ma.Text) - 1);
                this.g6aIyWD8jf1.PageBreaks = this.r3rIBccKeLy.Checked;
                this.g6aIyWD8jf1.DataOnly = this.q88Iy2psq9m.Checked;
                this.g6aIyWD8jf1.Frames = this.S1XIyReROUn.SelectedIndex != 0;
                this.g6aIyWD8jf1.TextFrames = this.S1XIyReROUn.SelectedIndex == 1;
                this.g6aIyWD8jf1.EmptyLines = this.gGWIBJclqxw.Checked;
                if (this.jNMIBzvVxAW.SelectedIndex == 0)
                {
                    this.g6aIyWD8jf1.Encoding = Encoding.Default;
                }
                else if (this.jNMIBzvVxAW.SelectedIndex == 1)
                {
                    this.g6aIyWD8jf1.Encoding = Encoding.UTF8;
                }
                else if (this.jNMIBzvVxAW.SelectedIndex == 2)
                {
                    this.g6aIyWD8jf1.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                }
                this.g6aIyWD8jf1.ScaleX = (float) this.TVsIyEjuEOv.Value;
                this.g6aIyWD8jf1.ScaleY = (float) this.nRmIyGhh05N.Value;
                this.dRVIygd9nkW.Text = this.g6aIyWD8jf1.MtyInvWOvf3(page);
                this.JOxIypudkXU.Text = this.g6aIyWD8jf1.PageWidth.ToString();
                this.CrSIykExBcU.Text = this.g6aIyWD8jf1.PageHeight.ToString();
                this.y4rIyIKIIaY.Visible = !this.g6aIyWD8jf1.gVyInLa8A8m();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            TextExport export = base.Export as TextExport;
            this.HnmIyeNicag = export.Report;
            ProfessionalColorTable professionalColorTable = new ProfessionalColorTable {
                UseSystemColors = true
            };
            this.dZ3Iy8EdarC.Renderer = new ToolStripProfessionalRenderer(professionalColorTable);
            this.r3rIBccKeLy.Checked = export.PageBreaks;
            this.gGWIBJclqxw.Checked = export.EmptyLines;
            this.S1XIyReROUn.SelectedIndex = (!export.Frames || !export.TextFrames) ? ((!export.Frames || export.TextFrames) ? 0 : 2) : 1;
            this.q88Iy2psq9m.Checked = export.DataOnly;
            if (ReferenceEquals(export.Encoding, Encoding.Default))
            {
                this.jNMIBzvVxAW.SelectedIndex = 0;
            }
            else if (ReferenceEquals(export.Encoding, Encoding.UTF8))
            {
                this.jNMIBzvVxAW.SelectedIndex = 1;
            }
            else if (ReferenceEquals(export.Encoding, Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage)))
            {
                this.jNMIBzvVxAW.SelectedIndex = 2;
            }
            this.TVsIyEjuEOv.Value = (decimal) export.ScaleX;
            this.nRmIyGhh05N.Value = (decimal) export.ScaleY;
            this.TVsIyEjuEOv.ValueChanged += new EventHandler(this.pkMIBH2ZAki);
            this.nRmIyGhh05N.ValueChanged += new EventHandler(this.pkMIBH2ZAki);
            this.S1XIyReROUn.SelectedIndexChanged += new EventHandler(this.Ta9IBfL7P17);
            MyRes res1 = new MyRes("Preview");
            this.UohIyOul9Ma.Text = "1";
            this.YMuIybjlSk6 = 1;
            this.YKSIyvqvl4W.Text = string.Format(Res.Get("Misc,ofM"), this.HnmIyeNicag.PreparedPages.Count);
            this.Fx8Iyi9WWjC.SelectedIndex = 4;
            this.g6aIyWD8jf1 = new TextExport();
            this.g6aIyWD8jf1.W41InUWw7LS(true);
            this.YgKIB9Ewtaq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K0nIBUjX7N2()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(aTHsOiWjtphUl0sXfCq));
            this.WZoIBrY7tIg = new GroupBox();
            this.k43IytLPdvF = new Label();
            this.S1XIyReROUn = new ComboBox();
            this.q88Iy2psq9m = new CheckBox();
            this.jNMIBzvVxAW = new ComboBox();
            this.TmOIyZCtWDK = new Label();
            this.gGWIBJclqxw = new CheckBox();
            this.r3rIBccKeLy = new CheckBox();
            this.y4rIyIKIIaY = new Label();
            this.dRVIygd9nkW = new TextBox();
            this.X65IyVtuHgB = new StatusStrip();
            this.VmPIyYA2Ij6 = new ToolStripStatusLabel();
            this.ppAIyoZw37n = new ToolStripStatusLabel();
            this.JOxIypudkXU = new ToolStripStatusLabel();
            this.zTNIyA1LvQ3 = new ToolStripStatusLabel();
            this.IrXIyld1eAR = new ToolStripStatusLabel();
            this.CrSIykExBcU = new ToolStripStatusLabel();
            this.dZ3Iy8EdarC = new ToolStrip();
            this.lHGIy5O3dwc = new ToolStripButton();
            this.lLDIynPIvBU = new ToolStripButton();
            this.kTAIyXV75RH = new ToolStripSeparator();
            this.tmpIyMHGVVy = new ToolStripButton();
            this.Fx8Iyi9WWjC = new ToolStripComboBox();
            this.WaoIySUC6KP = new ToolStripButton();
            this.wkTIy7Fo5fX = new ToolStripSeparator();
            this.OaGIy4VuEgd = new ToolStripButton();
            this.wG6Iy1ptwij = new ToolStripButton();
            this.UohIyOul9Ma = new ToolStripTextBox();
            this.YKSIyvqvl4W = new ToolStripLabel();
            this.fyUIyNaUkBr = new ToolStripButton();
            this.iOqIyLEV2cY = new ToolStripButton();
            this.PGDIyTiuejv = new ToolStripSeparator();
            this.k7fIys7i242 = new ToolStripButton();
            this.n2oIyCDFtFW = new PictureBox();
            this.oaSIyjFh2vW = new GroupBox();
            this.TVsIyEjuEOv = new NumericUpDown();
            this.lS4IyUZaxCO = new Label();
            this.QOsIy9RZNO8 = new Button();
            this.nRmIyGhh05N = new NumericUpDown();
            this.fPqIy3ALd78 = new Label();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.WZoIBrY7tIg.SuspendLayout();
            this.X65IyVtuHgB.SuspendLayout();
            this.dZ3Iy8EdarC.SuspendLayout();
            ((ISupportInitialize) this.n2oIyCDFtFW).BeginInit();
            this.oaSIyjFh2vW.SuspendLayout();
            this.TVsIyEjuEOv.BeginInit();
            this.nRmIyGhh05N.BeginInit();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 0x148);
            base.gbPageRange.Visible = false;
            base.gbPageRange.Enter += new EventHandler(this.evCIBQjv38r);
            base.pcPages.Location = new Point(4, 0x1c);
            base.pcPages.Size = new Size(0x114, 0x144);
            base.pcPages.Text = "";
            base.panPages.Controls.Add(this.oaSIyjFh2vW);
            base.panPages.Controls.Add(this.WZoIBrY7tIg);
            base.panPages.Size = new Size(0x114, 0x144);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.WZoIBrY7tIg, 0);
            base.panPages.Controls.SetChildIndex(this.oaSIyjFh2vW, 0);
            base.cbOpenAfter.Location = new Point(8, 360);
            base.cbOpenAfter.TabIndex = 15;
            base.cbOpenAfter.Visible = false;
            base.btnOk.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            base.btnOk.Enabled = false;
            base.btnOk.Location = new Point(0x74, 0x1c0);
            base.btnOk.Visible = false;
            base.btnCancel.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            base.btnCancel.Enabled = false;
            base.btnCancel.Location = new Point(200, 0x1c0);
            base.btnCancel.TabIndex = 1;
            base.btnCancel.Visible = false;
            this.WZoIBrY7tIg.Controls.Add(this.k43IytLPdvF);
            this.WZoIBrY7tIg.Controls.Add(this.S1XIyReROUn);
            this.WZoIBrY7tIg.Controls.Add(this.q88Iy2psq9m);
            this.WZoIBrY7tIg.Controls.Add(this.jNMIBzvVxAW);
            this.WZoIBrY7tIg.Controls.Add(this.TmOIyZCtWDK);
            this.WZoIBrY7tIg.Controls.Add(this.gGWIBJclqxw);
            this.WZoIBrY7tIg.Controls.Add(this.r3rIBccKeLy);
            this.WZoIBrY7tIg.Location = new Point(8, 4);
            this.WZoIBrY7tIg.Name = "gbOptions";
            this.WZoIBrY7tIg.Size = new Size(260, 0xac);
            this.WZoIBrY7tIg.TabIndex = 5;
            this.WZoIBrY7tIg.TabStop = false;
            this.WZoIBrY7tIg.Text = "Options";
            this.k43IytLPdvF.AutoSize = true;
            this.k43IytLPdvF.Location = new Point(12, 0x6b);
            this.k43IytLPdvF.Name = "lblFrames";
            this.k43IytLPdvF.Size = new Size(0x2a, 13);
            this.k43IytLPdvF.TabIndex = 0x1d;
            this.k43IytLPdvF.Text = "Frames";
            this.S1XIyReROUn.DropDownStyle = ComboBoxStyle.DropDownList;
            this.S1XIyReROUn.FormattingEnabled = true;
            object[] items = new object[] { "None", "Text", "Graphic" };
            this.S1XIyReROUn.Items.AddRange(items);
            this.S1XIyReROUn.Location = new Point(0x6c, 0x67);
            this.S1XIyReROUn.Name = "cbbFrames";
            this.S1XIyReROUn.Size = new Size(0x88, 0x15);
            this.S1XIyReROUn.TabIndex = 7;
            this.q88Iy2psq9m.AutoSize = true;
            this.q88Iy2psq9m.Location = new Point(12, 0x4c);
            this.q88Iy2psq9m.Name = "cbDataOnly";
            this.q88Iy2psq9m.Size = new Size(0x48, 0x11);
            this.q88Iy2psq9m.TabIndex = 6;
            this.q88Iy2psq9m.Text = "Data only";
            this.q88Iy2psq9m.UseVisualStyleBackColor = true;
            this.q88Iy2psq9m.Click += new EventHandler(this.gqWIB3aryiT);
            this.jNMIBzvVxAW.DropDownStyle = ComboBoxStyle.DropDownList;
            this.jNMIBzvVxAW.FormattingEnabled = true;
            object[] objArray2 = new object[] { "Default", "Unicode", "OEM" };
            this.jNMIBzvVxAW.Items.AddRange(objArray2);
            this.jNMIBzvVxAW.Location = new Point(0x6c, 0x88);
            this.jNMIBzvVxAW.Name = "cbbCodepage";
            this.jNMIBzvVxAW.Size = new Size(0x88, 0x15);
            this.jNMIBzvVxAW.TabIndex = 8;
            this.jNMIBzvVxAW.SelectedValueChanged += new EventHandler(this.qkYIBWraKhd);
            this.TmOIyZCtWDK.AutoSize = true;
            this.TmOIyZCtWDK.Location = new Point(12, 140);
            this.TmOIyZCtWDK.Name = "lblCodepage";
            this.TmOIyZCtWDK.Size = new Size(0x38, 13);
            this.TmOIyZCtWDK.TabIndex = 9;
            this.TmOIyZCtWDK.Text = "Codepage";
            this.gGWIBJclqxw.AutoSize = true;
            this.gGWIBJclqxw.Location = new Point(12, 0x34);
            this.gGWIBJclqxw.Name = "cbEmptyLines";
            this.gGWIBJclqxw.Size = new Size(80, 0x11);
            this.gGWIBJclqxw.TabIndex = 5;
            this.gGWIBJclqxw.Text = "Empty lines";
            this.gGWIBJclqxw.UseVisualStyleBackColor = true;
            this.gGWIBJclqxw.Click += new EventHandler(this.gqWIB3aryiT);
            this.r3rIBccKeLy.AutoSize = true;
            this.r3rIBccKeLy.Checked = true;
            this.r3rIBccKeLy.CheckState = CheckState.Checked;
            this.r3rIBccKeLy.Location = new Point(12, 0x1c);
            this.r3rIBccKeLy.Name = "cbPageBreaks";
            this.r3rIBccKeLy.Size = new Size(0x55, 0x11);
            this.r3rIBccKeLy.TabIndex = 4;
            this.r3rIBccKeLy.Text = "Page breaks";
            this.r3rIBccKeLy.UseVisualStyleBackColor = true;
            this.r3rIBccKeLy.Click += new EventHandler(this.gqWIB3aryiT);
            this.y4rIyIKIIaY.Anchor = AnchorStyles.Right | AnchorStyles.Left;
            this.y4rIyIKIIaY.BackColor = Color.WhiteSmoke;
            this.y4rIyIKIIaY.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.y4rIyIKIIaY.ForeColor = Color.Red;
            this.y4rIyIKIIaY.Location = new Point(0x173, 0xe3);
            this.y4rIyIKIIaY.Name = "lblLoss";
            this.y4rIyIKIIaY.Size = new Size(0x185, 0x34);
            this.y4rIyIKIIaY.TabIndex = 0x1b;
            this.y4rIyIKIIaY.Text = "POSSIBLE DATA LOSS\r\nplease increase Scale X/Y";
            this.y4rIyIKIIaY.TextAlign = ContentAlignment.MiddleCenter;
            this.y4rIyIKIIaY.Visible = false;
            this.dRVIygd9nkW.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dRVIygd9nkW.BackColor = Color.White;
            this.dRVIygd9nkW.BorderStyle = BorderStyle.None;
            this.dRVIygd9nkW.Font = new Font("Courier New", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.dRVIygd9nkW.ForeColor = Color.Black;
            this.dRVIygd9nkW.Location = new Point(0x13c, 0x19);
            this.dRVIygd9nkW.Multiline = true;
            this.dRVIygd9nkW.Name = "tbPreview";
            this.dRVIygd9nkW.ReadOnly = true;
            this.dRVIygd9nkW.ScrollBars = ScrollBars.Both;
            this.dRVIygd9nkW.Size = new Size(0x1f2, 0x1c7);
            this.dRVIygd9nkW.TabIndex = 0x11;
            this.dRVIygd9nkW.Text = "1\r\n2\r\n3";
            this.dRVIygd9nkW.WordWrap = false;
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.VmPIyYA2Ij6, this.ppAIyoZw37n, this.JOxIypudkXU, this.zTNIyA1LvQ3, this.IrXIyld1eAR, this.CrSIykExBcU };
            this.X65IyVtuHgB.Items.AddRange(toolStripItems);
            this.X65IyVtuHgB.Location = new Point(0, 480);
            this.X65IyVtuHgB.Name = "Status";
            this.X65IyVtuHgB.Size = new Size(0x32d, 0x16);
            this.X65IyVtuHgB.TabIndex = 0x1d;
            this.X65IyVtuHgB.Text = "Status";
            this.VmPIyYA2Ij6.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.VmPIyYA2Ij6.Name = "toolStripStatusLabel2";
            this.VmPIyYA2Ij6.Size = new Size(0x10, 0x11);
            this.VmPIyYA2Ij6.Text = "   ";
            this.ppAIyoZw37n.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.ppAIyoZw37n.Name = "lblPageWidth";
            this.ppAIyoZw37n.Size = new Size(0x40, 0x11);
            this.ppAIyoZw37n.Text = "Page width:";
            this.JOxIypudkXU.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.JOxIypudkXU.Name = "lblPageWidthValue";
            this.JOxIypudkXU.Size = new Size(0x19, 0x11);
            this.JOxIypudkXU.Text = "100";
            this.zTNIyA1LvQ3.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.zTNIyA1LvQ3.Name = "toolStripStatusLabel1";
            this.zTNIyA1LvQ3.Size = new Size(0x10, 0x11);
            this.zTNIyA1LvQ3.Text = "   ";
            this.IrXIyld1eAR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.IrXIyld1eAR.Name = "lblPageHeight";
            this.IrXIyld1eAR.Size = new Size(0x44, 0x11);
            this.IrXIyld1eAR.Text = "Page height:";
            this.CrSIykExBcU.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.CrSIykExBcU.Name = "lblPageHeightValue";
            this.CrSIykExBcU.Size = new Size(0x19, 0x11);
            this.CrSIykExBcU.Text = "100";
            ToolStripItem[] itemArray2 = new ToolStripItem[] { this.lHGIy5O3dwc, this.lLDIynPIvBU, this.kTAIyXV75RH, this.Fx8Iyi9WWjC, this.tmpIyMHGVVy, this.WaoIySUC6KP, this.wkTIy7Fo5fX, this.OaGIy4VuEgd, this.wG6Iy1ptwij };
            itemArray2[9] = this.UohIyOul9Ma;
            itemArray2[10] = this.YKSIyvqvl4W;
            itemArray2[11] = this.fyUIyNaUkBr;
            itemArray2[12] = this.iOqIyLEV2cY;
            itemArray2[13] = this.PGDIyTiuejv;
            itemArray2[14] = this.k7fIys7i242;
            this.dZ3Iy8EdarC.Items.AddRange(itemArray2);
            this.dZ3Iy8EdarC.Location = new Point(0, 0);
            this.dZ3Iy8EdarC.Name = "toolStrip";
            this.dZ3Iy8EdarC.Size = new Size(0x32d, 0x19);
            this.dZ3Iy8EdarC.TabIndex = 30;
            this.dZ3Iy8EdarC.Text = "toolStrip";
            this.lHGIy5O3dwc.ImageTransparentColor = Color.Magenta;
            this.lHGIy5O3dwc.Name = "btnPrint";
            this.lHGIy5O3dwc.Size = new Size(0x21, 0x16);
            this.lHGIy5O3dwc.Text = "Print";
            this.lHGIy5O3dwc.Click += new EventHandler(this.HagIB6CAB2i);
            this.lLDIynPIvBU.ImageTransparentColor = Color.Magenta;
            this.lLDIynPIvBU.Name = "btnSave";
            this.lLDIynPIvBU.Size = new Size(0x23, 0x16);
            this.lLDIynPIvBU.Text = "Save";
            this.lLDIynPIvBU.Click += new EventHandler(this.eoiIB04UTI6);
            this.kTAIyXV75RH.Name = "toolStripSeparator1";
            this.kTAIyXV75RH.Size = new Size(6, 0x19);
            this.tmpIyMHGVVy.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tmpIyMHGVVy.Image = (Image) manager.GetObject("btnZoomOut.Image");
            this.tmpIyMHGVVy.ImageTransparentColor = Color.Magenta;
            this.tmpIyMHGVVy.Name = "btnZoomOut";
            this.tmpIyMHGVVy.Size = new Size(0x17, 0x16);
            this.tmpIyMHGVVy.Text = "toolStripButton1";
            this.tmpIyMHGVVy.ToolTipText = "Zoom Out";
            this.tmpIyMHGVVy.Click += new EventHandler(this.TqoIBaCWXle);
            this.Fx8Iyi9WWjC.AutoSize = false;
            this.Fx8Iyi9WWjC.DropDownStyle = ComboBoxStyle.DropDownList;
            object[] objArray3 = new object[] { "6", "7", "8", "9", "10", "11", "12", "14" };
            this.Fx8Iyi9WWjC.Items.AddRange(objArray3);
            this.Fx8Iyi9WWjC.Name = "cbFontSize";
            this.Fx8Iyi9WWjC.Size = new Size(40, 0x15);
            this.Fx8Iyi9WWjC.SelectedIndexChanged += new EventHandler(this.i7RIBKXeDP1);
            this.WaoIySUC6KP.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.WaoIySUC6KP.Image = (Image) manager.GetObject("btnZoomIn.Image");
            this.WaoIySUC6KP.ImageTransparentColor = Color.Magenta;
            this.WaoIySUC6KP.Name = "btnZoomIn";
            this.WaoIySUC6KP.Size = new Size(0x17, 0x16);
            this.WaoIySUC6KP.Text = "toolStripButton2";
            this.WaoIySUC6KP.ToolTipText = "Zoom In";
            this.WaoIySUC6KP.Click += new EventHandler(this.pxKIBmaVPtG);
            this.wkTIy7Fo5fX.Name = "toolStripSeparator2";
            this.wkTIy7Fo5fX.Size = new Size(6, 0x19);
            this.OaGIy4VuEgd.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.OaGIy4VuEgd.Image = (Image) manager.GetObject("btnFirst.Image");
            this.OaGIy4VuEgd.ImageTransparentColor = Color.Magenta;
            this.OaGIy4VuEgd.Name = "btnFirst";
            this.OaGIy4VuEgd.Size = new Size(0x17, 0x16);
            this.OaGIy4VuEgd.ToolTipText = "First page";
            this.OaGIy4VuEgd.Click += new EventHandler(this.odgIBhuQeR9);
            this.wG6Iy1ptwij.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.wG6Iy1ptwij.Image = (Image) manager.GetObject("btnPrior.Image");
            this.wG6Iy1ptwij.ImageTransparentColor = Color.Magenta;
            this.wG6Iy1ptwij.Name = "btnPrior";
            this.wG6Iy1ptwij.Size = new Size(0x17, 0x16);
            this.wG6Iy1ptwij.ToolTipText = "Previous page";
            this.wG6Iy1ptwij.Click += new EventHandler(this.xMOIBFKRPp5);
            this.UohIyOul9Ma.MaxLength = 5;
            this.UohIyOul9Ma.Name = "tbPage";
            this.UohIyOul9Ma.Size = new Size(40, 0x19);
            this.UohIyOul9Ma.Text = "1";
            this.UohIyOul9Ma.TextBoxTextAlign = HorizontalAlignment.Center;
            this.UohIyOul9Ma.TextChanged += new EventHandler(this.nRIIBbm2tAh);
            this.YKSIyvqvl4W.Name = "lblTotalPages";
            this.YKSIyvqvl4W.Size = new Size(0x1a, 0x16);
            this.YKSIyvqvl4W.Text = "of 5";
            this.fyUIyNaUkBr.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.fyUIyNaUkBr.Image = (Image) manager.GetObject("btnNext.Image");
            this.fyUIyNaUkBr.ImageTransparentColor = Color.Magenta;
            this.fyUIyNaUkBr.Name = "btnNext";
            this.fyUIyNaUkBr.Size = new Size(0x17, 0x16);
            this.fyUIyNaUkBr.ToolTipText = "Next page";
            this.fyUIyNaUkBr.Click += new EventHandler(this.koTIBDJYKNq);
            this.iOqIyLEV2cY.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.iOqIyLEV2cY.Image = (Image) manager.GetObject("btnLast.Image");
            this.iOqIyLEV2cY.ImageTransparentColor = Color.Magenta;
            this.iOqIyLEV2cY.Name = "btnLast";
            this.iOqIyLEV2cY.Size = new Size(0x17, 0x16);
            this.iOqIyLEV2cY.ToolTipText = "Last page";
            this.iOqIyLEV2cY.Click += new EventHandler(this.FWjIBqy3ja6);
            this.PGDIyTiuejv.Name = "toolStripSeparator3";
            this.PGDIyTiuejv.Size = new Size(6, 0x19);
            this.k7fIys7i242.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.k7fIys7i242.Image = (Image) manager.GetObject("btnClose.Image");
            this.k7fIys7i242.ImageTransparentColor = Color.Magenta;
            this.k7fIys7i242.Name = "btnClose";
            this.k7fIys7i242.Size = new Size(0x25, 0x16);
            this.k7fIys7i242.Text = "Close";
            this.k7fIys7i242.Click += new EventHandler(this.UFHIBwLNoNh);
            this.n2oIyCDFtFW.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.n2oIyCDFtFW.BackColor = Color.Transparent;
            this.n2oIyCDFtFW.BackgroundImage = (Image) manager.GetObject("picPerforation.BackgroundImage");
            this.n2oIyCDFtFW.Location = new Point(0x11d, 0x19);
            this.n2oIyCDFtFW.Name = "picPerforation";
            this.n2oIyCDFtFW.Size = new Size(30, 0x1c7);
            this.n2oIyCDFtFW.TabIndex = 0x1f;
            this.n2oIyCDFtFW.TabStop = false;
            this.oaSIyjFh2vW.Controls.Add(this.TVsIyEjuEOv);
            this.oaSIyjFh2vW.Controls.Add(this.lS4IyUZaxCO);
            this.oaSIyjFh2vW.Controls.Add(this.QOsIy9RZNO8);
            this.oaSIyjFh2vW.Controls.Add(this.nRmIyGhh05N);
            this.oaSIyjFh2vW.Controls.Add(this.fPqIy3ALd78);
            this.oaSIyjFh2vW.Location = new Point(8, 180);
            this.oaSIyjFh2vW.Name = "gbScale";
            this.oaSIyjFh2vW.Size = new Size(260, 0x80);
            this.oaSIyjFh2vW.TabIndex = 6;
            this.oaSIyjFh2vW.TabStop = false;
            this.oaSIyjFh2vW.Text = "Scale";
            this.TVsIyEjuEOv.DecimalPlaces = 2;
            int[] bits = new int[] { 1 };
            bits[3] = 0x20000;
            this.TVsIyEjuEOv.Increment = new decimal(bits);
            this.TVsIyEjuEOv.Location = new Point(0x6c, 0x1c);
            int[] numArray2 = new int[] { 1 };
            numArray2[3] = 0x20000;
            this.TVsIyEjuEOv.Minimum = new decimal(numArray2);
            this.TVsIyEjuEOv.Name = "udX";
            this.TVsIyEjuEOv.Size = new Size(0x5c, 20);
            this.TVsIyEjuEOv.TabIndex = 0x1b;
            this.TVsIyEjuEOv.TextAlign = HorizontalAlignment.Right;
            this.TVsIyEjuEOv.Value = new decimal(new int[] { 1 });
            this.lS4IyUZaxCO.AutoSize = true;
            this.lS4IyUZaxCO.Location = new Point(0x10, 0x1f);
            this.lS4IyUZaxCO.Name = "lblX";
            this.lS4IyUZaxCO.Size = new Size(0x2d, 13);
            this.lS4IyUZaxCO.TabIndex = 30;
            this.lS4IyUZaxCO.Text = "Scale X:";
            this.QOsIy9RZNO8.AutoSize = true;
            this.QOsIy9RZNO8.Location = new Point(0x6c, 0x5c);
            this.QOsIy9RZNO8.Name = "btnCalculate";
            this.QOsIy9RZNO8.Size = new Size(0x5c, 0x17);
            this.QOsIy9RZNO8.TabIndex = 0x1d;
            this.QOsIy9RZNO8.Text = "Auto scale";
            this.QOsIy9RZNO8.UseVisualStyleBackColor = true;
            this.QOsIy9RZNO8.Click += new EventHandler(this.Nh1IBeHhiJC);
            this.nRmIyGhh05N.DecimalPlaces = 2;
            int[] numArray4 = new int[] { 1 };
            numArray4[3] = 0x20000;
            this.nRmIyGhh05N.Increment = new decimal(numArray4);
            this.nRmIyGhh05N.Location = new Point(0x6c, 60);
            int[] numArray5 = new int[] { 1 };
            numArray5[3] = 0x20000;
            this.nRmIyGhh05N.Minimum = new decimal(numArray5);
            this.nRmIyGhh05N.Name = "udY";
            this.nRmIyGhh05N.Size = new Size(0x5c, 20);
            this.nRmIyGhh05N.TabIndex = 0x1c;
            this.nRmIyGhh05N.TextAlign = HorizontalAlignment.Right;
            this.nRmIyGhh05N.Value = new decimal(new int[] { 1 });
            this.fPqIy3ALd78.AutoSize = true;
            this.fPqIy3ALd78.Location = new Point(0x10, 0x3e);
            this.fPqIy3ALd78.Name = "lblY";
            this.fPqIy3ALd78.Size = new Size(0x2d, 13);
            this.fPqIy3ALd78.TabIndex = 0x1f;
            this.fPqIy3ALd78.Text = "Scale Y:";
            base.AcceptButton = null;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.CancelButton = null;
            base.ClientSize = new Size(0x32d, 0x1f6);
            base.Controls.Add(this.n2oIyCDFtFW);
            base.Controls.Add(this.dZ3Iy8EdarC);
            base.Controls.Add(this.X65IyVtuHgB);
            base.Controls.Add(this.y4rIyIKIIaY);
            base.Controls.Add(this.dRVIygd9nkW);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            base.KeyPreview = true;
            base.MaximizeBox = true;
            base.MinimizeBox = true;
            base.Name = "TextExportForm";
            base.ShowIcon = false;
            base.StartPosition = FormStartPosition.WindowsDefaultLocation;
            this.Text = "Export to text/dot-matrix";
            base.WindowState = FormWindowState.Maximized;
            base.FormClosing += new FormClosingEventHandler(this.cH6IByqHCx4);
            base.KeyDown += new KeyEventHandler(this.Oj0IBBN19OY);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.cbOpenAfter, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.dRVIygd9nkW, 0);
            base.Controls.SetChildIndex(this.y4rIyIKIIaY, 0);
            base.Controls.SetChildIndex(this.X65IyVtuHgB, 0);
            base.Controls.SetChildIndex(this.dZ3Iy8EdarC, 0);
            base.Controls.SetChildIndex(this.n2oIyCDFtFW, 0);
            base.Controls.SetChildIndex(base.pcPages, 0);
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.WZoIBrY7tIg.ResumeLayout(false);
            this.WZoIBrY7tIg.PerformLayout();
            this.X65IyVtuHgB.ResumeLayout(false);
            this.X65IyVtuHgB.PerformLayout();
            this.dZ3Iy8EdarC.ResumeLayout(false);
            this.dZ3Iy8EdarC.PerformLayout();
            ((ISupportInitialize) this.n2oIyCDFtFW).EndInit();
            this.oaSIyjFh2vW.ResumeLayout(false);
            this.oaSIyjFh2vW.PerformLayout();
            this.TVsIyEjuEOv.EndInit();
            this.nRmIyGhh05N.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void koTIBDJYKNq(object  , EventArgs  )
        {
            int num = int.Parse(this.UohIyOul9Ma.Text);
            if (num < this.HnmIyeNicag.PreparedPages.Count)
            {
                this.UohIyOul9Ma.Text = (num + 1).ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Text");
            this.Text = res.Get("");
            this.k43IytLPdvF.Text = res.Get("Frames");
            this.gGWIBJclqxw.Text = res.Get("EmptyLines");
            this.q88Iy2psq9m.Text = res.Get("DataOnly");
            this.S1XIyReROUn.Items[0] = res.Get("FramesNone");
            this.S1XIyReROUn.Items[1] = res.Get("FramesText");
            this.S1XIyReROUn.Items[2] = res.Get("FramesGraphic");
            this.TmOIyZCtWDK.Text = res.Get("Codepage");
            this.jNMIBzvVxAW.Items[0] = res.Get("Default");
            this.jNMIBzvVxAW.Items[1] = res.Get("Unicode");
            this.jNMIBzvVxAW.Items[2] = res.Get("OEM");
            this.lS4IyUZaxCO.Text = res.Get("ScaleX");
            this.fPqIy3ALd78.Text = res.Get("ScaleY");
            this.QOsIy9RZNO8.Text = res.Get("AutoScale");
            this.y4rIyIKIIaY.Text = res.Get("DataLoss");
            this.ppAIyoZw37n.Text = res.Get("PageWidth");
            this.IrXIyld1eAR.Text = res.Get("PageHeight");
            this.oaSIyjFh2vW.Text = res.Get("Scale");
            res = new MyRes("Export,Misc");
            this.WZoIBrY7tIg.Text = res.Get("Options");
            this.r3rIBccKeLy.Text = res.Get("PageBreaks");
            res = new MyRes("Preview");
            this.lHGIy5O3dwc.Image = Res.GetImage(0xc3);
            this.lHGIy5O3dwc.Text = res.Get("PrintText");
            this.lHGIy5O3dwc.ToolTipText = res.Get("Print");
            this.lLDIynPIvBU.ToolTipText = res.Get("Save");
            this.lLDIynPIvBU.Text = res.Get("SaveText");
            this.tmpIyMHGVVy.ToolTipText = Res.Get("Designer,Toolbar,Zoom,ZoomOut");
            this.WaoIySUC6KP.ToolTipText = Res.Get("Designer,Toolbar,Zoom,ZoomIn");
            this.OaGIy4VuEgd.ToolTipText = res.Get("First");
            this.wG6Iy1ptwij.ToolTipText = res.Get("Prior");
            this.YKSIyvqvl4W.Text = string.Format(Res.Get("Misc,ofM"), 1);
            this.fyUIyNaUkBr.ToolTipText = res.Get("Next");
            this.iOqIyLEV2cY.ToolTipText = res.Get("Last");
            this.k7fIys7i242.Text = Res.Get("Buttons,Close");
            this.lHGIy5O3dwc.Image = Res.GetImage(0xc3);
            this.lLDIynPIvBU.Image = Res.GetImage(2);
            this.tmpIyMHGVVy.Image = Res.GetImage(0xc1);
            this.WaoIySUC6KP.Image = Res.GetImage(0xc0);
            this.OaGIy4VuEgd.Image = Res.GetImage(0xb9);
            this.wG6Iy1ptwij.Image = Res.GetImage(0xba);
            this.fyUIyNaUkBr.Image = Res.GetImage(0xbb);
            this.iOqIyLEV2cY.Image = Res.GetImage(0xbc);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LOeIBx0Pd4x(object  , EventArgs  )
        {
            this.iM9IBGFDg6N();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Nh1IBeHhiJC(object  , EventArgs  )
        {
            this.YgKIB9Ewtaq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nRIIBbm2tAh(object  , EventArgs  )
        {
            bool flag = false;
            try
            {
                int num = int.Parse(this.UohIyOul9Ma.Text);
                flag = (num > 0) && (num <= this.HnmIyeNicag.PreparedPages.Count);
                this.iM9IBGFDg6N();
                this.OaGIy4VuEgd.Enabled = num > 1;
                this.wG6Iy1ptwij.Enabled = this.OaGIy4VuEgd.Enabled;
                this.fyUIyNaUkBr.Enabled = num < this.HnmIyeNicag.PreparedPages.Count;
                this.iOqIyLEV2cY.Enabled = this.fyUIyNaUkBr.Enabled;
            }
            catch
            {
            }
            if (!flag)
            {
                this.UohIyOul9Ma.Text = this.YMuIybjlSk6.ToString();
            }
            else
            {
                this.YMuIybjlSk6 = int.Parse(this.UohIyOul9Ma.Text);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void odgIBhuQeR9(object  , EventArgs  )
        {
            this.UohIyOul9Ma.Text = "1";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Oj0IBBN19OY(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Escape)
            {
                base.DialogResult = DialogResult.Cancel;
            }
            else if ( .KeyCode == Keys.Next)
            {
                this.koTIBDJYKNq(null, null);
            }
            else if ( .KeyCode == Keys.PageUp)
            {
                this.xMOIBFKRPp5(null, null);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pkMIBH2ZAki(object  , EventArgs  )
        {
            this.iM9IBGFDg6N();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pxKIBmaVPtG(object  , EventArgs  )
        {
            if (this.Fx8Iyi9WWjC.SelectedIndex < (this.Fx8Iyi9WWjC.Items.Count - 1))
            {
                this.Fx8Iyi9WWjC.SelectedIndex++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qkYIBWraKhd(object  , EventArgs  )
        {
            this.iM9IBGFDg6N();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ta9IBfL7P17(object  , EventArgs  )
        {
            this.YgKIB9Ewtaq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TqoIBaCWXle(object  , EventArgs  )
        {
            if (this.Fx8Iyi9WWjC.SelectedIndex > 0)
            {
                this.Fx8Iyi9WWjC.SelectedIndex--;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UFHIBwLNoNh(object  , EventArgs  )
        {
            base.DialogResult = DialogResult.Cancel;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xMOIBFKRPp5(object  , EventArgs  )
        {
            int num = int.Parse(this.UohIyOul9Ma.Text);
            if (num > 1)
            {
                this.UohIyOul9Ma.Text = (num - 1).ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XRXIBP7ou1C(object  , EventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YgKIB9Ewtaq()
        {
            TextExport export = base.Export as TextExport;
            using (nqkyEh6e4R7g0DgGR3R ggrr = new nqkyEh6e4R7g0DgGR3R(null))
            {
                ggrr.Show();
                ggrr.hO32X93rpLv(new MyRes("Export,Text").Get("ScaleMessage"));
                export.EmptyLines = this.gGWIBJclqxw.Checked;
                export.Frames = this.S1XIyReROUn.SelectedIndex != 0;
                export.TextFrames = this.S1XIyReROUn.SelectedIndex == 1;
                export.DataOnly = this.q88Iy2psq9m.Checked;
                export.ScaleX = (float) this.TVsIyEjuEOv.Value;
                export.ScaleY = (float) this.nRmIyGhh05N.Value;
                export.NSFInNly00x(ggrr);
                this.TVsIyEjuEOv.Value = (decimal) Math.Round((double) export.ScaleX, 2);
                this.nRmIyGhh05N.Value = (decimal) Math.Round((double) export.ScaleY, 2);
            }
            this.iM9IBGFDg6N();
        }
    }
}

