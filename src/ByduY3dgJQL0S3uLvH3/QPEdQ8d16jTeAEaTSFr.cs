namespace ByduY3dgJQL0S3uLvH3
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using fcAx2xAy01oXJtB8NEw;
    using riR6VbqmVTPAwddsilW;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class QPEdQ8d16jTeAEaTSFr : BaseDialogForm
    {
        private IContainer aHjKYtisxq;
        private Label cjyKACf6Ro;
        private ComboBox gFYKl8FGGa;
        private Label q6sKkDXvpQ;
        private jjE0JUqlBr7PxStZwWt vbvK8vaEyy;
        private Label FKQK5AvbKT;
        private GroupBox zH2KnxqGVP;
        private Label VZEKXPKhxX;
        private TextBox HM4KMM6XdL;
        private Label J8nKi9Mygy;
        private jjE0JUqlBr7PxStZwWt sl6KSIAnQ8;
        private Label nSGK7rUb2i;
        private CheckBox Q4oK4knfhI;
        private TextBoxButton SAVK1ReKbg;
        private DataColumnComboBox pmEKOVeK6e;
        private CheckBox LtwKvGQyU0;
        private CheckBox SQkKNur6Ik;
        private GroupBox uTJKL6isA4;
        private ReportPage CK8KTYVt1h;
        private Report eZ6Ksmo7hs;
        private FastReport.Data.Total Qv3KtvhpLM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public QPEdQ8d16jTeAEaTSFr(Designer  )
        {
            this.eZ6Ksmo7hs =  .ActiveReport;
            this.CK8KTYVt1h =  .hAp27oTompN().zvj2o2lR4KP() as ReportPage;
            this.UYiqcKfYjR();
            this.Localize();
            this.IlHKgwhBkq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.aHjKYtisxq != null))
            {
                this.aHjKYtisxq.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fARqJIttwT()
        {
            this.HM4KMM6XdL.Text = this.Qv3KtvhpLM.Name;
            this.gFYKl8FGGa.SelectedIndex = (int) this.Qv3KtvhpLM.TotalType;
            if (this.Qv3KtvhpLM.TotalType != TotalType.Count)
            {
                this.pmEKOVeK6e.Text = this.Qv3KtvhpLM.Expression;
            }
            if ((this.Qv3KtvhpLM.Evaluator != null) && (this.vbvK8vaEyy.Items.IndexOf(this.Qv3KtvhpLM.Evaluator) != -1))
            {
                this.vbvK8vaEyy.SelectedItem = this.Qv3KtvhpLM.Evaluator;
            }
            this.Q4oK4knfhI.Checked = this.Qv3KtvhpLM.IncludeInvisibleRows;
            this.SAVK1ReKbg.Text = this.Qv3KtvhpLM.EvaluateCondition;
            if ((this.Qv3KtvhpLM.PrintOn != null) && (this.sl6KSIAnQ8.Items.IndexOf(this.Qv3KtvhpLM.PrintOn) != -1))
            {
                this.sl6KSIAnQ8.SelectedItem = this.Qv3KtvhpLM.PrintOn;
            }
            this.LtwKvGQyU0.Checked = this.Qv3KtvhpLM.ResetAfterPrint;
            this.SQkKNur6Ik.Checked = this.Qv3KtvhpLM.ResetOnReprint;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IlHKgwhBkq()
        {
            this.pmEKOVeK6e.Report = this.eZ6Ksmo7hs;
            this.gFYKl8FGGa.SelectedIndex = 0;
            foreach (Base base2 in this.eZ6Ksmo7hs.AllObjects)
            {
                if (base2 is DataBand)
                {
                    this.vbvK8vaEyy.Items.Add(base2);
                }
            }
            if (this.vbvK8vaEyy.Items.Count > 0)
            {
                this.vbvK8vaEyy.SelectedIndex = 0;
            }
            FastReport.Data.Total total = new FastReport.Data.Total {
                Name = this.eZ6Ksmo7hs.Dictionary.CreateUniqueName("Total")
            };
            this.Total = total;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void juNK2Yfkj2(object  , EventArgs  )
        {
            this.pmEKOVeK6e.Enabled = this.gFYKl8FGGa.SelectedIndex != 4;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void l69KZCNRWW(object  , EventArgs  )
        {
            this.sl6KSIAnQ8.Items.Clear();
            this.sl6KSIAnQ8.Items.Add(0);
            if (this.vbvK8vaEyy.SelectedIndex != -1)
            {
                ObjectCollection objects = new ObjectCollection();
                ReportPage page = (this.vbvK8vaEyy.SelectedItem as DataBand).Page as ReportPage;
                while (true)
                {
                    if (page != null)
                    {
                        objects.AddRange(page.AllObjects);
                        if (page.Subreport != null)
                        {
                            page = page.Subreport.Page as ReportPage;
                            continue;
                        }
                    }
                    foreach (Base base2 in objects)
                    {
                        Base base3 = base2 as BandBase;
                        if (base2 is ChildBand)
                        {
                            base3 = (base2 as ChildBand).hwY2aJpIxQj();
                        }
                        if ((base3 is DataFooterBand) || ((base3 is GroupFooterBand) || ((base3 is ColumnFooterBand) || ((base3 is PageFooterBand) || (base3 is ReportSummaryBand)))))
                        {
                            this.sl6KSIAnQ8.Items.Add(base2);
                        }
                    }
                    break;
                }
            }
            this.sl6KSIAnQ8.SelectedIndex = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,TotalEditor");
            this.Text = res.Get("");
            this.zH2KnxqGVP.Text = res.Get("Total");
            this.VZEKXPKhxX.Text = res.Get("TotalName");
            this.cjyKACf6Ro.Text = res.Get("Function");
            this.FKQK5AvbKT.Text = res.Get("DataColumnOrExpression");
            this.q6sKkDXvpQ.Text = res.Get("DataBand");
            this.nSGK7rUb2i.Text = res.Get("EvaluateCondition");
            this.J8nKi9Mygy.Text = res.Get("PrintOn");
            this.uTJKL6isA4.Text = res.Get("Options");
            this.LtwKvGQyU0.Text = res.Get("ResetAfterPrint");
            this.SQkKNur6Ik.Text = res.Get("ResetRepeated");
            this.Q4oK4knfhI.Text = res.Get("InvisibleRows");
            this.SAVK1ReKbg.Image = Res.GetImage(0x34);
            object[] items = new object[] { res.Get("Sum"), res.Get("Min"), res.Get("Max"), res.Get("Avg"), res.Get("Count") };
            this.gFYKl8FGGa.Items.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MJyKVy9IXt()
        {
            this.Qv3KtvhpLM.Name = this.HM4KMM6XdL.Text;
            this.Qv3KtvhpLM.TotalType = (TotalType) this.gFYKl8FGGa.SelectedIndex;
            this.Qv3KtvhpLM.Expression = this.pmEKOVeK6e.Text;
            this.Qv3KtvhpLM.Evaluator = (this.vbvK8vaEyy.SelectedIndex == -1) ? null : (this.vbvK8vaEyy.SelectedItem as DataBand);
            this.Qv3KtvhpLM.IncludeInvisibleRows = this.Q4oK4knfhI.Checked;
            this.Qv3KtvhpLM.EvaluateCondition = this.SAVK1ReKbg.Text;
            this.Qv3KtvhpLM.PrintOn = (this.sl6KSIAnQ8.SelectedIndex == 0) ? null : (this.sl6KSIAnQ8.SelectedItem as BandBase);
            this.Qv3KtvhpLM.ResetAfterPrint = this.LtwKvGQyU0.Checked;
            this.Qv3KtvhpLM.ResetOnReprint = this.SQkKNur6Ik.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mTEKIsWABB(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.MJyKVy9IXt();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PyHqzCjMBY(object  , EventArgs  )
        {
            using (ptu9wPAGbGpydxtnDOJ ndoj = new ptu9wPAGbGpydxtnDOJ(this.eZ6Ksmo7hs))
            {
                ndoj.BCt23EPk9ak(this.SAVK1ReKbg.Text);
                if (ndoj.ShowDialog() == DialogResult.OK)
                {
                    this.SAVK1ReKbg.Text = ndoj.TAZ23jiYV3Z();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UYiqcKfYjR()
        {
            this.cjyKACf6Ro = new Label();
            this.gFYKl8FGGa = new ComboBox();
            this.q6sKkDXvpQ = new Label();
            this.vbvK8vaEyy = new jjE0JUqlBr7PxStZwWt();
            this.FKQK5AvbKT = new Label();
            this.zH2KnxqGVP = new GroupBox();
            this.SQkKNur6Ik = new CheckBox();
            this.LtwKvGQyU0 = new CheckBox();
            this.sl6KSIAnQ8 = new jjE0JUqlBr7PxStZwWt();
            this.HM4KMM6XdL = new TextBox();
            this.nSGK7rUb2i = new Label();
            this.pmEKOVeK6e = new DataColumnComboBox();
            this.J8nKi9Mygy = new Label();
            this.VZEKXPKhxX = new Label();
            this.Q4oK4knfhI = new CheckBox();
            this.SAVK1ReKbg = new TextBoxButton();
            this.uTJKL6isA4 = new GroupBox();
            this.zH2KnxqGVP.SuspendLayout();
            this.uTJKL6isA4.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(200, 0x198);
            base.btnCancel.Location = new Point(280, 0x198);
            this.cjyKACf6Ro.AutoSize = true;
            this.cjyKACf6Ro.Location = new Point(12, 0x34);
            this.cjyKACf6Ro.Name = "lblFunction";
            this.cjyKACf6Ro.Size = new Size(0x34, 13);
            this.cjyKACf6Ro.TabIndex = 1;
            this.cjyKACf6Ro.Text = "Function:";
            this.gFYKl8FGGa.DropDownStyle = ComboBoxStyle.DropDownList;
            this.gFYKl8FGGa.FormattingEnabled = true;
            this.gFYKl8FGGa.Location = new Point(0x74, 0x30);
            this.gFYKl8FGGa.Name = "cbxFunction";
            this.gFYKl8FGGa.Size = new Size(0xdb, 0x15);
            this.gFYKl8FGGa.TabIndex = 2;
            this.gFYKl8FGGa.SelectedIndexChanged += new EventHandler(this.juNK2Yfkj2);
            this.q6sKkDXvpQ.AutoSize = true;
            this.q6sKkDXvpQ.Location = new Point(12, 0x84);
            this.q6sKkDXvpQ.Name = "lblDataBand";
            this.q6sKkDXvpQ.Size = new Size(0xae, 13);
            this.q6sKkDXvpQ.TabIndex = 3;
            this.q6sKkDXvpQ.Text = "Evaluate on each row of the band:";
            this.vbvK8vaEyy.DrawMode = DrawMode.OwnerDrawFixed;
            this.vbvK8vaEyy.DropDownStyle = ComboBoxStyle.DropDownList;
            this.vbvK8vaEyy.FormattingEnabled = true;
            this.vbvK8vaEyy.ItemHeight = 15;
            this.vbvK8vaEyy.Location = new Point(12, 0x98);
            this.vbvK8vaEyy.Name = "cbxDataBand";
            this.vbvK8vaEyy.Size = new Size(0x144, 0x15);
            this.vbvK8vaEyy.TabIndex = 4;
            this.vbvK8vaEyy.SelectedIndexChanged += new EventHandler(this.l69KZCNRWW);
            this.FKQK5AvbKT.AutoSize = true;
            this.FKQK5AvbKT.Location = new Point(12, 80);
            this.FKQK5AvbKT.Name = "lblDataColumnOrExpression";
            this.FKQK5AvbKT.Size = new Size(0x8a, 13);
            this.FKQK5AvbKT.TabIndex = 5;
            this.FKQK5AvbKT.Text = "Data column or expression:";
            this.zH2KnxqGVP.Controls.Add(this.sl6KSIAnQ8);
            this.zH2KnxqGVP.Controls.Add(this.HM4KMM6XdL);
            this.zH2KnxqGVP.Controls.Add(this.nSGK7rUb2i);
            this.zH2KnxqGVP.Controls.Add(this.pmEKOVeK6e);
            this.zH2KnxqGVP.Controls.Add(this.J8nKi9Mygy);
            this.zH2KnxqGVP.Controls.Add(this.VZEKXPKhxX);
            this.zH2KnxqGVP.Controls.Add(this.vbvK8vaEyy);
            this.zH2KnxqGVP.Controls.Add(this.q6sKkDXvpQ);
            this.zH2KnxqGVP.Controls.Add(this.SAVK1ReKbg);
            this.zH2KnxqGVP.Controls.Add(this.gFYKl8FGGa);
            this.zH2KnxqGVP.Controls.Add(this.FKQK5AvbKT);
            this.zH2KnxqGVP.Controls.Add(this.cjyKACf6Ro);
            this.zH2KnxqGVP.Location = new Point(8, 4);
            this.zH2KnxqGVP.Name = "gbTotal";
            this.zH2KnxqGVP.Size = new Size(0x15c, 0x124);
            this.zH2KnxqGVP.TabIndex = 10;
            this.zH2KnxqGVP.TabStop = false;
            this.zH2KnxqGVP.Text = "Total";
            this.SQkKNur6Ik.AutoSize = true;
            this.SQkKNur6Ik.Location = new Point(12, 0x2c);
            this.SQkKNur6Ik.Name = "cbResetRepeated";
            this.SQkKNur6Ik.Size = new Size(0x93, 0x11);
            this.SQkKNur6Ik.TabIndex = 15;
            this.SQkKNur6Ik.Text = "Reset if band is repeated";
            this.SQkKNur6Ik.UseVisualStyleBackColor = true;
            this.LtwKvGQyU0.AutoSize = true;
            this.LtwKvGQyU0.Location = new Point(12, 20);
            this.LtwKvGQyU0.Name = "cbResetAfterPrint";
            this.LtwKvGQyU0.Size = new Size(0x6a, 0x11);
            this.LtwKvGQyU0.TabIndex = 14;
            this.LtwKvGQyU0.Text = "Reset after print";
            this.LtwKvGQyU0.UseVisualStyleBackColor = true;
            this.sl6KSIAnQ8.DrawMode = DrawMode.OwnerDrawFixed;
            this.sl6KSIAnQ8.DropDownStyle = ComboBoxStyle.DropDownList;
            this.sl6KSIAnQ8.FormattingEnabled = true;
            this.sl6KSIAnQ8.ItemHeight = 15;
            this.sl6KSIAnQ8.Location = new Point(12, 0x100);
            this.sl6KSIAnQ8.Name = "cbxPrintOn";
            this.sl6KSIAnQ8.Size = new Size(0x144, 0x15);
            this.sl6KSIAnQ8.TabIndex = 12;
            this.HM4KMM6XdL.Location = new Point(0x74, 20);
            this.HM4KMM6XdL.Name = "tbTotalName";
            this.HM4KMM6XdL.Size = new Size(0xdb, 20);
            this.HM4KMM6XdL.TabIndex = 12;
            this.nSGK7rUb2i.AutoSize = true;
            this.nSGK7rUb2i.Location = new Point(12, 0xb8);
            this.nSGK7rUb2i.Name = "lblEvaluateCondition";
            this.nSGK7rUb2i.Size = new Size(0xcb, 13);
            this.nSGK7rUb2i.TabIndex = 11;
            this.nSGK7rUb2i.Text = "Evaluate if the following condition is met:";
            this.pmEKOVeK6e.Location = new Point(12, 100);
            this.pmEKOVeK6e.Name = "cbxDataColumn";
            this.pmEKOVeK6e.Size = new Size(0x144, 0x15);
            this.pmEKOVeK6e.TabIndex = 13;
            this.J8nKi9Mygy.AutoSize = true;
            this.J8nKi9Mygy.Location = new Point(12, 0xec);
            this.J8nKi9Mygy.Name = "lblPrintOn";
            this.J8nKi9Mygy.Size = new Size(0x5e, 13);
            this.J8nKi9Mygy.TabIndex = 9;
            this.J8nKi9Mygy.Text = "Print on the band:";
            this.VZEKXPKhxX.AutoSize = true;
            this.VZEKXPKhxX.Location = new Point(12, 0x18);
            this.VZEKXPKhxX.Name = "lblTotalName";
            this.VZEKXPKhxX.Size = new Size(0x40, 13);
            this.VZEKXPKhxX.TabIndex = 11;
            this.VZEKXPKhxX.Text = "Total name:";
            this.Q4oK4knfhI.AutoSize = true;
            this.Q4oK4knfhI.Location = new Point(12, 0x44);
            this.Q4oK4knfhI.Name = "cbInvisibleRows";
            this.Q4oK4knfhI.Size = new Size(0x7f, 0x11);
            this.Q4oK4knfhI.TabIndex = 10;
            this.Q4oK4knfhI.Text = "Include invisible rows";
            this.Q4oK4knfhI.UseVisualStyleBackColor = true;
            this.SAVK1ReKbg.Image = null;
            this.SAVK1ReKbg.Location = new Point(12, 0xcc);
            this.SAVK1ReKbg.Name = "tbEvaluateCondition";
            this.SAVK1ReKbg.Size = new Size(0x144, 0x15);
            this.SAVK1ReKbg.TabIndex = 8;
            this.SAVK1ReKbg.ButtonClick += new EventHandler(this.PyHqzCjMBY);
            this.uTJKL6isA4.Controls.Add(this.SQkKNur6Ik);
            this.uTJKL6isA4.Controls.Add(this.LtwKvGQyU0);
            this.uTJKL6isA4.Controls.Add(this.Q4oK4knfhI);
            this.uTJKL6isA4.Location = new Point(8, 300);
            this.uTJKL6isA4.Name = "gbOptions";
            this.uTJKL6isA4.Size = new Size(0x15c, 0x60);
            this.uTJKL6isA4.TabIndex = 11;
            this.uTJKL6isA4.TabStop = false;
            this.uTJKL6isA4.Text = "Options";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x16c, 0x1b9);
            base.Controls.Add(this.uTJKL6isA4);
            base.Controls.Add(this.zH2KnxqGVP);
            base.Name = "TotalEditorForm";
            base.ShowIcon = false;
            this.Text = "Edit Total";
            base.FormClosed += new FormClosedEventHandler(this.mTEKIsWABB);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.zH2KnxqGVP, 0);
            base.Controls.SetChildIndex(this.uTJKL6isA4, 0);
            this.zH2KnxqGVP.ResumeLayout(false);
            this.zH2KnxqGVP.PerformLayout();
            this.uTJKL6isA4.ResumeLayout(false);
            this.uTJKL6isA4.PerformLayout();
            base.ResumeLayout(false);
        }

        public FastReport.Data.Total Total
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Qv3KtvhpLM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Qv3KtvhpLM = value;
                this.fARqJIttwT();
            }
        }
    }
}

