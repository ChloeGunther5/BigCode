namespace HNCpsJ6UfIaKJI38iMu
{
    using adq9IZH2vxTyCUdNvhu;
    using f1c5Jcx6oY6s5ScIhtG;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.MSChart;
    using FastReport.Utils;
    using FcIOrvA3bLpxsU0BhAo;
    using sfX0NZxsd3TPKiYoKi4;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;
    using TUOGDMh9BlSK38iyGD;

    internal class xcNv116MMe6ZKbj7nnu : BaseDialogForm
    {
        private MSChartObject lUa2iVVmjvs;
        private MSChartObject vWe2ioVHsiY;
        private YqqrNIHfAEql22KhEVQ zyM2ipybHk6;
        private kbtMTBAIZx5si43DZI8 ugm2iYt7mCB;
        private IContainer kml2iAk0iWd;
        private Button Ckx2ilaVPEM;
        private Button HhM2ikRHGI6;
        private Button Qot2i84DDJE;
        private Button RR02i5oo7ai;
        private TreeView Wr72in5cLTN;
        private Panel wmS2iXf9ntP;
        private PageControl stl2iMg4bjS;
        private PageControlPage IfX2iidGVGm;
        private Label s1h2iSsl180;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public xcNv116MMe6ZKbj7nnu()
        {
            this.yh02iZnxLk0();
            this.ULE2MHxRoGi();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a4M2MuvHaqm()
        {
            this.wmS2iXf9ntP.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void B1G2iICS1sa(MSChartObject  )
        {
            this.lUa2iVVmjvs =  ;
            this.vWe2ioVHsiY = new MSChartObject();
            this.vWe2ioVHsiY.AssignAll(this.lUa2iVVmjvs);
            for (int i = 0; i < this.lUa2iVVmjvs.Series.Count; i++)
            {
                this.vWe2ioVHsiY.Series[i].Name = this.lUa2iVVmjvs.Series[i].Name;
            }
            this.vWe2ioVHsiY.SetReport(this.lUa2iVVmjvs.Report);
            this.ntB2MPOReCC( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.kml2iAk0iWd != null))
            {
                this.kml2iAk0iWd.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dpk2Mf7vtJ8(object  )
        {
            if (!(  is MSChartObject))
            {
                if (this.ugm2iYt7mCB == null)
                {
                    this.ugm2iYt7mCB = new kbtMTBAIZx5si43DZI8();
                    this.ugm2iYt7mCB.Location = new Point(this.stl2iMg4bjS.Right + this.stl2iMg4bjS.Left, this.stl2iMg4bjS.Top);
                    this.ugm2iYt7mCB.Parent = this;
                    this.ugm2iYt7mCB.rKs2b1723AG(new EventHandler(this.W3s2Myl1NP4));
                }
                if (this.zyM2ipybHk6 != null)
                {
                    this.zyM2ipybHk6.Hide();
                }
                this.ugm2iYt7mCB.Series =   as MSChartSeries;
                this.ugm2iYt7mCB.Show();
            }
            else
            {
                if (this.zyM2ipybHk6 == null)
                {
                    this.zyM2ipybHk6 = new YqqrNIHfAEql22KhEVQ();
                    this.zyM2ipybHk6.Location = new Point(this.stl2iMg4bjS.Right + this.stl2iMg4bjS.Left, this.stl2iMg4bjS.Top);
                    this.zyM2ipybHk6.Parent = this;
                    this.zyM2ipybHk6.Chart = this.JXq2i2SmJI1();
                    this.zyM2ipybHk6.tPtxdIFGPS(new EventHandler(this.W3s2Myl1NP4));
                }
                if (this.ugm2iYt7mCB != null)
                {
                    this.ugm2iYt7mCB.Hide();
                }
                this.zyM2ipybHk6.i5lPi1Seja();
                this.zyM2ipybHk6.Show();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MSChartObject JXq2i2SmJI1() => 
            this.vWe2ioVHsiY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Kkg2MxSrj3H(object  , TreeViewEventArgs  )
        {
            object tag = this.Wr72in5cLTN.SelectedNode.Tag;
            this.Qot2i84DDJE.Enabled = tag is MSChartSeries;
            this.HhM2ikRHGI6.Enabled = (tag is MSChartSeries) && (this.Wr72in5cLTN.SelectedNode.Index > 0);
            this.Ckx2ilaVPEM.Enabled = (tag is MSChartSeries) && (this.Wr72in5cLTN.SelectedNode.Index < (this.Wr72in5cLTN.SelectedNode.Parent.Nodes.Count - 1));
            this.Dpk2Mf7vtJ8(tag);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,ChartEditor");
            this.Text = res.Get("");
            this.s1h2iSsl180.Text = res.Get("Hint");
            this.RR02i5oo7ai.Text = res.Get("Add");
            this.Qot2i84DDJE.Text = res.Get("Delete");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ntB2MPOReCC(object  )
        {
            this.Wr72in5cLTN.Nodes.Clear();
            TreeNode node = this.Wr72in5cLTN.Nodes.Add(Res.Get("Forms,ChartEditor,Chart"));
            node.Tag = this.JXq2i2SmJI1();
            foreach (MSChartSeries series in this.JXq2i2SmJI1().Series)
            {
                yNOjT1xHDWeC0vWCsF0 sf = XAe9yjzMcmReXgsJ8b.BqK5LJwuNo(series.SeriesSettings.ChartType);
                TreeNode node2 = node.Nodes.Add(series.SeriesSettings.Name + " (" + Res.Get("Forms,ChartGallery,Series," + sf.ulR5EeXdtv) + ")");
                node2.Tag = series;
                node2.ImageIndex = sf.jHT59ot7bk;
                node2.SelectedImageIndex = node2.ImageIndex;
                if (ReferenceEquals(series,  ))
                {
                    this.Wr72in5cLTN.SelectedNode = node2;
                }
            }
            node.Expand();
            if (ReferenceEquals(this.JXq2i2SmJI1(),  ))
            {
                this.Wr72in5cLTN.SelectedNode = node;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void s8u2MdySmAZ(object  , EventArgs  )
        {
            MSChartSeries tag = this.Wr72in5cLTN.SelectedNode.Tag as MSChartSeries;
            string chartArea = tag.SeriesSettings.ChartArea;
            if (chartArea != "Default")
            {
                ChartArea item = this.JXq2i2SmJI1().Chart.ChartAreas.FindByName(chartArea);
                this.JXq2i2SmJI1().Chart.ChartAreas.Remove(item);
                item.Dispose();
            }
            else if (this.JXq2i2SmJI1().Chart.ChartAreas.Count > 1)
            {
                ChartArea item = this.JXq2i2SmJI1().Chart.ChartAreas.FindByName(chartArea);
                this.JXq2i2SmJI1().Chart.ChartAreas.Remove(item);
                item.Dispose();
                this.JXq2i2SmJI1().Chart.ChartAreas[0].Name = "Default";
            }
            this.JXq2i2SmJI1().DeleteSeries(this.JXq2i2SmJI1().Series.IndexOf(tag));
            this.ntB2MPOReCC(this.JXq2i2SmJI1());
            this.a4M2MuvHaqm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void scd2Mc7ceKn(object  , PaintEventArgs  )
        {
            try
            {
                this.JXq2i2SmJI1().Chart.Printing.PrintPaint( .Graphics, this.wmS2iXf9ntP.DisplayRectangle);
            }
            catch (Exception exception)
            {
                 .Graphics.ResetClip();
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                     .Graphics.DrawString(exception.Message, this.Font, Brushes.Red, this.wmS2iXf9ntP.DisplayRectangle, format);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t412MJk2ctY(object  , MouseEventArgs  )
        {
            Chart chart = this.JXq2i2SmJI1().Chart;
            chart.Size = this.wmS2iXf9ntP.Size;
            HitTestResult result = chart.HitTest( .X,  .Y);
            switch (result.ChartElementType)
            {
                case ChartElementType.Title:
                    this.zyM2ipybHk6.p7Exe7d2W5(6);
                    this.Wr72in5cLTN.SelectedNode = this.Wr72in5cLTN.Nodes[0];
                    break;

                case ChartElementType.PlottingArea:
                    this.zyM2ipybHk6.p7Exe7d2W5(2);
                    this.Wr72in5cLTN.SelectedNode = this.Wr72in5cLTN.Nodes[0];
                    return;

                case ChartElementType.Axis:
                case ChartElementType.TickMarks:
                case ChartElementType.Gridlines:
                case ChartElementType.StripLines:
                case ChartElementType.AxisLabelImage:
                case ChartElementType.AxisLabels:
                case ChartElementType.AxisTitle:
                    this.zyM2ipybHk6.p7Exe7d2W5(4);
                    this.Wr72in5cLTN.SelectedNode = this.Wr72in5cLTN.Nodes[0];
                    return;

                case ChartElementType.ScrollBarThumbTracker:
                case ChartElementType.ScrollBarSmallDecrement:
                case ChartElementType.ScrollBarSmallIncrement:
                case ChartElementType.ScrollBarLargeDecrement:
                case ChartElementType.ScrollBarLargeIncrement:
                case ChartElementType.ScrollBarZoomReset:
                    break;

                case ChartElementType.DataPoint:
                case ChartElementType.DataPointLabel:
                    foreach (TreeNode node in this.Wr72in5cLTN.Nodes[0].Nodes)
                    {
                        if (ReferenceEquals((node.Tag as MSChartSeries).SeriesSettings, result.Series))
                        {
                            this.Wr72in5cLTN.SelectedNode = node;
                            break;
                        }
                    }
                    break;

                case ChartElementType.LegendArea:
                case ChartElementType.LegendTitle:
                case ChartElementType.LegendHeader:
                case ChartElementType.LegendItem:
                    this.zyM2ipybHk6.p7Exe7d2W5(5);
                    this.Wr72in5cLTN.SelectedNode = this.Wr72in5cLTN.Nodes[0];
                    return;

                default:
                    return;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Tq42MBm9nIR(object  , EventArgs  )
        {
            MSChartSeries tag = this.Wr72in5cLTN.SelectedNode.Tag as MSChartSeries;
            Series seriesSettings = tag.SeriesSettings;
            int index = this.JXq2i2SmJI1().Series.IndexOf(tag);
            this.JXq2i2SmJI1().Series.RemoveAt(index);
            this.JXq2i2SmJI1().Chart.Series.RemoveAt(index);
            this.JXq2i2SmJI1().Series.Insert(index + 1, tag);
            this.JXq2i2SmJI1().Chart.Series.Insert(index + 1, seriesSettings);
            this.ntB2MPOReCC(tag);
            this.a4M2MuvHaqm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tYY2MQlv6xl(object  , EventArgs  )
        {
            using (lL8cSbYGhIkyUpOeXr xr = new lL8cSbYGhIkyUpOeXr())
            {
                if (xr.ShowDialog() == DialogResult.OK)
                {
                    ChartArea item = this.JXq2i2SmJI1().Chart.ChartAreas[0];
                    bool flag = ((xr.H1I5M1E6b8() == SeriesChartType.Pie) || ((xr.H1I5M1E6b8() == SeriesChartType.Doughnut) || ((xr.H1I5M1E6b8() == SeriesChartType.Funnel) || ((xr.H1I5M1E6b8() == SeriesChartType.Pyramid) || ((xr.H1I5M1E6b8() == SeriesChartType.Kagi) || ((xr.H1I5M1E6b8() == SeriesChartType.Renko) || (xr.H1I5M1E6b8() == SeriesChartType.PointAndFigure))))))) || (xr.H1I5M1E6b8() == SeriesChartType.ThreeLineBreak);
                    if ((xr.iKn5SpujNf() || flag) && (this.JXq2i2SmJI1().Series.Count > 0))
                    {
                        item = new ChartArea();
                        this.JXq2i2SmJI1().Chart.ChartAreas.Add(item);
                    }
                    MSChartSeries series = this.JXq2i2SmJI1().AddSeries(xr.H1I5M1E6b8());
                    series.SeriesSettings.ChartArea = item.Name;
                    series.yMb0HBsTjD();
                    this.ntB2MPOReCC(series);
                    this.a4M2MuvHaqm();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ULE2MHxRoGi()
        {
            this.HhM2ikRHGI6.Image = Res.GetImage(0xd0);
            this.Ckx2ilaVPEM.Image = Res.GetImage(0xd1);
            this.Wr72in5cLTN.ImageList = XAe9yjzMcmReXgsJ8b.DlK5tNOjTO;
            object[] parameters = new object[] { ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true };
            this.wmS2iXf9ntP.GetType().GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(this.wmS2iXf9ntP, parameters);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VQx2M62rMnI(object  , EventArgs  )
        {
            MSChartSeries tag = this.Wr72in5cLTN.SelectedNode.Tag as MSChartSeries;
            Series seriesSettings = tag.SeriesSettings;
            int index = this.JXq2i2SmJI1().Series.IndexOf(tag);
            this.JXq2i2SmJI1().Series.RemoveAt(index);
            this.JXq2i2SmJI1().Chart.Series.RemoveAt(index);
            this.JXq2i2SmJI1().Series.Insert(index - 1, tag);
            this.JXq2i2SmJI1().Chart.Series.Insert(index - 1, seriesSettings);
            this.ntB2MPOReCC(tag);
            this.a4M2MuvHaqm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W3s2Myl1NP4(object  , EventArgs  )
        {
            this.a4M2MuvHaqm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xgL2MrkILxZ(object  , EventArgs  )
        {
            this.Wr72in5cLTN.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xOF2MzZhisS(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.lUa2iVVmjvs.AssignAll(this.JXq2i2SmJI1());
                for (int i = 0; i < this.lUa2iVVmjvs.Series.Count; i++)
                {
                    this.lUa2iVVmjvs.Series[i].SetName(this.JXq2i2SmJI1().Series[i].Name);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yh02iZnxLk0()
        {
            this.Ckx2ilaVPEM = new Button();
            this.HhM2ikRHGI6 = new Button();
            this.Qot2i84DDJE = new Button();
            this.RR02i5oo7ai = new Button();
            this.Wr72in5cLTN = new TreeView();
            this.wmS2iXf9ntP = new Panel();
            this.stl2iMg4bjS = new PageControl();
            this.IfX2iidGVGm = new PageControlPage();
            this.s1h2iSsl180 = new Label();
            this.stl2iMg4bjS.SuspendLayout();
            this.IfX2iidGVGm.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x274, 0x210);
            base.btnCancel.Location = new Point(0x2c4, 0x210);
            this.Ckx2ilaVPEM.Location = new Point(280, 0xd8);
            this.Ckx2ilaVPEM.Name = "btnDown";
            this.Ckx2ilaVPEM.Size = new Size(0x18, 0x17);
            this.Ckx2ilaVPEM.TabIndex = 11;
            this.Ckx2ilaVPEM.Text = " ";
            this.Ckx2ilaVPEM.UseVisualStyleBackColor = true;
            this.Ckx2ilaVPEM.Click += new EventHandler(this.Tq42MBm9nIR);
            this.HhM2ikRHGI6.Location = new Point(0xfc, 0xd8);
            this.HhM2ikRHGI6.Name = "btnUp";
            this.HhM2ikRHGI6.Size = new Size(0x18, 0x17);
            this.HhM2ikRHGI6.TabIndex = 10;
            this.HhM2ikRHGI6.Text = " ";
            this.HhM2ikRHGI6.UseVisualStyleBackColor = true;
            this.HhM2ikRHGI6.Click += new EventHandler(this.VQx2M62rMnI);
            this.Qot2i84DDJE.Location = new Point(0x60, 0xd8);
            this.Qot2i84DDJE.Name = "btnDelete";
            this.Qot2i84DDJE.Size = new Size(0x4b, 0x17);
            this.Qot2i84DDJE.TabIndex = 9;
            this.Qot2i84DDJE.Text = "Delete";
            this.Qot2i84DDJE.UseVisualStyleBackColor = true;
            this.Qot2i84DDJE.Click += new EventHandler(this.s8u2MdySmAZ);
            this.RR02i5oo7ai.Location = new Point(0x10, 0xd8);
            this.RR02i5oo7ai.Name = "btnAdd";
            this.RR02i5oo7ai.Size = new Size(0x4b, 0x17);
            this.RR02i5oo7ai.TabIndex = 8;
            this.RR02i5oo7ai.Text = "Add...";
            this.RR02i5oo7ai.UseVisualStyleBackColor = true;
            this.RR02i5oo7ai.Click += new EventHandler(this.tYY2MQlv6xl);
            this.Wr72in5cLTN.HideSelection = false;
            this.Wr72in5cLTN.Location = new Point(0x10, 0x24);
            this.Wr72in5cLTN.Name = "tvChart";
            this.Wr72in5cLTN.ShowRootLines = false;
            this.Wr72in5cLTN.Size = new Size(0x120, 0xa8);
            this.Wr72in5cLTN.TabIndex = 12;
            this.Wr72in5cLTN.AfterSelect += new TreeViewEventHandler(this.Kkg2MxSrj3H);
            this.wmS2iXf9ntP.Cursor = Cursors.Hand;
            this.wmS2iXf9ntP.Location = new Point(0x10, 0xfc);
            this.wmS2iXf9ntP.Name = "pnSample";
            this.wmS2iXf9ntP.Size = new Size(0x120, 0xe8);
            this.wmS2iXf9ntP.TabIndex = 13;
            this.wmS2iXf9ntP.Paint += new PaintEventHandler(this.scd2Mc7ceKn);
            this.wmS2iXf9ntP.MouseDown += new MouseEventHandler(this.t412MJk2ctY);
            this.stl2iMg4bjS.Controls.Add(this.IfX2iidGVGm);
            this.stl2iMg4bjS.Location = new Point(12, 12);
            this.stl2iMg4bjS.Name = "pcSeries";
            this.stl2iMg4bjS.SelectorWidth = 1;
            this.stl2iMg4bjS.Size = new Size(0x144, 0x1f8);
            this.stl2iMg4bjS.TabIndex = 14;
            this.stl2iMg4bjS.Text = "pageControl1";
            this.IfX2iidGVGm.BackColor = SystemColors.Window;
            this.IfX2iidGVGm.Controls.Add(this.s1h2iSsl180);
            this.IfX2iidGVGm.Controls.Add(this.Wr72in5cLTN);
            this.IfX2iidGVGm.Controls.Add(this.wmS2iXf9ntP);
            this.IfX2iidGVGm.Controls.Add(this.HhM2ikRHGI6);
            this.IfX2iidGVGm.Controls.Add(this.Ckx2ilaVPEM);
            this.IfX2iidGVGm.Controls.Add(this.Qot2i84DDJE);
            this.IfX2iidGVGm.Controls.Add(this.RR02i5oo7ai);
            this.IfX2iidGVGm.Dock = DockStyle.Fill;
            this.IfX2iidGVGm.Location = new Point(1, 1);
            this.IfX2iidGVGm.Name = "pageControlPage1";
            this.IfX2iidGVGm.Size = new Size(0x142, 0x1f6);
            this.IfX2iidGVGm.TabIndex = 0;
            this.IfX2iidGVGm.Text = "Page1";
            this.s1h2iSsl180.AutoSize = true;
            this.s1h2iSsl180.Location = new Point(0x10, 12);
            this.s1h2iSsl180.Name = "lblHint";
            this.s1h2iSsl180.Size = new Size(0xb6, 13);
            this.s1h2iSsl180.TabIndex = 14;
            this.s1h2iSsl180.Text = "Click an item to set up its properties.";
            base.AcceptButton = null;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x31a, 0x232);
            base.Controls.Add(this.stl2iMg4bjS);
            base.Name = "MSChartObjectEditorForm";
            this.Text = "Chart Editor";
            base.Shown += new EventHandler(this.xgL2MrkILxZ);
            base.FormClosed += new FormClosedEventHandler(this.xOF2MzZhisS);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.stl2iMg4bjS, 0);
            this.stl2iMg4bjS.ResumeLayout(false);
            this.IfX2iidGVGm.ResumeLayout(false);
            this.IfX2iidGVGm.PerformLayout();
            base.ResumeLayout(false);
        }
    }
}

