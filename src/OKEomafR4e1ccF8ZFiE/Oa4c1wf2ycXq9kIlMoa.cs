namespace OKEomafR4e1ccF8ZFiE
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class Oa4c1wf2ycXq9kIlMoa : BaseDialogForm
    {
        private IContainer kpKICJrFBUQ;
        private DataTreeView dDXICzI1gsf;
        private Label lSwIjZyrjuq;
        private TextBoxButton WTIIj25tTYh;
        private Label r8rIjIsNGwQ;
        private DataColumnComboBox fWuIjgpfRt8;
        private RadioButton J6GIjV0JfVt;
        private RadioButton xSuIjok5pYW;
        private RadioButton CyUIjpCUJr5;
        private RadioButton IqXIjY1tFfo;
        private RadioButton XfbIjA7LxjE;
        private RadioButton mV8IjljvUh9;
        private LabelLine vIlIjkmB13E;
        private LabelLine rKwIj8xwc6n;
        private LabelLine Pl3Ij5mM1fn;
        private DataColumnComboBox yrwIjny8DMg;
        private DataColumnComboBox qdQIjXGK8P2;
        private PageControl v3XIjMlMhOb;
        private PageControlPage Fl1IjimVLGH;
        private PageControlPage zV3IjSfTokp;
        private PageControlPage yJfIj7vomqe;
        private Panel xvIIj4DVLci;
        private Panel l5nIj19BDl7;
        private Panel qUxIjODoxbg;
        private DataBand GKsIjvs8D0U;
        private bool DZbIjNfHi9P;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Oa4c1wf2ycXq9kIlMoa(DataBand  )
        {
            this.GKsIjvs8D0U =  ;
            this.QSVICqFA88a();
            this.Localize();
            this.fLNICf684wx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.kpKICJrFBUQ != null))
            {
                this.kpKICJrFBUQ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fLNICf684wx()
        {
            this.DZbIjNfHi9P = true;
            this.WTIIj25tTYh.Image = Res.GetImage(0x34);
            this.dDXICzI1gsf.CreateNodes(this.GKsIjvs8D0U.Report.Dictionary);
            this.dDXICzI1gsf.SelectedItem = (this.GKsIjvs8D0U.DataSource == null) ? "" : this.GKsIjvs8D0U.DataSource.xtKhMU1j9b();
            this.dDXICzI1gsf.Visible = this.dDXICzI1gsf.Nodes.Count > 1;
            this.r8rIjIsNGwQ.Visible = !this.dDXICzI1gsf.Visible;
            this.uF6ICKByKC1(this.GKsIjvs8D0U.DataSource, false);
            this.WTIIj25tTYh.Text = this.GKsIjvs8D0U.Filter;
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gHvICQZbvMA()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.GKsIjvs8D0U.DataSource = (this.dDXICzI1gsf.SelectedNode == null) ? null : (this.dDXICzI1gsf.SelectedNode.Tag as DataSourceBase);
                this.w0QICadL3gT();
                this.GKsIjvs8D0U.Filter = this.WTIIj25tTYh.Text;
            }
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DataColumnComboBox[] h0xIC64LbuQ() => 
            new DataColumnComboBox[] { this.fWuIjgpfRt8, this.qdQIjXGK8P2, this.yrwIjny8DMg };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KiKICmYdoN1(object  , TreeViewEventArgs  )
        {
            if (!this.DZbIjNfHi9P)
            {
                DataSourceBase tag = this.dDXICzI1gsf.SelectedNode.Tag as DataSourceBase;
                this.uF6ICKByKC1(tag, true);
            }
            this.DZbIjNfHi9P = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,DataBandEditor");
            this.Text = res.Get("");
            this.Fl1IjimVLGH.Text = res.Get("DataSource");
            this.r8rIjIsNGwQ.Text = res.Get("NoData");
            this.zV3IjSfTokp.Text = res.Get("Sort");
            this.Pl3Ij5mM1fn.Text = res.Get("SortBy");
            this.rKwIj8xwc6n.Text = res.Get("ThenBy");
            this.vIlIjkmB13E.Text = res.Get("ThenBy");
            for (int i = 0; i < this.ThpICynOy1q().Length; i++)
            {
                this.ThpICynOy1q()[i].Text = res.Get("Ascending");
                this.SOTICr7NcfH()[i].Text = res.Get("Descending");
            }
            this.yJfIj7vomqe.Text = res.Get("Filter");
            this.lSwIjZyrjuq.Text = res.Get("Expression");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mURICPcuvY2(object  , EventArgs  )
        {
            this.WTIIj25tTYh.Text = Editors.EditExpression(this.Report, this.WTIIj25tTYh.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o3WIC0njVPk(object  , TreeNodeMouseClickEventArgs  )
        {
            base.DialogResult = DialogResult.OK;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P66ICxyMEBV(object  , FormClosedEventArgs  )
        {
            this.gHvICQZbvMA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QSVICqFA88a()
        {
            this.kpKICJrFBUQ = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Oa4c1wf2ycXq9kIlMoa));
            this.dDXICzI1gsf = new DataTreeView();
            this.r8rIjIsNGwQ = new Label();
            this.yrwIjny8DMg = new DataColumnComboBox();
            this.vIlIjkmB13E = new LabelLine();
            this.IqXIjY1tFfo = new RadioButton();
            this.J6GIjV0JfVt = new RadioButton();
            this.qdQIjXGK8P2 = new DataColumnComboBox();
            this.rKwIj8xwc6n = new LabelLine();
            this.XfbIjA7LxjE = new RadioButton();
            this.xSuIjok5pYW = new RadioButton();
            this.fWuIjgpfRt8 = new DataColumnComboBox();
            this.Pl3Ij5mM1fn = new LabelLine();
            this.mV8IjljvUh9 = new RadioButton();
            this.CyUIjpCUJr5 = new RadioButton();
            this.lSwIjZyrjuq = new Label();
            this.WTIIj25tTYh = new TextBoxButton();
            this.v3XIjMlMhOb = new PageControl();
            this.Fl1IjimVLGH = new PageControlPage();
            this.zV3IjSfTokp = new PageControlPage();
            this.xvIIj4DVLci = new Panel();
            this.l5nIj19BDl7 = new Panel();
            this.qUxIjODoxbg = new Panel();
            this.yJfIj7vomqe = new PageControlPage();
            this.v3XIjMlMhOb.SuspendLayout();
            this.Fl1IjimVLGH.SuspendLayout();
            this.zV3IjSfTokp.SuspendLayout();
            this.xvIIj4DVLci.SuspendLayout();
            this.l5nIj19BDl7.SuspendLayout();
            this.qUxIjODoxbg.SuspendLayout();
            this.yJfIj7vomqe.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x170, 0xf6);
            base.btnOk.TabIndex = 1;
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x1c0, 0xf6);
            base.btnCancel.TabIndex = 2;
            this.dDXICzI1gsf.Dock = DockStyle.Fill;
            this.dDXICzI1gsf.ExpandedNodes = (List<string>) manager.GetObject("tvDataSource.ExpandedNodes");
            this.dDXICzI1gsf.HideSelection = false;
            this.dDXICzI1gsf.ImageIndex = 0;
            this.dDXICzI1gsf.Location = new Point(3, 3);
            this.dDXICzI1gsf.Name = "tvDataSource";
            this.dDXICzI1gsf.SelectedImageIndex = 0;
            this.dDXICzI1gsf.ShowColumns = false;
            this.dDXICzI1gsf.ShowDataSources = true;
            this.dDXICzI1gsf.ShowEnabledOnly = true;
            this.dDXICzI1gsf.ShowNone = true;
            this.dDXICzI1gsf.ShowParameters = false;
            this.dDXICzI1gsf.ShowRelations = false;
            this.dDXICzI1gsf.ShowTotals = false;
            this.dDXICzI1gsf.ShowVariables = false;
            this.dDXICzI1gsf.Size = new Size(0x170, 0xd4);
            this.dDXICzI1gsf.TabIndex = 0;
            this.dDXICzI1gsf.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(this.o3WIC0njVPk);
            this.dDXICzI1gsf.AfterSelect += new TreeViewEventHandler(this.KiKICmYdoN1);
            this.r8rIjIsNGwQ.Dock = DockStyle.Fill;
            this.r8rIjIsNGwQ.Location = new Point(3, 3);
            this.r8rIjIsNGwQ.Name = "lblNoData";
            this.r8rIjIsNGwQ.Padding = new Padding(20);
            this.r8rIjIsNGwQ.Size = new Size(0x170, 0xd4);
            this.r8rIjIsNGwQ.TabIndex = 1;
            this.r8rIjIsNGwQ.Text = "NoData";
            this.r8rIjIsNGwQ.TextAlign = ContentAlignment.MiddleCenter;
            this.yrwIjny8DMg.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.yrwIjny8DMg.Location = new Point(0x10, 0x22);
            this.yrwIjny8DMg.Name = "cbxSort3";
            this.yrwIjny8DMg.Size = new Size(0xcb, 0x15);
            this.yrwIjny8DMg.TabIndex = 0;
            this.vIlIjkmB13E.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.vIlIjkmB13E.ForeColor = SystemColors.ControlText;
            this.vIlIjkmB13E.Location = new Point(0x10, 4);
            this.vIlIjkmB13E.Name = "lblSort3";
            this.vIlIjkmB13E.Size = new Size(0x156, 0x10);
            this.vIlIjkmB13E.TabIndex = 1;
            this.vIlIjkmB13E.Text = "Then by";
            this.IqXIjY1tFfo.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.IqXIjY1tFfo.Location = new Point(0xeb, 0x1b);
            this.IqXIjY1tFfo.Name = "rbSortAsc3";
            this.IqXIjY1tFfo.Size = new Size(120, 0x11);
            this.IqXIjY1tFfo.TabIndex = 2;
            this.IqXIjY1tFfo.TabStop = true;
            this.IqXIjY1tFfo.Text = "Ascending";
            this.IqXIjY1tFfo.UseVisualStyleBackColor = true;
            this.J6GIjV0JfVt.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.J6GIjV0JfVt.Location = new Point(0xeb, 0x2f);
            this.J6GIjV0JfVt.Name = "rbSortDesc3";
            this.J6GIjV0JfVt.Size = new Size(120, 0x11);
            this.J6GIjV0JfVt.TabIndex = 2;
            this.J6GIjV0JfVt.TabStop = true;
            this.J6GIjV0JfVt.Text = "Descending";
            this.J6GIjV0JfVt.UseVisualStyleBackColor = true;
            this.qdQIjXGK8P2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.qdQIjXGK8P2.Location = new Point(0x10, 0x20);
            this.qdQIjXGK8P2.Name = "cbxSort2";
            this.qdQIjXGK8P2.Size = new Size(0xc7, 0x15);
            this.qdQIjXGK8P2.TabIndex = 0;
            this.rKwIj8xwc6n.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.rKwIj8xwc6n.ForeColor = SystemColors.ControlText;
            this.rKwIj8xwc6n.Location = new Point(0x10, 4);
            this.rKwIj8xwc6n.Name = "lblSort2";
            this.rKwIj8xwc6n.Size = new Size(0x156, 0x10);
            this.rKwIj8xwc6n.TabIndex = 1;
            this.rKwIj8xwc6n.Text = "Then by";
            this.XfbIjA7LxjE.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.XfbIjA7LxjE.Location = new Point(0xeb, 0x18);
            this.XfbIjA7LxjE.Name = "rbSortAsc2";
            this.XfbIjA7LxjE.Size = new Size(120, 0x11);
            this.XfbIjA7LxjE.TabIndex = 2;
            this.XfbIjA7LxjE.TabStop = true;
            this.XfbIjA7LxjE.Text = "Ascending";
            this.XfbIjA7LxjE.UseVisualStyleBackColor = true;
            this.xSuIjok5pYW.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.xSuIjok5pYW.Location = new Point(0xeb, 0x2c);
            this.xSuIjok5pYW.Name = "rbSortDesc2";
            this.xSuIjok5pYW.Size = new Size(120, 0x11);
            this.xSuIjok5pYW.TabIndex = 2;
            this.xSuIjok5pYW.TabStop = true;
            this.xSuIjok5pYW.Text = "Descending";
            this.xSuIjok5pYW.UseVisualStyleBackColor = true;
            this.fWuIjgpfRt8.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.fWuIjgpfRt8.Location = new Point(0x10, 0x2c);
            this.fWuIjgpfRt8.Name = "cbxSort1";
            this.fWuIjgpfRt8.Size = new Size(0xc7, 0x15);
            this.fWuIjgpfRt8.TabIndex = 0;
            this.Pl3Ij5mM1fn.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.Pl3Ij5mM1fn.ForeColor = SystemColors.ControlText;
            this.Pl3Ij5mM1fn.Location = new Point(0x10, 0x10);
            this.Pl3Ij5mM1fn.Name = "lblSort1";
            this.Pl3Ij5mM1fn.Size = new Size(0x156, 0x10);
            this.Pl3Ij5mM1fn.TabIndex = 1;
            this.Pl3Ij5mM1fn.Text = "Sort by";
            this.mV8IjljvUh9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.mV8IjljvUh9.Location = new Point(0xeb, 0x24);
            this.mV8IjljvUh9.Name = "rbSortAsc1";
            this.mV8IjljvUh9.Size = new Size(120, 0x11);
            this.mV8IjljvUh9.TabIndex = 2;
            this.mV8IjljvUh9.TabStop = true;
            this.mV8IjljvUh9.Text = "Ascending";
            this.mV8IjljvUh9.UseVisualStyleBackColor = true;
            this.CyUIjpCUJr5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.CyUIjpCUJr5.Location = new Point(0xeb, 0x38);
            this.CyUIjpCUJr5.Name = "rbSortDesc1";
            this.CyUIjpCUJr5.Size = new Size(120, 0x11);
            this.CyUIjpCUJr5.TabIndex = 2;
            this.CyUIjpCUJr5.TabStop = true;
            this.CyUIjpCUJr5.Text = "Descending";
            this.CyUIjpCUJr5.UseVisualStyleBackColor = true;
            this.lSwIjZyrjuq.AutoSize = true;
            this.lSwIjZyrjuq.Location = new Point(0x10, 0x10);
            this.lSwIjZyrjuq.Name = "lblFilter";
            this.lSwIjZyrjuq.Size = new Size(90, 13);
            this.lSwIjZyrjuq.TabIndex = 1;
            this.lSwIjZyrjuq.Text = "Filter expression:";
            this.WTIIj25tTYh.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.WTIIj25tTYh.Image = null;
            this.WTIIj25tTYh.Location = new Point(0x10, 0x24);
            this.WTIIj25tTYh.Name = "tbFilter";
            this.WTIIj25tTYh.Size = new Size(0x156, 0x15);
            this.WTIIj25tTYh.TabIndex = 0;
            this.WTIIj25tTYh.ButtonClick += new EventHandler(this.mURICPcuvY2);
            this.v3XIjMlMhOb.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.v3XIjMlMhOb.Controls.Add(this.Fl1IjimVLGH);
            this.v3XIjMlMhOb.Controls.Add(this.zV3IjSfTokp);
            this.v3XIjMlMhOb.Controls.Add(this.yJfIj7vomqe);
            this.v3XIjMlMhOb.Location = new Point(12, 12);
            this.v3XIjMlMhOb.Name = "pageControl1";
            this.v3XIjMlMhOb.SelectorWidth = 0x87;
            this.v3XIjMlMhOb.Size = new Size(510, 220);
            this.v3XIjMlMhOb.TabIndex = 3;
            this.v3XIjMlMhOb.Text = "pageControl1";
            this.Fl1IjimVLGH.BackColor = SystemColors.Window;
            this.Fl1IjimVLGH.Controls.Add(this.dDXICzI1gsf);
            this.Fl1IjimVLGH.Controls.Add(this.r8rIjIsNGwQ);
            this.Fl1IjimVLGH.Dock = DockStyle.Fill;
            this.Fl1IjimVLGH.Location = new Point(0x87, 1);
            this.Fl1IjimVLGH.Name = "pnDataSource";
            this.Fl1IjimVLGH.Padding = new Padding(3);
            this.Fl1IjimVLGH.Size = new Size(0x176, 0xda);
            this.Fl1IjimVLGH.TabIndex = 0;
            this.Fl1IjimVLGH.Text = "Data source";
            this.zV3IjSfTokp.BackColor = SystemColors.Window;
            this.zV3IjSfTokp.Controls.Add(this.xvIIj4DVLci);
            this.zV3IjSfTokp.Controls.Add(this.l5nIj19BDl7);
            this.zV3IjSfTokp.Controls.Add(this.qUxIjODoxbg);
            this.zV3IjSfTokp.Dock = DockStyle.Fill;
            this.zV3IjSfTokp.Location = new Point(0x87, 1);
            this.zV3IjSfTokp.Name = "pnSort";
            this.zV3IjSfTokp.Size = new Size(0x176, 0xda);
            this.zV3IjSfTokp.TabIndex = 1;
            this.zV3IjSfTokp.Text = "Sort";
            this.xvIIj4DVLci.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.xvIIj4DVLci.Controls.Add(this.vIlIjkmB13E);
            this.xvIIj4DVLci.Controls.Add(this.yrwIjny8DMg);
            this.xvIIj4DVLci.Controls.Add(this.IqXIjY1tFfo);
            this.xvIIj4DVLci.Controls.Add(this.J6GIjV0JfVt);
            this.xvIIj4DVLci.Location = new Point(0, 140);
            this.xvIIj4DVLci.Name = "panel3";
            this.xvIIj4DVLci.Size = new Size(0x176, 0x44);
            this.xvIIj4DVLci.TabIndex = 5;
            this.l5nIj19BDl7.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.l5nIj19BDl7.Controls.Add(this.rKwIj8xwc6n);
            this.l5nIj19BDl7.Controls.Add(this.qdQIjXGK8P2);
            this.l5nIj19BDl7.Controls.Add(this.XfbIjA7LxjE);
            this.l5nIj19BDl7.Controls.Add(this.xSuIjok5pYW);
            this.l5nIj19BDl7.Location = new Point(0, 0x4c);
            this.l5nIj19BDl7.Name = "panel2";
            this.l5nIj19BDl7.Size = new Size(0x176, 0x40);
            this.l5nIj19BDl7.TabIndex = 4;
            this.qUxIjODoxbg.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.qUxIjODoxbg.Controls.Add(this.Pl3Ij5mM1fn);
            this.qUxIjODoxbg.Controls.Add(this.fWuIjgpfRt8);
            this.qUxIjODoxbg.Controls.Add(this.mV8IjljvUh9);
            this.qUxIjODoxbg.Controls.Add(this.CyUIjpCUJr5);
            this.qUxIjODoxbg.Location = new Point(0, 0);
            this.qUxIjODoxbg.Name = "panel1";
            this.qUxIjODoxbg.Size = new Size(0x176, 0x4c);
            this.qUxIjODoxbg.TabIndex = 3;
            this.yJfIj7vomqe.BackColor = SystemColors.Window;
            this.yJfIj7vomqe.Controls.Add(this.WTIIj25tTYh);
            this.yJfIj7vomqe.Controls.Add(this.lSwIjZyrjuq);
            this.yJfIj7vomqe.Dock = DockStyle.Fill;
            this.yJfIj7vomqe.Location = new Point(0x87, 1);
            this.yJfIj7vomqe.Name = "pnFilter";
            this.yJfIj7vomqe.Size = new Size(0x176, 0xda);
            this.yJfIj7vomqe.TabIndex = 2;
            this.yJfIj7vomqe.Text = "Filter";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x214, 0x116);
            base.Controls.Add(this.v3XIjMlMhOb);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(540, 0x138);
            base.Name = "DataBandEditorForm";
            base.ShowIcon = false;
            this.Text = "Edit DataBand";
            base.Shown += new EventHandler(this.XJWICHHMEt8);
            base.FormClosed += new FormClosedEventHandler(this.P66ICxyMEBV);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.v3XIjMlMhOb, 0);
            this.v3XIjMlMhOb.ResumeLayout(false);
            this.Fl1IjimVLGH.ResumeLayout(false);
            this.zV3IjSfTokp.ResumeLayout(false);
            this.xvIIj4DVLci.ResumeLayout(false);
            this.l5nIj19BDl7.ResumeLayout(false);
            this.qUxIjODoxbg.ResumeLayout(false);
            this.yJfIj7vomqe.ResumeLayout(false);
            this.yJfIj7vomqe.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RadioButton[] SOTICr7NcfH() => 
            new RadioButton[] { this.CyUIjpCUJr5, this.xSuIjok5pYW, this.J6GIjV0JfVt };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RadioButton[] ThpICynOy1q() => 
            new RadioButton[] { this.mV8IjljvUh9, this.XfbIjA7LxjE, this.IqXIjY1tFfo };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uF6ICKByKC1(DataSourceBase  , bool  )
        {
            SortCollection sort = this.GKsIjvs8D0U.Sort;
            for (int i = 0; i < this.h0xIC64LbuQ().Length; i++)
            {
                this.h0xIC64LbuQ()[i].Report = this.Report;
                this.h0xIC64LbuQ()[i].DataSource =  ;
                if ((i < sort.Count) && ! )
                {
                    this.h0xIC64LbuQ()[i].Text = sort[i].Expression;
                    this.ThpICynOy1q()[i].Checked = !sort[i].Descending;
                    this.SOTICr7NcfH()[i].Checked = sort[i].Descending;
                }
                else
                {
                    this.h0xIC64LbuQ()[i].Text = "";
                    this.ThpICynOy1q()[i].Checked = true;
                    this.SOTICr7NcfH()[i].Checked = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w0QICadL3gT()
        {
            this.GKsIjvs8D0U.Sort.Clear();
            for (int i = 0; i < this.h0xIC64LbuQ().Length; i++)
            {
                if (!string.IsNullOrEmpty(this.h0xIC64LbuQ()[i].Text))
                {
                    this.GKsIjvs8D0U.Sort.Add(new Sort(this.h0xIC64LbuQ()[i].Text, this.SOTICr7NcfH()[i].Checked));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XJWICHHMEt8(object  , EventArgs  )
        {
            this.dDXICzI1gsf.Focus();
        }

        private FastReport.Report Report =>
            this.GKsIjvs8D0U.Report;
    }
}

