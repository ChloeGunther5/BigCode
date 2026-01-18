namespace FastReport.Design.ToolWindows
{
    using ByduY3dgJQL0S3uLvH3;
    using FastReport;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.Utils;
    using heTk2u65rjIm4n4REtR;
    using mVVNk5xpFyB5oHAVQCo;
    using OPY2nPJf5U9Ht5vxIXu;
    using rVKhklPWxHka5j1hN2U;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using x7HQU9derdhatLMLIDd;

    public class DictionaryWindow : ToolWindowBase
    {
        private Bar LTq45cgJJq;
        private ButtonItem Dwv4n1HnGW;
        private ButtonItem Mnx4XiMoWO;
        private ButtonItem Mdo4Men1jc;
        private ButtonItem WZf4iWAsrN;
        private ButtonItem jEJ4SXwIID;
        private ButtonItem m7j47oYNth;
        private ButtonItem GnC44ISyKl;
        private ButtonItem DU6410RKsB;
        private ButtonItem hXg4OkffgJ;
        private ButtonItem di54v0LS4o;
        private ButtonItem Apf4N93TWb;
        private ButtonItem ULJ4L0CnSU;
        private ButtonItem QSD4TALVLS;
        private ButtonItem uP74sujSNX;
        private ContextMenuBar yXG4tkg1LD;
        private ButtonItem hTS4Rlss4M;
        private ButtonItem dEU4Co85rb;
        private ButtonItem QnG4j0fLrk;
        private ButtonItem BZW4EZEfbF;
        private ButtonItem A3Y4UJ4dwR;
        private ButtonItem gjk49rirOC;
        private TreeView Qf94GvQ5kW;
        private Splitter REp43oXWl3;
        private XA1aFc6m8GysbpRiq0q Ayq4WyWuxE;
        private Report yWL4eTuZQs;
        private List<string> qVU4bDBHss;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DictionaryWindow(Designer designer) : base(designer)
        {
            this.set_Name("DictionaryWindow");
            base.set_Image(Res.GetImage(0x48));
            this.LTq45cgJJq = new Bar();
            this.LTq45cgJJq.Dock = DockStyle.Top;
            this.LTq45cgJJq.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.LTq45cgJJq.set_RoundCorners(false);
            this.Dwv4n1HnGW = new ButtonItem();
            this.Dwv4n1HnGW.set_AutoExpandOnClick(true);
            this.Mnx4XiMoWO = this.WBE7q1BIOe(Res.GetImage(0x44), new EventHandler(this.C9A7Cf9JiD));
            this.Mdo4Men1jc = this.WBE7q1BIOe(Res.GetImage(0x33), new EventHandler(this.rE87jjlbMY));
            this.WZf4iWAsrN = this.WBE7q1BIOe(Res.GetImage(0x36), new EventHandler(this.J4B7UqidlF));
            ButtonItem[] itemArray = new ButtonItem[] { this.Dwv4n1HnGW, this.Mnx4XiMoWO, this.Mdo4Men1jc, this.WZf4iWAsrN };
            this.LTq45cgJJq.get_Items().AddRange(itemArray);
            this.jEJ4SXwIID = this.WBE7q1BIOe(Res.GetImage(0), new EventHandler(this.uiF77LO2eG));
            this.m7j47oYNth = this.WBE7q1BIOe(Res.GetImage(1), new EventHandler(this.QJt74BT23g));
            this.GnC44ISyKl = this.WBE7q1BIOe(null, new EventHandler(this.xVC7O1LKbY));
            this.DU6410RKsB = this.WBE7q1BIOe(Res.GetImage(2), new EventHandler(this.JEu71IveXd));
            this.hXg4OkffgJ = this.WBE7q1BIOe(null, new EventHandler(base.Designer.cmdChooseData.Invoke));
            this.hXg4OkffgJ.set_BeginGroup(true);
            this.di54v0LS4o = this.WBE7q1BIOe(Res.GetImage(0x89), new EventHandler(base.Designer.cmdAddData.Invoke));
            this.di54v0LS4o.set_BeginGroup(true);
            this.Apf4N93TWb = this.WBE7q1BIOe(Res.GetImage(0x8b), new EventHandler(this.Qv07LtitTu));
            this.uP74sujSNX = this.WBE7q1BIOe(Res.GetImage(0x37), new EventHandler(this.tgu7TtUfSS));
            this.ULJ4L0CnSU = this.WBE7q1BIOe(Res.GetImage(0x38), new EventHandler(this.k0g7sFkEkA));
            this.QSD4TALVLS = this.WBE7q1BIOe(Res.GetImage(0x41), new EventHandler(this.ujs7tICKba));
            ButtonItem[] itemArray2 = new ButtonItem[] { this.jEJ4SXwIID, this.m7j47oYNth, this.GnC44ISyKl, this.DU6410RKsB, this.hXg4OkffgJ, this.di54v0LS4o, this.Apf4N93TWb, this.uP74sujSNX, this.ULJ4L0CnSU };
            itemArray2[9] = this.QSD4TALVLS;
            this.Dwv4n1HnGW.get_SubItems().AddRange(itemArray2);
            this.Dwv4n1HnGW.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.AI37vguhmA));
            this.yXG4tkg1LD = new ContextMenuBar();
            this.yXG4tkg1LD.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.hTS4Rlss4M = new ButtonItem();
            this.yXG4tkg1LD.get_Items().Add(this.hTS4Rlss4M);
            this.dEU4Co85rb = this.WBE7q1BIOe(null, new EventHandler(this.I7q7R15TWL));
            this.dEU4Co85rb.get_Shortcuts().Add(0x71);
            this.QnG4j0fLrk = this.WBE7q1BIOe(Res.GetImage(0x44), new EventHandler(this.C9A7Cf9JiD));
            this.BZW4EZEfbF = this.WBE7q1BIOe(Res.GetImage(0x33), new EventHandler(this.rE87jjlbMY));
            this.A3Y4UJ4dwR = this.WBE7q1BIOe(null, new EventHandler(this.TDp7EXiWCc));
            this.gjk49rirOC = this.WBE7q1BIOe(Res.GetImage(0x36), new EventHandler(this.J4B7UqidlF));
            ButtonItem[] itemArray3 = new ButtonItem[] { this.dEU4Co85rb, this.QnG4j0fLrk, this.BZW4EZEfbF, this.A3Y4UJ4dwR, this.gjk49rirOC };
            this.hTS4Rlss4M.get_SubItems().AddRange(itemArray3);
            this.hTS4Rlss4M.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.jmi7NZD3uU));
            this.Qf94GvQ5kW = new TreeView();
            this.Qf94GvQ5kW.Dock = DockStyle.Fill;
            this.Qf94GvQ5kW.BorderStyle = BorderStyle.None;
            this.Qf94GvQ5kW.ImageList = Res.GetImages();
            this.Qf94GvQ5kW.LabelEdit = true;
            this.Qf94GvQ5kW.HideSelection = false;
            this.Qf94GvQ5kW.AllowDrop = true;
            this.Qf94GvQ5kW.MouseDown += new MouseEventHandler(this.OeD7W1st4V);
            this.Qf94GvQ5kW.BeforeLabelEdit += new NodeLabelEditEventHandler(this.eBl7e8qgK1);
            this.Qf94GvQ5kW.AfterLabelEdit += new NodeLabelEditEventHandler(this.VQO7bimd7x);
            this.Qf94GvQ5kW.KeyDown += new KeyEventHandler(this.uZx73CO8in);
            this.Qf94GvQ5kW.AfterSelect += new TreeViewEventHandler(this.fBF7wIcDH9);
            this.Qf94GvQ5kW.DoubleClick += new EventHandler(this.C9A7Cf9JiD);
            this.Qf94GvQ5kW.ItemDrag += new ItemDragEventHandler(this.DXk7hWlXdI);
            this.Qf94GvQ5kW.DragOver += new DragEventHandler(this.lB47FiIrDb);
            this.Qf94GvQ5kW.DragDrop += new DragEventHandler(this.OpI7D0sspQ);
            this.yXG4tkg1LD.SetContextMenuEx(this.Qf94GvQ5kW, this.hTS4Rlss4M);
            this.REp43oXWl3 = new Splitter();
            this.REp43oXWl3.Dock = DockStyle.Bottom;
            this.REp43oXWl3.Visible = false;
            this.Ayq4WyWuxE = new XA1aFc6m8GysbpRiq0q();
            this.Ayq4WyWuxE.Dock = DockStyle.Bottom;
            this.Ayq4WyWuxE.Height = 70;
            this.Ayq4WyWuxE.Visible = false;
            Control[] controls = new Control[] { this.Qf94GvQ5kW, this.REp43oXWl3, this.Ayq4WyWuxE, this.LTq45cgJJq };
            base.ParentControl.Controls.AddRange(controls);
            this.qVU4bDBHss = new List<string>();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AI37vguhmA(object  , PopupOpenEventArgs  )
        {
            while (this.Dwv4n1HnGW.get_SubItems().get_Item(this.Dwv4n1HnGW.get_SubItems().Count - 1) != this.hXg4OkffgJ)
            {
                this.Dwv4n1HnGW.get_SubItems().RemoveAt(this.Dwv4n1HnGW.get_SubItems().Count - 1);
            }
            ButtonItem[] itemArray = new ButtonItem[] { this.di54v0LS4o, this.Apf4N93TWb, this.uP74sujSNX, this.ULJ4L0CnSU, this.QSD4TALVLS };
            this.Dwv4n1HnGW.get_SubItems().AddRange(itemArray);
            this.jEJ4SXwIID.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.m7j47oYNth.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.GnC44ISyKl.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.DU6410RKsB.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.hXg4OkffgJ.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.di54v0LS4o.set_Enabled(base.Designer.cmdAddData.Enabled);
            this.Apf4N93TWb.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.ULJ4L0CnSU.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.QSD4TALVLS.set_Enabled(base.Designer.cmdChooseData.Enabled);
            this.uP74sujSNX.set_Enabled(base.Designer.cmdChooseData.Enabled && this.fPx4A08q0I());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool aLA7KkT0I2() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag is DataComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C9A7Cf9JiD(object  , EventArgs  )
        {
            if (this.pyn4VvLGJl())
            {
                IHasEditor tag = this.Qf94GvQ5kW.SelectedNode.Tag as IHasEditor;
                if ((tag != null) && tag.InvokeEditor())
                {
                    this.G7L7MTy7NY();
                    this.ecE7iVVjq5();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TreeNode dCZ7kK5s4w(TreeNodeCollection  , string  )
        {
            TreeNode node2;
            using (IEnumerator enumerator =  .GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        TreeNode current = (TreeNode) enumerator.Current;
                        if (current.Text !=  )
                        {
                            continue;
                        }
                        node2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return node2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DXk7hWlXdI(object  , ItemDragEventArgs  )
        {
            this.Qf94GvQ5kW.SelectedNode =  .Item as TreeNode;
            string text = "";
            TreeNode selectedNode = this.Qf94GvQ5kW.SelectedNode;
            switch (selectedNode.Tag)
            {
                case ((Column _) && !(selectedNode.Tag is DataSourceBase)):
                    while (true)
                    {
                        if (selectedNode.Tag is DataSourceBase)
                        {
                            text = (selectedNode.Tag as DataSourceBase).xtKhMU1j9b() + "." + text;
                            break;
                        }
                        text = selectedNode.Text + ((text == "") ? "" : ".") + text;
                        selectedNode = selectedNode.Parent;
                    }
                    break;

                default:
                    if ((selectedNode.Tag is Parameter) || (selectedNode.Tag is Total))
                    {
                        while ((selectedNode != null) && (selectedNode.Tag != null))
                        {
                            if ((selectedNode.Tag is Parameter) || (selectedNode.Tag is Total))
                            {
                                text = selectedNode.Text + ((text == "") ? "" : ".") + text;
                            }
                            selectedNode = selectedNode.Parent;
                        }
                    }
                    else if (selectedNode.Tag is MethodInfo)
                    {
                        MethodInfo tag = selectedNode.Tag as MethodInfo;
                        ParameterInfo[] parameters = tag.GetParameters();
                        int length = parameters.Length;
                        if ((length > 0) && (parameters[0].Name == "thisReport"))
                        {
                            length--;
                        }
                        text = tag.Name + "(" + ((length > 1) ? "".PadRight(length - 1, ',') : "") + ")";
                    }
                    break;
            }
            if (text != "")
            {
                this.Qf94GvQ5kW.DoDragDrop(new DraggedItem(this.Qf94GvQ5kW.SelectedNode.Tag, text), DragDropEffects.Move);
            }
            else
            {
                this.Qf94GvQ5kW.DoDragDrop( .Item, DragDropEffects.None);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eBl7e8qgK1(object  , NodeLabelEditEventArgs  )
        {
            if (((!this.HP27QUoNcU() && (!this.YNi7y3FZyg() && (!this.xNl7mXDuKX() && !this.Nem7PHgvTB()))) || base.Designer.Restrictions.DontEditData) || (this.Qf94GvQ5kW.SelectedNode.Tag as Base).HasRestriction(Restrictions.DontModify))
            {
                 .CancelEdit = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ecE7iVVjq5()
        {
            base.Designer.SetModified(this, "EditData");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fBF7wIcDH9(object  , TreeViewEventArgs  )
        {
            if (this.Qf94GvQ5kW.SelectedNode != null)
            {
                object tag = this.Qf94GvQ5kW.SelectedNode.Tag;
                base.Designer.SelectedObjects.Clear();
                if (tag is Base)
                {
                    base.Designer.SelectedObjects.Add(tag as Base);
                }
                base.Designer.SelectionChanged(this);
                this.FsX7SAK9Gp();
                bool flag = (tag is MethodInfo) || (tag is SystemVariable);
                this.REp43oXWl3.Visible = flag;
                this.Ayq4WyWuxE.Visible = flag;
                if (flag)
                {
                    this.Ayq4WyWuxE.zNq21VmuxV5(this.yWL4eTuZQs, tag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool fPx4A08q0I() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && ((this.Qf94GvQ5kW.SelectedNode.Tag is DataSourceBase) && !(this.Qf94GvQ5kW.SelectedNode.Tag is BusinessObjectDataSource));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FsX7SAK9Gp()
        {
            this.Mnx4XiMoWO.set_Enabled(this.pyn4VvLGJl());
            this.Mdo4Men1jc.set_Enabled(this.vEq4prUgay());
            this.WZf4iWAsrN.set_Enabled(this.HP27QUoNcU());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G7L7MTy7NY()
        {
            this.qVU4bDBHss.Clear();
            this.H5S759Prjk(this.Qf94GvQ5kW.Nodes);
            TreeView view = new TreeView();
            if (this.yWL4eTuZQs != null)
            {
                bool flag = this.yWL4eTuZQs.Dictionary.Connections.Count > 0;
                foreach (DataSourceBase base2 in this.yWL4eTuZQs.Dictionary.DataSources)
                {
                    if (base2.Enabled)
                    {
                        flag = true;
                        break;
                    }
                }
                TreeNode node = null;
                if (flag)
                {
                    node = view.Nodes.Add(Res.Get("Designer,ToolWindow,Dictionary,DataSources"));
                    node.Tag = this.yWL4eTuZQs.Dictionary.DataSources;
                    node.ImageIndex = 0x35;
                    node.SelectedImageIndex = node.ImageIndex;
                    wXqfWTdvpfEAS2Z8h5t.iFFeWVq0j7(this.yWL4eTuZQs.Dictionary, node.Nodes, true, true, true, true);
                }
                node = view.Nodes.Add(Res.Get("Designer,ToolWindow,Dictionary,SystemVariables"));
                node.Tag = this.yWL4eTuZQs.Dictionary.SystemVariables;
                node.ImageIndex = 60;
                node.SelectedImageIndex = node.ImageIndex;
                wXqfWTdvpfEAS2Z8h5t.KORewJuDx7(this.yWL4eTuZQs.Dictionary.SystemVariables, node.Nodes);
                node = view.Nodes.Add(Res.Get("Designer,ToolWindow,Dictionary,Totals"));
                node.Tag = this.yWL4eTuZQs.Dictionary.Totals;
                node.ImageIndex = 0x84;
                node.SelectedImageIndex = node.ImageIndex;
                wXqfWTdvpfEAS2Z8h5t.LP9ehYT707(this.yWL4eTuZQs.Dictionary.Totals, node.Nodes);
                node = view.Nodes.Add(Res.Get("Designer,ToolWindow,Dictionary,Parameters"));
                node.Tag = this.yWL4eTuZQs.Dictionary.Parameters;
                node.ImageIndex = 0xea;
                node.SelectedImageIndex = node.ImageIndex;
                wXqfWTdvpfEAS2Z8h5t.ybeebfOEQr(this.yWL4eTuZQs.Dictionary.Parameters, node.Nodes);
                node = view.Nodes.Add(Res.Get("Designer,ToolWindow,Dictionary,Functions"));
                node.ImageIndex = 0x34;
                node.SelectedImageIndex = node.ImageIndex;
                wXqfWTdvpfEAS2Z8h5t.g0ieFCgaqy(this.yWL4eTuZQs, node.Nodes);
            }
            if (!this.mJG7nE9TZy(view.Nodes, this.Qf94GvQ5kW.Nodes))
            {
                this.Qf94GvQ5kW.BeginUpdate();
                this.Qf94GvQ5kW.Nodes.Clear();
                this.VG27X0invh(view.Nodes, this.Qf94GvQ5kW.Nodes);
                this.Qf94GvQ5kW.EndUpdate();
            }
            view.Dispose();
            this.FsX7SAK9Gp();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool GnZ76pjcoq() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag is Relation);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H5S759Prjk(TreeNodeCollection  )
        {
            foreach (TreeNode node in  )
            {
                if (node.IsExpanded)
                {
                    this.qVU4bDBHss.Add(node.FullPath);
                }
                this.H5S759Prjk(node.Nodes);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool HP27QUoNcU() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag is DataSourceBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool hub7rkvRrk() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag == this.yWL4eTuZQs.Dictionary.DataSources);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I7q7R15TWL(object  , EventArgs  )
        {
            if (this.Qf94GvQ5kW.SelectedNode != null)
            {
                this.Qf94GvQ5kW.SelectedNode.BeginEdit();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J4B7UqidlF(object  , EventArgs  )
        {
            DataSourceBase tag = this.Qf94GvQ5kW.SelectedNode.Tag as DataSourceBase;
            if (tag != null)
            {
                try
                {
                    tag.Init();
                }
                catch (Exception exception1)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(exception1.Message);
                    return;
                }
                object obj2 = null;
                obj2 = !(tag is TableDataSource) ? ((object) tag.Rows) : ((object) (tag as TableDataSource).Table);
                if (obj2 != null)
                {
                    using (Form form = new Form())
                    {
                        DataGridViewX wx = new DataGridViewX {
                            Dock = DockStyle.Fill,
                            DataSource = obj2,
                            AllowUserToAddRows = false,
                            AllowUserToDeleteRows = false,
                            BorderStyle = BorderStyle.None,
                            BackgroundColor = Color.White,
                            GridColor = Color.LightGray,
                            AlternatingRowsDefaultCellStyle = { BackColor = Color.WhiteSmoke },
                            RowHeadersVisible = false,
                            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                        };
                        wx.DataError += new DataGridViewDataErrorEventHandler(this.zeK79m8XXL);
                        form.Controls.Add(wx);
                        StatusStrip strip = new StatusStrip();
                        form.Controls.Add(strip);
                        ToolStripLabel label = new ToolStripLabel {
                            Text = string.Format(Res.Get("Designer,ToolWindow,Dictionary,NRows"), tag.RowCount)
                        };
                        strip.Items.Add(label);
                        form.Name = "PreviewDataForm";
                        form.Text = tag.Alias;
                        form.Icon = Res.GetIcon(0xde);
                        form.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
                        form.ShowInTaskbar = false;
                        form.Location = new Point(200, 200);
                        form.Size = new Size(600, 400);
                        form.StartPosition = FormStartPosition.Manual;
                        Config.RestoreFormState(form);
                        form.Shown += new EventHandler(this.RvI7GEMmdU);
                        form.ShowDialog();
                        Config.SaveFormState(form);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JEu71IveXd(object  , EventArgs  )
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Dictionary");
                dialog.DefaultExt = "frd";
                dialog.FileName = "Dictionary.frd";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.yWL4eTuZQs.Dictionary.Save(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jmi7NZD3uU(object  , PopupOpenEventArgs  )
        {
            this.hTS4Rlss4M.get_SubItems().Clear();
            if (!base.Designer.cmdChooseData.Enabled)
            {
                 .Cancel = true;
            }
            else
            {
                if ((this.hub7rkvRrk() || this.ooK7xE2VyJ()) && base.Designer.cmdAddData.Enabled)
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.di54v0LS4o);
                }
                else if (this.KnC7JO5MSa() || this.xNl7mXDuKX())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.ULJ4L0CnSU);
                }
                else if (this.QEJ4IVWS6D() || this.Nem7PHgvTB())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.QSD4TALVLS);
                }
                else if (this.fPx4A08q0I())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.uP74sujSNX);
                    this.uP74sujSNX.set_Enabled(true);
                }
                if (this.pyn4VvLGJl())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.QnG4j0fLrk);
                }
                if (this.HP27QUoNcU() || (this.YNi7y3FZyg() || (this.xNl7mXDuKX() || this.Nem7PHgvTB())))
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.dEU4Co85rb);
                }
                if (this.vEq4prUgay())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.BZW4EZEfbF);
                }
                if (this.jSP4kImAgd())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.A3Y4UJ4dwR);
                }
                if (this.HP27QUoNcU())
                {
                    this.hTS4Rlss4M.get_SubItems().Add(this.gjk49rirOC);
                }
                if (this.hTS4Rlss4M.get_SubItems().Count == 0)
                {
                     .Cancel = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool jSP4kImAgd() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && ((this.Qf94GvQ5kW.SelectedNode.Tag is DataComponentBase) && (this.Qf94GvQ5kW.SelectedNode.Tag as DataComponentBase).IsAliased);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k0g7sFkEkA(object  , EventArgs  )
        {
            Parameter parameter = new Parameter();
            ParameterCollection parameters = null;
            parameters = !this.xNl7mXDuKX() ? this.yWL4eTuZQs.Dictionary.Parameters : (this.Qf94GvQ5kW.SelectedNode.Tag as Parameter).Parameters;
            parameter.Name = parameters.CreateUniqueName("Parameter");
            parameters.Add(parameter);
            this.G7L7MTy7NY();
            this.oBG78eBTsR(Res.Get("Designer,ToolWindow,Dictionary,Parameters") + "." + parameter.FullName);
            this.ecE7iVVjq5();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool KnC7JO5MSa() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag == this.yWL4eTuZQs.Dictionary.Parameters);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lB47FiIrDb(object  , DragEventArgs  )
        {
             .Effect = DragDropEffects.None;
            DraggedItem data = (DraggedItem)  .Data.GetData(typeof(DraggedItem));
            TreeNode nodeAt = this.Qf94GvQ5kW.GetNodeAt(this.Qf94GvQ5kW.PointToClient(new Point( .X,  .Y)));
            if ((data.Obj is Parameter) && ((nodeAt.Tag is ParameterCollection) || ((nodeAt.Tag is Parameter) && ((nodeAt.Tag != data.Obj) && !(nodeAt.Tag as Parameter).HasParent(data.Obj as Parameter)))))
            {
                 .Effect =  .AllowedEffect;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool lNN4ZGPFQ3() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag == this.yWL4eTuZQs.Dictionary.SystemVariables);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            MyRes res = new MyRes("Designer,ToolWindow,Dictionary");
            this.set_Text(res.Get(""));
            this.Dwv4n1HnGW.set_Text(Res.Get("Buttons,Actions"));
            this.Mnx4XiMoWO.set_Tooltip(res.Get("Edit"));
            this.Mdo4Men1jc.set_Tooltip(res.Get("Delete"));
            this.WZf4iWAsrN.set_Tooltip(res.Get("View"));
            this.jEJ4SXwIID.set_Text(res.Get("New"));
            this.m7j47oYNth.set_Text(res.Get("Open"));
            this.GnC44ISyKl.set_Text(res.Get("Merge"));
            this.DU6410RKsB.set_Text(res.Get("Save"));
            this.hXg4OkffgJ.set_Text(Res.Get("Designer,Menu,Data,Choose"));
            this.di54v0LS4o.set_Text(res.Get("NewDataSource"));
            this.Apf4N93TWb.set_Text(res.Get("NewRelation"));
            this.ULJ4L0CnSU.set_Text(res.Get("NewParameter"));
            this.QSD4TALVLS.set_Text(res.Get("NewTotal"));
            this.uP74sujSNX.set_Text(res.Get("NewCalculatedColumn"));
            this.dEU4Co85rb.set_Text(res.Get("Rename"));
            this.QnG4j0fLrk.set_Text(res.Get("Edit"));
            this.BZW4EZEfbF.set_Text(res.Get("Delete"));
            this.A3Y4UJ4dwR.set_Text(res.Get("DeleteAlias"));
            this.gjk49rirOC.set_Text(res.Get("View"));
            this.G7L7MTy7NY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool mJG7nE9TZy(TreeNodeCollection  , TreeNodeCollection  )
        {
            if ( .Count !=  .Count)
            {
                return false;
            }
            for (int i = 0; i <  .Count; i++)
            {
                if (( [i].Text !=  [i].Text) || ( [i].ImageIndex !=  [i].ImageIndex))
                {
                    return false;
                }
                 [i].Tag =  [i].Tag;
                if (!this.mJG7nE9TZy( [i].Nodes,  [i].Nodes))
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Nem7PHgvTB() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag is Total);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oBG78eBTsR(string  )
        {
            TreeNodeCollection nodes = this.Qf94GvQ5kW.Nodes;
            TreeNode node = null;
            foreach (string str in  .Split(new char[] { '.' }))
            {
                node = this.dCZ7kK5s4w(nodes, str);
                nodes = node.Nodes;
            }
            this.Qf94GvQ5kW.SelectedNode = node;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OeD7W1st4V(object  , MouseEventArgs  )
        {
            if ( .Button == MouseButtons.Right)
            {
                TreeNode nodeAt = this.Qf94GvQ5kW.GetNodeAt( .Location);
                if (!object.ReferenceEquals(this.Qf94GvQ5kW.SelectedNode, nodeAt))
                {
                    this.Qf94GvQ5kW.SelectedNode = nodeAt;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool ooK7xE2VyJ() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag is DataConnectionBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OpI7D0sspQ(object  , DragEventArgs  )
        {
            TreeNode nodeAt = this.Qf94GvQ5kW.GetNodeAt(this.Qf94GvQ5kW.PointToClient(new Point( .X,  .Y)));
            Parameter parameter = ((DraggedItem)  .Data.GetData(typeof(DraggedItem))).Obj as Parameter;
            object tag = nodeAt.Tag;
            if (tag is ParameterCollection)
            {
                ParameterCollection parameters = tag as ParameterCollection;
                if (parameters.IndexOf(parameter) == -1)
                {
                    parameters.Add(parameter);
                }
                else
                {
                    parameters.Remove(parameter);
                    parameters.Insert(0, parameter);
                }
            }
            else if (tag is Parameter)
            {
                if ((tag as Parameter).Parameters.IndexOf(parameter) != -1)
                {
                    parameter.ZOrder = 0;
                }
                else
                {
                    parameter.Parent = tag as Parameter;
                }
            }
            string fullName = parameter.FullName;
            this.Qf94GvQ5kW.SelectedNode = nodeAt;
            base.Designer.SetModified(null, "EditData");
            this.oBG78eBTsR(Res.Get("Designer,ToolWindow,Dictionary,Parameters") + "." + fullName);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool pyn4VvLGJl() => 
            (this.aLA7KkT0I2() || (this.xNl7mXDuKX() || this.Nem7PHgvTB())) ? (!base.Designer.Restrictions.DontEditData && ((this.Qf94GvQ5kW.SelectedNode.Tag as Base).HasFlag(Flags.CanEdit) && !(this.Qf94GvQ5kW.SelectedNode.Tag as Base).HasRestriction(Restrictions.DontEdit))) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool QEJ4IVWS6D() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && (this.Qf94GvQ5kW.SelectedNode.Tag == this.yWL4eTuZQs.Dictionary.Totals);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QJt74BT23g(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Dictionary");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.yWL4eTuZQs.Dictionary.Load(dialog.FileName);
                    this.G7L7MTy7NY();
                    this.ecE7iVVjq5();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Qv07LtitTu(object  , EventArgs  )
        {
            Relation relation = new Relation();
            this.yWL4eTuZQs.Dictionary.Relations.Add(relation);
            using (fbj4UWPRFKv4Ok3gsrb okgsrb = new fbj4UWPRFKv4Ok3gsrb(relation))
            {
                if (okgsrb.ShowDialog() != DialogResult.OK)
                {
                    relation.Dispose();
                }
                else
                {
                    relation.Name = this.yWL4eTuZQs.Dictionary.CreateUniqueName(relation.ParentDataSource.Name + "_" + relation.ChildDataSource.Name);
                    this.G7L7MTy7NY();
                    this.ecE7iVVjq5();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rE87jjlbMY(object  , EventArgs  )
        {
            if (this.vEq4prUgay())
            {
                (this.Qf94GvQ5kW.SelectedNode.Tag as Base).Delete();
                TreeNode parent = this.Qf94GvQ5kW.SelectedNode.Parent;
                int index = parent.Nodes.IndexOf(this.Qf94GvQ5kW.SelectedNode);
                this.Qf94GvQ5kW.SelectedNode.Remove();
                if (index < parent.Nodes.Count)
                {
                    this.Qf94GvQ5kW.SelectedNode = parent.Nodes[index];
                }
                else if (index > 0)
                {
                    this.Qf94GvQ5kW.SelectedNode = parent.Nodes[index - 1];
                }
                this.ecE7iVVjq5();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            string prop = Config.Root.FindItem("Designer").FindItem(this.get_Name()).GetProp("DescriptionHeight");
            if (prop != "")
            {
                this.Ayq4WyWuxE.Height = int.Parse(prop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RvI7GEMmdU(object  , EventArgs  )
        {
            DataGridView view = (  as Form).Controls[0] as DataGridView;
            DataSourceBase tag = this.Qf94GvQ5kW.SelectedNode.Tag as DataSourceBase;
            for (int i = 0; i < view.Columns.Count; i++)
            {
                Column column = tag.Columns.FindByName(view.Columns[i].HeaderText);
                if (column != null)
                {
                    if (column.Enabled)
                    {
                        view.Columns[i].HeaderText = column.Alias;
                    }
                    else
                    {
                        view.Columns.RemoveAt(i);
                        i--;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            Config.Root.FindItem("Designer").FindItem(this.get_Name()).SetProp("DescriptionHeight", this.Ayq4WyWuxE.Height.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            base.SelectionChanged();
            if ((base.Designer.SelectedObjects.Count == 0) || (base.Designer.SelectedObjects[0] is ComponentBase))
            {
                this.Qf94GvQ5kW.SelectedNode = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TDp7EXiWCc(object  , EventArgs  )
        {
            if (this.jSP4kImAgd())
            {
                DataComponentBase tag = this.Qf94GvQ5kW.SelectedNode.Tag as DataComponentBase;
                tag.Alias = tag.Name;
                this.Qf94GvQ5kW.SelectedNode.Text = tag.Name;
                this.ecE7iVVjq5();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tgu7TtUfSS(object  , EventArgs  )
        {
            DataSourceBase tag = this.Qf94GvQ5kW.SelectedNode.Tag as DataSourceBase;
            Column column = new Column {
                Name = tag.Columns.CreateUniqueName("Column")
            };
            column.Alias = tag.Columns.CreateUniqueAlias(column.Alias);
            column.Calculated = true;
            tag.Columns.Add(column);
            this.G7L7MTy7NY();
            string str = Res.Get("Designer,ToolWindow,Dictionary,DataSources");
            if (tag.Parent is DataConnectionBase)
            {
                str = str + "." + tag.Parent.Name;
            }
            string[] strArray = new string[] { str, ".", tag.Alias, ".", column.Alias };
            str = string.Concat(strArray);
            this.oBG78eBTsR(str);
            this.ecE7iVVjq5();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uiF77LO2eG(object  , EventArgs  )
        {
            this.yWL4eTuZQs.Dictionary.Clear();
            this.yWL4eTuZQs.Dictionary.ReRegisterData();
            this.G7L7MTy7NY();
            this.ecE7iVVjq5();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ujs7tICKba(object  , EventArgs  )
        {
            using (QPEdQ8d16jTeAEaTSFr fr = new QPEdQ8d16jTeAEaTSFr(base.Designer))
            {
                if (fr.ShowDialog() == DialogResult.OK)
                {
                    this.yWL4eTuZQs.Dictionary.Totals.Add(fr.Total);
                    this.G7L7MTy7NY();
                    this.oBG78eBTsR(Res.Get("Designer,ToolWindow,Dictionary,Totals") + "." + fr.Total.Name);
                    this.ecE7iVVjq5();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateContent()
        {
            this.yWL4eTuZQs = base.Designer.ActiveReport;
            this.G7L7MTy7NY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateUIStyle()
        {
            base.UpdateUIStyle();
            this.LTq45cgJJq.set_Style(UIStyleUtils.GetDotNetBarStyle(base.Designer.UIStyle));
            this.yXG4tkg1LD.set_Style(this.LTq45cgJJq.get_Style());
            this.REp43oXWl3.BackColor = UIStyleUtils.GetControlColor(base.Designer.UIStyle);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uZx73CO8in(object  , KeyEventArgs  )
        {
            if (( .KeyCode == Keys.Enter) || ( .KeyCode == Keys.F2))
            {
                this.I7q7R15TWL(this, null);
            }
            else if ( .KeyCode == Keys.Delete)
            {
                this.rE87jjlbMY(this, null);
            }
            else if ( .Control)
            {
                TreeNode selectedNode = this.Qf94GvQ5kW.SelectedNode;
                if ((selectedNode != null) && ((selectedNode.Tag is Parameter) && !(selectedNode.Tag is SystemVariable)))
                {
                    Parameter tag = selectedNode.Tag as Parameter;
                    TreeNode parent = selectedNode.Parent;
                    ParameterCollection parameters = null;
                    parameters = !(parent.Tag is ParameterCollection) ? (parent.Tag as Parameter).Parameters : (parent.Tag as ParameterCollection);
                    if ( .KeyCode == Keys.Up)
                    {
                        parameters.qqW23q9JmN3(tag);
                         .Handled = true;
                    }
                    else if ( .KeyCode == Keys.Down)
                    {
                        parameters.RkL23KyqcJa(tag);
                         .Handled = true;
                    }
                    if ( .Handled)
                    {
                        base.Designer.SetModified(null, "EditData");
                        this.oBG78eBTsR(Res.Get("Designer,ToolWindow,Dictionary,Parameters") + "." + tag.FullName);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool vEq4prUgay() => 
            (this.aLA7KkT0I2() || (this.xNl7mXDuKX() || this.Nem7PHgvTB())) ? (!base.Designer.Restrictions.DontEditData && ((this.Qf94GvQ5kW.SelectedNode.Tag as Base).HasFlag(Flags.CanDelete) && !(this.Qf94GvQ5kW.SelectedNode.Tag as Base).HasRestriction(Restrictions.DontDelete))) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VG27X0invh(TreeNodeCollection  , TreeNodeCollection  )
        {
            foreach (TreeNode node in  )
            {
                TreeNode node2 =  .Add(node.Text);
                node2.Tag = node.Tag;
                node2.ImageIndex = node.ImageIndex;
                node2.SelectedImageIndex = node.SelectedImageIndex;
                this.VG27X0invh(node.Nodes, node2.Nodes);
                if (this.qVU4bDBHss.Contains(node.FullPath))
                {
                    node2.Expand();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VQO7bimd7x(object  , NodeLabelEditEventArgs  )
        {
            string alias = ( .Label == null) ? this.Qf94GvQ5kW.SelectedNode.Text :  .Label;
            switch (alias)
            {
                case (alias == this.Qf94GvQ5kW.SelectedNode.Text):
                    break;

                default:
                {
                    Base tag = this.Qf94GvQ5kW.SelectedNode.Tag as Base;
                    bool flag = false;
                    if (tag is DataSourceBase)
                    {
                        if (this.yWL4eTuZQs.Dictionary.FindByAlias(alias) != null)
                        {
                            flag = true;
                        }
                        else
                        {
                            (tag as DataSourceBase).Alias = alias;
                        }
                    }
                    else if (tag is Column)
                    {
                        string str2 = alias;
                        TreeNode selectedNode = this.Qf94GvQ5kW.SelectedNode;
                        while (true)
                        {
                            selectedNode = selectedNode.Parent;
                            if (selectedNode.Tag is DataSourceBase)
                            {
                                if ((tag.Parent as DataSourceBase).Columns.FindByAlias(str2) != null)
                                {
                                    flag = true;
                                }
                                else
                                {
                                    (tag as Column).Alias = str2;
                                }
                                break;
                            }
                            str2 = selectedNode.Text + "." + str2;
                        }
                    }
                    else if (tag is Parameter)
                    {
                        TreeNode parent = this.Qf94GvQ5kW.SelectedNode.Parent;
                        ParameterCollection parameters = null;
                        parameters = !(parent.Tag is Parameter) ? this.yWL4eTuZQs.Dictionary.Parameters : (parent.Tag as Parameter).Parameters;
                        if (parameters.FindByName(alias) != null)
                        {
                            flag = true;
                        }
                        else
                        {
                            tag.Name = alias;
                        }
                    }
                    else if (tag is Total)
                    {
                        if (this.yWL4eTuZQs.Dictionary.FindByName(alias) != null)
                        {
                            flag = true;
                        }
                        else
                        {
                            tag.Name = alias;
                        }
                    }
                    if (!flag)
                    {
                        this.ecE7iVVjq5();
                    }
                    else
                    {
                         .CancelEdit = true;
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Designer,ToolWindow,Dictionary,DuplicateName"));
                    }
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ButtonItem WBE7q1BIOe(Image  , EventHandler  )
        {
            ButtonItem item = new ButtonItem();
            item.set_Image( );
            if (  != null)
            {
                item.add_Click( );
            }
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool xNl7mXDuKX() => 
            (this.Qf94GvQ5kW.SelectedNode != null) && ((this.Qf94GvQ5kW.SelectedNode.Tag is Parameter) && !(this.Qf94GvQ5kW.SelectedNode.Parent.Tag is SystemVariables));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xVC7O1LKbY(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Dictionary");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Dictionary source = new Dictionary();
                    source.Load(dialog.FileName);
                    this.yWL4eTuZQs.Dictionary.Merge(source);
                    this.G7L7MTy7NY();
                    this.ecE7iVVjq5();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool YNi7y3FZyg()
        {
            TreeNode selectedNode = this.Qf94GvQ5kW.SelectedNode;
            bool flag = (selectedNode != null) && (selectedNode.Tag is Column);
            if (flag)
            {
                while (selectedNode != null)
                {
                    if (selectedNode.Tag is Relation)
                    {
                        flag = false;
                    }
                    else if (!(selectedNode.Tag is DataSourceBase))
                    {
                        selectedNode = selectedNode.Parent;
                        continue;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zeK79m8XXL(object  , DataGridViewDataErrorEventArgs  )
        {
             .Cancel = true;
        }

        public class DraggedItem
        {
            public object Obj;
            public string Text;

            [MethodImpl(MethodImplOptions.NoInlining)]
            internal DraggedItem(object obj, string text)
            {
                this.Obj = obj;
                this.Text = text;
            }
        }
    }
}

