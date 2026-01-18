namespace IxOSsBVYo80aEW7wF9
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Utils;
    using hM6PtXaSmsGh1ECPeox;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using skF0KXmqyF4H0YFaU4;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class LVyPO75KxJXVEpFo03 : LTQHq1lHR7if7cM2Va
    {
        private IContainer f5XlC6kFDQ;
        private Panel m4fljF1sHT;
        private Button MOVlEvBiu3;
        private Button ig0lU88mi5;
        private Button GvEl90XSZl;
        private Button cBUlGDFfmN;
        private Label Vt7l3TQi7C;
        private Label c3SlWZAunP;
        private ListView KLRlesSZmr;
        private ListView YillbCnLHG;
        private Label sF7lw40jNq;
        private Panel spQlhO7qb2;
        private GroupBox M8UlFsufjV;
        private GroupBox aXFlDD1Fvc;
        private Label M2alq63IXf;
        private tZG0y9aVEsxC0kaMa35 YsKlKLGKs6;
        private RadioButton XBElaIZ0AU;
        private RadioButton gMZlmNCgXK;
        private RadioButton VdZl0Rt2ji;
        private RadioButton PAxlP2fnQW;
        private Panel kfflHul7i0;
        private ListBox JSZlxyEv5r;
        private Label toglfqCB8O;
        private tZG0y9aVEsxC0kaMa35 EUflQNiFw6;
        private Report LsaldNZir7;
        private Report lnul611nYG;
        private Report HQClBpfiyb;
        private StyleSheet WI7ly2ET0d;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LVyPO75KxJXVEpFo03()
        {
            this.xxhllkc5N7();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aVwlsTWXlE(object  , FormClosedEventArgs  )
        {
            this.KTNlthbHhj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ColumnsChanged()
        {
            base.ColumnsChanged();
            this.GjMlkyf6SC();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dFhl5FRZgU(object  , EventArgs  )
        {
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.f5XlC6kFDQ != null))
            {
                this.f5XlC6kFDQ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fB2li3D6A0(object  , EventArgs  )
        {
            ListViewItem item = this.YillbCnLHG.SelectedItems[0];
            int index = item.Index;
            this.YillbCnLHG.Items.Remove(item);
            this.YillbCnLHG.Items.Insert(index - 1, item);
            item.Selected = true;
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FxClLvgPHS(object  , EventArgs  )
        {
            this.lx6lTD0tZt();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GjMlkyf6SC()
        {
            this.KLRlesSZmr.Items.Clear();
            this.YillbCnLHG.Items.Clear();
            foreach (Column column in base.SelectedColumns)
            {
                ListViewItem item = this.KLRlesSZmr.Items.Add(column.Alias, column.dNEhobwCZa());
                item.Tag = column;
            }
            if (this.KLRlesSZmr.Items.Count > 0)
            {
                this.KLRlesSZmr.Items[0].Selected = true;
            }
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HNxl7Oy4fr()
        {
            this.LsaldNZir7 = new Report();
            this.LsaldNZir7.Load(ResourceLoader.GetStream("samplereporttabular.frx"));
            this.lnul611nYG = new Report();
            this.lnul611nYG.Load(ResourceLoader.GetStream("samplereportcolumnar.frx"));
            this.xCyl4l2vMu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitWizard(Report  )
        {
            base.InitWizard( );
            this.KLRlesSZmr.SmallImageList = Res.GetImages();
            this.YillbCnLHG.SmallImageList = Res.GetImages();
            this.HNxl7Oy4fr();
            this.vYLlOpr4B2();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KTNlthbHhj()
        {
            this.lnul611nYG.Dispose();
            this.LsaldNZir7.Dispose();
            this.HQClBpfiyb.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,StandardReportWizard");
            this.Text = res.Get("");
            this.m4fljF1sHT.Text = res.Get("GroupsPage");
            this.sF7lw40jNq.Text = res.Get("CreateGroups");
            this.Vt7l3TQi7C.Text = Res.Get("Forms,BaseReportWizard,AvailableColumns");
            this.c3SlWZAunP.Text = res.Get("Groups");
            this.spQlhO7qb2.Text = res.Get("LayoutPage");
            this.M2alq63IXf.Text = res.Get("DefineLayout");
            this.aXFlDD1Fvc.Text = res.Get("Orientation");
            this.PAxlP2fnQW.Text = res.Get("Portrait");
            this.VdZl0Rt2ji.Text = res.Get("Landscape");
            this.M8UlFsufjV.Text = res.Get("Layout");
            this.gMZlmNCgXK.Text = res.Get("Tabular");
            this.XBElaIZ0AU.Text = res.Get("Columnar");
            this.kfflHul7i0.Text = res.Get("StylePage");
            this.toglfqCB8O.Text = res.Get("Styles");
            base.J7BACWRMg1.Image = ResourceLoader.GetBitmap("reportwizard.png");
            this.GvEl90XSZl.Image = Res.GetImage(0xd0);
            this.cBUlGDFfmN.Image = Res.GetImage(0xd1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void lx6lTD0tZt()
        {
            foreach (Base base2 in base.Report.Dictionary.AllObjects)
            {
                if ((base2 is DataSourceBase) && !ReferenceEquals(base2, base.DataSource))
                {
                    (base2 as DataSourceBase).Enabled = false;
                }
            }
            ReportPage page = base.Report.Pages[0] as ReportPage;
            page.Landscape = this.VdZl0Rt2ji.Checked;
            float num = ((page.PaperWidth - page.LeftMargin) - page.RightMargin) * Units.Millimeters;
            float snapSize = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize;
            float height = page.IsImperialUnitsUsed ? (Units.Inches * 0.2f) : (Units.Millimeters * 5f);
            MyRes res = new MyRes("Forms,StandardReportWizard,Styles");
            if (this.JSZlxyEv5r.SelectedIndex != -1)
            {
                StyleCollection styles = this.WI7ly2ET0d[this.WI7ly2ET0d.IndexOf((string) this.JSZlxyEv5r.SelectedItem)];
                this.WI7ly2ET0d.Remove(styles);
                this.HQClBpfiyb.Styles = new StyleCollection();
                base.Report.Styles = styles;
                foreach (Style style in styles)
                {
                    style.Name = res.Get(style.Name);
                    style.Font = new Font(FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI().Name, style.Font.Size, style.Font.Style);
                }
            }
            TextObject obj2 = new TextObject {
                Parent = page.ReportTitle
            };
            obj2.CreateUniqueName();
            obj2.Dock = DockStyle.Fill;
            obj2.HorzAlign = HorzAlign.Center;
            obj2.VertAlign = VertAlign.Center;
            obj2.Text = base.DataSource.Alias;
            obj2.Style = res.Get("Title");
            List<Column> selectedColumns = base.SelectedColumns;
            DataBand band = page.Bands[0] as DataBand;
            band.DataSource = base.DataSource;
            if (this.gMZlmNCgXK.Checked)
            {
                float[] numArray = new float[selectedColumns.Count];
                float num4 = ((int) ((num / ((float) selectedColumns.Count)) / snapSize)) * snapSize;
                int index = 0;
                while (true)
                {
                    if (index >= selectedColumns.Count)
                    {
                        float num6 = num - (num4 * selectedColumns.Count);
                        int num7 = 0;
                        while (true)
                        {
                            if ((num7 >= selectedColumns.Count) || ((num6 - snapSize) < 0f))
                            {
                                float x = 0f;
                                int num9 = 0;
                                while (true)
                                {
                                    if (num9 >= selectedColumns.Count)
                                    {
                                        band.Height = height;
                                        band.EvenStyle = res.Get("EvenRows");
                                        page.PageHeader.Height = height + snapSize;
                                        break;
                                    }
                                    TextObject obj3 = new TextObject {
                                        Parent = band
                                    };
                                    obj3.CreateUniqueName();
                                    obj3.Bounds = new RectangleF(x, 0f, numArray[num9], height);
                                    string[] strArray = new string[] { "[", base.DataSource.Alias, ".", selectedColumns[num9].Alias, "]" };
                                    obj3.Text = string.Concat(strArray);
                                    obj3.Style = res.Get("Data");
                                    TextObject obj4 = new TextObject {
                                        Parent = page.PageHeader
                                    };
                                    obj4.CreateUniqueName();
                                    obj4.Bounds = new RectangleF(x, 0f, numArray[num9], height);
                                    obj4.Text = selectedColumns[num9].Alias;
                                    obj4.Style = res.Get("Header");
                                    x += numArray[num9];
                                    num9++;
                                }
                                break;
                            }
                            float* singlePtr1 = &(numArray[num7]);
                            singlePtr1[0] += snapSize;
                            num6 -= snapSize;
                            num7++;
                        }
                        break;
                    }
                    numArray[index] = num4;
                    index++;
                }
            }
            else
            {
                page.PageHeader = null;
                float width = 0f;
                using (TextObject obj5 = new TextObject())
                {
                    obj5.Parent = band;
                    obj5.Style = res.Get("Header");
                    for (int i = 0; i < selectedColumns.Count; i++)
                    {
                        obj5.Text = selectedColumns[i].Alias;
                        float num12 = ((int) ((obj5.CalcWidth() / snapSize) + 1f)) * snapSize;
                        if (num12 > width)
                        {
                            width = num12;
                        }
                    }
                }
                float num13 = ((int) ((num - width) / snapSize)) * snapSize;
                float y = 0f;
                int num15 = 0;
                while (true)
                {
                    if (num15 >= selectedColumns.Count)
                    {
                        band.Height = y + snapSize;
                        break;
                    }
                    TextObject obj6 = new TextObject {
                        Parent = band
                    };
                    obj6.CreateUniqueName();
                    obj6.Bounds = new RectangleF(0f, y, width, height);
                    obj6.Text = selectedColumns[num15].Alias;
                    obj6.Style = res.Get("Header");
                    TextObject obj7 = new TextObject {
                        Parent = band
                    };
                    obj7.CreateUniqueName();
                    obj7.Bounds = new RectangleF(width, y, num13, height);
                    string[] strArray2 = new string[] { "[", base.DataSource.Alias, ".", selectedColumns[num15].Alias, "]" };
                    obj7.Text = string.Concat(strArray2);
                    obj7.Style = res.Get("Data");
                    y += height;
                    num15++;
                }
            }
            if (this.Groups.Count > 0)
            {
                Base base3 = page;
                foreach (Column column in this.Groups)
                {
                    GroupHeaderBand band2 = new GroupHeaderBand {
                        Parent = base3
                    };
                    band2.CreateUniqueName();
                    band2.Height = height;
                    string[] strArray3 = new string[] { "[", base.DataSource.Alias, ".", column.Alias, "]" };
                    band2.Condition = string.Concat(strArray3);
                    band2.GroupFooter = new GroupFooterBand();
                    band2.GroupFooter.CreateUniqueName();
                    band2.GroupFooter.Height = height;
                    TextObject obj8 = new TextObject {
                        Parent = band2
                    };
                    obj8.CreateUniqueName();
                    obj8.Dock = DockStyle.Fill;
                    obj8.Text = band2.Condition;
                    obj8.Style = res.Get("Group");
                    base3 = band2;
                }
                (base3 as GroupHeaderBand).Data = band;
            }
            TextObject obj9 = new TextObject {
                Parent = page.PageFooter
            };
            obj9.CreateUniqueName();
            obj9.Dock = DockStyle.Fill;
            obj9.HorzAlign = HorzAlign.Right;
            obj9.Text = "[PageN]";
            obj9.Style = res.Get("Footer");
            page.PageFooter.Height = height;
            base.Report.Designer.SetModified(null, "ChangeReport");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NIdlSG3kUc(object  , EventArgs  )
        {
            ListViewItem item = this.YillbCnLHG.SelectedItems[0];
            int index = item.Index;
            this.YillbCnLHG.Items.Remove(item);
            this.YillbCnLHG.Items.Insert(index + 1, item);
            item.Selected = true;
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oFElNmmIW9(object  , EventArgs  )
        {
            this.paElvPUdFY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void paElvPUdFY()
        {
            if (this.JSZlxyEv5r.SelectedIndex != -1)
            {
                StyleCollection styles = this.WI7ly2ET0d[this.WI7ly2ET0d.IndexOf((string) this.JSZlxyEv5r.SelectedItem)];
                this.HQClBpfiyb.Styles = styles;
                this.HQClBpfiyb.ApplyStyles();
            }
            this.EUflQNiFw6.oARIV5pc5MC = true;
            this.EUflQNiFw6.Report = this.HQClBpfiyb;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R84l1OJqPR(object  , EventArgs  )
        {
            this.xCyl4l2vMu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rZpl8uUDJT()
        {
            this.MOVlEvBiu3.Enabled = this.KLRlesSZmr.SelectedItems.Count > 0;
            this.ig0lU88mi5.Enabled = this.YillbCnLHG.SelectedItems.Count > 0;
            bool flag = this.YillbCnLHG.SelectedItems.Count == 1;
            this.GvEl90XSZl.Enabled = flag;
            this.cBUlGDFfmN.Enabled = flag;
            if (flag)
            {
                if (this.YillbCnLHG.SelectedIndices[0] == 0)
                {
                    this.GvEl90XSZl.Enabled = false;
                }
                if (this.YillbCnLHG.SelectedIndices[0] == (this.YillbCnLHG.Items.Count - 1))
                {
                    this.cBUlGDFfmN.Enabled = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void T6elXUBQeD(object  , EventArgs  )
        {
            int index = 0;
            while (this.KLRlesSZmr.SelectedItems.Count > 0)
            {
                ListViewItem item = this.KLRlesSZmr.SelectedItems[0];
                index = item.Index;
                this.KLRlesSZmr.Items.Remove(item);
                this.YillbCnLHG.Items.Add(item);
                item.Selected = false;
            }
            if (index >= this.KLRlesSZmr.Items.Count)
            {
                index = this.KLRlesSZmr.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.KLRlesSZmr.Items.Count)
            {
                this.KLRlesSZmr.Items[index].Selected = true;
            }
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VjmlnQhhFe(object  , EventArgs  )
        {
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vYLlOpr4B2()
        {
            this.WI7ly2ET0d = new StyleSheet();
            this.WI7ly2ET0d.Load(ResourceLoader.GetStream("reportstyles.frss"));
            this.HQClBpfiyb = new Report();
            this.HQClBpfiyb.Load(ResourceLoader.GetStream("samplestylereport.frx"));
            MyRes res = new MyRes("Forms,StandardReportWizard,Styles");
            foreach (StyleCollection styles in this.WI7ly2ET0d)
            {
                styles.Name = res.Get(styles.Name);
            }
            this.JSZlxyEv5r.Items.AddRange(this.WI7ly2ET0d.ToArray());
            if (this.JSZlxyEv5r.Items.Count > 0)
            {
                this.JSZlxyEv5r.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xCyl4l2vMu()
        {
            this.YsKlKLGKs6.Report = this.gMZlmNCgXK.Checked ? this.LsaldNZir7 : this.lnul611nYG;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xHHlMpaOgp(object  , EventArgs  )
        {
            int index = 0;
            while (this.YillbCnLHG.SelectedItems.Count > 0)
            {
                ListViewItem item = this.YillbCnLHG.SelectedItems[0];
                index = item.Index;
                this.YillbCnLHG.Items.Remove(item);
                this.KLRlesSZmr.Items.Add(item);
                item.Selected = false;
            }
            if (index >= this.YillbCnLHG.Items.Count)
            {
                index = this.YillbCnLHG.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.YillbCnLHG.Items.Count)
            {
                this.YillbCnLHG.Items[index].Selected = true;
            }
            this.rZpl8uUDJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xxhllkc5N7()
        {
            this.m4fljF1sHT = new Panel();
            this.MOVlEvBiu3 = new Button();
            this.ig0lU88mi5 = new Button();
            this.GvEl90XSZl = new Button();
            this.cBUlGDFfmN = new Button();
            this.Vt7l3TQi7C = new Label();
            this.c3SlWZAunP = new Label();
            this.YillbCnLHG = new ListView();
            this.KLRlesSZmr = new ListView();
            this.sF7lw40jNq = new Label();
            this.spQlhO7qb2 = new Panel();
            this.M2alq63IXf = new Label();
            this.YsKlKLGKs6 = new tZG0y9aVEsxC0kaMa35();
            this.M8UlFsufjV = new GroupBox();
            this.XBElaIZ0AU = new RadioButton();
            this.gMZlmNCgXK = new RadioButton();
            this.aXFlDD1Fvc = new GroupBox();
            this.VdZl0Rt2ji = new RadioButton();
            this.PAxlP2fnQW = new RadioButton();
            this.kfflHul7i0 = new Panel();
            this.JSZlxyEv5r = new ListBox();
            this.toglfqCB8O = new Label();
            this.EUflQNiFw6 = new tZG0y9aVEsxC0kaMa35();
            base.NCBAt3fSMb.SuspendLayout();
            ((ISupportInitialize) base.J7BACWRMg1).BeginInit();
            base.xkFAjmZNWu.SuspendLayout();
            base.PofA3nfX37.SuspendLayout();
            this.m4fljF1sHT.SuspendLayout();
            this.spQlhO7qb2.SuspendLayout();
            this.M8UlFsufjV.SuspendLayout();
            this.aXFlDD1Fvc.SuspendLayout();
            this.kfflHul7i0.SuspendLayout();
            base.SuspendLayout();
            base.gGBAUeluIe.Click += new EventHandler(this.FxClLvgPHS);
            base.PofA3nfX37.Controls.Add(this.m4fljF1sHT);
            base.PofA3nfX37.Controls.Add(this.spQlhO7qb2);
            base.PofA3nfX37.Controls.Add(this.kfflHul7i0);
            this.m4fljF1sHT.Controls.Add(this.MOVlEvBiu3);
            this.m4fljF1sHT.Controls.Add(this.ig0lU88mi5);
            this.m4fljF1sHT.Controls.Add(this.GvEl90XSZl);
            this.m4fljF1sHT.Controls.Add(this.cBUlGDFfmN);
            this.m4fljF1sHT.Controls.Add(this.Vt7l3TQi7C);
            this.m4fljF1sHT.Controls.Add(this.c3SlWZAunP);
            this.m4fljF1sHT.Controls.Add(this.YillbCnLHG);
            this.m4fljF1sHT.Controls.Add(this.KLRlesSZmr);
            this.m4fljF1sHT.Controls.Add(this.sF7lw40jNq);
            this.m4fljF1sHT.Dock = DockStyle.Fill;
            this.m4fljF1sHT.Location = new Point(0, 0);
            this.m4fljF1sHT.Name = "panGroups";
            this.m4fljF1sHT.Size = new Size(0x1d1, 290);
            this.m4fljF1sHT.TabIndex = 4;
            this.MOVlEvBiu3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.MOVlEvBiu3.Location = new Point(0xd8, 0x40);
            this.MOVlEvBiu3.Name = "btnAddGroup";
            this.MOVlEvBiu3.Size = new Size(0x20, 0x18);
            this.MOVlEvBiu3.TabIndex = 10;
            this.MOVlEvBiu3.Text = ">";
            this.MOVlEvBiu3.UseVisualStyleBackColor = true;
            this.MOVlEvBiu3.Click += new EventHandler(this.T6elXUBQeD);
            this.ig0lU88mi5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.ig0lU88mi5.Location = new Point(0xd8, 0x58);
            this.ig0lU88mi5.Name = "btnRemoveGroup";
            this.ig0lU88mi5.Size = new Size(0x20, 0x18);
            this.ig0lU88mi5.TabIndex = 12;
            this.ig0lU88mi5.Text = "<";
            this.ig0lU88mi5.UseVisualStyleBackColor = true;
            this.ig0lU88mi5.Click += new EventHandler(this.xHHlMpaOgp);
            this.GvEl90XSZl.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.GvEl90XSZl.Location = new Point(0xd8, 0xe4);
            this.GvEl90XSZl.Name = "btnGroupUp";
            this.GvEl90XSZl.Size = new Size(0x20, 0x18);
            this.GvEl90XSZl.TabIndex = 13;
            this.GvEl90XSZl.UseVisualStyleBackColor = true;
            this.GvEl90XSZl.Click += new EventHandler(this.fB2li3D6A0);
            this.cBUlGDFfmN.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cBUlGDFfmN.Location = new Point(0xd8, 0xfc);
            this.cBUlGDFfmN.Name = "btnGroupDown";
            this.cBUlGDFfmN.Size = new Size(0x20, 0x18);
            this.cBUlGDFfmN.TabIndex = 14;
            this.cBUlGDFfmN.UseVisualStyleBackColor = true;
            this.cBUlGDFfmN.Click += new EventHandler(this.NIdlSG3kUc);
            this.Vt7l3TQi7C.AutoSize = true;
            this.Vt7l3TQi7C.Location = new Point(12, 0x2c);
            this.Vt7l3TQi7C.Name = "lblAvailableColumns1";
            this.Vt7l3TQi7C.Size = new Size(0x5f, 13);
            this.Vt7l3TQi7C.TabIndex = 9;
            this.Vt7l3TQi7C.Text = "Available columns:";
            this.c3SlWZAunP.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.c3SlWZAunP.AutoSize = true;
            this.c3SlWZAunP.Location = new Point(260, 0x2c);
            this.c3SlWZAunP.Name = "lblGroups";
            this.c3SlWZAunP.Size = new Size(0x2d, 13);
            this.c3SlWZAunP.TabIndex = 8;
            this.c3SlWZAunP.Text = "Groups:";
            this.YillbCnLHG.Anchor = AnchorStyles.Right | AnchorStyles.Bottom | AnchorStyles.Top;
            this.YillbCnLHG.HideSelection = false;
            this.YillbCnLHG.Location = new Point(260, 0x40);
            this.YillbCnLHG.Name = "lvGroups";
            this.YillbCnLHG.Size = new Size(0xc0, 0xd5);
            this.YillbCnLHG.TabIndex = 6;
            this.YillbCnLHG.UseCompatibleStateImageBehavior = false;
            this.YillbCnLHG.View = View.List;
            this.YillbCnLHG.SelectedIndexChanged += new EventHandler(this.VjmlnQhhFe);
            this.KLRlesSZmr.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.KLRlesSZmr.HideSelection = false;
            this.KLRlesSZmr.Location = new Point(12, 0x40);
            this.KLRlesSZmr.Name = "lvAvailableColumns1";
            this.KLRlesSZmr.Size = new Size(0xc0, 0xd5);
            this.KLRlesSZmr.TabIndex = 7;
            this.KLRlesSZmr.UseCompatibleStateImageBehavior = false;
            this.KLRlesSZmr.View = View.List;
            this.KLRlesSZmr.SelectedIndexChanged += new EventHandler(this.dFhl5FRZgU);
            this.sF7lw40jNq.AutoSize = true;
            this.sF7lw40jNq.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.sF7lw40jNq.Location = new Point(12, 12);
            this.sF7lw40jNq.Name = "lblCreateGroups";
            this.sF7lw40jNq.Size = new Size(0x81, 13);
            this.sF7lw40jNq.TabIndex = 5;
            this.sF7lw40jNq.Text = "Create groups (optional).";
            this.spQlhO7qb2.Controls.Add(this.M2alq63IXf);
            this.spQlhO7qb2.Controls.Add(this.YsKlKLGKs6);
            this.spQlhO7qb2.Controls.Add(this.M8UlFsufjV);
            this.spQlhO7qb2.Controls.Add(this.aXFlDD1Fvc);
            this.spQlhO7qb2.Dock = DockStyle.Fill;
            this.spQlhO7qb2.Location = new Point(0, 0);
            this.spQlhO7qb2.Name = "panLayout";
            this.spQlhO7qb2.Size = new Size(0x1d1, 290);
            this.spQlhO7qb2.TabIndex = 5;
            this.M2alq63IXf.AutoSize = true;
            this.M2alq63IXf.Location = new Point(12, 12);
            this.M2alq63IXf.Name = "lblLayout";
            this.M2alq63IXf.Size = new Size(0xe2, 13);
            this.M2alq63IXf.TabIndex = 3;
            this.M2alq63IXf.Text = "Define the paper orientation and data layout.";
            this.YsKlKLGKs6.BackColor = SystemColors.AppWorkspace;
            this.YsKlKLGKs6.oARIV5pc5MC = true;
            this.YsKlKLGKs6.Location = new Point(0xe0, 40);
            this.YsKlKLGKs6.Name = "pnPreview";
            this.YsKlKLGKs6.Size = new Size(0xe4, 0xec);
            this.YsKlKLGKs6.TabIndex = 2;
            this.YsKlKLGKs6.Text = "sampleReportControl1";
            this.M8UlFsufjV.Controls.Add(this.XBElaIZ0AU);
            this.M8UlFsufjV.Controls.Add(this.gMZlmNCgXK);
            this.M8UlFsufjV.Location = new Point(12, 0x70);
            this.M8UlFsufjV.Name = "gbLayout";
            this.M8UlFsufjV.Size = new Size(200, 0x48);
            this.M8UlFsufjV.TabIndex = 1;
            this.M8UlFsufjV.TabStop = false;
            this.M8UlFsufjV.Text = "Layout";
            this.XBElaIZ0AU.AutoSize = true;
            this.XBElaIZ0AU.Location = new Point(12, 0x2c);
            this.XBElaIZ0AU.Name = "rbColumnar";
            this.XBElaIZ0AU.Size = new Size(70, 0x11);
            this.XBElaIZ0AU.TabIndex = 1;
            this.XBElaIZ0AU.Text = "Columnar";
            this.XBElaIZ0AU.UseVisualStyleBackColor = true;
            this.XBElaIZ0AU.CheckedChanged += new EventHandler(this.R84l1OJqPR);
            this.gMZlmNCgXK.AutoSize = true;
            this.gMZlmNCgXK.Checked = true;
            this.gMZlmNCgXK.Location = new Point(12, 20);
            this.gMZlmNCgXK.Name = "rbTabular";
            this.gMZlmNCgXK.Size = new Size(0x3d, 0x11);
            this.gMZlmNCgXK.TabIndex = 0;
            this.gMZlmNCgXK.TabStop = true;
            this.gMZlmNCgXK.Text = "Tabular";
            this.gMZlmNCgXK.UseVisualStyleBackColor = true;
            this.gMZlmNCgXK.CheckedChanged += new EventHandler(this.R84l1OJqPR);
            this.aXFlDD1Fvc.Controls.Add(this.VdZl0Rt2ji);
            this.aXFlDD1Fvc.Controls.Add(this.PAxlP2fnQW);
            this.aXFlDD1Fvc.Location = new Point(12, 0x24);
            this.aXFlDD1Fvc.Name = "gbOrientation";
            this.aXFlDD1Fvc.Size = new Size(200, 0x48);
            this.aXFlDD1Fvc.TabIndex = 0;
            this.aXFlDD1Fvc.TabStop = false;
            this.aXFlDD1Fvc.Text = "Paper orientation";
            this.VdZl0Rt2ji.AutoSize = true;
            this.VdZl0Rt2ji.Location = new Point(12, 0x2c);
            this.VdZl0Rt2ji.Name = "rbLandscape";
            this.VdZl0Rt2ji.Size = new Size(0x4c, 0x11);
            this.VdZl0Rt2ji.TabIndex = 1;
            this.VdZl0Rt2ji.Text = "Landscape";
            this.VdZl0Rt2ji.UseVisualStyleBackColor = true;
            this.PAxlP2fnQW.AutoSize = true;
            this.PAxlP2fnQW.Checked = true;
            this.PAxlP2fnQW.Location = new Point(12, 20);
            this.PAxlP2fnQW.Name = "rbPortrait";
            this.PAxlP2fnQW.Size = new Size(0x3d, 0x11);
            this.PAxlP2fnQW.TabIndex = 0;
            this.PAxlP2fnQW.TabStop = true;
            this.PAxlP2fnQW.Text = "Portrait";
            this.PAxlP2fnQW.UseVisualStyleBackColor = true;
            this.kfflHul7i0.Controls.Add(this.JSZlxyEv5r);
            this.kfflHul7i0.Controls.Add(this.toglfqCB8O);
            this.kfflHul7i0.Controls.Add(this.EUflQNiFw6);
            this.kfflHul7i0.Dock = DockStyle.Fill;
            this.kfflHul7i0.Location = new Point(0, 0);
            this.kfflHul7i0.Name = "panStyle";
            this.kfflHul7i0.Size = new Size(0x1d1, 290);
            this.kfflHul7i0.TabIndex = 6;
            this.JSZlxyEv5r.FormattingEnabled = true;
            this.JSZlxyEv5r.IntegralHeight = false;
            this.JSZlxyEv5r.Location = new Point(12, 40);
            this.JSZlxyEv5r.Name = "lbStyles";
            this.JSZlxyEv5r.Size = new Size(0xe4, 0xec);
            this.JSZlxyEv5r.TabIndex = 2;
            this.JSZlxyEv5r.SelectedIndexChanged += new EventHandler(this.oFElNmmIW9);
            this.toglfqCB8O.AutoSize = true;
            this.toglfqCB8O.Location = new Point(12, 12);
            this.toglfqCB8O.Name = "lblStyles";
            this.toglfqCB8O.Size = new Size(0x76, 13);
            this.toglfqCB8O.TabIndex = 1;
            this.toglfqCB8O.Text = "Select the report style.";
            this.EUflQNiFw6.BackColor = SystemColors.AppWorkspace;
            this.EUflQNiFw6.Location = new Point(0xfc, 40);
            this.EUflQNiFw6.Name = "pnStylePreview";
            this.EUflQNiFw6.Size = new Size(200, 0xec);
            this.EUflQNiFw6.TabIndex = 0;
            this.EUflQNiFw6.Text = "sampleReportControl1";
            this.EUflQNiFw6.Zoom = 0.75f;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1d1, 0x193);
            base.Name = "StandardReportWizardForm";
            base.FormClosed += new FormClosedEventHandler(this.aVwlsTWXlE);
            base.NCBAt3fSMb.ResumeLayout(false);
            base.NCBAt3fSMb.PerformLayout();
            ((ISupportInitialize) base.J7BACWRMg1).EndInit();
            base.xkFAjmZNWu.ResumeLayout(false);
            base.PofA3nfX37.ResumeLayout(false);
            this.m4fljF1sHT.ResumeLayout(false);
            this.m4fljF1sHT.PerformLayout();
            this.spQlhO7qb2.ResumeLayout(false);
            this.spQlhO7qb2.PerformLayout();
            this.M8UlFsufjV.ResumeLayout(false);
            this.M8UlFsufjV.PerformLayout();
            this.aXFlDD1Fvc.ResumeLayout(false);
            this.aXFlDD1Fvc.PerformLayout();
            this.kfflHul7i0.ResumeLayout(false);
            this.kfflHul7i0.PerformLayout();
            base.ResumeLayout(false);
        }

        private List<Column> Groups
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                List<Column> list = new List<Column>();
                foreach (ListViewItem item in this.YillbCnLHG.Items)
                {
                    list.Add(item.Tag as Column);
                }
                return list;
            }
        }
    }
}

