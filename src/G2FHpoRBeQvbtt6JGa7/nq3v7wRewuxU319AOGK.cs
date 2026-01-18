namespace G2FHpoRBeQvbtt6JGa7
{
    using cvSFdCyvrMBN3xoYD5d;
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

    internal class nq3v7wRewuxU319AOGK : BaseDialogForm
    {
        private IContainer gynIKaGQY5p;
        private DataTreeView KCSIKm2B3r3;
        private CheckBox kMNIK0Nvef1;
        private Label yPDIKPcdLEt;
        private Report Y45IKHxuw2k;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public nq3v7wRewuxU319AOGK(Report  )
        {
            this.Y45IKHxuw2k =  ;
            this.KFCIK93QWiH();
            this.Localize();
            this.chkIKqnwMDI();
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aAIIKe70EYq(TreeNodeCollection  )
        {
            foreach (TreeNode node in  )
            {
                DataComponentBase tag = node.Tag as DataComponentBase;
                if ((tag != null) && !(tag is DataConnectionBase))
                {
                    tag.Enabled = node.Checked;
                }
                if (!(tag is Relation))
                {
                    this.aAIIKe70EYq(node.Nodes);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void chkIKqnwMDI()
        {
            this.KCSIKm2B3r3.CreateNodes(this.Y45IKHxuw2k.Dictionary);
            for (int i = 0; i < this.KCSIKm2B3r3.Nodes.Count; i++)
            {
                if (this.KCSIKm2B3r3.Nodes[i].Tag is BusinessObjectDataSource)
                {
                    this.KCSIKm2B3r3.Nodes.RemoveAt(i);
                    i--;
                }
            }
            AfRhdGy7tuoeeVTQwZW wzw = new AfRhdGy7tuoeeVTQwZW(this.Y45IKHxuw2k.Dictionary);
            foreach (DataSourceBase base2 in this.Y45IKHxuw2k.Dictionary.DataSources)
            {
                if (base2 is BusinessObjectDataSource)
                {
                    wzw.umQgnyo1Eao(this.KCSIKm2B3r3.Nodes, base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.gynIKaGQY5p != null))
            {
                this.gynIKaGQY5p.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FRFIKhuV1XC(object  , TreeViewCancelEventArgs  )
        {
            TreeNode node =  .Node;
            if (!node.Checked && this.JqkIKGcq39u(node))
            {
                node.Checked = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GKsIKwqRmeq(object  , FormClosingEventArgs  )
        {
            Config.SaveFormState(this);
            if (base.DialogResult == DialogResult.OK)
            {
                this.WM5IKKSDWpx();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gT1IKF2kr4P(object  , TreeViewEventArgs  )
        {
            TreeNode node =  .Node;
            if (this.JqkIKGcq39u(node))
            {
                new AfRhdGy7tuoeeVTQwZW(this.Y45IKHxuw2k.Dictionary).aLognuAG9d1(node);
            }
            else
            {
                DataComponentBase tag = node.Tag as DataComponentBase;
                if (node.Checked && (tag is Relation))
                {
                    this.MuWIKbcXyC1(this.KCSIKm2B3r3.Nodes, (tag as Relation).ParentDataSource);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool JqkIKGcq39u(TreeNode  )
        {
            while (  != null)
            {
                if ( .Tag is BusinessObjectDataSource)
                {
                    return true;
                }
                  =  .Parent;
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KFCIK93QWiH()
        {
            this.gynIKaGQY5p = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(nq3v7wRewuxU319AOGK));
            this.KCSIKm2B3r3 = new DataTreeView();
            this.kMNIK0Nvef1 = new CheckBox();
            this.yPDIKPcdLEt = new Label();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x68, 0x105);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0xb8, 0x105);
            this.KCSIKm2B3r3.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.KCSIKm2B3r3.CheckBoxes = true;
            this.KCSIKm2B3r3.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.KCSIKm2B3r3.ImageIndex = 0;
            this.KCSIKm2B3r3.Location = new Point(12, 0x2c);
            this.KCSIKm2B3r3.Name = "tvData";
            this.KCSIKm2B3r3.SelectedImageIndex = 0;
            this.KCSIKm2B3r3.ShowColumns = true;
            this.KCSIKm2B3r3.ShowDataSources = true;
            this.KCSIKm2B3r3.ShowEnabledOnly = false;
            this.KCSIKm2B3r3.ShowFunctions = false;
            this.KCSIKm2B3r3.ShowLines = false;
            this.KCSIKm2B3r3.ShowNone = false;
            this.KCSIKm2B3r3.ShowParameters = false;
            this.KCSIKm2B3r3.ShowRelations = true;
            this.KCSIKm2B3r3.ShowTotals = false;
            this.KCSIKm2B3r3.ShowVariables = false;
            this.KCSIKm2B3r3.Size = new Size(0xf8, 0xb6);
            this.KCSIKm2B3r3.TabIndex = 1;
            this.KCSIKm2B3r3.AfterCheck += new TreeViewEventHandler(this.gT1IKF2kr4P);
            this.KCSIKm2B3r3.BeforeExpand += new TreeViewCancelEventHandler(this.FRFIKhuV1XC);
            this.kMNIK0Nvef1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.kMNIK0Nvef1.AutoSize = true;
            this.kMNIK0Nvef1.Checked = true;
            this.kMNIK0Nvef1.CheckState = CheckState.Checked;
            this.kMNIK0Nvef1.Location = new Point(12, 0xea);
            this.kMNIK0Nvef1.Name = "cbAliases";
            this.kMNIK0Nvef1.Size = new Size(0x57, 0x11);
            this.kMNIK0Nvef1.TabIndex = 2;
            this.kMNIK0Nvef1.Text = "Show aliases";
            this.kMNIK0Nvef1.UseVisualStyleBackColor = true;
            this.kMNIK0Nvef1.CheckedChanged += new EventHandler(this.u5kIKD0ab05);
            this.yPDIKPcdLEt.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.yPDIKPcdLEt.Location = new Point(12, 8);
            this.yPDIKPcdLEt.Name = "lblHint";
            this.yPDIKPcdLEt.Size = new Size(0xf8, 0x1c);
            this.yPDIKPcdLEt.TabIndex = 3;
            this.yPDIKPcdLEt.Text = "Select data sources and fields that you want to use in the report:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x110, 0x128);
            base.Controls.Add(this.yPDIKPcdLEt);
            base.Controls.Add(this.kMNIK0Nvef1);
            base.Controls.Add(this.KCSIKm2B3r3);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(280, 330);
            base.Name = "ReportDataForm";
            base.ShowIcon = false;
            this.Text = "Select Data Sources";
            base.FormClosing += new FormClosingEventHandler(this.GKsIKwqRmeq);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.KCSIKm2B3r3, 0);
            base.Controls.SetChildIndex(this.kMNIK0Nvef1, 0);
            base.Controls.SetChildIndex(this.yPDIKPcdLEt, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = Res.Get("Forms,ReportData");
            this.yPDIKPcdLEt.Text = Res.Get("Forms,ReportData,Hint");
            this.kMNIK0Nvef1.Text = Res.Get("Forms,ReportData,Aliases");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MuWIKbcXyC1(TreeNodeCollection  , DataComponentBase  )
        {
            foreach (TreeNode node in  )
            {
                DataComponentBase tag = node.Tag as DataComponentBase;
                if (ReferenceEquals(tag,  ))
                {
                    node.Checked = true;
                    break;
                }
                this.aAIIKe70EYq(node.Nodes);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NPfIK3jhcTv(TreeNodeCollection  )
        {
            foreach (TreeNode node in  )
            {
                DataComponentBase tag = node.Tag as DataComponentBase;
                if ((tag != null) && !(tag is DataConnectionBase))
                {
                    node.Text = this.kMNIK0Nvef1.Checked ? tag.Alias : tag.Name;
                }
                this.NPfIK3jhcTv(node.Nodes);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u5kIKD0ab05(object  , EventArgs  )
        {
            this.vC8IKWibSyS();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vC8IKWibSyS()
        {
            this.KCSIKm2B3r3.BeginUpdate();
            this.NPfIK3jhcTv(this.KCSIKm2B3r3.Nodes);
            this.KCSIKm2B3r3.EndUpdate();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WM5IKKSDWpx()
        {
            this.aAIIKe70EYq(this.KCSIKm2B3r3.Nodes);
            this.Y45IKHxuw2k.Dictionary.UpdateRelations();
            AfRhdGy7tuoeeVTQwZW wzw = new AfRhdGy7tuoeeVTQwZW(this.Y45IKHxuw2k.Dictionary);
            foreach (TreeNode node in this.KCSIKm2B3r3.Nodes)
            {
                if (node.Tag is BusinessObjectDataSource)
                {
                    wzw.ka1gnrAOrfN(node);
                }
            }
        }
    }
}

