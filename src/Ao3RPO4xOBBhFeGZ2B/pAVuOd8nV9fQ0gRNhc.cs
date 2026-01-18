namespace Ao3RPO4xOBBhFeGZ2B
{
    using FastReport.Design;
    using FastReport.Design.StandardDesigner;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class pAVuOd8nV9fQ0gRNhc : DesignerOptionsPage
    {
        private IContainer pJBk3Zn4x9;
        private TabPage iwZkWVwwk4;
        private ListBox xB1keKG0jh;
        private Label FsVkbOYNZp;
        private Button KEvkw4jEqi;
        private Button MiJkhk4qi2;
        private Button mU8kF0B025;
        private Button OTTkDOK4xx;
        private Label fq2kqsWYIW;
        private ComboBox cf2kKIcvOi;
        private Label YWpkaYWue8;
        private CheckBox BwSkmygcxR;
        private Designer Vhhk0iAKMc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public pAVuOd8nV9fQ0gRNhc(Designer  )
        {
            this.Vhhk0iAKMc =  ;
            this.RQAksmOSya();
            this.tyhktdnpYn();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.pJBk3Zn4x9 != null))
            {
                this.pJBk3Zn4x9.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Done(DialogResult  )
        {
            if (  == DialogResult.OK)
            {
                if (this.BwSkmygcxR.Checked && !Config.UseRibbon)
                {
                    foreach (Bar bar in this.Vhhk0iAKMc.FYQ27vCvw47().get_Bars())
                    {
                        if (bar is ToolbarBase)
                        {
                            bar.Hide();
                        }
                    }
                }
                else if (!this.BwSkmygcxR.Checked && Config.UseRibbon)
                {
                    foreach (Bar bar2 in this.Vhhk0iAKMc.FYQ27vCvw47().get_Bars())
                    {
                        if (bar2 is ToolbarBase)
                        {
                            bar2.Show();
                        }
                    }
                }
                Config.UseRibbon = this.BwSkmygcxR.Checked;
                Config.UIStyle = (UIStyle) this.cf2kKIcvOi.SelectedIndex;
                this.Vhhk0iAKMc.UIStyle = (UIStyle) this.cf2kKIcvOi.SelectedIndex;
                XmlItem item = Config.Root.FindItem("Plugins");
                item.Clear();
                foreach (object obj2 in this.xB1keKG0jh.Items)
                {
                    XmlItem item2 = item.Add();
                    item2.Name = "Plugin";
                    item2.SetProp("Name", obj2.ToString());
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EVokUg4XAc(object  , EventArgs  )
        {
            int selectedIndex = this.xB1keKG0jh.SelectedIndex;
            if (selectedIndex < (this.xB1keKG0jh.Items.Count - 1))
            {
                object selectedItem = this.xB1keKG0jh.SelectedItem;
                this.xB1keKG0jh.Items.Remove(selectedItem);
                this.xB1keKG0jh.Items.Insert(selectedIndex + 1, selectedItem);
                this.xB1keKG0jh.SelectedItem = selectedItem;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init()
        {
            this.cf2kKIcvOi.SelectedIndex = (int) this.Vhhk0iAKMc.UIStyle;
            this.BwSkmygcxR.Checked = Config.UseRibbon;
            this.MiJkhk4qi2.Image = Res.GetImage(0xd0);
            this.KEvkw4jEqi.Image = Res.GetImage(0xd1);
            XmlItem item = Config.Root.FindItem("Plugins");
            for (int i = 0; i < item.Count; i++)
            {
                XmlItem item2 = item[i];
                this.k0CkR2YmP1(item2.GetProp("Name"));
            }
            this.FsVkbOYNZp.Width = this.iwZkWVwwk4.Width - (this.FsVkbOYNZp.Left * 2);
            this.FsVkbOYNZp.Height = this.iwZkWVwwk4.Height - this.FsVkbOYNZp.Top;
            this.KX2k9q8T5j(this, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k0CkR2YmP1(string  )
        {
            this.xB1keKG0jh.Items.Add( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void knrkEuTUIS(object  , EventArgs  )
        {
            int selectedIndex = this.xB1keKG0jh.SelectedIndex;
            if (selectedIndex > 0)
            {
                object selectedItem = this.xB1keKG0jh.SelectedItem;
                this.xB1keKG0jh.Items.Remove(selectedItem);
                this.xB1keKG0jh.Items.Insert(selectedIndex - 1, selectedItem);
                this.xB1keKG0jh.SelectedItem = selectedItem;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KX2k9q8T5j(object  , EventArgs  )
        {
            bool flag = this.xB1keKG0jh.SelectedItems.Count != 0;
            this.mU8kF0B025.Enabled = flag;
            this.MiJkhk4qi2.Enabled = flag;
            this.KEvkw4jEqi.Enabled = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ONikCdyYap(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Assembly");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.k0CkR2YmP1(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RQAksmOSya()
        {
            this.iwZkWVwwk4 = new TabPage();
            this.xB1keKG0jh = new ListBox();
            this.FsVkbOYNZp = new Label();
            this.KEvkw4jEqi = new Button();
            this.MiJkhk4qi2 = new Button();
            this.mU8kF0B025 = new Button();
            this.OTTkDOK4xx = new Button();
            this.fq2kqsWYIW = new Label();
            this.YWpkaYWue8 = new Label();
            this.cf2kKIcvOi = new ComboBox();
            this.BwSkmygcxR = new CheckBox();
            base.tc1.SuspendLayout();
            base.tab1.SuspendLayout();
            this.iwZkWVwwk4.SuspendLayout();
            base.SuspendLayout();
            base.tc1.Controls.Add(this.iwZkWVwwk4);
            base.tc1.Controls.SetChildIndex(this.iwZkWVwwk4, 0);
            base.tc1.Controls.SetChildIndex(base.tab1, 0);
            base.tab1.Controls.Add(this.BwSkmygcxR);
            base.tab1.Controls.Add(this.cf2kKIcvOi);
            base.tab1.Controls.Add(this.YWpkaYWue8);
            base.tab1.Text = "User Interface";
            this.iwZkWVwwk4.Controls.Add(this.xB1keKG0jh);
            this.iwZkWVwwk4.Controls.Add(this.FsVkbOYNZp);
            this.iwZkWVwwk4.Controls.Add(this.KEvkw4jEqi);
            this.iwZkWVwwk4.Controls.Add(this.MiJkhk4qi2);
            this.iwZkWVwwk4.Controls.Add(this.mU8kF0B025);
            this.iwZkWVwwk4.Controls.Add(this.OTTkDOK4xx);
            this.iwZkWVwwk4.Controls.Add(this.fq2kqsWYIW);
            this.iwZkWVwwk4.Location = new Point(4, 0x16);
            this.iwZkWVwwk4.Name = "tab2";
            this.iwZkWVwwk4.Padding = new Padding(3);
            this.iwZkWVwwk4.Size = new Size(0x170, 250);
            this.iwZkWVwwk4.TabIndex = 1;
            this.iwZkWVwwk4.Text = "Plugins";
            this.iwZkWVwwk4.UseVisualStyleBackColor = true;
            this.xB1keKG0jh.DrawMode = DrawMode.OwnerDrawFixed;
            this.xB1keKG0jh.FormattingEnabled = true;
            this.xB1keKG0jh.IntegralHeight = false;
            this.xB1keKG0jh.ItemHeight = 0x13;
            this.xB1keKG0jh.Location = new Point(0x10, 0x24);
            this.xB1keKG0jh.Name = "lbPlugins";
            this.xB1keKG0jh.Size = new Size(0xfc, 0xb0);
            this.xB1keKG0jh.TabIndex = 14;
            this.xB1keKG0jh.DrawItem += new DrawItemEventHandler(this.sYHkGN7PrT);
            this.xB1keKG0jh.SelectedIndexChanged += new EventHandler(this.KX2k9q8T5j);
            this.FsVkbOYNZp.Location = new Point(0x10, 0xd8);
            this.FsVkbOYNZp.Name = "lblNote";
            this.FsVkbOYNZp.Size = new Size(0x150, 0x1c);
            this.FsVkbOYNZp.TabIndex = 13;
            this.FsVkbOYNZp.Text = "Note: changes made will take effect on FastReport restart.";
            this.KEvkw4jEqi.Location = new Point(280, 0xbc);
            this.KEvkw4jEqi.Name = "btnDown";
            this.KEvkw4jEqi.Size = new Size(0x18, 0x17);
            this.KEvkw4jEqi.TabIndex = 12;
            this.KEvkw4jEqi.UseVisualStyleBackColor = true;
            this.KEvkw4jEqi.Click += new EventHandler(this.EVokUg4XAc);
            this.MiJkhk4qi2.Location = new Point(280, 160);
            this.MiJkhk4qi2.Name = "btnUp";
            this.MiJkhk4qi2.Size = new Size(0x18, 0x17);
            this.MiJkhk4qi2.TabIndex = 11;
            this.MiJkhk4qi2.UseVisualStyleBackColor = true;
            this.MiJkhk4qi2.Click += new EventHandler(this.knrkEuTUIS);
            this.mU8kF0B025.Location = new Point(280, 0x40);
            this.mU8kF0B025.Name = "btnRemove";
            this.mU8kF0B025.Size = new Size(0x4b, 0x17);
            this.mU8kF0B025.TabIndex = 10;
            this.mU8kF0B025.Text = "Remove";
            this.mU8kF0B025.UseVisualStyleBackColor = true;
            this.mU8kF0B025.Click += new EventHandler(this.VFLkjIEo69);
            this.OTTkDOK4xx.Location = new Point(280, 0x24);
            this.OTTkDOK4xx.Name = "btnAdd";
            this.OTTkDOK4xx.Size = new Size(0x4b, 0x17);
            this.OTTkDOK4xx.TabIndex = 9;
            this.OTTkDOK4xx.Text = "Add";
            this.OTTkDOK4xx.UseVisualStyleBackColor = true;
            this.OTTkDOK4xx.Click += new EventHandler(this.ONikCdyYap);
            this.fq2kqsWYIW.AutoSize = true;
            this.fq2kqsWYIW.Location = new Point(0x10, 0x10);
            this.fq2kqsWYIW.Name = "lblHint";
            this.fq2kqsWYIW.Size = new Size(0xaf, 13);
            this.fq2kqsWYIW.TabIndex = 8;
            this.fq2kqsWYIW.Text = "List of installed FastReport plugins:";
            this.YWpkaYWue8.AutoSize = true;
            this.YWpkaYWue8.Location = new Point(0x10, 20);
            this.YWpkaYWue8.Name = "lblUIStyle";
            this.YWpkaYWue8.Size = new Size(0x69, 13);
            this.YWpkaYWue8.TabIndex = 0;
            this.YWpkaYWue8.Text = "User interface style:";
            this.cf2kKIcvOi.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cf2kKIcvOi.FormattingEnabled = true;
            this.cf2kKIcvOi.Location = new Point(0xc0, 0x10);
            this.cf2kKIcvOi.Name = "cbxUIStyle";
            this.cf2kKIcvOi.Size = new Size(160, 0x15);
            this.cf2kKIcvOi.TabIndex = 1;
            this.BwSkmygcxR.AutoSize = true;
            this.BwSkmygcxR.Location = new Point(0x13, 0x38);
            this.BwSkmygcxR.Name = "cbxRibbon";
            this.BwSkmygcxR.Size = new Size(0xa8, 0x11);
            this.BwSkmygcxR.TabIndex = 2;
            this.BwSkmygcxR.Text = "Use the new Ribbon interface";
            this.BwSkmygcxR.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x18e, 0x143);
            base.Name = "PluginsOptions";
            base.tc1.ResumeLayout(false);
            base.tab1.ResumeLayout(false);
            base.tab1.PerformLayout();
            this.iwZkWVwwk4.ResumeLayout(false);
            this.iwZkWVwwk4.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sYHkGN7PrT(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                 .Graphics.DrawImage(Res.GetImage(0x59),  .Bounds.Left,  .Bounds.Top + 1);
                TextRenderer.DrawText( .Graphics, this.xB1keKG0jh.Items[ .Index].ToString(),  .Font, new Rectangle( .Bounds.Left + 20,  .Bounds.Top + 2,  .Bounds.Width - 20,  .Bounds.Height),  .ForeColor, TextFormatFlags.PathEllipsis);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tyhktdnpYn()
        {
            MyRes res = new MyRes("Forms,UIOptions");
            base.tab1.Text = res.Get("");
            this.YWpkaYWue8.Text = res.Get("Appearance");
            this.cf2kKIcvOi.Items.AddRange(UIStyleUtils.UIStyleNames);
            this.BwSkmygcxR.Text = res.Get("Ribbon");
            res = new MyRes("Forms,PluginsOptions");
            this.iwZkWVwwk4.Text = res.Get("");
            this.fq2kqsWYIW.Text = res.Get("Hint");
            this.OTTkDOK4xx.Text = res.Get("Add");
            this.mU8kF0B025.Text = res.Get("Remove");
            this.FsVkbOYNZp.Text = res.Get("Note");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VFLkjIEo69(object  , EventArgs  )
        {
            this.xB1keKG0jh.Items.Remove(this.xB1keKG0jh.SelectedItem);
        }
    }
}

