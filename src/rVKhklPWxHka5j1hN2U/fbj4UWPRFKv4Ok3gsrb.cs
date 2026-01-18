namespace rVKhklPWxHka5j1hN2U
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class fbj4UWPRFKv4Ok3gsrb : BaseDialogForm
    {
        private Relation SZV2NWOHIet;
        private IContainer v4V2NeyKWIt;
        private Label MOn2Nb1GalF;
        private ComboBox u5M2NwHF3lT;
        private Label wJB2NhZpWQK;
        private ComboBox gM22NFEYgyk;
        private Label xAC2NDFpWYX;
        private DataGridView x7i2NqYPdCb;
        private DataGridViewComboBoxColumn TZu2NKjLEJG;
        private DataGridViewComboBoxColumn NjQ2Nafaco5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public fbj4UWPRFKv4Ok3gsrb(Relation  )
        {
            this.SZV2NWOHIet =  ;
            this.Uqm2N3BYHZM();
            this.Localize();
            this.ct02N91b2DD();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int Aic2NUEOBhA(ComboBox  )
        {
            int num = 0;
            int width = 0;
            foreach (object obj2 in  .Items)
            {
                Size size = TextRenderer.MeasureText( .GetItemText(obj2),  .Font);
                width = size.Width;
                if (width > num)
                {
                    num = width;
                }
            }
            return (num + SystemInformation.VerticalScrollBarWidth);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void at82NGU9VAr()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.SZV2NWOHIet.ParentDataSource = this.u5M2NwHF3lT.SelectedItem as DataSourceBase;
                this.SZV2NWOHIet.ChildDataSource = this.gM22NFEYgyk.SelectedItem as DataSourceBase;
                List<string> list = new List<string>();
                List<string> list2 = new List<string>();
                this.y9E2NtddTMP(list, list2);
                this.SZV2NWOHIet.ParentColumns = list.ToArray();
                this.SZV2NWOHIet.ChildColumns = list2.ToArray();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ct02N91b2DD()
        {
            SortedList<string, DataSourceBase> list = new SortedList<string, DataSourceBase>();
            foreach (Base base2 in this.SZV2NWOHIet.Report.Dictionary.AllObjects)
            {
                if (base2 is DataSourceBase)
                {
                    DataSourceBase base3 = base2 as DataSourceBase;
                    if (!list.ContainsKey(base3.Alias))
                    {
                        list.Add(base3.Alias, base3);
                    }
                }
            }
            foreach (KeyValuePair<string, DataSourceBase> pair in list)
            {
                DataSourceBase item = pair.Value;
                this.u5M2NwHF3lT.Items.Add(item);
                this.gM22NFEYgyk.Items.Add(item);
            }
            this.u5M2NwHF3lT.SelectedItem = this.SZV2NWOHIet.ParentDataSource;
            this.gM22NFEYgyk.SelectedItem = this.SZV2NWOHIet.ChildDataSource;
            if (this.SZV2NWOHIet.ParentColumns != null)
            {
                for (int i = 0; i < this.SZV2NWOHIet.ParentColumns.Length; i++)
                {
                    string[] values = new string[] { this.SZV2NWOHIet.ParentColumns[i], this.SZV2NWOHIet.ChildColumns[i] };
                    this.x7i2NqYPdCb.Rows.Add(values);
                }
            }
            this.u5M2NwHF3lT.DropDownWidth = this.Aic2NUEOBhA(this.u5M2NwHF3lT);
            this.gM22NFEYgyk.DropDownWidth = this.Aic2NUEOBhA(this.gM22NFEYgyk);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.v4V2NeyKWIt != null))
            {
                this.v4V2NeyKWIt.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EyL2NjQgV3p(object  , FormClosingEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                List<string> list = new List<string>();
                List<string> list2 = new List<string>();
                this.y9E2NtddTMP(list, list2);
                 .Cancel = ((list.Count <= 0) || (list2.Count <= 0)) || (list.Count != list2.Count);
                if ( .Cancel)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Forms,RelationEditor,Error"));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hqm2NEgr3kS(object  , FormClosedEventArgs  )
        {
            this.at82NGU9VAr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string[] IyD2Nsnw45W(DataSourceBase  )
        {
            string[] strArray = new string[] { "" };
            for (int i = 0; i <  .Columns.Count; i++)
            {
                strArray[i + 1] =  .Columns[i].Alias;
            }
            return strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,RelationEditor");
            this.Text = res.Get("");
            this.MOn2Nb1GalF.Text = res.Get("ParentTable");
            this.wJB2NhZpWQK.Text = res.Get("ChildTable");
            this.TZu2NKjLEJG.HeaderText = res.Get("Parent");
            this.NjQ2Nafaco5.HeaderText = res.Get("Child");
            this.xAC2NDFpWYX.Text = res.Get("Columns");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oaB2NRSJ4r8(object  , EventArgs  )
        {
            foreach (DataGridViewRow row in (IEnumerable) this.x7i2NqYPdCb.Rows)
            {
                row.Cells[0].Value = "";
            }
            DataSourceBase selectedItem = this.u5M2NwHF3lT.SelectedItem as DataSourceBase;
            this.TZu2NKjLEJG.Items.Clear();
            this.TZu2NKjLEJG.Items.AddRange(this.IyD2Nsnw45W(selectedItem));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Uqm2N3BYHZM()
        {
            this.MOn2Nb1GalF = new Label();
            this.u5M2NwHF3lT = new ComboBox();
            this.wJB2NhZpWQK = new Label();
            this.gM22NFEYgyk = new ComboBox();
            this.xAC2NDFpWYX = new Label();
            this.x7i2NqYPdCb = new DataGridView();
            this.TZu2NKjLEJG = new DataGridViewComboBoxColumn();
            this.NjQ2Nafaco5 = new DataGridViewComboBoxColumn();
            ((ISupportInitialize) this.x7i2NqYPdCb).BeginInit();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xcc, 0xd4);
            base.btnCancel.Location = new Point(0x11c, 0xd4);
            this.MOn2Nb1GalF.AutoSize = true;
            this.MOn2Nb1GalF.Location = new Point(12, 12);
            this.MOn2Nb1GalF.Name = "lblParentTable";
            this.MOn2Nb1GalF.Size = new Size(70, 13);
            this.MOn2Nb1GalF.TabIndex = 3;
            this.MOn2Nb1GalF.Text = "Parent table:";
            this.u5M2NwHF3lT.DrawMode = DrawMode.OwnerDrawFixed;
            this.u5M2NwHF3lT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.u5M2NwHF3lT.FormattingEnabled = true;
            this.u5M2NwHF3lT.Location = new Point(12, 0x20);
            this.u5M2NwHF3lT.Name = "cbxParent";
            this.u5M2NwHF3lT.Size = new Size(0xa8, 0x15);
            this.u5M2NwHF3lT.TabIndex = 4;
            this.u5M2NwHF3lT.DrawItem += new DrawItemEventHandler(this.yqT2NTNgKWh);
            this.u5M2NwHF3lT.SelectedIndexChanged += new EventHandler(this.oaB2NRSJ4r8);
            this.wJB2NhZpWQK.AutoSize = true;
            this.wJB2NhZpWQK.Location = new Point(0xc0, 12);
            this.wJB2NhZpWQK.Name = "lblChildTable";
            this.wJB2NhZpWQK.Size = new Size(0x3d, 13);
            this.wJB2NhZpWQK.TabIndex = 3;
            this.wJB2NhZpWQK.Text = "Child table:";
            this.gM22NFEYgyk.DrawMode = DrawMode.OwnerDrawFixed;
            this.gM22NFEYgyk.DropDownStyle = ComboBoxStyle.DropDownList;
            this.gM22NFEYgyk.FormattingEnabled = true;
            this.gM22NFEYgyk.Location = new Point(0xc0, 0x20);
            this.gM22NFEYgyk.Name = "cbxChild";
            this.gM22NFEYgyk.Size = new Size(0xa8, 0x15);
            this.gM22NFEYgyk.TabIndex = 4;
            this.gM22NFEYgyk.DrawItem += new DrawItemEventHandler(this.yqT2NTNgKWh);
            this.gM22NFEYgyk.SelectedIndexChanged += new EventHandler(this.V1n2NCNDFPE);
            this.xAC2NDFpWYX.AutoSize = true;
            this.xAC2NDFpWYX.Location = new Point(12, 0x44);
            this.xAC2NDFpWYX.Name = "lblColumns";
            this.xAC2NDFpWYX.Size = new Size(0x2f, 13);
            this.xAC2NDFpWYX.TabIndex = 5;
            this.xAC2NDFpWYX.Text = "Columns";
            this.x7i2NqYPdCb.AllowUserToResizeRows = false;
            this.x7i2NqYPdCb.BorderStyle = BorderStyle.Fixed3D;
            this.x7i2NqYPdCb.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            this.x7i2NqYPdCb.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.x7i2NqYPdCb.ColumnHeadersHeight = 20;
            DataGridViewColumn[] dataGridViewColumns = new DataGridViewColumn[] { this.TZu2NKjLEJG, this.NjQ2Nafaco5 };
            this.x7i2NqYPdCb.Columns.AddRange(dataGridViewColumns);
            this.x7i2NqYPdCb.Location = new Point(12, 0x58);
            this.x7i2NqYPdCb.Name = "gvColumns";
            this.x7i2NqYPdCb.RowHeadersVisible = false;
            this.x7i2NqYPdCb.ScrollBars = ScrollBars.None;
            this.x7i2NqYPdCb.Size = new Size(0x15c, 0x70);
            this.x7i2NqYPdCb.TabIndex = 6;
            this.TZu2NKjLEJG.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.TZu2NKjLEJG.DisplayStyleForCurrentCellOnly = true;
            this.TZu2NKjLEJG.HeaderText = "Parent";
            this.TZu2NKjLEJG.Name = "clParent";
            this.TZu2NKjLEJG.Resizable = DataGridViewTriState.False;
            this.NjQ2Nafaco5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.NjQ2Nafaco5.DisplayStyleForCurrentCellOnly = true;
            this.NjQ2Nafaco5.HeaderText = "Child";
            this.NjQ2Nafaco5.Name = "clChild";
            this.NjQ2Nafaco5.Resizable = DataGridViewTriState.False;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x174, 0xf5);
            base.Controls.Add(this.x7i2NqYPdCb);
            base.Controls.Add(this.xAC2NDFpWYX);
            base.Controls.Add(this.u5M2NwHF3lT);
            base.Controls.Add(this.MOn2Nb1GalF);
            base.Controls.Add(this.gM22NFEYgyk);
            base.Controls.Add(this.wJB2NhZpWQK);
            base.Name = "RelationEditorForm";
            this.Text = "Edit Relation";
            base.FormClosed += new FormClosedEventHandler(this.hqm2NEgr3kS);
            base.FormClosing += new FormClosingEventHandler(this.EyL2NjQgV3p);
            base.Controls.SetChildIndex(this.wJB2NhZpWQK, 0);
            base.Controls.SetChildIndex(this.gM22NFEYgyk, 0);
            base.Controls.SetChildIndex(this.MOn2Nb1GalF, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.u5M2NwHF3lT, 0);
            base.Controls.SetChildIndex(this.xAC2NDFpWYX, 0);
            base.Controls.SetChildIndex(this.x7i2NqYPdCb, 0);
            ((ISupportInitialize) this.x7i2NqYPdCb).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V1n2NCNDFPE(object  , EventArgs  )
        {
            foreach (DataGridViewRow row in (IEnumerable) this.x7i2NqYPdCb.Rows)
            {
                row.Cells[1].Value = "";
            }
            DataSourceBase selectedItem = this.gM22NFEYgyk.SelectedItem as DataSourceBase;
            this.NjQ2Nafaco5.Items.Clear();
            this.NjQ2Nafaco5.Items.AddRange(this.IyD2Nsnw45W(selectedItem));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y9E2NtddTMP(List<string> Nwrqi3PGnQ1lIS0unZh, List<string> RXyMg6PyrVSNOTUY2qc)
        {
            foreach (DataGridViewRow row in (IEnumerable) this.x7i2NqYPdCb.Rows)
            {
                object obj2 = row.Cells[0].Value;
                if ((obj2 != null) && (obj2.ToString() != ""))
                {
                    Nwrqi3PGnQ1lIS0unZh.Add(obj2.ToString());
                }
                obj2 = row.Cells[1].Value;
                if ((obj2 != null) && (obj2.ToString() != ""))
                {
                    RXyMg6PyrVSNOTUY2qc.Add(obj2.ToString());
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yqT2NTNgKWh(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                DataSourceBase base2 = (  as ComboBox).Items[ .Index] as DataSourceBase;
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                     .Graphics.DrawString(base2.Alias,  .Font, brush, (float)  .Bounds.X, (float)  .Bounds.Y);
                }
            }
        }
    }
}

