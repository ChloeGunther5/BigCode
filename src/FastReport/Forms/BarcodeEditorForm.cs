namespace FastReport.Forms
{
    using AqIx11qWfnhVyoRbqHX;
    using ayg2RyqHtorftd9Aw7M;
    using cYbAJNqqT4LZEmG6tfg;
    using FastReport;
    using FastReport.Code;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using GiquxiqxoQIJI87ykVg;
    using heTk2u65rjIm4n4REtR;
    using hrc7tcq2oFJ4T1h85WB;
    using jU3IviqPpHYjxECHUOh;
    using Lc241bq7BNTuAqVwrM2;
    using PYvl8nqaTUU5MQdK5ZR;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using TrZ39ZqeN973NcgfnJS;
    using UalcOLqJqjl01cpwL69;
    using YsxXsfqyBJ2WuIpZGCk;

    public class BarcodeEditorForm : Form
    {
        private IContainer ufHpddS8NV;
        private Button yGwp6mZlGH;
        private Button xlRpBts0uS;
        private TabControl qy8pyc6l6a;
        private TabPage xrXpuWAU2L;
        private TabPage HGOprV6cfK;
        private TabPage UECpcP4bjl;
        private TextBox SP6pJrvRCd;
        private TabPage kRGpz4DR3w;
        private TextBox pe9YZVNeKu;
        private TabPage wbCY2DrlJ0;
        private Label a4pYI20MjG;
        private TextBox JAQYgN1flI;
        private Label IR1YVbuLAx;
        private Label DuiYoyM5fX;
        private TextBox nHtYp2TVlm;
        private TabPage FKQYYhTFed;
        private TextBox WalYAnwcfT;
        private Label nKfYlygMdP;
        private TextBox tAxYkmgnig;
        private Label c89Y8O8SYB;
        private TextBox zAwY5Qi4bS;
        private Label OrIYnJsXwl;
        private TabPage S5tYXR04K8;
        private TextBox XxRYMwNOCg;
        private Label xNjYiYHfOQ;
        private TextBox L5AYSIhmwi;
        private Label qK2Y7WngTk;
        private TabPage GiUY4JHv43;
        private TextBox jLDY1SXElA;
        private Label t0bYOaPsHb;
        private TabPage ScEYvBkC7P;
        private TabPage y78YNFqG4K;
        private DateTimePicker xEPYLKjqUS;
        private Label NCEYTcYdsa;
        private DateTimePicker l8DYs4n8Y9;
        private Label u30YtCfEfa;
        private TextBox ktQYRL2EsV;
        private Label nVRYCG26AF;
        private ComboBox IAvYjUnpun;
        private Label OsEYEcjI7H;
        private Label asKYUa1UwI;
        private TextBox FAZY99xRVD;
        private Label FarYGDtJic;
        private TextBox ifVY3QoDkL;
        private TextBox YmaYWGbYL8;
        private Label gGGYeoP8nm;
        private TextBox iUGYbV6ymn;
        private Label xWMYwwBhJj;
        private TextBox tsSYh0733X;
        private Label EN9YFRZi1S;
        private TextBox PVuYDqlSOO;
        private CheckBox au2YqhXBcd;
        private TextBox rU9YKNyba3;
        private Label AG7YaPYx4i;
        private TextBox dakYmtOyE4;
        private Label vSkY0GPAyh;
        private Label xUCYPkuZwp;
        private TextBox BdqYHkiXnD;
        private Label ho7YxYvUcC;
        private TextBox cIBYfRGW04;
        private Label LrrYQiEXuG;
        private TextBox r8kYdcGdY4;
        private Label Jd2Y60DqUt;
        private TextBox Ib1YBri5r1;
        private Label kddYyy3s5Q;
        private TextBox eXlYuSB6uH;
        private Label hLXYrMOjlR;
        private Label z2UYcGTggW;
        private TextBox eGCYJDtdZY;
        private Label I0lYzoohSj;
        private TextBox DCBAZEF3Lv;
        private Label jopA2g2976;
        private TextBox wFoAIun7uw;
        private Label OHyAgu55jZ;
        private Label eS9AVyaTUL;
        private ComboBox YZqAo8j0ul;
        private TabItem vM9AplrxBQ;
        private TabItem nKkAYhbT4p;
        private TabItem HFLAAPxBky;
        private TabItem my7AltsVrS;
        private TabItem zHiAkq2uwt;
        private TextBox FgVA808KdB;
        private TextBox fndA5yKFcM;
        private Panel jwCAn80Jnl;
        private DataTreeView JtrAXtuJqR;
        private Splitter Pj6AMAlepI;
        private XA1aFc6m8GysbpRiq0q CtqAix5ICF;
        public string Result;
        private Report VSJASRGCNu;
        private static List<string> zTtA7Sa1s0;
        private string GWpA4K3JRx;
        private TextBox jJqA1oNhYt;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeEditorForm(string data, Report report, string Brackets, bool isRichBarcode)
        {
            this.X2upbWMLp5();
            this.SA2pwEXDZ5();
            base.FormClosed += new FormClosedEventHandler(this.REKphcu646);
            this.VSJASRGCNu = report;
            this.IAvYjUnpun.SelectedIndex = 0;
            this.qy8pyc6l6a.Appearance = TabAppearance.FlatButtons;
            this.qy8pyc6l6a.ItemSize = new Size(0, 1);
            this.qy8pyc6l6a.SizeMode = TabSizeMode.Fixed;
            this.JtrAXtuJqR.CreateNodes(report.Dictionary);
            this.GWpA4K3JRx = Brackets;
            this.JtrAXtuJqR.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(this.qPupmi4DNe);
            this.JtrAXtuJqR.ItemDrag += new ItemDragEventHandler(this.L9lpFjX8Yq);
            if (zTtA7Sa1s0 != null)
            {
                this.JtrAXtuJqR.ExpandedNodes = zTtA7Sa1s0;
            }
            foreach (Control control in this.LvFpK1AGwt(base.Controls))
            {
                TextBox box = control as TextBox;
                if (box != null)
                {
                    box.GotFocus += new EventHandler(this.AYSpaZ4ffC);
                    box.DragOver += new DragEventHandler(this.SKLpDTg6gK);
                    box.DragDrop += new DragEventHandler(this.UUjpq6yK4P);
                }
            }
            if (isRichBarcode)
            {
                this.pcBpH9hIQj(data);
            }
            else
            {
                this.FgVA808KdB.Text = data;
                this.YZqAo8j0ul.SelectedIndex = 0;
                this.YZqAo8j0ul.Visible = false;
                this.qy8pyc6l6a.Location = new Point(4, 4);
                this.FgVA808KdB.Height = this.jwCAn80Jnl.Height;
                this.qy8pyc6l6a.Height = this.FgVA808KdB.Height + 50;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aMxpQSDofh(object  , TreeViewEventArgs  )
        {
            bool flag = (this.JtrAXtuJqR.SelectedNode != null) && ((this.JtrAXtuJqR.SelectedNode.Tag is MethodInfo) || (this.JtrAXtuJqR.SelectedNode.Tag is SystemVariable));
            this.Pj6AMAlepI.Visible = flag;
            this.CtqAix5ICF.Visible = flag;
            if (flag)
            {
                this.CtqAix5ICF.zNq21VmuxV5(this.VSJASRGCNu, this.JtrAXtuJqR.SelectedNode.Tag);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AYSpaZ4ffC(object  , EventArgs  )
        {
            this.jJqA1oNhYt =   as TextBox;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.ufHpddS8NV != null))
            {
                this.ufHpddS8NV.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iTNpxskZJS(object  , EventArgs  )
        {
            if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.xrXpuWAU2L))
            {
                this.Result = new Ni06w5qdAeO7G1ik5BI { ojs2DFrvVqq = this.FgVA808KdB.Text }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.HGOprV6cfK))
            {
                this.Result = new Bg80jwq6ISaCOYuXpqh { 
                    Rtd2Dq90NAe = this.PVuYDqlSOO.Text,
                    QR72DKJ3vjN = this.tsSYh0733X.Text,
                    GPf2DxI1GSg = this.iUGYbV6ymn.Text,
                    dHc2DfLWH9E = this.ifVY3QoDkL.Text,
                    KVT2DQIK2yM = this.FAZY99xRVD.Text,
                    Xsd2DySGZsN = this.DCBAZEF3Lv.Text,
                    kLn2Du8cND0 = this.eGCYJDtdZY.Text,
                    z5G2DdhuVfy = this.eXlYuSB6uH.Text,
                    QKq2DBxakSu = this.YmaYWGbYL8.Text,
                    t6F2D6DQl85 = this.wFoAIun7uw.Text,
                    mgh2DaBAbr5 = this.Ib1YBri5r1.Text,
                    VGF2DmZDGva = this.r8kYdcGdY4.Text,
                    awb2D0Jud3Y = this.cIBYfRGW04.Text,
                    Yim2DPZ1q6N = this.BdqYHkiXnD.Text
                }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.UECpcP4bjl))
            {
                this.Result = new a25uncqAur155kEpaXQ { ojs2DFrvVqq = this.SP6pJrvRCd.Text }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.kRGpz4DR3w))
            {
                this.Result = new LbTDIBq0eKsS1aVKBL4 { ojs2DFrvVqq = this.pe9YZVNeKu.Text }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.wbCY2DrlJ0))
            {
                this.Result = new md4yyoqFaEEkmbYBAl6 { 
                    h9N2DrINWg1 = this.nHtYp2TVlm.Text,
                    eu62DcQGYX1 = this.JAQYgN1flI.Text,
                    Uhs2DJlEWtH = this.fndA5yKFcM.Text
                }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.FKQYYhTFed))
            {
                this.Result = new unnyq3qfG7Y70wRkteT { 
                    v632Dz6q1DQ = this.zAwY5Qi4bS.Text,
                    sRC2qZE8cUg = this.tAxYkmgnig.Text,
                    Y0s2q2Aukpb = this.WalYAnwcfT.Text
                }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.S5tYXR04K8))
            {
                this.Result = new lwJH6fqR53bPdyd7OiH { 
                    VPB2qI5ymCp = this.L5AYSIhmwi.Text,
                    Fjj2qgsJZt3 = this.XxRYMwNOCg.Text
                }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.GiUY4JHv43))
            {
                this.Result = new m4Mj8TqGMtnpyZXr4bA { GOV2qVZdjBx = this.jLDY1SXElA.Text }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.ScEYvBkC7P))
            {
                this.Result = new JXVmcoqTmNUZt4VfPso { 
                    BEN2qo1c6d2 = this.ktQYRL2EsV.Text,
                    VvD2qp1QWZG = this.l8DYs4n8Y9.Value,
                    h5n2qY4l8kD = this.xEPYLKjqUS.Value
                }.zvrjmiok5lI();
            }
            else if (ReferenceEquals(this.qy8pyc6l6a.SelectedTab, this.y78YNFqG4K))
            {
                this.Result = new jFqGFqqvjlmig7u4pD4 { 
                    f3y2qArSPkw = this.IAvYjUnpun.Text,
                    e472qlEd8Q0 = this.dakYmtOyE4.Text,
                    Lkr2qksS1bn = this.rU9YKNyba3.Text,
                    tHt2q8wslrh = this.au2YqhXBcd.Checked
                }.zvrjmiok5lI();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KTZpfyiknL(object  , EventArgs  )
        {
            this.qy8pyc6l6a.SelectedIndex = (  as ComboBox).SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L9lpFjX8Yq(object  , ItemDragEventArgs  )
        {
            this.JtrAXtuJqR.SelectedNode =  .Item as TreeNode;
            if (this.JtrAXtuJqR.SelectedItem != "")
            {
                this.JtrAXtuJqR.DoDragDrop( .Item, DragDropEffects.Move);
            }
            else
            {
                this.JtrAXtuJqR.DoDragDrop( .Item, DragDropEffects.None);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<Control> LvFpK1AGwt(Control.ControlCollection  )
        {
            List<Control> list = new List<Control>();
            foreach (Control control in  )
            {
                list.Add(control);
                list.AddRange(this.LvFpK1AGwt(control.Controls));
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool N9LpPu0tHV(int  )
        {
            string[] strArray = this.GWpA4K3JRx.Split(new char[] { ',' });
            FindTextArgs args = new FindTextArgs {
                Text = new StringBuilder(this.jJqA1oNhYt.Text),
                OpenBracket = strArray[0],
                CloseBracket = strArray[1],
                StartIndex =  
            };
            return CodeUtils.HNP2cLmbu1D(args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string NgWp0jGeDu()
        {
            string selectedItem = this.JtrAXtuJqR.SelectedItem;
            string[] strArray = this.GWpA4K3JRx.Split(new char[] { ',' });
            return (!this.N9LpPu0tHV(this.jJqA1oNhYt.SelectionStart) ? (strArray[0] + selectedItem + strArray[1]) : (((this.JtrAXtuJqR.SelectedItemType == DataTreeSelectedItemType.Function) || (this.JtrAXtuJqR.SelectedItemType == DataTreeSelectedItemType.DialogControl)) ? selectedItem : ("[" + selectedItem + "]")));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pcBpH9hIQj(string  )
        {
            X2Nm0bqsJUECI6bJ3VH bjvh = null;
            try
            {
                bjvh = X2Nm0bqsJUECI6bJ3VH.V7H2DhRre7a( );
            }
            catch
            {
                try
                {
                    bjvh = new Ni06w5qdAeO7G1ik5BI( );
                }
                catch
                {
                    MessageBox.Show("Can't parse", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    base.Close();
                    return;
                }
            }
            switch (bjvh)
            {
                case (Ni06w5qdAeO7G1ik5BI _):
                    this.FgVA808KdB.Text = bjvh.ojs2DFrvVqq;
                    this.YZqAo8j0ul.SelectedIndex = 0;
                    break;

                case (Bg80jwq6ISaCOYuXpqh _):
                {
                    Bg80jwq6ISaCOYuXpqh xpqh = bjvh as Bg80jwq6ISaCOYuXpqh;
                    this.PVuYDqlSOO.Text = xpqh.Rtd2Dq90NAe;
                    this.tsSYh0733X.Text = xpqh.QR72DKJ3vjN;
                    this.iUGYbV6ymn.Text = xpqh.GPf2DxI1GSg;
                    this.ifVY3QoDkL.Text = xpqh.dHc2DfLWH9E;
                    this.FAZY99xRVD.Text = xpqh.KVT2DQIK2yM;
                    this.DCBAZEF3Lv.Text = xpqh.Xsd2DySGZsN;
                    this.eGCYJDtdZY.Text = xpqh.kLn2Du8cND0;
                    this.eXlYuSB6uH.Text = xpqh.z5G2DdhuVfy;
                    this.YmaYWGbYL8.Text = xpqh.QKq2DBxakSu;
                    this.wFoAIun7uw.Text = xpqh.t6F2D6DQl85;
                    this.Ib1YBri5r1.Text = xpqh.mgh2DaBAbr5;
                    this.r8kYdcGdY4.Text = xpqh.VGF2DmZDGva;
                    this.cIBYfRGW04.Text = xpqh.awb2D0Jud3Y;
                    this.BdqYHkiXnD.Text = xpqh.Yim2DPZ1q6N;
                    this.YZqAo8j0ul.SelectedIndex = 1;
                    break;
                }
                case (a25uncqAur155kEpaXQ _):
                    this.SP6pJrvRCd.Text = bjvh.ojs2DFrvVqq;
                    this.YZqAo8j0ul.SelectedIndex = 2;
                    break;

                case (LbTDIBq0eKsS1aVKBL4 _):
                    this.pe9YZVNeKu.Text = bjvh.ojs2DFrvVqq;
                    this.YZqAo8j0ul.SelectedIndex = 3;
                    break;

                case (md4yyoqFaEEkmbYBAl6 _):
                {
                    md4yyoqFaEEkmbYBAl6 al = bjvh as md4yyoqFaEEkmbYBAl6;
                    this.nHtYp2TVlm.Text = al.h9N2DrINWg1;
                    this.JAQYgN1flI.Text = al.eu62DcQGYX1;
                    this.fndA5yKFcM.Text = al.Uhs2DJlEWtH;
                    this.YZqAo8j0ul.SelectedIndex = 4;
                    break;
                }
                case (unnyq3qfG7Y70wRkteT _):
                {
                    unnyq3qfG7Y70wRkteT et = bjvh as unnyq3qfG7Y70wRkteT;
                    this.zAwY5Qi4bS.Text = et.v632Dz6q1DQ;
                    this.tAxYkmgnig.Text = et.sRC2qZE8cUg;
                    this.WalYAnwcfT.Text = et.Y0s2q2Aukpb;
                    this.YZqAo8j0ul.SelectedIndex = 5;
                    break;
                }
                case (lwJH6fqR53bPdyd7OiH _):
                {
                    lwJH6fqR53bPdyd7OiH ih = bjvh as lwJH6fqR53bPdyd7OiH;
                    this.L5AYSIhmwi.Text = ih.VPB2qI5ymCp;
                    this.XxRYMwNOCg.Text = ih.Fjj2qgsJZt3;
                    this.YZqAo8j0ul.SelectedIndex = 6;
                    break;
                }
                case (m4Mj8TqGMtnpyZXr4bA _):
                {
                    m4Mj8TqGMtnpyZXr4bA ba = bjvh as m4Mj8TqGMtnpyZXr4bA;
                    this.jLDY1SXElA.Text = ba.GOV2qVZdjBx;
                    this.YZqAo8j0ul.SelectedIndex = 7;
                    break;
                }
                case (JXVmcoqTmNUZt4VfPso _):
                {
                    JXVmcoqTmNUZt4VfPso pso = bjvh as JXVmcoqTmNUZt4VfPso;
                    this.ktQYRL2EsV.Text = pso.BEN2qo1c6d2;
                    this.l8DYs4n8Y9.Value = pso.VvD2qp1QWZG;
                    this.xEPYLKjqUS.Value = pso.h5n2qY4l8kD;
                    this.YZqAo8j0ul.SelectedIndex = 8;
                    break;
                }
                case (jFqGFqqvjlmig7u4pD4 _):
                {
                    jFqGFqqvjlmig7u4pD4 pd = bjvh as jFqGFqqvjlmig7u4pD4;
                    this.IAvYjUnpun.Text = pd.f3y2qArSPkw;
                    this.dakYmtOyE4.Text = pd.e472qlEd8Q0;
                    this.rU9YKNyba3.Text = pd.Lkr2qksS1bn;
                    this.au2YqhXBcd.Checked = pd.tHt2q8wslrh;
                    this.YZqAo8j0ul.SelectedIndex = 9;
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qPupmi4DNe(object  , TreeNodeMouseClickEventArgs  )
        {
            if ((this.JtrAXtuJqR.SelectedItem != "") && (this.jJqA1oNhYt != null))
            {
                this.jJqA1oNhYt.SelectedText = this.NgWp0jGeDu();
                this.jJqA1oNhYt.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void REKphcu646(object  , FormClosedEventArgs  )
        {
            zTtA7Sa1s0 = this.JtrAXtuJqR.ExpandedNodes;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SA2pwEXDZ5()
        {
            MyRes res = new MyRes("Forms,BarcodeEditor");
            this.Text = res.Get("");
            this.yGwp6mZlGH.Text = res.Get("Save");
            this.xlRpBts0uS.Text = res.Get("Cancel");
            this.YZqAo8j0ul.Items[0] = res.Get("Text");
            this.YZqAo8j0ul.Items[1] = res.Get("vCard");
            this.YZqAo8j0ul.Items[2] = res.Get("URI");
            this.YZqAo8j0ul.Items[3] = res.Get("EmailAddress");
            this.YZqAo8j0ul.Items[4] = res.Get("EmailMessage");
            this.YZqAo8j0ul.Items[5] = res.Get("Geolocation");
            this.YZqAo8j0ul.Items[6] = res.Get("SMS");
            this.YZqAo8j0ul.Items[7] = res.Get("Call");
            this.YZqAo8j0ul.Items[8] = res.Get("Event");
            this.YZqAo8j0ul.Items[9] = res.Get("Wifi");
            this.EN9YFRZi1S.Text = res.Get("FirstName");
            this.xWMYwwBhJj.Text = res.Get("LastName");
            this.gGGYeoP8nm.Text = res.Get("Title");
            this.FarYGDtJic.Text = res.Get("Company");
            this.asKYUa1UwI.Text = res.Get("Website");
            this.I0lYzoohSj.Text = res.Get("EmailPersonal");
            this.z2UYcGTggW.Text = res.Get("EmailBusiness");
            this.kddYyy3s5Q.Text = res.Get("PhoneMobile");
            this.hLXYrMOjlR.Text = res.Get("PhonePersonal");
            this.jopA2g2976.Text = res.Get("PhoneBusiness");
            this.Jd2Y60DqUt.Text = res.Get("Street");
            this.LrrYQiEXuG.Text = res.Get("ZipCode");
            this.ho7YxYvUcC.Text = res.Get("City");
            this.xUCYPkuZwp.Text = res.Get("Country");
            this.OHyAgu55jZ.Text = res.Get("URI");
            this.eS9AVyaTUL.Text = res.Get("Email");
            this.DuiYoyM5fX.Text = res.Get("Email");
            this.IR1YVbuLAx.Text = res.Get("Subject");
            this.a4pYI20MjG.Text = res.Get("Text");
            this.OrIYnJsXwl.Text = res.Get("Latitude");
            this.c89Y8O8SYB.Text = res.Get("Longitude");
            this.nKfYlygMdP.Text = res.Get("Height");
            this.qK2Y7WngTk.Text = res.Get("PhoneNumber");
            this.xNjYiYHfOQ.Text = res.Get("Text");
            this.t0bYOaPsHb.Text = res.Get("PhoneNumber");
            this.nVRYCG26AF.Text = res.Get("Description");
            this.u30YtCfEfa.Text = res.Get("From");
            this.NCEYTcYdsa.Text = res.Get("To");
            this.OsEYEcjI7H.Text = res.Get("Encryption");
            this.vSkY0GPAyh.Text = res.Get("NetworkName");
            this.AG7YaPYx4i.Text = res.Get("Password");
            this.au2YqhXBcd.Text = res.Get("WifiHidden");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SKLpDTg6gK(object  , DragEventArgs  )
        {
            TextBox box =   as TextBox;
            int charIndexFromPosition = box.GetCharIndexFromPosition(box.PointToClient(new Point( .X,  .Y)));
            if (charIndexFromPosition == (box.Text.Length - 1))
            {
                charIndexFromPosition++;
            }
            box.Focus();
            box.Select(charIndexFromPosition, 0);
             .Effect =  .AllowedEffect;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UUjpq6yK4P(object  , DragEventArgs  )
        {
            TextBox box =   as TextBox;
            box.SelectedText = this.NgWp0jGeDu();
            box.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X2upbWMLp5()
        {
            this.ufHpddS8NV = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(BarcodeEditorForm));
            this.yGwp6mZlGH = new Button();
            this.xlRpBts0uS = new Button();
            this.qy8pyc6l6a = new TabControl();
            this.xrXpuWAU2L = new TabPage();
            this.FgVA808KdB = new TextBox();
            this.HGOprV6cfK = new TabPage();
            this.jopA2g2976 = new Label();
            this.wFoAIun7uw = new TextBox();
            this.kddYyy3s5Q = new Label();
            this.eXlYuSB6uH = new TextBox();
            this.hLXYrMOjlR = new Label();
            this.z2UYcGTggW = new Label();
            this.eGCYJDtdZY = new TextBox();
            this.I0lYzoohSj = new Label();
            this.DCBAZEF3Lv = new TextBox();
            this.xUCYPkuZwp = new Label();
            this.BdqYHkiXnD = new TextBox();
            this.ho7YxYvUcC = new Label();
            this.cIBYfRGW04 = new TextBox();
            this.LrrYQiEXuG = new Label();
            this.r8kYdcGdY4 = new TextBox();
            this.Jd2Y60DqUt = new Label();
            this.Ib1YBri5r1 = new TextBox();
            this.asKYUa1UwI = new Label();
            this.FAZY99xRVD = new TextBox();
            this.FarYGDtJic = new Label();
            this.ifVY3QoDkL = new TextBox();
            this.YmaYWGbYL8 = new TextBox();
            this.gGGYeoP8nm = new Label();
            this.iUGYbV6ymn = new TextBox();
            this.xWMYwwBhJj = new Label();
            this.tsSYh0733X = new TextBox();
            this.EN9YFRZi1S = new Label();
            this.PVuYDqlSOO = new TextBox();
            this.UECpcP4bjl = new TabPage();
            this.OHyAgu55jZ = new Label();
            this.SP6pJrvRCd = new TextBox();
            this.kRGpz4DR3w = new TabPage();
            this.eS9AVyaTUL = new Label();
            this.pe9YZVNeKu = new TextBox();
            this.wbCY2DrlJ0 = new TabPage();
            this.fndA5yKFcM = new TextBox();
            this.a4pYI20MjG = new Label();
            this.JAQYgN1flI = new TextBox();
            this.IR1YVbuLAx = new Label();
            this.DuiYoyM5fX = new Label();
            this.nHtYp2TVlm = new TextBox();
            this.FKQYYhTFed = new TabPage();
            this.WalYAnwcfT = new TextBox();
            this.nKfYlygMdP = new Label();
            this.tAxYkmgnig = new TextBox();
            this.c89Y8O8SYB = new Label();
            this.zAwY5Qi4bS = new TextBox();
            this.OrIYnJsXwl = new Label();
            this.S5tYXR04K8 = new TabPage();
            this.XxRYMwNOCg = new TextBox();
            this.xNjYiYHfOQ = new Label();
            this.L5AYSIhmwi = new TextBox();
            this.qK2Y7WngTk = new Label();
            this.GiUY4JHv43 = new TabPage();
            this.jLDY1SXElA = new TextBox();
            this.t0bYOaPsHb = new Label();
            this.ScEYvBkC7P = new TabPage();
            this.xEPYLKjqUS = new DateTimePicker();
            this.NCEYTcYdsa = new Label();
            this.l8DYs4n8Y9 = new DateTimePicker();
            this.u30YtCfEfa = new Label();
            this.ktQYRL2EsV = new TextBox();
            this.nVRYCG26AF = new Label();
            this.y78YNFqG4K = new TabPage();
            this.au2YqhXBcd = new CheckBox();
            this.rU9YKNyba3 = new TextBox();
            this.AG7YaPYx4i = new Label();
            this.dakYmtOyE4 = new TextBox();
            this.vSkY0GPAyh = new Label();
            this.IAvYjUnpun = new ComboBox();
            this.OsEYEcjI7H = new Label();
            this.YZqAo8j0ul = new ComboBox();
            this.vM9AplrxBQ = new TabItem(this.ufHpddS8NV);
            this.nKkAYhbT4p = new TabItem(this.ufHpddS8NV);
            this.HFLAAPxBky = new TabItem(this.ufHpddS8NV);
            this.my7AltsVrS = new TabItem(this.ufHpddS8NV);
            this.zHiAkq2uwt = new TabItem(this.ufHpddS8NV);
            this.jwCAn80Jnl = new Panel();
            this.JtrAXtuJqR = new DataTreeView();
            this.Pj6AMAlepI = new Splitter();
            this.CtqAix5ICF = new XA1aFc6m8GysbpRiq0q();
            this.qy8pyc6l6a.SuspendLayout();
            this.xrXpuWAU2L.SuspendLayout();
            this.HGOprV6cfK.SuspendLayout();
            this.UECpcP4bjl.SuspendLayout();
            this.kRGpz4DR3w.SuspendLayout();
            this.wbCY2DrlJ0.SuspendLayout();
            this.FKQYYhTFed.SuspendLayout();
            this.S5tYXR04K8.SuspendLayout();
            this.GiUY4JHv43.SuspendLayout();
            this.ScEYvBkC7P.SuspendLayout();
            this.y78YNFqG4K.SuspendLayout();
            this.jwCAn80Jnl.SuspendLayout();
            base.SuspendLayout();
            this.yGwp6mZlGH.DialogResult = DialogResult.OK;
            this.yGwp6mZlGH.Location = new Point(0x1ac, 0x13f);
            this.yGwp6mZlGH.Name = "okButton";
            this.yGwp6mZlGH.Size = new Size(0x54, 0x17);
            this.yGwp6mZlGH.TabIndex = 0;
            this.yGwp6mZlGH.Text = "Create";
            this.yGwp6mZlGH.UseVisualStyleBackColor = true;
            this.yGwp6mZlGH.Click += new EventHandler(this.iTNpxskZJS);
            this.xlRpBts0uS.DialogResult = DialogResult.Cancel;
            this.xlRpBts0uS.Location = new Point(0x207, 0x13f);
            this.xlRpBts0uS.Name = "cancelButton";
            this.xlRpBts0uS.Size = new Size(0x54, 0x17);
            this.xlRpBts0uS.TabIndex = 1;
            this.xlRpBts0uS.Text = "Cancel";
            this.xlRpBts0uS.UseVisualStyleBackColor = true;
            this.qy8pyc6l6a.Controls.Add(this.xrXpuWAU2L);
            this.qy8pyc6l6a.Controls.Add(this.HGOprV6cfK);
            this.qy8pyc6l6a.Controls.Add(this.UECpcP4bjl);
            this.qy8pyc6l6a.Controls.Add(this.kRGpz4DR3w);
            this.qy8pyc6l6a.Controls.Add(this.wbCY2DrlJ0);
            this.qy8pyc6l6a.Controls.Add(this.FKQYYhTFed);
            this.qy8pyc6l6a.Controls.Add(this.S5tYXR04K8);
            this.qy8pyc6l6a.Controls.Add(this.GiUY4JHv43);
            this.qy8pyc6l6a.Controls.Add(this.ScEYvBkC7P);
            this.qy8pyc6l6a.Controls.Add(this.y78YNFqG4K);
            this.qy8pyc6l6a.Location = new Point(5, 0x27);
            this.qy8pyc6l6a.Name = "qrTabs";
            this.qy8pyc6l6a.RightToLeft = RightToLeft.No;
            this.qy8pyc6l6a.SelectedIndex = 0;
            this.qy8pyc6l6a.Size = new Size(0x1a5, 0x12a);
            this.qy8pyc6l6a.TabIndex = 2;
            this.xrXpuWAU2L.Controls.Add(this.FgVA808KdB);
            this.xrXpuWAU2L.Location = new Point(4, 0x16);
            this.xrXpuWAU2L.Name = "qrTypeText";
            this.xrXpuWAU2L.Padding = new Padding(3);
            this.xrXpuWAU2L.Size = new Size(0x19d, 0x110);
            this.xrXpuWAU2L.TabIndex = 0;
            this.xrXpuWAU2L.Text = "Text";
            this.xrXpuWAU2L.UseVisualStyleBackColor = true;
            this.FgVA808KdB.AllowDrop = true;
            this.FgVA808KdB.Location = new Point(3, 3);
            this.FgVA808KdB.Multiline = true;
            this.FgVA808KdB.Name = "qrText";
            this.FgVA808KdB.ScrollBars = ScrollBars.Both;
            this.FgVA808KdB.Size = new Size(0x197, 0x10a);
            this.FgVA808KdB.TabIndex = 0;
            this.HGOprV6cfK.Controls.Add(this.jopA2g2976);
            this.HGOprV6cfK.Controls.Add(this.wFoAIun7uw);
            this.HGOprV6cfK.Controls.Add(this.kddYyy3s5Q);
            this.HGOprV6cfK.Controls.Add(this.eXlYuSB6uH);
            this.HGOprV6cfK.Controls.Add(this.hLXYrMOjlR);
            this.HGOprV6cfK.Controls.Add(this.z2UYcGTggW);
            this.HGOprV6cfK.Controls.Add(this.eGCYJDtdZY);
            this.HGOprV6cfK.Controls.Add(this.I0lYzoohSj);
            this.HGOprV6cfK.Controls.Add(this.DCBAZEF3Lv);
            this.HGOprV6cfK.Controls.Add(this.xUCYPkuZwp);
            this.HGOprV6cfK.Controls.Add(this.BdqYHkiXnD);
            this.HGOprV6cfK.Controls.Add(this.ho7YxYvUcC);
            this.HGOprV6cfK.Controls.Add(this.cIBYfRGW04);
            this.HGOprV6cfK.Controls.Add(this.LrrYQiEXuG);
            this.HGOprV6cfK.Controls.Add(this.r8kYdcGdY4);
            this.HGOprV6cfK.Controls.Add(this.Jd2Y60DqUt);
            this.HGOprV6cfK.Controls.Add(this.Ib1YBri5r1);
            this.HGOprV6cfK.Controls.Add(this.asKYUa1UwI);
            this.HGOprV6cfK.Controls.Add(this.FAZY99xRVD);
            this.HGOprV6cfK.Controls.Add(this.FarYGDtJic);
            this.HGOprV6cfK.Controls.Add(this.ifVY3QoDkL);
            this.HGOprV6cfK.Controls.Add(this.YmaYWGbYL8);
            this.HGOprV6cfK.Controls.Add(this.gGGYeoP8nm);
            this.HGOprV6cfK.Controls.Add(this.iUGYbV6ymn);
            this.HGOprV6cfK.Controls.Add(this.xWMYwwBhJj);
            this.HGOprV6cfK.Controls.Add(this.tsSYh0733X);
            this.HGOprV6cfK.Controls.Add(this.EN9YFRZi1S);
            this.HGOprV6cfK.Controls.Add(this.PVuYDqlSOO);
            this.HGOprV6cfK.Location = new Point(4, 0x16);
            this.HGOprV6cfK.Name = "qrTypeVcard";
            this.HGOprV6cfK.Padding = new Padding(3);
            this.HGOprV6cfK.Size = new Size(0x19d, 0x110);
            this.HGOprV6cfK.TabIndex = 1;
            this.HGOprV6cfK.Text = "vCard";
            this.HGOprV6cfK.UseVisualStyleBackColor = true;
            this.jopA2g2976.AutoSize = true;
            this.jopA2g2976.Location = new Point(0xd1, 0x4e);
            this.jopA2g2976.Name = "label28";
            this.jopA2g2976.Size = new Size(0x58, 13);
            this.jopA2g2976.TabIndex = 0x23;
            this.jopA2g2976.Text = "Phone (business)";
            this.wFoAIun7uw.AllowDrop = true;
            this.wFoAIun7uw.Location = new Point(0xd3, 0x5e);
            this.wFoAIun7uw.Name = "qrVcPhoneWork";
            this.wFoAIun7uw.Size = new Size(200, 20);
            this.wFoAIun7uw.TabIndex = 0x22;
            this.kddYyy3s5Q.AutoSize = true;
            this.kddYyy3s5Q.Location = new Point(0xd1, 3);
            this.kddYyy3s5Q.Name = "label19";
            this.kddYyy3s5Q.Size = new Size(0x4d, 13);
            this.kddYyy3s5Q.TabIndex = 0x21;
            this.kddYyy3s5Q.Text = "Phone (mobile)";
            this.eXlYuSB6uH.AllowDrop = true;
            this.eXlYuSB6uH.Location = new Point(0xd3, 0x10);
            this.eXlYuSB6uH.Name = "qrVcPhone";
            this.eXlYuSB6uH.Size = new Size(200, 20);
            this.eXlYuSB6uH.TabIndex = 0x20;
            this.hLXYrMOjlR.AutoSize = true;
            this.hLXYrMOjlR.Location = new Point(0xd1, 0x27);
            this.hLXYrMOjlR.Name = "label27";
            this.hLXYrMOjlR.Size = new Size(0x57, 13);
            this.hLXYrMOjlR.TabIndex = 0x1f;
            this.hLXYrMOjlR.Text = "Phone (personal)";
            this.z2UYcGTggW.AutoSize = true;
            this.z2UYcGTggW.Location = new Point(0, 0xea);
            this.z2UYcGTggW.Name = "label26";
            this.z2UYcGTggW.Size = new Size(0x52, 13);
            this.z2UYcGTggW.TabIndex = 0x1d;
            this.z2UYcGTggW.Text = "Email (business)";
            this.eGCYJDtdZY.AllowDrop = true;
            this.eGCYJDtdZY.Location = new Point(2, 250);
            this.eGCYJDtdZY.Name = "qrVcEmailWork";
            this.eGCYJDtdZY.Size = new Size(200, 20);
            this.eGCYJDtdZY.TabIndex = 0x1c;
            this.I0lYzoohSj.AutoSize = true;
            this.I0lYzoohSj.Location = new Point(0, 0xc3);
            this.I0lYzoohSj.Name = "label25";
            this.I0lYzoohSj.Size = new Size(0x51, 13);
            this.I0lYzoohSj.TabIndex = 0x1b;
            this.I0lYzoohSj.Text = "Email (personal)";
            this.DCBAZEF3Lv.AllowDrop = true;
            this.DCBAZEF3Lv.Location = new Point(2, 0xd3);
            this.DCBAZEF3Lv.Name = "qrVcEmailHome";
            this.DCBAZEF3Lv.Size = new Size(200, 20);
            this.DCBAZEF3Lv.TabIndex = 0x1a;
            this.xUCYPkuZwp.AutoSize = true;
            this.xUCYPkuZwp.Location = new Point(0xd1, 0xea);
            this.xUCYPkuZwp.Name = "label24";
            this.xUCYPkuZwp.Size = new Size(0x2b, 13);
            this.xUCYPkuZwp.TabIndex = 0x19;
            this.xUCYPkuZwp.Text = "Country";
            this.BdqYHkiXnD.AllowDrop = true;
            this.BdqYHkiXnD.Location = new Point(0xd3, 250);
            this.BdqYHkiXnD.Name = "qrVcCountry";
            this.BdqYHkiXnD.Size = new Size(200, 20);
            this.BdqYHkiXnD.TabIndex = 0x18;
            this.ho7YxYvUcC.AutoSize = true;
            this.ho7YxYvUcC.Location = new Point(0xd1, 0xc3);
            this.ho7YxYvUcC.Name = "label23";
            this.ho7YxYvUcC.Size = new Size(0x18, 13);
            this.ho7YxYvUcC.TabIndex = 0x17;
            this.ho7YxYvUcC.Text = "City";
            this.cIBYfRGW04.AllowDrop = true;
            this.cIBYfRGW04.Location = new Point(0xd3, 0xd3);
            this.cIBYfRGW04.Name = "qrVcCity";
            this.cIBYfRGW04.Size = new Size(200, 20);
            this.cIBYfRGW04.TabIndex = 0x16;
            this.LrrYQiEXuG.AutoSize = true;
            this.LrrYQiEXuG.Location = new Point(0xd1, 0x9c);
            this.LrrYQiEXuG.Name = "label22";
            this.LrrYQiEXuG.Size = new Size(0x31, 13);
            this.LrrYQiEXuG.TabIndex = 0x15;
            this.LrrYQiEXuG.Text = "Zip code";
            this.r8kYdcGdY4.AllowDrop = true;
            this.r8kYdcGdY4.Location = new Point(0xd3, 0xac);
            this.r8kYdcGdY4.Name = "qrVcZip";
            this.r8kYdcGdY4.Size = new Size(200, 20);
            this.r8kYdcGdY4.TabIndex = 20;
            this.Jd2Y60DqUt.AutoSize = true;
            this.Jd2Y60DqUt.Location = new Point(0xd1, 0x75);
            this.Jd2Y60DqUt.Name = "label31";
            this.Jd2Y60DqUt.Size = new Size(0x23, 13);
            this.Jd2Y60DqUt.TabIndex = 0x13;
            this.Jd2Y60DqUt.Text = "Street";
            this.Ib1YBri5r1.AllowDrop = true;
            this.Ib1YBri5r1.Location = new Point(0xd3, 0x85);
            this.Ib1YBri5r1.Name = "qrVcStreet";
            this.Ib1YBri5r1.Size = new Size(200, 20);
            this.Ib1YBri5r1.TabIndex = 0x12;
            this.asKYUa1UwI.AutoSize = true;
            this.asKYUa1UwI.Location = new Point(0, 0x9c);
            this.asKYUa1UwI.Name = "label21";
            this.asKYUa1UwI.Size = new Size(0x2e, 13);
            this.asKYUa1UwI.TabIndex = 0x11;
            this.asKYUa1UwI.Text = "Website";
            this.FAZY99xRVD.AllowDrop = true;
            this.FAZY99xRVD.Location = new Point(2, 0xac);
            this.FAZY99xRVD.Name = "qrVcWebsite";
            this.FAZY99xRVD.Size = new Size(200, 20);
            this.FAZY99xRVD.TabIndex = 0x10;
            this.FarYGDtJic.AutoSize = true;
            this.FarYGDtJic.Location = new Point(0, 0x75);
            this.FarYGDtJic.Name = "label20";
            this.FarYGDtJic.Size = new Size(0x33, 13);
            this.FarYGDtJic.TabIndex = 15;
            this.FarYGDtJic.Text = "Company";
            this.ifVY3QoDkL.AllowDrop = true;
            this.ifVY3QoDkL.Location = new Point(2, 0x85);
            this.ifVY3QoDkL.Name = "qrVcCompany";
            this.ifVY3QoDkL.Size = new Size(200, 20);
            this.ifVY3QoDkL.TabIndex = 14;
            this.YmaYWGbYL8.AllowDrop = true;
            this.YmaYWGbYL8.Location = new Point(0xd3, 0x37);
            this.YmaYWGbYL8.Name = "qrVcPhoneHome";
            this.YmaYWGbYL8.Size = new Size(200, 20);
            this.YmaYWGbYL8.TabIndex = 12;
            this.gGGYeoP8nm.AutoSize = true;
            this.gGGYeoP8nm.Location = new Point(0, 0x4e);
            this.gGGYeoP8nm.Name = "label18";
            this.gGGYeoP8nm.Size = new Size(0x1b, 13);
            this.gGGYeoP8nm.TabIndex = 9;
            this.gGGYeoP8nm.Text = "Title";
            this.iUGYbV6ymn.AllowDrop = true;
            this.iUGYbV6ymn.Location = new Point(2, 0x5e);
            this.iUGYbV6ymn.Name = "qrVcTitle";
            this.iUGYbV6ymn.Size = new Size(200, 20);
            this.iUGYbV6ymn.TabIndex = 8;
            this.xWMYwwBhJj.AutoSize = true;
            this.xWMYwwBhJj.Location = new Point(0, 0x27);
            this.xWMYwwBhJj.Name = "label17";
            this.xWMYwwBhJj.Size = new Size(0x38, 13);
            this.xWMYwwBhJj.TabIndex = 7;
            this.xWMYwwBhJj.Text = "Last name";
            this.tsSYh0733X.AllowDrop = true;
            this.tsSYh0733X.Location = new Point(2, 0x37);
            this.tsSYh0733X.Name = "qrVcLN";
            this.tsSYh0733X.Size = new Size(200, 20);
            this.tsSYh0733X.TabIndex = 6;
            this.EN9YFRZi1S.AutoSize = true;
            this.EN9YFRZi1S.Location = new Point(0, 0);
            this.EN9YFRZi1S.Name = "label16";
            this.EN9YFRZi1S.Size = new Size(0x37, 13);
            this.EN9YFRZi1S.TabIndex = 5;
            this.EN9YFRZi1S.Text = "First name";
            this.PVuYDqlSOO.AllowDrop = true;
            this.PVuYDqlSOO.Location = new Point(3, 0x10);
            this.PVuYDqlSOO.Name = "qrVcFN";
            this.PVuYDqlSOO.Size = new Size(200, 20);
            this.PVuYDqlSOO.TabIndex = 4;
            this.UECpcP4bjl.Controls.Add(this.OHyAgu55jZ);
            this.UECpcP4bjl.Controls.Add(this.SP6pJrvRCd);
            this.UECpcP4bjl.Location = new Point(4, 0x16);
            this.UECpcP4bjl.Name = "qrTypeURI";
            this.UECpcP4bjl.Size = new Size(0x19d, 0x110);
            this.UECpcP4bjl.TabIndex = 2;
            this.UECpcP4bjl.Text = "URI";
            this.UECpcP4bjl.UseVisualStyleBackColor = true;
            this.OHyAgu55jZ.AutoSize = true;
            this.OHyAgu55jZ.Location = new Point(0, 0);
            this.OHyAgu55jZ.Name = "label30";
            this.OHyAgu55jZ.Size = new Size(0x1a, 13);
            this.OHyAgu55jZ.TabIndex = 4;
            this.OHyAgu55jZ.Text = "URI";
            this.SP6pJrvRCd.AllowDrop = true;
            this.SP6pJrvRCd.Location = new Point(3, 0x10);
            this.SP6pJrvRCd.Name = "qrURI";
            this.SP6pJrvRCd.Size = new Size(0x197, 20);
            this.SP6pJrvRCd.TabIndex = 0;
            this.kRGpz4DR3w.Controls.Add(this.eS9AVyaTUL);
            this.kRGpz4DR3w.Controls.Add(this.pe9YZVNeKu);
            this.kRGpz4DR3w.Location = new Point(4, 0x16);
            this.kRGpz4DR3w.Name = "qrTypeEmailAddress";
            this.kRGpz4DR3w.Size = new Size(0x19d, 0x110);
            this.kRGpz4DR3w.TabIndex = 3;
            this.kRGpz4DR3w.Text = "E-mail Address";
            this.kRGpz4DR3w.UseVisualStyleBackColor = true;
            this.eS9AVyaTUL.AutoSize = true;
            this.eS9AVyaTUL.Location = new Point(0, 0);
            this.eS9AVyaTUL.Name = "label29";
            this.eS9AVyaTUL.Size = new Size(0x23, 13);
            this.eS9AVyaTUL.TabIndex = 4;
            this.eS9AVyaTUL.Text = "E-mail";
            this.pe9YZVNeKu.AllowDrop = true;
            this.pe9YZVNeKu.Location = new Point(3, 0x10);
            this.pe9YZVNeKu.Name = "qrEmail";
            this.pe9YZVNeKu.Size = new Size(0x197, 20);
            this.pe9YZVNeKu.TabIndex = 1;
            this.wbCY2DrlJ0.Controls.Add(this.fndA5yKFcM);
            this.wbCY2DrlJ0.Controls.Add(this.a4pYI20MjG);
            this.wbCY2DrlJ0.Controls.Add(this.JAQYgN1flI);
            this.wbCY2DrlJ0.Controls.Add(this.IR1YVbuLAx);
            this.wbCY2DrlJ0.Controls.Add(this.DuiYoyM5fX);
            this.wbCY2DrlJ0.Controls.Add(this.nHtYp2TVlm);
            this.wbCY2DrlJ0.Location = new Point(4, 0x16);
            this.wbCY2DrlJ0.Name = "qrTypeEmailMessage";
            this.wbCY2DrlJ0.Size = new Size(0x19d, 0x110);
            this.wbCY2DrlJ0.TabIndex = 4;
            this.wbCY2DrlJ0.Text = "E-mail Message";
            this.wbCY2DrlJ0.UseVisualStyleBackColor = true;
            this.fndA5yKFcM.AllowDrop = true;
            this.fndA5yKFcM.Location = new Point(3, 0x75);
            this.fndA5yKFcM.Multiline = true;
            this.fndA5yKFcM.Name = "qrEmailText";
            this.fndA5yKFcM.ScrollBars = ScrollBars.Both;
            this.fndA5yKFcM.Size = new Size(0x197, 0x98);
            this.fndA5yKFcM.TabIndex = 7;
            this.a4pYI20MjG.AutoSize = true;
            this.a4pYI20MjG.Location = new Point(0, 0x65);
            this.a4pYI20MjG.Name = "label3";
            this.a4pYI20MjG.Size = new Size(0x1c, 13);
            this.a4pYI20MjG.TabIndex = 6;
            this.a4pYI20MjG.Text = "Text";
            this.JAQYgN1flI.AllowDrop = true;
            this.JAQYgN1flI.Location = new Point(3, 0x42);
            this.JAQYgN1flI.Name = "qrEmailSub";
            this.JAQYgN1flI.Size = new Size(0x197, 20);
            this.JAQYgN1flI.TabIndex = 5;
            this.IR1YVbuLAx.AutoSize = true;
            this.IR1YVbuLAx.Location = new Point(0, 50);
            this.IR1YVbuLAx.Name = "label2";
            this.IR1YVbuLAx.Size = new Size(0x2b, 13);
            this.IR1YVbuLAx.TabIndex = 4;
            this.IR1YVbuLAx.Text = "Subject";
            this.DuiYoyM5fX.AutoSize = true;
            this.DuiYoyM5fX.Location = new Point(0, 0);
            this.DuiYoyM5fX.Name = "label1";
            this.DuiYoyM5fX.Size = new Size(0x23, 13);
            this.DuiYoyM5fX.TabIndex = 3;
            this.DuiYoyM5fX.Text = "E-mail";
            this.nHtYp2TVlm.AllowDrop = true;
            this.nHtYp2TVlm.Location = new Point(3, 0x10);
            this.nHtYp2TVlm.Name = "qrEmailTo";
            this.nHtYp2TVlm.Size = new Size(0x197, 20);
            this.nHtYp2TVlm.TabIndex = 2;
            this.FKQYYhTFed.Controls.Add(this.WalYAnwcfT);
            this.FKQYYhTFed.Controls.Add(this.nKfYlygMdP);
            this.FKQYYhTFed.Controls.Add(this.tAxYkmgnig);
            this.FKQYYhTFed.Controls.Add(this.c89Y8O8SYB);
            this.FKQYYhTFed.Controls.Add(this.zAwY5Qi4bS);
            this.FKQYYhTFed.Controls.Add(this.OrIYnJsXwl);
            this.FKQYYhTFed.Location = new Point(4, 0x16);
            this.FKQYYhTFed.Name = "qrTypeGeo";
            this.FKQYYhTFed.Size = new Size(0x19d, 0x110);
            this.FKQYYhTFed.TabIndex = 5;
            this.FKQYYhTFed.Text = "Geolocation";
            this.FKQYYhTFed.UseVisualStyleBackColor = true;
            this.WalYAnwcfT.AllowDrop = true;
            this.WalYAnwcfT.Location = new Point(3, 0x76);
            this.WalYAnwcfT.Name = "qrGeoMeters";
            this.WalYAnwcfT.Size = new Size(0x197, 20);
            this.WalYAnwcfT.TabIndex = 10;
            this.nKfYlygMdP.AutoSize = true;
            this.nKfYlygMdP.Location = new Point(0, 0x66);
            this.nKfYlygMdP.Name = "label6";
            this.nKfYlygMdP.Size = new Size(0x26, 13);
            this.nKfYlygMdP.TabIndex = 9;
            this.nKfYlygMdP.Text = "Height";
            this.tAxYkmgnig.AllowDrop = true;
            this.tAxYkmgnig.Location = new Point(3, 0x42);
            this.tAxYkmgnig.Name = "qrGeoLongitude";
            this.tAxYkmgnig.Size = new Size(0x197, 20);
            this.tAxYkmgnig.TabIndex = 8;
            this.c89Y8O8SYB.AutoSize = true;
            this.c89Y8O8SYB.Location = new Point(0, 50);
            this.c89Y8O8SYB.Name = "label4";
            this.c89Y8O8SYB.Size = new Size(0x36, 13);
            this.c89Y8O8SYB.TabIndex = 7;
            this.c89Y8O8SYB.Text = "Longitude";
            this.zAwY5Qi4bS.AllowDrop = true;
            this.zAwY5Qi4bS.Location = new Point(3, 0x10);
            this.zAwY5Qi4bS.Name = "qrGeoLatitude";
            this.zAwY5Qi4bS.Size = new Size(0x197, 20);
            this.zAwY5Qi4bS.TabIndex = 6;
            this.OrIYnJsXwl.AutoSize = true;
            this.OrIYnJsXwl.Location = new Point(0, 0);
            this.OrIYnJsXwl.Name = "label5";
            this.OrIYnJsXwl.Size = new Size(0x2d, 13);
            this.OrIYnJsXwl.TabIndex = 4;
            this.OrIYnJsXwl.Text = "Latitude";
            this.S5tYXR04K8.Controls.Add(this.XxRYMwNOCg);
            this.S5tYXR04K8.Controls.Add(this.xNjYiYHfOQ);
            this.S5tYXR04K8.Controls.Add(this.L5AYSIhmwi);
            this.S5tYXR04K8.Controls.Add(this.qK2Y7WngTk);
            this.S5tYXR04K8.Location = new Point(4, 0x16);
            this.S5tYXR04K8.Name = "qrTypeSMS";
            this.S5tYXR04K8.Size = new Size(0x19d, 0x110);
            this.S5tYXR04K8.TabIndex = 6;
            this.S5tYXR04K8.Text = "SMS";
            this.S5tYXR04K8.UseVisualStyleBackColor = true;
            this.XxRYMwNOCg.AllowDrop = true;
            this.XxRYMwNOCg.Location = new Point(3, 0x42);
            this.XxRYMwNOCg.Name = "qrSMSText";
            this.XxRYMwNOCg.Size = new Size(0x197, 20);
            this.XxRYMwNOCg.TabIndex = 12;
            this.xNjYiYHfOQ.AutoSize = true;
            this.xNjYiYHfOQ.Location = new Point(0, 50);
            this.xNjYiYHfOQ.Name = "label8";
            this.xNjYiYHfOQ.Size = new Size(0x1c, 13);
            this.xNjYiYHfOQ.TabIndex = 11;
            this.xNjYiYHfOQ.Text = "Text";
            this.L5AYSIhmwi.AllowDrop = true;
            this.L5AYSIhmwi.Location = new Point(3, 0x10);
            this.L5AYSIhmwi.Name = "qrSMSTo";
            this.L5AYSIhmwi.Size = new Size(0x197, 20);
            this.L5AYSIhmwi.TabIndex = 10;
            this.qK2Y7WngTk.AutoSize = true;
            this.qK2Y7WngTk.Location = new Point(0, 0);
            this.qK2Y7WngTk.Name = "label7";
            this.qK2Y7WngTk.Size = new Size(0x4c, 13);
            this.qK2Y7WngTk.TabIndex = 9;
            this.qK2Y7WngTk.Text = "Phone number";
            this.GiUY4JHv43.Controls.Add(this.jLDY1SXElA);
            this.GiUY4JHv43.Controls.Add(this.t0bYOaPsHb);
            this.GiUY4JHv43.Location = new Point(4, 0x16);
            this.GiUY4JHv43.Name = "qrTypeCall";
            this.GiUY4JHv43.Size = new Size(0x19d, 0x110);
            this.GiUY4JHv43.TabIndex = 7;
            this.GiUY4JHv43.Text = "Call";
            this.GiUY4JHv43.UseVisualStyleBackColor = true;
            this.jLDY1SXElA.AllowDrop = true;
            this.jLDY1SXElA.Location = new Point(3, 0x10);
            this.jLDY1SXElA.Name = "qrCall";
            this.jLDY1SXElA.Size = new Size(0x197, 20);
            this.jLDY1SXElA.TabIndex = 12;
            this.t0bYOaPsHb.AutoSize = true;
            this.t0bYOaPsHb.Location = new Point(0, 0);
            this.t0bYOaPsHb.Name = "label9";
            this.t0bYOaPsHb.Size = new Size(0x4c, 13);
            this.t0bYOaPsHb.TabIndex = 11;
            this.t0bYOaPsHb.Text = "Phone number";
            this.ScEYvBkC7P.Controls.Add(this.xEPYLKjqUS);
            this.ScEYvBkC7P.Controls.Add(this.NCEYTcYdsa);
            this.ScEYvBkC7P.Controls.Add(this.l8DYs4n8Y9);
            this.ScEYvBkC7P.Controls.Add(this.u30YtCfEfa);
            this.ScEYvBkC7P.Controls.Add(this.ktQYRL2EsV);
            this.ScEYvBkC7P.Controls.Add(this.nVRYCG26AF);
            this.ScEYvBkC7P.Location = new Point(4, 0x16);
            this.ScEYvBkC7P.Name = "qrTypeEvent";
            this.ScEYvBkC7P.Size = new Size(0x19d, 0x110);
            this.ScEYvBkC7P.TabIndex = 8;
            this.ScEYvBkC7P.Text = "Event";
            this.ScEYvBkC7P.UseVisualStyleBackColor = true;
            this.xEPYLKjqUS.CustomFormat = "dd MMMM yyyy    HH:mm:ss";
            this.xEPYLKjqUS.Format = DateTimePickerFormat.Custom;
            this.xEPYLKjqUS.Location = new Point(0xd1, 0x42);
            this.xEPYLKjqUS.Name = "qrEventTo";
            this.xEPYLKjqUS.Size = new Size(200, 20);
            this.xEPYLKjqUS.TabIndex = 0x12;
            this.NCEYTcYdsa.AutoSize = true;
            this.NCEYTcYdsa.Location = new Point(0xce, 50);
            this.NCEYTcYdsa.Name = "label12";
            this.NCEYTcYdsa.Size = new Size(20, 13);
            this.NCEYTcYdsa.TabIndex = 0x11;
            this.NCEYTcYdsa.Text = "To";
            this.l8DYs4n8Y9.CustomFormat = "dd MMMM yyyy    HH:mm:ss";
            this.l8DYs4n8Y9.Format = DateTimePickerFormat.Custom;
            this.l8DYs4n8Y9.Location = new Point(3, 0x42);
            this.l8DYs4n8Y9.Name = "qrEventFrom";
            this.l8DYs4n8Y9.Size = new Size(200, 20);
            this.l8DYs4n8Y9.TabIndex = 0x10;
            this.u30YtCfEfa.AutoSize = true;
            this.u30YtCfEfa.Location = new Point(0, 50);
            this.u30YtCfEfa.Name = "label11";
            this.u30YtCfEfa.Size = new Size(30, 13);
            this.u30YtCfEfa.TabIndex = 15;
            this.u30YtCfEfa.Text = "From";
            this.ktQYRL2EsV.AllowDrop = true;
            this.ktQYRL2EsV.Location = new Point(3, 0x10);
            this.ktQYRL2EsV.Name = "qrEventDesc";
            this.ktQYRL2EsV.Size = new Size(0x197, 20);
            this.ktQYRL2EsV.TabIndex = 14;
            this.nVRYCG26AF.AutoSize = true;
            this.nVRYCG26AF.Location = new Point(0, 0);
            this.nVRYCG26AF.Name = "label10";
            this.nVRYCG26AF.Size = new Size(60, 13);
            this.nVRYCG26AF.TabIndex = 13;
            this.nVRYCG26AF.Text = "Description";
            this.y78YNFqG4K.Controls.Add(this.au2YqhXBcd);
            this.y78YNFqG4K.Controls.Add(this.rU9YKNyba3);
            this.y78YNFqG4K.Controls.Add(this.AG7YaPYx4i);
            this.y78YNFqG4K.Controls.Add(this.dakYmtOyE4);
            this.y78YNFqG4K.Controls.Add(this.vSkY0GPAyh);
            this.y78YNFqG4K.Controls.Add(this.IAvYjUnpun);
            this.y78YNFqG4K.Controls.Add(this.OsEYEcjI7H);
            this.y78YNFqG4K.Location = new Point(4, 0x16);
            this.y78YNFqG4K.Name = "qrTypeWifi";
            this.y78YNFqG4K.Size = new Size(0x19d, 0x110);
            this.y78YNFqG4K.TabIndex = 9;
            this.y78YNFqG4K.Text = "Wi-Fi";
            this.y78YNFqG4K.UseVisualStyleBackColor = true;
            this.au2YqhXBcd.AutoSize = true;
            this.au2YqhXBcd.Location = new Point(3, 100);
            this.au2YqhXBcd.Name = "qrWifiHidden";
            this.au2YqhXBcd.Size = new Size(130, 0x11);
            this.au2YqhXBcd.TabIndex = 20;
            this.au2YqhXBcd.Text = "Wifi network is hidden";
            this.au2YqhXBcd.UseVisualStyleBackColor = true;
            this.rU9YKNyba3.AllowDrop = true;
            this.rU9YKNyba3.Location = new Point(0xd1, 0x42);
            this.rU9YKNyba3.Name = "qrWifiPass";
            this.rU9YKNyba3.Size = new Size(200, 20);
            this.rU9YKNyba3.TabIndex = 0x13;
            this.AG7YaPYx4i.AutoSize = true;
            this.AG7YaPYx4i.Location = new Point(0xce, 50);
            this.AG7YaPYx4i.Name = "label15";
            this.AG7YaPYx4i.Size = new Size(0x35, 13);
            this.AG7YaPYx4i.TabIndex = 0x12;
            this.AG7YaPYx4i.Text = "Password";
            this.dakYmtOyE4.AllowDrop = true;
            this.dakYmtOyE4.Location = new Point(3, 0x42);
            this.dakYmtOyE4.Name = "qrWifiName";
            this.dakYmtOyE4.Size = new Size(200, 20);
            this.dakYmtOyE4.TabIndex = 0x11;
            this.vSkY0GPAyh.AutoSize = true;
            this.vSkY0GPAyh.Location = new Point(0, 50);
            this.vSkY0GPAyh.Name = "label14";
            this.vSkY0GPAyh.Size = new Size(0x4c, 13);
            this.vSkY0GPAyh.TabIndex = 0x10;
            this.vSkY0GPAyh.Text = "Network name";
            this.IAvYjUnpun.DropDownStyle = ComboBoxStyle.DropDownList;
            this.IAvYjUnpun.FormattingEnabled = true;
            object[] items = new object[] { "WPA", "WEP", "unencrypted" };
            this.IAvYjUnpun.Items.AddRange(items);
            this.IAvYjUnpun.Location = new Point(3, 0x10);
            this.IAvYjUnpun.Name = "qrWifiEncryption";
            this.IAvYjUnpun.Size = new Size(0x79, 0x15);
            this.IAvYjUnpun.TabIndex = 15;
            this.OsEYEcjI7H.AutoSize = true;
            this.OsEYEcjI7H.Location = new Point(0, 0);
            this.OsEYEcjI7H.Name = "label13";
            this.OsEYEcjI7H.Size = new Size(0x39, 13);
            this.OsEYEcjI7H.TabIndex = 14;
            this.OsEYEcjI7H.Text = "Encryption";
            this.YZqAo8j0ul.DropDownStyle = ComboBoxStyle.DropDownList;
            this.YZqAo8j0ul.FormattingEnabled = true;
            object[] objArray2 = new object[] { "Text", "vCard", "URI", "E-mail Address", "E-mail Message", "Geolocation", "SMS", "Call", "Event" };
            objArray2[9] = "Wi-Fi";
            this.YZqAo8j0ul.Items.AddRange(objArray2);
            this.YZqAo8j0ul.Location = new Point(12, 12);
            this.YZqAo8j0ul.Name = "qrSelectType";
            this.YZqAo8j0ul.Size = new Size(0x197, 0x15);
            this.YZqAo8j0ul.TabIndex = 0x10;
            this.YZqAo8j0ul.SelectedIndexChanged += new EventHandler(this.KTZpfyiknL);
            this.vM9AplrxBQ.set_Name("tabItem1");
            this.vM9AplrxBQ.set_Text("1");
            this.vM9AplrxBQ.set_Visible(false);
            this.nKkAYhbT4p.set_Name("tabItem2");
            this.nKkAYhbT4p.set_Text("2");
            this.HFLAAPxBky.set_Name("tabItem3");
            this.HFLAAPxBky.set_Text("3");
            this.my7AltsVrS.set_Name("tabItem4");
            this.my7AltsVrS.set_Text("4");
            this.zHiAkq2uwt.set_Name("tabItem5");
            this.zHiAkq2uwt.set_Text("5");
            this.jwCAn80Jnl.Controls.Add(this.JtrAXtuJqR);
            this.jwCAn80Jnl.Controls.Add(this.Pj6AMAlepI);
            this.jwCAn80Jnl.Controls.Add(this.CtqAix5ICF);
            this.jwCAn80Jnl.Location = new Point(0x1ac, 12);
            this.jwCAn80Jnl.Name = "panel1";
            this.jwCAn80Jnl.Size = new Size(0xaf, 0x12d);
            this.jwCAn80Jnl.TabIndex = 0x11;
            this.JtrAXtuJqR.AllowDrop = true;
            this.JtrAXtuJqR.Dock = DockStyle.Fill;
            this.JtrAXtuJqR.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.JtrAXtuJqR.ImageIndex = 0;
            this.JtrAXtuJqR.Location = new Point(0, 0);
            this.JtrAXtuJqR.Name = "tvData";
            this.JtrAXtuJqR.SelectedImageIndex = 0;
            this.JtrAXtuJqR.ShowColumns = true;
            this.JtrAXtuJqR.ShowDataSources = true;
            this.JtrAXtuJqR.ShowDialogs = true;
            this.JtrAXtuJqR.ShowEnabledOnly = true;
            this.JtrAXtuJqR.ShowFunctions = true;
            this.JtrAXtuJqR.ShowNone = false;
            this.JtrAXtuJqR.ShowParameters = true;
            this.JtrAXtuJqR.ShowRelations = true;
            this.JtrAXtuJqR.ShowTotals = true;
            this.JtrAXtuJqR.ShowVariables = true;
            this.JtrAXtuJqR.Size = new Size(0xaf, 0xde);
            this.JtrAXtuJqR.TabIndex = 3;
            this.JtrAXtuJqR.AfterSelect += new TreeViewEventHandler(this.aMxpQSDofh);
            this.Pj6AMAlepI.Dock = DockStyle.Bottom;
            this.Pj6AMAlepI.Location = new Point(0, 0xde);
            this.Pj6AMAlepI.Name = "expandableSplitter1";
            this.Pj6AMAlepI.Size = new Size(0xaf, 3);
            this.Pj6AMAlepI.TabIndex = 4;
            this.Pj6AMAlepI.TabStop = false;
            this.Pj6AMAlepI.Visible = false;
            this.CtqAix5ICF.AutoScroll = true;
            this.CtqAix5ICF.BackColor = SystemColors.Window;
            this.CtqAix5ICF.Dock = DockStyle.Bottom;
            this.CtqAix5ICF.Location = new Point(0, 0xe1);
            this.CtqAix5ICF.Name = "lblDescription";
            this.CtqAix5ICF.Size = new Size(0xaf, 0x4c);
            this.CtqAix5ICF.TabIndex = 5;
            this.CtqAix5ICF.Visible = false;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x266, 350);
            base.Controls.Add(this.jwCAn80Jnl);
            base.Controls.Add(this.YZqAo8j0ul);
            base.Controls.Add(this.qy8pyc6l6a);
            base.Controls.Add(this.xlRpBts0uS);
            base.Controls.Add(this.yGwp6mZlGH);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "BarcodeEditorForm";
            base.ShowIcon = false;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "QR_Edit";
            this.qy8pyc6l6a.ResumeLayout(false);
            this.xrXpuWAU2L.ResumeLayout(false);
            this.xrXpuWAU2L.PerformLayout();
            this.HGOprV6cfK.ResumeLayout(false);
            this.HGOprV6cfK.PerformLayout();
            this.UECpcP4bjl.ResumeLayout(false);
            this.UECpcP4bjl.PerformLayout();
            this.kRGpz4DR3w.ResumeLayout(false);
            this.kRGpz4DR3w.PerformLayout();
            this.wbCY2DrlJ0.ResumeLayout(false);
            this.wbCY2DrlJ0.PerformLayout();
            this.FKQYYhTFed.ResumeLayout(false);
            this.FKQYYhTFed.PerformLayout();
            this.S5tYXR04K8.ResumeLayout(false);
            this.S5tYXR04K8.PerformLayout();
            this.GiUY4JHv43.ResumeLayout(false);
            this.GiUY4JHv43.PerformLayout();
            this.ScEYvBkC7P.ResumeLayout(false);
            this.ScEYvBkC7P.PerformLayout();
            this.y78YNFqG4K.ResumeLayout(false);
            this.y78YNFqG4K.PerformLayout();
            this.jwCAn80Jnl.ResumeLayout(false);
            base.ResumeLayout(false);
        }
    }
}

