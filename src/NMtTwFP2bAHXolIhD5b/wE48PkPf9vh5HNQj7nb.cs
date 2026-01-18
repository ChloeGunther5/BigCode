namespace NMtTwFP2bAHXolIhD5b
{
    using FastReport;
    using FastReport.Code;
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
    using System.Text;
    using System.Windows.Forms;

    internal class wE48PkPf9vh5HNQj7nb : BaseDialogForm
    {
        private IContainer t8L2NMP5q9R;
        private SplitContainer J782Nib1u9I;
        private TextBox WXi2NSEFgfW;
        private DataTreeView T2x2N7HxGLB;
        private CheckBox IRc2N4vF7T3;
        private Splitter UZV2N1yyiL9;
        private XA1aFc6m8GysbpRiq0q o0X2NO394Ag;
        private Report Qws2NvEXNxm;
        private static List<string> EcD2NNwinhR;
        private string V5U2NLsxIEw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public wE48PkPf9vh5HNQj7nb(Report  )
        {
            this.Qws2NvEXNxm =  ;
            this.V5U2NLsxIEw = "[,]";
            this.cWf2vu4FV82();
            this.Localize();
            this.uI32NAkCMOZ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cEc2NYtoaE6(object  , FormClosedEventArgs  )
        {
            this.jDe2Nlf4Zcl();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cWf2vu4FV82()
        {
            this.t8L2NMP5q9R = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(wE48PkPf9vh5HNQj7nb));
            this.J782Nib1u9I = new SplitContainer();
            this.WXi2NSEFgfW = new TextBox();
            this.T2x2N7HxGLB = new DataTreeView();
            this.UZV2N1yyiL9 = new Splitter();
            this.o0X2NO394Ag = new XA1aFc6m8GysbpRiq0q();
            this.IRc2N4vF7T3 = new CheckBox();
            this.J782Nib1u9I.Panel1.SuspendLayout();
            this.J782Nib1u9I.Panel2.SuspendLayout();
            this.J782Nib1u9I.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x14c, 0x124);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x19c, 0x124);
            this.J782Nib1u9I.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.J782Nib1u9I.FixedPanel = FixedPanel.Panel2;
            this.J782Nib1u9I.Location = new Point(0, 0);
            this.J782Nib1u9I.Name = "splitContainer1";
            this.J782Nib1u9I.Panel1.Controls.Add(this.WXi2NSEFgfW);
            this.J782Nib1u9I.Panel2.Controls.Add(this.T2x2N7HxGLB);
            this.J782Nib1u9I.Panel2.Controls.Add(this.UZV2N1yyiL9);
            this.J782Nib1u9I.Panel2.Controls.Add(this.o0X2NO394Ag);
            this.J782Nib1u9I.Size = new Size(0x1f1, 280);
            this.J782Nib1u9I.SplitterDistance = 0x141;
            this.J782Nib1u9I.TabIndex = 1;
            this.J782Nib1u9I.SplitterMoved += new SplitterEventHandler(this.nt52NoErvkr);
            this.WXi2NSEFgfW.AcceptsReturn = true;
            this.WXi2NSEFgfW.AcceptsTab = true;
            this.WXi2NSEFgfW.AllowDrop = true;
            this.WXi2NSEFgfW.Dock = DockStyle.Fill;
            this.WXi2NSEFgfW.HideSelection = false;
            this.WXi2NSEFgfW.Location = new Point(0, 0);
            this.WXi2NSEFgfW.MaxLength = 0;
            this.WXi2NSEFgfW.Multiline = true;
            this.WXi2NSEFgfW.Name = "tbText";
            this.WXi2NSEFgfW.ScrollBars = ScrollBars.Both;
            this.WXi2NSEFgfW.Size = new Size(0x141, 280);
            this.WXi2NSEFgfW.TabIndex = 0;
            this.WXi2NSEFgfW.DragDrop += new DragEventHandler(this.NHn2N2LXrf1);
            this.WXi2NSEFgfW.KeyDown += new KeyEventHandler(this.SVG2vJqjgEI);
            this.WXi2NSEFgfW.DragOver += new DragEventHandler(this.e6T2NZjoQX3);
            this.T2x2N7HxGLB.AllowDrop = true;
            this.T2x2N7HxGLB.Dock = DockStyle.Fill;
            this.T2x2N7HxGLB.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.T2x2N7HxGLB.ImageIndex = 0;
            this.T2x2N7HxGLB.Location = new Point(0, 0);
            this.T2x2N7HxGLB.Name = "tvData";
            this.T2x2N7HxGLB.SelectedImageIndex = 0;
            this.T2x2N7HxGLB.ShowColumns = true;
            this.T2x2N7HxGLB.ShowDataSources = true;
            this.T2x2N7HxGLB.ShowDialogs = true;
            this.T2x2N7HxGLB.ShowEnabledOnly = true;
            this.T2x2N7HxGLB.ShowFunctions = true;
            this.T2x2N7HxGLB.ShowNone = false;
            this.T2x2N7HxGLB.ShowParameters = true;
            this.T2x2N7HxGLB.ShowRelations = true;
            this.T2x2N7HxGLB.ShowTotals = true;
            this.T2x2N7HxGLB.ShowVariables = true;
            this.T2x2N7HxGLB.Size = new Size(0xac, 0xc9);
            this.T2x2N7HxGLB.TabIndex = 0;
            this.T2x2N7HxGLB.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(this.LZE2Ngm90ZJ);
            this.T2x2N7HxGLB.AfterSelect += new TreeViewEventHandler(this.jk32NIrVZNG);
            this.T2x2N7HxGLB.ItemDrag += new ItemDragEventHandler(this.LYK2vzRA41E);
            this.UZV2N1yyiL9.Dock = DockStyle.Bottom;
            this.UZV2N1yyiL9.Location = new Point(0, 0xc9);
            this.UZV2N1yyiL9.Name = "expandableSplitter1";
            this.UZV2N1yyiL9.Size = new Size(0xac, 3);
            this.UZV2N1yyiL9.TabIndex = 1;
            this.UZV2N1yyiL9.TabStop = false;
            this.UZV2N1yyiL9.Visible = false;
            this.o0X2NO394Ag.AutoScroll = true;
            this.o0X2NO394Ag.BackColor = SystemColors.Window;
            this.o0X2NO394Ag.Dock = DockStyle.Bottom;
            this.o0X2NO394Ag.Location = new Point(0, 0xcc);
            this.o0X2NO394Ag.Name = "lblDescription";
            this.o0X2NO394Ag.Size = new Size(0xac, 0x4c);
            this.o0X2NO394Ag.TabIndex = 2;
            this.o0X2NO394Ag.Visible = false;
            this.IRc2N4vF7T3.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.IRc2N4vF7T3.AutoSize = true;
            this.IRc2N4vF7T3.Checked = true;
            this.IRc2N4vF7T3.CheckState = CheckState.Checked;
            this.IRc2N4vF7T3.Location = new Point(8, 0x128);
            this.IRc2N4vF7T3.Name = "cbWordWrap";
            this.IRc2N4vF7T3.Size = new Size(0x4f, 0x11);
            this.IRc2N4vF7T3.TabIndex = 2;
            this.IRc2N4vF7T3.Text = "Word wrap";
            this.IRc2N4vF7T3.UseVisualStyleBackColor = true;
            this.IRc2N4vF7T3.CheckedChanged += new EventHandler(this.hhx2NVxFZdL);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1f1, 0x144);
            base.Controls.Add(this.IRc2N4vF7T3);
            base.Controls.Add(this.J782Nib1u9I);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(360, 230);
            base.Name = "TextEditorForm";
            base.ShowIcon = false;
            this.Text = "Edit Text";
            base.Shown += new EventHandler(this.v5P2NpnH1bg);
            base.FormClosed += new FormClosedEventHandler(this.cEc2NYtoaE6);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.J782Nib1u9I, 0);
            base.Controls.SetChildIndex(this.IRc2N4vF7T3, 0);
            this.J782Nib1u9I.Panel1.ResumeLayout(false);
            this.J782Nib1u9I.Panel1.PerformLayout();
            this.J782Nib1u9I.Panel2.ResumeLayout(false);
            this.J782Nib1u9I.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.t8L2NMP5q9R != null))
            {
                this.t8L2NMP5q9R.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e6T2NZjoQX3(object  , DragEventArgs  )
        {
            int charIndexFromPosition = this.WXi2NSEFgfW.GetCharIndexFromPosition(this.WXi2NSEFgfW.PointToClient(new Point( .X,  .Y)));
            if (charIndexFromPosition == (this.WXi2NSEFgfW.Text.Length - 1))
            {
                charIndexFromPosition++;
            }
            this.WXi2NSEFgfW.Focus();
            this.WXi2NSEFgfW.Select(charIndexFromPosition, 0);
             .Effect =  .AllowedEffect;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hhx2NVxFZdL(object  , EventArgs  )
        {
            this.WXi2NSEFgfW.WordWrap = this.IRc2N4vF7T3.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void HZ42N8OtEIA(string  )
        {
            this.WXi2NSEFgfW.Text =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jDe2Nlf4Zcl()
        {
            EcD2NNwinhR = this.T2x2N7HxGLB.ExpandedNodes;
            Config.SaveFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("TextEditorForm");
            item.SetProp("WordWrap", this.IRc2N4vF7T3.Checked ? "1" : "0");
            item.SetProp("Splitter", this.J782Nib1u9I.SplitterDistance.ToString());
            item.SetProp("DescriptionHeight", this.o0X2NO394Ag.Height.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jk32NIrVZNG(object  , TreeViewEventArgs  )
        {
            bool flag = (this.T2x2N7HxGLB.SelectedNode != null) && ((this.T2x2N7HxGLB.SelectedNode.Tag is MethodInfo) || (this.T2x2N7HxGLB.SelectedNode.Tag is SystemVariable));
            this.UZV2N1yyiL9.Visible = flag;
            this.o0X2NO394Ag.Visible = flag;
            if (flag)
            {
                this.o0X2NO394Ag.zNq21VmuxV5(this.Qws2NvEXNxm, this.T2x2N7HxGLB.SelectedNode.Tag);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,TextEditor");
            this.Text = res.Get("");
            this.IRc2N4vF7T3.Text = res.Get("WordWrap");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LYK2vzRA41E(object  , ItemDragEventArgs  )
        {
            this.T2x2N7HxGLB.SelectedNode =  .Item as TreeNode;
            if (this.T2x2N7HxGLB.SelectedItem != "")
            {
                this.T2x2N7HxGLB.DoDragDrop( .Item, DragDropEffects.Move);
            }
            else
            {
                this.T2x2N7HxGLB.DoDragDrop( .Item, DragDropEffects.None);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LZE2Ngm90ZJ(object  , TreeNodeMouseClickEventArgs  )
        {
            if (this.T2x2N7HxGLB.SelectedItem != "")
            {
                this.WXi2NSEFgfW.SelectedText = this.ne72vrT2mlY();
                this.WXi2NSEFgfW.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ne72vrT2mlY()
        {
            string selectedItem = this.T2x2N7HxGLB.SelectedItem;
            string[] strArray = this.Brackets.Split(new char[] { ',' });
            return (!this.VP82vcCBr3T(this.WXi2NSEFgfW.SelectionStart) ? (strArray[0] + selectedItem + strArray[1]) : (((this.T2x2N7HxGLB.SelectedItemType == DataTreeSelectedItemType.Function) || (this.T2x2N7HxGLB.SelectedItemType == DataTreeSelectedItemType.DialogControl)) ? selectedItem : ("[" + selectedItem + "]")));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NHn2N2LXrf1(object  , DragEventArgs  )
        {
            this.WXi2NSEFgfW.SelectedText = this.ne72vrT2mlY();
            this.WXi2NSEFgfW.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nt52NoErvkr(object  , SplitterEventArgs  )
        {
            this.WXi2NSEFgfW.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string SOe2NkhVkKA() => 
            this.WXi2NSEFgfW.Text;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SVG2vJqjgEI(object  , KeyEventArgs  )
        {
            if (( .KeyCode == Keys.Enter) &&  .Control)
            {
                base.DialogResult = DialogResult.OK;
            }
            else if (( .KeyCode == Keys.A) &&  .Control)
            {
                this.WXi2NSEFgfW.SelectAll();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uI32NAkCMOZ()
        {
            this.WXi2NSEFgfW.Font = FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI();
            this.T2x2N7HxGLB.CreateNodes(this.Qws2NvEXNxm.Dictionary);
            if (EcD2NNwinhR != null)
            {
                this.T2x2N7HxGLB.ExpandedNodes = EcD2NNwinhR;
            }
            Config.RestoreFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("TextEditorForm");
            this.IRc2N4vF7T3.Checked = item.GetProp("WordWrap") != "0";
            string prop = item.GetProp("Splitter");
            if (prop != "")
            {
                this.J782Nib1u9I.SplitterDistance = int.Parse(prop);
            }
            prop = item.GetProp("DescriptionHeight");
            if (prop != "")
            {
                this.o0X2NO394Ag.Height = int.Parse(prop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v5P2NpnH1bg(object  , EventArgs  )
        {
            this.WXi2NSEFgfW.Focus();
            this.WXi2NSEFgfW.Select(0, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool VP82vcCBr3T(int  )
        {
            string[] strArray = this.Brackets.Split(new char[] { ',' });
            FindTextArgs args = new FindTextArgs {
                Text = new StringBuilder(this.WXi2NSEFgfW.Text),
                OpenBracket = strArray[0],
                CloseBracket = strArray[1],
                StartIndex =  
            };
            return CodeUtils.HNP2cLmbu1D(args);
        }

        public string Brackets
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.V5U2NLsxIEw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.V5U2NLsxIEw = value;
        }
    }
}

