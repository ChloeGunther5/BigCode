namespace Is4qgmJwC7K2Kckn5Pi
{
    using FastReport.Data;
    using FastReport.Dialog;
    using FastReport.Forms;
    using FastReport.Utils;
    using ORHOkkHwjWkIqZa3x5e;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class mieNoKJodIagRLbhrKm : BaseDialogForm
    {
        private IContainer uHMIOYF0qdN;
        private GroupBox AyBIOA4slEu;
        private Button kicIOlYkfGK;
        private Button sruIOkgXnZ9;
        private Button GujIO8d5hs4;
        private Button f52IO5c9IfC;
        private ListView vBtIOnCsTA6;
        private GroupBox gUrIOXvfC6i;
        private wU9gMoHofwQfPUKlBtk sk7IOMiJd5W;
        private Button RB4IOigcWxM;
        private GridControl hgjIOSYBOgL;
        private GridControl jONIO7oPk8W;
        private Timer o7aIO4Eee4q;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public mieNoKJodIagRLbhrKm()
        {
            this.CPjI1fYaI2r();
            this.Localize();
            this.vBtIOnCsTA6.SmallImageList = Res.GetImages();
            this.o7aIO4Eee4q = new Timer();
            this.o7aIO4Eee4q.Interval = 50;
            this.o7aIO4Eee4q.Tick += new EventHandler(this.BUYI1JR9PAH);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aEbI1c7umpk(object  , EventArgs  )
        {
            this.o7aIO4Eee4q.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BUYI1JR9PAH(object  , EventArgs  )
        {
            this.NBfI1dhR47Y();
            this.o7aIO4Eee4q.Stop();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CPjI1fYaI2r()
        {
            this.AyBIOA4slEu = new GroupBox();
            this.kicIOlYkfGK = new Button();
            this.sruIOkgXnZ9 = new Button();
            this.GujIO8d5hs4 = new Button();
            this.f52IO5c9IfC = new Button();
            this.vBtIOnCsTA6 = new ListView();
            this.gUrIOXvfC6i = new GroupBox();
            this.sk7IOMiJd5W = new wU9gMoHofwQfPUKlBtk();
            this.RB4IOigcWxM = new Button();
            this.AyBIOA4slEu.SuspendLayout();
            this.gUrIOXvfC6i.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x188, 0x13f);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x1d8, 0x13f);
            this.AyBIOA4slEu.Controls.Add(this.RB4IOigcWxM);
            this.AyBIOA4slEu.Controls.Add(this.kicIOlYkfGK);
            this.AyBIOA4slEu.Controls.Add(this.sruIOkgXnZ9);
            this.AyBIOA4slEu.Controls.Add(this.GujIO8d5hs4);
            this.AyBIOA4slEu.Controls.Add(this.f52IO5c9IfC);
            this.AyBIOA4slEu.Controls.Add(this.vBtIOnCsTA6);
            this.AyBIOA4slEu.Location = new Point(8, 4);
            this.AyBIOA4slEu.Name = "gbColumns";
            this.AyBIOA4slEu.Size = new Size(0x114, 0x130);
            this.AyBIOA4slEu.TabIndex = 1;
            this.AyBIOA4slEu.TabStop = false;
            this.AyBIOA4slEu.Text = "Columns";
            this.kicIOlYkfGK.Location = new Point(0xac, 0x10c);
            this.kicIOlYkfGK.Name = "btnDown";
            this.kicIOlYkfGK.Size = new Size(0x18, 0x18);
            this.kicIOlYkfGK.TabIndex = 4;
            this.kicIOlYkfGK.UseVisualStyleBackColor = true;
            this.kicIOlYkfGK.Click += new EventHandler(this.XBGI1r6YCFq);
            this.sruIOkgXnZ9.Location = new Point(0xac, 240);
            this.sruIOkgXnZ9.Name = "btnUp";
            this.sruIOkgXnZ9.Size = new Size(0x18, 0x18);
            this.sruIOkgXnZ9.TabIndex = 3;
            this.sruIOkgXnZ9.UseVisualStyleBackColor = true;
            this.sruIOkgXnZ9.Click += new EventHandler(this.mQaI1uB9hdg);
            this.GujIO8d5hs4.Location = new Point(0xac, 0x30);
            this.GujIO8d5hs4.Name = "btnRemove";
            this.GujIO8d5hs4.Size = new Size(0x5f, 0x17);
            this.GujIO8d5hs4.TabIndex = 2;
            this.GujIO8d5hs4.Text = "Remove";
            this.GujIO8d5hs4.UseVisualStyleBackColor = true;
            this.GujIO8d5hs4.Click += new EventHandler(this.i22I1BP3y2p);
            this.f52IO5c9IfC.Location = new Point(0xac, 20);
            this.f52IO5c9IfC.Name = "btnAdd";
            this.f52IO5c9IfC.Size = new Size(0x5f, 0x17);
            this.f52IO5c9IfC.TabIndex = 1;
            this.f52IO5c9IfC.Text = "Add";
            this.f52IO5c9IfC.UseVisualStyleBackColor = true;
            this.f52IO5c9IfC.Click += new EventHandler(this.WZuI16RxiEE);
            this.vBtIOnCsTA6.HideSelection = false;
            this.vBtIOnCsTA6.LabelEdit = true;
            this.vBtIOnCsTA6.Location = new Point(12, 20);
            this.vBtIOnCsTA6.Name = "lvColumns";
            this.vBtIOnCsTA6.Size = new Size(0x98, 0x110);
            this.vBtIOnCsTA6.TabIndex = 0;
            this.vBtIOnCsTA6.UseCompatibleStateImageBehavior = false;
            this.vBtIOnCsTA6.View = View.List;
            this.vBtIOnCsTA6.SelectedIndexChanged += new EventHandler(this.aEbI1c7umpk);
            this.vBtIOnCsTA6.AfterLabelEdit += new LabelEditEventHandler(this.oTkI1z6eyb0);
            this.gUrIOXvfC6i.Controls.Add(this.sk7IOMiJd5W);
            this.gUrIOXvfC6i.Location = new Point(0x124, 4);
            this.gUrIOXvfC6i.Name = "gbProperties";
            this.gUrIOXvfC6i.Size = new Size(0x100, 0x130);
            this.gUrIOXvfC6i.TabIndex = 2;
            this.gUrIOXvfC6i.TabStop = false;
            this.gUrIOXvfC6i.Text = "Properties";
            this.sk7IOMiJd5W.CommandsActiveLinkColor = SystemColors.ActiveCaption;
            this.sk7IOMiJd5W.CommandsDisabledLinkColor = SystemColors.ControlDark;
            this.sk7IOMiJd5W.CommandsLinkColor = SystemColors.ActiveCaption;
            this.sk7IOMiJd5W.LineColor = SystemColors.Control;
            this.sk7IOMiJd5W.Location = new Point(12, 20);
            this.sk7IOMiJd5W.Name = "frPropertyGrid1";
            this.sk7IOMiJd5W.PropertySort = PropertySort.Alphabetical;
            this.sk7IOMiJd5W.Size = new Size(0xe8, 0x110);
            this.sk7IOMiJd5W.TabIndex = 0;
            this.sk7IOMiJd5W.PropertyValueChanged += new PropertyValueChangedEventHandler(this.ukQIOZ5Wrv4);
            this.RB4IOigcWxM.Location = new Point(0xac, 0x4c);
            this.RB4IOigcWxM.Name = "btnAddAll";
            this.RB4IOigcWxM.Size = new Size(0x5f, 0x17);
            this.RB4IOigcWxM.TabIndex = 5;
            this.RB4IOigcWxM.Text = "Add all";
            this.RB4IOigcWxM.UseVisualStyleBackColor = true;
            this.RB4IOigcWxM.Click += new EventHandler(this.lKdI1yOSbLZ);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x22c, 0x161);
            base.Controls.Add(this.gUrIOXvfC6i);
            base.Controls.Add(this.AyBIOA4slEu);
            base.Name = "GridControlColumnsEditorForm";
            this.Text = "Edit Columns";
            base.FormClosed += new FormClosedEventHandler(this.gcWIO2aG2qx);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.AyBIOA4slEu, 0);
            base.Controls.SetChildIndex(this.gUrIOXvfC6i, 0);
            this.AyBIOA4slEu.ResumeLayout(false);
            this.gUrIOXvfC6i.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CwEI1QWJiMT()
        {
            this.vBtIOnCsTA6.Items.Clear();
            foreach (GridControlColumn column in this.Columns)
            {
                ListViewItem item = this.vBtIOnCsTA6.Items.Add(column.HeaderText, 0x71);
                item.Tag = column;
            }
            if (this.vBtIOnCsTA6.Items.Count > 0)
            {
                this.vBtIOnCsTA6.Items[0].Selected = true;
            }
            this.NBfI1dhR47Y();
            this.vBtIOnCsTA6.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.uHMIOYF0qdN != null))
            {
                this.uHMIOYF0qdN.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gcWIO2aG2qx(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult != DialogResult.OK)
            {
                this.hgjIOSYBOgL.Assign(this.jONIO7oPk8W);
            }
            this.o7aIO4Eee4q.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i22I1BP3y2p(object  , EventArgs  )
        {
            while (this.vBtIOnCsTA6.SelectedItems.Count > 0)
            {
                GridControlColumn tag = this.vBtIOnCsTA6.SelectedItems[0].Tag as GridControlColumn;
                this.Columns.Remove(tag);
                this.vBtIOnCsTA6.Items.Remove(this.vBtIOnCsTA6.SelectedItems[0]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lKdI1yOSbLZ(object  , EventArgs  )
        {
            this.hgjIOSYBOgL.Columns.Clear();
            foreach (Column column in this.hgjIOSYBOgL.DataSource.Columns)
            {
                GridControlColumn column2 = new GridControlColumn {
                    HeaderText = column.Alias,
                    DataColumn = this.hgjIOSYBOgL.DataSource.Alias + "." + column.Alias
                };
                this.hgjIOSYBOgL.Columns.Add(column2);
            }
            this.CwEI1QWJiMT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,GridControlColumnsEditor");
            this.Text = res.Get("");
            this.AyBIOA4slEu.Text = res.Get("Columns");
            this.gUrIOXvfC6i.Text = res.Get("Properties");
            this.f52IO5c9IfC.Text = res.Get("Add");
            this.GujIO8d5hs4.Text = res.Get("Remove");
            this.RB4IOigcWxM.Text = res.Get("AddAll");
            this.sruIOkgXnZ9.Image = Res.GetImage(0xd0);
            this.kicIOlYkfGK.Image = Res.GetImage(0xd1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mQaI1uB9hdg(object  , EventArgs  )
        {
            if (this.vBtIOnCsTA6.SelectedItems.Count == 1)
            {
                int num = this.vBtIOnCsTA6.SelectedIndices[0];
                if (num > 0)
                {
                    ListViewItem item = this.vBtIOnCsTA6.SelectedItems[0];
                    this.vBtIOnCsTA6.Items.Remove(item);
                    this.vBtIOnCsTA6.Items.Insert(num - 1, item);
                    GridControlColumn column = this.Columns[num];
                    this.Columns.Remove(column);
                    this.Columns.Insert(num - 1, column);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NBfI1dhR47Y()
        {
            bool flag = !ReferenceEquals(this.Wq5IOoQQWlW(), null);
            this.GujIO8d5hs4.Enabled = flag;
            this.sruIOkgXnZ9.Enabled = flag;
            this.kicIOlYkfGK.Enabled = flag;
            this.gUrIOXvfC6i.Enabled = flag;
            List<object> list = new List<object>();
            foreach (ListViewItem item in this.vBtIOnCsTA6.SelectedItems)
            {
                list.Add(item.Tag);
            }
            this.sk7IOMiJd5W.SelectedObjects = list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oTkI1z6eyb0(object  , LabelEditEventArgs  )
        {
            if ( .Label != null)
            {
                if ( .Label == "")
                {
                     .CancelEdit = true;
                }
                else
                {
                    (this.vBtIOnCsTA6.Items[ .Item].Tag as GridControlColumn).HeaderText =  .Label;
                    this.NBfI1dhR47Y();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ukQIOZ5Wrv4(object  , PropertyValueChangedEventArgs  )
        {
            List<object> list = new List<object>();
            list.AddRange(this.sk7IOMiJd5W.SelectedObjects);
            foreach (ListViewItem item in this.vBtIOnCsTA6.Items)
            {
                GridControlColumn tag = item.Tag as GridControlColumn;
                if (list.Contains(tag))
                {
                    item.Text = tag.HeaderText;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GridControlColumn Wq5IOoQQWlW() => 
            (this.vBtIOnCsTA6.SelectedItems.Count != 0) ? (this.vBtIOnCsTA6.SelectedItems[0].Tag as GridControlColumn) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WZuI16RxiEE(object  , EventArgs  )
        {
            GridControlColumn column = new GridControlColumn {
                HeaderText = "Column"
            };
            this.Columns.Add(column);
            ListViewItem item = this.vBtIOnCsTA6.Items.Add(column.HeaderText, 0x71);
            item.Tag = column;
            item.BeginEdit();
            this.NBfI1dhR47Y();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XBGI1r6YCFq(object  , EventArgs  )
        {
            if (this.vBtIOnCsTA6.SelectedItems.Count == 1)
            {
                int num = this.vBtIOnCsTA6.SelectedIndices[0];
                if (num < (this.vBtIOnCsTA6.Items.Count - 1))
                {
                    ListViewItem item = this.vBtIOnCsTA6.SelectedItems[0];
                    this.vBtIOnCsTA6.Items.Remove(item);
                    this.vBtIOnCsTA6.Items.Insert(num + 1, item);
                    GridControlColumn column = this.Columns[num];
                    this.Columns.Remove(column);
                    this.Columns.Insert(num + 1, column);
                }
            }
        }

        public GridControl Grid
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hgjIOSYBOgL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.hgjIOSYBOgL = value;
                this.jONIO7oPk8W = new GridControl();
                this.jONIO7oPk8W.Assign(value);
                this.CwEI1QWJiMT();
                this.RB4IOigcWxM.Enabled = !ReferenceEquals(this.hgjIOSYBOgL.DataSource, null);
            }
        }

        private GridControlColumnCollection Columns =>
            this.hgjIOSYBOgL.Columns;
    }
}

