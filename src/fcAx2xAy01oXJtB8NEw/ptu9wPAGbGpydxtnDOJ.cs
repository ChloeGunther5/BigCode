namespace fcAx2xAy01oXJtB8NEw
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Forms;
    using FastReport.Utils;
    using heTk2u65rjIm4n4REtR;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class ptu9wPAGbGpydxtnDOJ : BaseDialogForm
    {
        private IContainer lHw23986Cx5;
        private SplitContainer dYs23GbV256;
        private TextBox Moo233c5Tv5;
        private DataTreeView O5623WXtNwu;
        private Splitter sfu23eOcXWv;
        private XA1aFc6m8GysbpRiq0q kWW23bdwyK4;
        private Report I1t23wEKnGJ;
        private static List<string> xac23hBig9L;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ptu9wPAGbGpydxtnDOJ(Report  )
        {
            this.I1t23wEKnGJ =  ;
            this.aSR23Sv5tGN();
            this.Localize();
            this.EBR23R8hkqR();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aeb23OtDr8A(object  , ItemDragEventArgs  )
        {
            this.O5623WXtNwu.SelectedNode =  .Item as TreeNode;
            if (this.O5623WXtNwu.SelectedItem != "")
            {
                this.O5623WXtNwu.DoDragDrop( .Item, DragDropEffects.Move);
            }
            else
            {
                this.O5623WXtNwu.DoDragDrop( .Item, DragDropEffects.None);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aSR23Sv5tGN()
        {
            this.lHw23986Cx5 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(ptu9wPAGbGpydxtnDOJ));
            this.dYs23GbV256 = new SplitContainer();
            this.Moo233c5Tv5 = new TextBox();
            this.O5623WXtNwu = new DataTreeView();
            this.sfu23eOcXWv = new Splitter();
            this.kWW23bdwyK4 = new XA1aFc6m8GysbpRiq0q();
            this.dYs23GbV256.Panel1.SuspendLayout();
            this.dYs23GbV256.Panel2.SuspendLayout();
            this.dYs23GbV256.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x14c, 0x128);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x19c, 0x128);
            this.dYs23GbV256.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dYs23GbV256.FixedPanel = FixedPanel.Panel2;
            this.dYs23GbV256.Location = new Point(0, 0);
            this.dYs23GbV256.Name = "splitContainer1";
            this.dYs23GbV256.Panel1.Controls.Add(this.Moo233c5Tv5);
            this.dYs23GbV256.Panel2.Controls.Add(this.O5623WXtNwu);
            this.dYs23GbV256.Panel2.Controls.Add(this.sfu23eOcXWv);
            this.dYs23GbV256.Panel2.Controls.Add(this.kWW23bdwyK4);
            this.dYs23GbV256.Size = new Size(0x1f1, 0x11c);
            this.dYs23GbV256.SplitterDistance = 0x141;
            this.dYs23GbV256.TabIndex = 1;
            this.dYs23GbV256.SplitterMoved += new SplitterEventHandler(this.Xca23TalWFg);
            this.Moo233c5Tv5.AcceptsReturn = true;
            this.Moo233c5Tv5.AcceptsTab = true;
            this.Moo233c5Tv5.AllowDrop = true;
            this.Moo233c5Tv5.Dock = DockStyle.Fill;
            this.Moo233c5Tv5.HideSelection = false;
            this.Moo233c5Tv5.Location = new Point(0, 0);
            this.Moo233c5Tv5.MaxLength = 0;
            this.Moo233c5Tv5.Multiline = true;
            this.Moo233c5Tv5.Name = "tbText";
            this.Moo233c5Tv5.Size = new Size(0x141, 0x11c);
            this.Moo233c5Tv5.TabIndex = 0;
            this.Moo233c5Tv5.DragDrop += new DragEventHandler(this.Ett23NToWUk);
            this.Moo233c5Tv5.KeyDown += new KeyEventHandler(this.Scp234mqSIL);
            this.Moo233c5Tv5.DragOver += new DragEventHandler(this.ewf23vhA9lR);
            this.O5623WXtNwu.AllowDrop = true;
            this.O5623WXtNwu.Dock = DockStyle.Fill;
            this.O5623WXtNwu.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.O5623WXtNwu.ImageIndex = 0;
            this.O5623WXtNwu.Location = new Point(0, 0);
            this.O5623WXtNwu.Name = "tvData";
            this.O5623WXtNwu.SelectedImageIndex = 0;
            this.O5623WXtNwu.ShowColumns = true;
            this.O5623WXtNwu.ShowDataSources = true;
            this.O5623WXtNwu.ShowDialogs = true;
            this.O5623WXtNwu.ShowEnabledOnly = true;
            this.O5623WXtNwu.ShowFunctions = true;
            this.O5623WXtNwu.ShowNone = false;
            this.O5623WXtNwu.ShowParameters = true;
            this.O5623WXtNwu.ShowRelations = true;
            this.O5623WXtNwu.ShowTotals = true;
            this.O5623WXtNwu.ShowVariables = true;
            this.O5623WXtNwu.Size = new Size(0xac, 0xb5);
            this.O5623WXtNwu.TabIndex = 0;
            this.O5623WXtNwu.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(this.f1f23LVfyy1);
            this.O5623WXtNwu.AfterSelect += new TreeViewEventHandler(this.PJt2310CtSy);
            this.O5623WXtNwu.ItemDrag += new ItemDragEventHandler(this.aeb23OtDr8A);
            this.sfu23eOcXWv.Dock = DockStyle.Bottom;
            this.sfu23eOcXWv.Location = new Point(0, 0xb5);
            this.sfu23eOcXWv.Name = "expandableSplitter1";
            this.sfu23eOcXWv.Size = new Size(0xac, 3);
            this.sfu23eOcXWv.TabIndex = 2;
            this.sfu23eOcXWv.TabStop = false;
            this.sfu23eOcXWv.Visible = false;
            this.kWW23bdwyK4.AutoScroll = true;
            this.kWW23bdwyK4.BackColor = SystemColors.Window;
            this.kWW23bdwyK4.Dock = DockStyle.Bottom;
            this.kWW23bdwyK4.Location = new Point(0, 0xb8);
            this.kWW23bdwyK4.Name = "lblDescription";
            this.kWW23bdwyK4.Size = new Size(0xac, 100);
            this.kWW23bdwyK4.TabIndex = 1;
            this.kWW23bdwyK4.Visible = false;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1f1, 0x148);
            base.Controls.Add(this.dYs23GbV256);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(360, 230);
            base.Name = "ExpressionEditorForm";
            base.ShowIcon = false;
            this.Text = "Edit Expression";
            base.Shown += new EventHandler(this.nyW23sc9VvP);
            base.FormClosed += new FormClosedEventHandler(this.GJ423tgGle3);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.dYs23GbV256, 0);
            this.dYs23GbV256.Panel1.ResumeLayout(false);
            this.dYs23GbV256.Panel1.PerformLayout();
            this.dYs23GbV256.Panel2.ResumeLayout(false);
            this.dYs23GbV256.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BCt23EPk9ak(string  )
        {
            this.Moo233c5Tv5.Text =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.lHw23986Cx5 != null))
            {
                this.lHw23986Cx5.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EBR23R8hkqR()
        {
            this.Moo233c5Tv5.Font = FNF0rwJJ4ldsuMELpeu.ycjISh2EnHK();
            this.O5623WXtNwu.CreateNodes(this.I1t23wEKnGJ.Dictionary);
            if (xac23hBig9L != null)
            {
                this.O5623WXtNwu.ExpandedNodes = xac23hBig9L;
            }
            Config.RestoreFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("ExpressionEditorForm");
            string prop = item.GetProp("Splitter");
            if (prop != "")
            {
                this.dYs23GbV256.SplitterDistance = int.Parse(prop);
            }
            prop = item.GetProp("DescriptionHeight");
            if (prop != "")
            {
                this.kWW23bdwyK4.Height = int.Parse(prop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ett23NToWUk(object  , DragEventArgs  )
        {
            this.Moo233c5Tv5.SelectedText = this.ii6237omsKd();
            this.Moo233c5Tv5.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ewf23vhA9lR(object  , DragEventArgs  )
        {
            int charIndexFromPosition = this.Moo233c5Tv5.GetCharIndexFromPosition(this.Moo233c5Tv5.PointToClient(new Point( .X,  .Y)));
            if (charIndexFromPosition == (this.Moo233c5Tv5.Text.Length - 1))
            {
                charIndexFromPosition++;
            }
            this.Moo233c5Tv5.Focus();
            this.Moo233c5Tv5.Select(charIndexFromPosition, 0);
             .Effect =  .AllowedEffect;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f1f23LVfyy1(object  , TreeNodeMouseClickEventArgs  )
        {
            if (this.O5623WXtNwu.SelectedItem != "")
            {
                this.Moo233c5Tv5.SelectedText = this.ii6237omsKd();
                this.Moo233c5Tv5.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GJ423tgGle3(object  , FormClosedEventArgs  )
        {
            this.N6G23CG2b4M();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ii6237omsKd() => 
            ((this.O5623WXtNwu.SelectedItemType == DataTreeSelectedItemType.Function) || (this.O5623WXtNwu.SelectedItemType == DataTreeSelectedItemType.DialogControl)) ? this.O5623WXtNwu.SelectedItem : ("[" + this.O5623WXtNwu.SelectedItem + "]");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = Res.Get("Forms,ExpressionEditor");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N6G23CG2b4M()
        {
            xac23hBig9L = this.O5623WXtNwu.ExpandedNodes;
            Config.SaveFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("ExpressionEditorForm");
            item.SetProp("Splitter", this.dYs23GbV256.SplitterDistance.ToString());
            item.SetProp("DescriptionHeight", this.kWW23bdwyK4.Height.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nyW23sc9VvP(object  , EventArgs  )
        {
            this.Moo233c5Tv5.Focus();
            this.Moo233c5Tv5.Select(0, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PJt2310CtSy(object  , TreeViewEventArgs  )
        {
            bool flag = (this.O5623WXtNwu.SelectedNode != null) && ((this.O5623WXtNwu.SelectedNode.Tag is MethodInfo) || (this.O5623WXtNwu.SelectedNode.Tag is SystemVariable));
            this.sfu23eOcXWv.Visible = flag;
            this.kWW23bdwyK4.Visible = flag;
            if (flag)
            {
                this.kWW23bdwyK4.zNq21VmuxV5(this.I1t23wEKnGJ, this.O5623WXtNwu.SelectedNode.Tag);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Scp234mqSIL(object  , KeyEventArgs  )
        {
            if (( .KeyCode == Keys.Enter) &&  .Control)
            {
                base.DialogResult = DialogResult.OK;
            }
            else if (( .KeyCode == Keys.A) &&  .Control)
            {
                this.Moo233c5Tv5.SelectAll();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string TAZ23jiYV3Z() => 
            this.Moo233c5Tv5.Text;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Xca23TalWFg(object  , SplitterEventArgs  )
        {
            this.Moo233c5Tv5.Focus();
        }
    }
}

