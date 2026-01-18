namespace Xg4PE6dzau9v4YdblBX
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Editor;
    using FastReport.Forms;
    using FastReport.Utils;
    using MemXXHJeim9sI0EXOeg;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class ScSZrtdhKfdeLQn78nn : BaseDialogForm
    {
        private IContainer BUKakYZW10;
        private Label hXka8ZtpjM;
        private ComboBox I1Aa58rcey;
        private GroupBox iwFan119V4;
        private CheckBox ad3aX2icvj;
        private CheckBox C74aMp0JLT;
        private ComboBox pIxaiZMHGt;
        private Label PS0aSYd99T;
        private Button SxNa7a1vV2;
        private Button fofa4eP2jn;
        private Panel riva1YaEcV;
        private Panel DeVaORXyXa;
        private Panel Js2avnvWaQ;
        private Button OPbaN6wmFe;
        private Panel NOcaLbC1W1;
        private Panel L3xaTPLGSO;
        private Designer WF9asj8RHS;
        private bool J1Uat4dXk2;
        private bool F1VaRnpM9V;
        private int EL7aCmo6py;
        private static string[] BInajUA9wJ;
        private static string[] DDFaEUBsVP;
        private static bool hJnaUhWYVy;
        private static bool aHba9Oc0t5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ScSZrtdhKfdeLQn78nn(Designer  )
        {
            this.WF9asj8RHS =  ;
            this.NkeKcewgOD();
            this.Localize();
            this.hCDapSXD0D();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a8GaYqhhBu()
        {
            List<string> list = new List<string>();
            foreach (object obj2 in this.I1Aa58rcey.Items)
            {
                list.Add(obj2.ToString());
            }
            if (list.IndexOf(this.I1Aa58rcey.Text) == -1)
            {
                list.Add(this.I1Aa58rcey.Text);
            }
            BInajUA9wJ = list.ToArray();
            foreach (object obj3 in this.pIxaiZMHGt.Items)
            {
                list.Add(obj3.ToString());
            }
            if (list.IndexOf(this.pIxaiZMHGt.Text) == -1)
            {
                list.Add(this.pIxaiZMHGt.Text);
            }
            DDFaEUBsVP = list.ToArray();
            hJnaUhWYVy = this.C74aMp0JLT.Checked;
            aHba9Oc0t5 = this.ad3aX2icvj.Checked;
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ccmaZWUUGo(object  , EventArgs  )
        {
            bool flag = !string.IsNullOrEmpty(this.I1Aa58rcey.Text);
            this.OPbaN6wmFe.Enabled = flag;
            this.fofa4eP2jn.Enabled = flag;
            this.SxNa7a1vV2.Enabled = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CY1agwB2MK(object  , EventArgs  )
        {
            this.YJKKzpjLyH(true, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.BUKakYZW10 != null))
            {
                this.BUKakYZW10.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EDsaowfoa0(object  , FormClosedEventArgs  )
        {
            this.a8GaYqhhBu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hCDapSXD0D()
        {
            if (BInajUA9wJ != null)
            {
                foreach (string str in BInajUA9wJ)
                {
                    this.I1Aa58rcey.Items.Add(str);
                }
            }
            if (DDFaEUBsVP != null)
            {
                foreach (string str2 in DDFaEUBsVP)
                {
                    this.pIxaiZMHGt.Items.Add(str2);
                }
            }
            this.C74aMp0JLT.Checked = hJnaUhWYVy;
            this.ad3aX2icvj.Checked = aHba9Oc0t5;
            this.F1VaRnpM9V = true;
            this.EL7aCmo6py = 0;
            this.ccmaZWUUGo(this, EventArgs.Empty);
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iHAaVnZtkI(object  , KeyEventArgs  )
        {
            if ( .KeyData == Keys.Escape)
            {
                base.Close();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,SearchReplace");
            this.Text = res.Get("");
            this.hXka8ZtpjM.Text = res.Get("Find");
            this.PS0aSYd99T.Text = res.Get("Replace");
            this.iwFan119V4.Text = res.Get("Options");
            this.C74aMp0JLT.Text = res.Get("MatchCase");
            this.ad3aX2icvj.Text = res.Get("MatchWholeWord");
            this.OPbaN6wmFe.Text = res.Get("FindNext");
            this.fofa4eP2jn.Text = res.Get("ReplaceBtn");
            this.SxNa7a1vV2.Text = res.Get("ReplaceAll");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NkeKcewgOD()
        {
            this.hXka8ZtpjM = new Label();
            this.I1Aa58rcey = new ComboBox();
            this.iwFan119V4 = new GroupBox();
            this.ad3aX2icvj = new CheckBox();
            this.C74aMp0JLT = new CheckBox();
            this.pIxaiZMHGt = new ComboBox();
            this.PS0aSYd99T = new Label();
            this.SxNa7a1vV2 = new Button();
            this.fofa4eP2jn = new Button();
            this.riva1YaEcV = new Panel();
            this.DeVaORXyXa = new Panel();
            this.Js2avnvWaQ = new Panel();
            this.OPbaN6wmFe = new Button();
            this.NOcaLbC1W1 = new Panel();
            this.L3xaTPLGSO = new Panel();
            this.iwFan119V4.SuspendLayout();
            this.riva1YaEcV.SuspendLayout();
            this.DeVaORXyXa.SuspendLayout();
            this.Js2avnvWaQ.SuspendLayout();
            this.NOcaLbC1W1.SuspendLayout();
            this.L3xaTPLGSO.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(8, 0xe4);
            base.btnOk.Size = new Size(0x60, 0x17);
            base.btnOk.Visible = false;
            base.btnCancel.Location = new Point(0x70, 0xe4);
            base.btnCancel.Size = new Size(0x60, 0x17);
            base.btnCancel.Visible = false;
            this.hXka8ZtpjM.AutoSize = true;
            this.hXka8ZtpjM.Location = new Point(8, 8);
            this.hXka8ZtpjM.Name = "lblFind";
            this.hXka8ZtpjM.Size = new Size(0x3a, 13);
            this.hXka8ZtpjM.TabIndex = 4;
            this.hXka8ZtpjM.Text = "Find what:";
            this.I1Aa58rcey.FormattingEnabled = true;
            this.I1Aa58rcey.Location = new Point(8, 0x18);
            this.I1Aa58rcey.Name = "cbxFind";
            this.I1Aa58rcey.Size = new Size(200, 0x15);
            this.I1Aa58rcey.TabIndex = 2;
            this.I1Aa58rcey.TextChanged += new EventHandler(this.ccmaZWUUGo);
            this.iwFan119V4.Controls.Add(this.ad3aX2icvj);
            this.iwFan119V4.Controls.Add(this.C74aMp0JLT);
            this.iwFan119V4.Location = new Point(8, 8);
            this.iwFan119V4.Name = "gbOptions";
            this.iwFan119V4.Size = new Size(200, 0x48);
            this.iwFan119V4.TabIndex = 3;
            this.iwFan119V4.TabStop = false;
            this.iwFan119V4.Text = "Find options";
            this.ad3aX2icvj.AutoSize = true;
            this.ad3aX2icvj.Location = new Point(12, 0x2c);
            this.ad3aX2icvj.Name = "cbMatchWholeWord";
            this.ad3aX2icvj.Size = new Size(0x71, 0x11);
            this.ad3aX2icvj.TabIndex = 1;
            this.ad3aX2icvj.Text = "Match whole word";
            this.ad3aX2icvj.UseVisualStyleBackColor = true;
            this.C74aMp0JLT.AutoSize = true;
            this.C74aMp0JLT.Location = new Point(12, 20);
            this.C74aMp0JLT.Name = "cbMatchCase";
            this.C74aMp0JLT.Size = new Size(80, 0x11);
            this.C74aMp0JLT.TabIndex = 0;
            this.C74aMp0JLT.Text = "Match case";
            this.C74aMp0JLT.UseVisualStyleBackColor = true;
            this.pIxaiZMHGt.FormattingEnabled = true;
            this.pIxaiZMHGt.Location = new Point(8, 0x18);
            this.pIxaiZMHGt.Name = "cbxReplace";
            this.pIxaiZMHGt.Size = new Size(200, 0x15);
            this.pIxaiZMHGt.TabIndex = 2;
            this.PS0aSYd99T.AutoSize = true;
            this.PS0aSYd99T.Location = new Point(8, 8);
            this.PS0aSYd99T.Name = "lblReplace";
            this.PS0aSYd99T.Size = new Size(0x48, 13);
            this.PS0aSYd99T.TabIndex = 4;
            this.PS0aSYd99T.Text = "Replace with:";
            this.SxNa7a1vV2.Location = new Point(0x70, 0);
            this.SxNa7a1vV2.Name = "btnReplaceAll";
            this.SxNa7a1vV2.Size = new Size(0x60, 0x17);
            this.SxNa7a1vV2.TabIndex = 5;
            this.SxNa7a1vV2.Text = "Replace all";
            this.SxNa7a1vV2.UseVisualStyleBackColor = true;
            this.SxNa7a1vV2.Click += new EventHandler(this.CY1agwB2MK);
            this.fofa4eP2jn.Location = new Point(8, 0);
            this.fofa4eP2jn.Name = "btnReplace";
            this.fofa4eP2jn.Size = new Size(0x60, 0x17);
            this.fofa4eP2jn.TabIndex = 5;
            this.fofa4eP2jn.Text = "Replace";
            this.fofa4eP2jn.UseVisualStyleBackColor = true;
            this.fofa4eP2jn.Click += new EventHandler(this.Va1aIBIDxY);
            this.riva1YaEcV.Controls.Add(this.hXka8ZtpjM);
            this.riva1YaEcV.Controls.Add(this.I1Aa58rcey);
            this.riva1YaEcV.Dock = DockStyle.Top;
            this.riva1YaEcV.Location = new Point(0, 0);
            this.riva1YaEcV.Name = "pnFind";
            this.riva1YaEcV.Size = new Size(0xd8, 0x30);
            this.riva1YaEcV.TabIndex = 6;
            this.DeVaORXyXa.Controls.Add(this.PS0aSYd99T);
            this.DeVaORXyXa.Controls.Add(this.pIxaiZMHGt);
            this.DeVaORXyXa.Dock = DockStyle.Top;
            this.DeVaORXyXa.Location = new Point(0, 0x30);
            this.DeVaORXyXa.Name = "pnReplace";
            this.DeVaORXyXa.Size = new Size(0xd8, 0x30);
            this.DeVaORXyXa.TabIndex = 7;
            this.Js2avnvWaQ.Controls.Add(this.iwFan119V4);
            this.Js2avnvWaQ.Dock = DockStyle.Top;
            this.Js2avnvWaQ.Location = new Point(0, 0x60);
            this.Js2avnvWaQ.Name = "pnOptions";
            this.Js2avnvWaQ.Size = new Size(0xd8, 0x5c);
            this.Js2avnvWaQ.TabIndex = 8;
            this.OPbaN6wmFe.DialogResult = DialogResult.Cancel;
            this.OPbaN6wmFe.Location = new Point(0x70, 0);
            this.OPbaN6wmFe.Name = "btnFindNext";
            this.OPbaN6wmFe.Size = new Size(0x60, 0x17);
            this.OPbaN6wmFe.TabIndex = 5;
            this.OPbaN6wmFe.Text = "Find next";
            this.OPbaN6wmFe.UseVisualStyleBackColor = true;
            this.OPbaN6wmFe.Click += new EventHandler(this.VCea2H5tyy);
            this.NOcaLbC1W1.Controls.Add(this.OPbaN6wmFe);
            this.NOcaLbC1W1.Dock = DockStyle.Top;
            this.NOcaLbC1W1.Location = new Point(0, 0xbc);
            this.NOcaLbC1W1.Name = "pnFindButton";
            this.NOcaLbC1W1.Size = new Size(0xd8, 0x1c);
            this.NOcaLbC1W1.TabIndex = 9;
            this.L3xaTPLGSO.Controls.Add(this.fofa4eP2jn);
            this.L3xaTPLGSO.Controls.Add(this.SxNa7a1vV2);
            this.L3xaTPLGSO.Dock = DockStyle.Top;
            this.L3xaTPLGSO.Location = new Point(0, 0xd8);
            this.L3xaTPLGSO.Name = "pnReplaceButton";
            this.L3xaTPLGSO.Size = new Size(0xd8, 0x1c);
            this.L3xaTPLGSO.TabIndex = 10;
            base.AcceptButton = this.OPbaN6wmFe;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0xd8, 0xf4);
            base.Controls.Add(this.L3xaTPLGSO);
            base.Controls.Add(this.NOcaLbC1W1);
            base.Controls.Add(this.Js2avnvWaQ);
            base.Controls.Add(this.DeVaORXyXa);
            base.Controls.Add(this.riva1YaEcV);
            base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            base.KeyPreview = true;
            base.Name = "SearchReplaceForm";
            base.StartPosition = FormStartPosition.Manual;
            this.Text = "Find";
            base.TopMost = true;
            base.FormClosed += new FormClosedEventHandler(this.EDsaowfoa0);
            base.KeyDown += new KeyEventHandler(this.iHAaVnZtkI);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.riva1YaEcV, 0);
            base.Controls.SetChildIndex(this.DeVaORXyXa, 0);
            base.Controls.SetChildIndex(this.Js2avnvWaQ, 0);
            base.Controls.SetChildIndex(this.NOcaLbC1W1, 0);
            base.Controls.SetChildIndex(this.L3xaTPLGSO, 0);
            this.iwFan119V4.ResumeLayout(false);
            this.iwFan119V4.PerformLayout();
            this.riva1YaEcV.ResumeLayout(false);
            this.riva1YaEcV.PerformLayout();
            this.DeVaORXyXa.ResumeLayout(false);
            this.DeVaORXyXa.PerformLayout();
            this.Js2avnvWaQ.ResumeLayout(false);
            this.NOcaLbC1W1.ResumeLayout(false);
            this.L3xaTPLGSO.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Va1aIBIDxY(object  , EventArgs  )
        {
            this.YJKKzpjLyH(true, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VCea2H5tyy(object  , EventArgs  )
        {
            this.YJKKzpjLyH(false, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YJKKzpjLyH(bool  , bool  )
        {
            ObjectCollection allObjects;
            bool flag = false;
            if (this.WF9asj8RHS.hAp27oTompN().zvj2o2lR4KP() != null)
            {
                allObjects = this.WF9asj8RHS.hAp27oTompN().zvj2o2lR4KP().AllObjects;
            }
            else
            {
                SyntaxEdit edit = (this.WF9asj8RHS.hAp27oTompN().JoW2oV4eio0() as e2aK0oJvrewt68IdeCL).Edit;
                if (this.F1VaRnpM9V)
                {
                    edit.set_FirstSearch(true);
                }
                SearchOptions options = 0;
                if (this.C74aMp0JLT.Checked)
                {
                    options |= 1;
                }
                if (this.ad3aX2icvj.Checked)
                {
                    options |= 2;
                }
                if ((edit.get_Selection().get_SelectedText() == this.I1Aa58rcey.Text) && (  && ! ))
                {
                    edit.get_Selection().set_SelectedText(this.pIxaiZMHGt.Text);
                    flag = true;
                }
                else
                {
                    while (edit.Find(this.I1Aa58rcey.Text, options))
                    {
                        flag = true;
                        if ( )
                        {
                            edit.get_Selection().set_SelectedText(this.pIxaiZMHGt.Text);
                        }
                        if (! )
                        {
                            break;
                        }
                    }
                }
                goto TR_0008;
            }
            goto TR_0032;
        TR_0008:
            if (flag &&  )
            {
                this.WF9asj8RHS.SetModified(null, "Change");
            }
            if (!this.F1VaRnpM9V)
            {
                if (!flag)
                {
                    Dyta3Wx934djXSeCRgt.aejS9l8u7M(Res.Get("Forms,SearchReplace,NoMoreFound"));
                }
                return;
            }
            if (!flag)
            {
                Dyta3Wx934djXSeCRgt.aejS9l8u7M(Res.Get("Forms,SearchReplace,NotFound"));
            }
            this.F1VaRnpM9V = false;
            return;
        TR_001B:
            this.EL7aCmo6py++;
        TR_0032:
            while (true)
            {
                if (this.EL7aCmo6py < allObjects.Count)
                {
                    Base base2 = allObjects[this.EL7aCmo6py];
                    string text = "";
                    if (base2 is TextObject)
                    {
                        text = (base2 as TextObject).Text;
                    }
                    else if (base2 is RichObject)
                    {
                        text = (base2 as RichObject).Text;
                    }
                    List<CharacterRange> list = this.YQdKJtrQyQ(text, 0);
                    if (list.Count <= 0)
                    {
                        goto TR_001B;
                    }
                    else
                    {
                        flag = true;
                        if (! )
                        {
                            this.WF9asj8RHS.SelectedObjects.Clear();
                            this.WF9asj8RHS.SelectedObjects.Add(base2);
                            this.WF9asj8RHS.SelectionChanged(null);
                        }
                        if ( )
                        {
                            int num = 0;
                            foreach (CharacterRange range in list)
                            {
                                text = text.Remove(range.First + num, range.Length).Insert(range.First + num, this.pIxaiZMHGt.Text);
                                num += this.pIxaiZMHGt.Text.Length - range.Length;
                            }
                            if (base2 is TextObject)
                            {
                                (base2 as TextObject).Text = text;
                            }
                            else if (base2 is RichObject)
                            {
                                (base2 as RichObject).Text = text;
                            }
                        }
                        if ( )
                        {
                            goto TR_001B;
                        }
                        else
                        {
                            this.EL7aCmo6py++;
                        }
                    }
                }
                break;
            }
            goto TR_0008;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<CharacterRange> YQdKJtrQyQ(string  , int  )
        {
            string text = this.I1Aa58rcey.Text;
            bool flag = this.C74aMp0JLT.Checked;
            bool flag2 = this.ad3aX2icvj.Checked;
            List<CharacterRange> list = new List<CharacterRange>();
            string str2 = " `-=[];',./~!@#$%^&*()+{}:\"<>?\\|";
            while (true)
            {
                if (  <  .Length)
                {
                    int first =  .IndexOf(text,  , flag ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
                    if (first >= 0)
                    {
                        bool flag3 = false;
                        if (flag2)
                        {
                            if ((first > 0) && (str2.IndexOf( [first - 1]) != -1))
                            {
                                flag3 = true;
                            }
                            if ((first < ( .Length - 1)) && (str2.IndexOf( [first + 1]) != -1))
                            {
                                flag3 = true;
                            }
                        }
                        if (!flag3)
                        {
                            list.Add(new CharacterRange(first, text.Length));
                        }
                          = first + text.Length;
                        continue;
                    }
                }
                return list;
            }
        }

        public bool Replace
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.J1Uat4dXk2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.J1Uat4dXk2 = value;
                this.DeVaORXyXa.Visible = value;
                this.L3xaTPLGSO.Visible = value;
                base.PerformLayout();
                this.ClientSize = new Size(this.iwFan119V4.Right + this.iwFan119V4.Left, (value ? this.L3xaTPLGSO.Bottom : this.NOcaLbC1W1.Bottom) + 4);
            }
        }
    }
}

