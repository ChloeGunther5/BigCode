namespace e0WvVRGGPtMAV0yb3CW
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using fcAx2xAy01oXJtB8NEw;
    using QOImPG2qJOUuAZbmB0;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    internal class T5tNsOGWfUPWTEXBBG8 : BaseDialogForm
    {
        private Report NJqIJmVB5mx;
        private ImageList MqbIJ0n4KIA;
        private ConditionCollection ttVIJPEYHWY;
        private Timer GIZIJHjTf2H;
        private bool ao6IJxIiFPe;
        private IContainer aEDIJfQDx6k;
        private GroupBox pBQIJQf5clt;
        private GroupBox AAaIJdpmUEC;
        private Button VYGIJ6JBRo3;
        private Panel VQLIJBwckCe;
        private Button uLAIJyxSNyt;
        private Button horIJuDnHLn;
        private Button z3uIJrS3vV9;
        private Button nOEIJcODTk5;
        private Button CVVIJJp1UX4;
        private Button RD8IJzG1smf;
        private ListView IYBIzZ89pGh;
        private CheckBox Md4Iz2DywbB;
        private Button LQvIzIfknKu;
        private CheckBox XABIzglvlXx;
        private CheckBox s44IzVe02jo;
        private CheckBox idWIzoo9h1G;
        private CheckBox Q7gIzpA5Knc;
        private Button prkIzYO9WlN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public T5tNsOGWfUPWTEXBBG8(Report  )
        {
            this.NJqIJmVB5mx =  ;
            this.wgsIJFio2W2();
            this.n26IJwa8uDq();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void deQIJNk6GV6(object  , EventArgs  )
        {
            using (ptu9wPAGbGpydxtnDOJ ndoj = new ptu9wPAGbGpydxtnDOJ(this.NJqIJmVB5mx))
            {
                ndoj.BCt23EPk9ak((this.NJqIJmVB5mx.ScriptLanguage == Language.CSharp) ? "Value == 0" : "Value = 0");
                if (ndoj.ShowDialog() == DialogResult.OK)
                {
                    HighlightCondition condition = new HighlightCondition();
                    this.ttVIJPEYHWY.Add(condition);
                    condition.Expression = ndoj.TAZ23jiYV3Z();
                    ListViewItem item = this.IYBIzZ89pGh.Items.Add(condition.Expression, this.VlYIJMje8io(condition));
                    item.Tag = condition;
                    this.IYBIzZ89pGh.SelectedItems.Clear();
                    item.Selected = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.aEDIJfQDx6k != null))
            {
                this.aEDIJfQDx6k.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void egrIJ7oerQY()
        {
            foreach (ListViewItem item in this.IYBIzZ89pGh.SelectedItems)
            {
                HighlightCondition tag = item.Tag as HighlightCondition;
                tag.ApplyBorder = this.Q7gIzpA5Knc.Checked;
                tag.ApplyFill = this.Md4Iz2DywbB.Checked;
                tag.ApplyTextFill = this.s44IzVe02jo.Checked;
                tag.ApplyFont = this.XABIzglvlXx.Checked;
                tag.Visible = this.idWIzoo9h1G.Checked;
                item.ImageIndex = this.VlYIJMje8io(tag);
            }
            this.SWbIJipQDlJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eRuIJ9TqvIL(object  , EventArgs  )
        {
            if (this.l8KIJKur2Up() != null)
            {
                using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
                {
                    sv.Fill = this.l8KIJKur2Up().Fill.Clone();
                    if (sv.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.IYBIzZ89pGh.SelectedItems)
                        {
                            HighlightCondition tag = item.Tag as HighlightCondition;
                            tag.Fill = sv.Fill.Clone();
                            item.ImageIndex = this.VlYIJMje8io(tag);
                        }
                        this.SWbIJipQDlJ();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fq7IJeHYWAk(object  , EventArgs  )
        {
            if (!this.ao6IJxIiFPe && (this.l8KIJKur2Up() != null))
            {
                this.egrIJ7oerQY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i2cIJEgFmpA(object  , EventArgs  )
        {
            if (!this.ao6IJxIiFPe && (this.l8KIJKur2Up() != null))
            {
                this.LQvIzIfknKu.Enabled = this.XABIzglvlXx.Checked;
                this.egrIJ7oerQY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J5xIJCXrguk(object  , EventArgs  )
        {
            if (!this.ao6IJxIiFPe && (this.l8KIJKur2Up() != null))
            {
                this.VYGIJ6JBRo3.Enabled = this.Md4Iz2DywbB.Checked;
                this.egrIJ7oerQY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Bitmap JEFIJXSqB8R(HighlightCondition  )
        {
            Bitmap image = new Bitmap(0x10, 0x10);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.FillRectangle(Brushes.White, 0, 0, 0x10, 0x10);
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Bounds = new RectangleF(0f, 0f, 15f, 15f);
                    obj2.FKu2ZcPXZBS( );
                    obj2.Font = new Font("Times New Roman", 12f, FontStyle.Bold);
                    obj2.Text = "A";
                    obj2.HorzAlign = HorzAlign.Center;
                    obj2.VertAlign = VertAlign.Center;
                    using (GraphicCache cache = new GraphicCache())
                    {
                        obj2.Draw(new FRPaintEventArgs(graphics, 1f, 1f, cache));
                    }
                }
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JxcIJvHcSiU(object  , EventArgs  )
        {
            this.GIZIJHjTf2H.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kAQIJ4EvZZM()
        {
            foreach (HighlightCondition condition in this.ttVIJPEYHWY)
            {
                ListViewItem item = this.IYBIzZ89pGh.Items.Add(condition.Expression, this.VlYIJMje8io(condition));
                item.Tag = condition;
            }
            if (this.IYBIzZ89pGh.Items.Count > 0)
            {
                this.IYBIzZ89pGh.Items[0].Selected = true;
            }
            this.UJMIJSS5JXC();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HighlightCondition l8KIJKur2Up() => 
            (this.IYBIzZ89pGh.SelectedItems.Count != 0) ? (this.IYBIzZ89pGh.SelectedItems[0].Tag as HighlightCondition) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LjmIJhr5E7x()
        {
            this.MqbIJ0n4KIA.Dispose();
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,HighlightEditor");
            this.Text = res.Get("");
            this.pBQIJQf5clt.Text = res.Get("Conditions");
            this.RD8IJzG1smf.Text = res.Get("Add");
            this.CVVIJJp1UX4.Text = res.Get("Delete");
            this.nOEIJcODTk5.Text = res.Get("Edit");
            this.z3uIJrS3vV9.Image = Res.GetImage(0xd0);
            this.horIJuDnHLn.Image = Res.GetImage(0xd1);
            this.AAaIJdpmUEC.Text = res.Get("Style");
            this.prkIzYO9WlN.Image = Res.GetImage(0x24);
            this.prkIzYO9WlN.Text = Res.Get("Forms,Style,Border");
            this.VYGIJ6JBRo3.Image = Res.GetImage(0x26);
            this.VYGIJ6JBRo3.Text = res.Get("Fill");
            this.uLAIJyxSNyt.Image = Res.GetImage(0x17);
            this.uLAIJyxSNyt.Text = res.Get("TextColor");
            this.LQvIzIfknKu.Text = res.Get("Font");
            this.LQvIzIfknKu.Image = Res.GetImage(0x3b);
            this.idWIzoo9h1G.Text = res.Get("Visible");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mdqIJb5ewdw(object  , FormClosedEventArgs  )
        {
            this.LjmIJhr5E7x();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mi5IJGkaRaa(object  , EventArgs  )
        {
            if (this.l8KIJKur2Up() != null)
            {
                ColorPopup popup = new ColorPopup(this);
                if (this.l8KIJKur2Up().TextFill is SolidFill)
                {
                    popup.Color = (this.l8KIJKur2Up().TextFill as SolidFill).Color;
                }
                popup.ColorSelected += new EventHandler(this.pDYIJ3Mtje2);
                popup.Show(this.uLAIJyxSNyt, 0, this.uLAIJyxSNyt.Height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n26IJwa8uDq()
        {
            this.MqbIJ0n4KIA = new ImageList();
            this.MqbIJ0n4KIA.ImageSize = new Size(0x10, 0x10);
            this.MqbIJ0n4KIA.ColorDepth = ColorDepth.Depth24Bit;
            this.IYBIzZ89pGh.SmallImageList = this.MqbIJ0n4KIA;
            this.GIZIJHjTf2H = new Timer();
            this.GIZIJHjTf2H.Interval = 50;
            this.GIZIJHjTf2H.Tick += new EventHandler(this.R1kIJOoO5dV);
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OCpIJTATHgE(object  , EventArgs  )
        {
            if (this.IYBIzZ89pGh.SelectedItems.Count == 1)
            {
                using (ptu9wPAGbGpydxtnDOJ ndoj = new ptu9wPAGbGpydxtnDOJ(this.NJqIJmVB5mx))
                {
                    ndoj.BCt23EPk9ak(this.l8KIJKur2Up().Expression);
                    if (ndoj.ShowDialog() == DialogResult.OK)
                    {
                        this.l8KIJKur2Up().Expression = ndoj.TAZ23jiYV3Z();
                        this.IYBIzZ89pGh.SelectedItems[0].Text = this.l8KIJKur2Up().Expression;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OXdIJLo89OU(object  , EventArgs  )
        {
            while (this.IYBIzZ89pGh.SelectedItems.Count > 0)
            {
                HighlightCondition tag = this.IYBIzZ89pGh.SelectedItems[0].Tag as HighlightCondition;
                this.ttVIJPEYHWY.Remove(tag);
                this.IYBIzZ89pGh.Items.Remove(this.IYBIzZ89pGh.SelectedItems[0]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pDYIJ3Mtje2(object  , EventArgs  )
        {
            Color color = (  as ColorPopup).Color;
            foreach (ListViewItem item in this.IYBIzZ89pGh.SelectedItems)
            {
                HighlightCondition tag = item.Tag as HighlightCondition;
                tag.TextFill = new SolidFill(color);
                item.ImageIndex = this.VlYIJMje8io(tag);
            }
            this.SWbIJipQDlJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pqvIJjXFJLC(object  , EventArgs  )
        {
            if (!this.ao6IJxIiFPe && (this.l8KIJKur2Up() != null))
            {
                this.uLAIJyxSNyt.Enabled = this.s44IzVe02jo.Checked;
                this.egrIJ7oerQY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qPtIJsA0vMD(object  , EventArgs  )
        {
            if (this.IYBIzZ89pGh.SelectedItems.Count == 1)
            {
                int num = this.IYBIzZ89pGh.SelectedIndices[0];
                if (num > 0)
                {
                    ListViewItem item = this.IYBIzZ89pGh.SelectedItems[0];
                    this.IYBIzZ89pGh.Items.Remove(item);
                    this.IYBIzZ89pGh.Items.Insert(num - 1, item);
                    HighlightCondition tag = item.Tag as HighlightCondition;
                    this.ttVIJPEYHWY.Remove(tag);
                    this.ttVIJPEYHWY.Insert(num - 1, tag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R1kIJOoO5dV(object  , EventArgs  )
        {
            this.UJMIJSS5JXC();
            this.SWbIJipQDlJ();
            this.GIZIJHjTf2H.Stop();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SWbIJipQDlJ()
        {
            this.VQLIJBwckCe.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UJMIJSS5JXC()
        {
            bool flag = !ReferenceEquals(this.l8KIJKur2Up(), null);
            this.CVVIJJp1UX4.Enabled = flag;
            this.nOEIJcODTk5.Enabled = flag;
            this.z3uIJrS3vV9.Enabled = flag;
            this.horIJuDnHLn.Enabled = flag;
            this.AAaIJdpmUEC.Enabled = flag;
            if (flag)
            {
                this.ao6IJxIiFPe = true;
                this.Q7gIzpA5Knc.Checked = this.l8KIJKur2Up().ApplyBorder;
                this.Md4Iz2DywbB.Checked = this.l8KIJKur2Up().ApplyFill;
                this.s44IzVe02jo.Checked = this.l8KIJKur2Up().ApplyTextFill;
                this.XABIzglvlXx.Checked = this.l8KIJKur2Up().ApplyFont;
                this.idWIzoo9h1G.Checked = this.l8KIJKur2Up().Visible;
                this.prkIzYO9WlN.Enabled = this.l8KIJKur2Up().ApplyBorder;
                this.VYGIJ6JBRo3.Enabled = this.l8KIJKur2Up().ApplyFill;
                this.uLAIJyxSNyt.Enabled = this.l8KIJKur2Up().ApplyTextFill;
                this.LQvIzIfknKu.Enabled = this.l8KIJKur2Up().ApplyFont;
                this.ao6IJxIiFPe = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VdhIJ11S83D(object  , PaintEventArgs  )
        {
            if (this.l8KIJKur2Up() != null)
            {
                TextObject obj2 = new TextObject {
                    Text = Res.Get("Misc,Sample")
                };
                obj2.FKu2ZcPXZBS(this.l8KIJKur2Up());
                obj2.Bounds = new RectangleF(2f, 2f, (float) (this.VQLIJBwckCe.Width - 4), (float) (this.VQLIJBwckCe.Height - 4));
                obj2.HorzAlign = HorzAlign.Center;
                obj2.VertAlign = VertAlign.Center;
                using (GraphicCache cache = new GraphicCache())
                {
                    obj2.Draw(new FRPaintEventArgs( .Graphics, 1f, 1f, cache));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vlOIJRbZ8wq(object  , EventArgs  )
        {
            if (!this.ao6IJxIiFPe && (this.l8KIJKur2Up() != null))
            {
                this.prkIzYO9WlN.Enabled = this.Q7gIzpA5Knc.Checked;
                this.egrIJ7oerQY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int VlYIJMje8io(HighlightCondition  )
        {
            Bitmap bitmap = this.JEFIJXSqB8R( );
            this.MqbIJ0n4KIA.Images.Add(bitmap, bitmap.GetPixel(0, 15));
            return (this.MqbIJ0n4KIA.Images.Count - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W5AIJtZphos(object  , EventArgs  )
        {
            if (this.IYBIzZ89pGh.SelectedItems.Count == 1)
            {
                int num = this.IYBIzZ89pGh.SelectedIndices[0];
                if (num < (this.IYBIzZ89pGh.Items.Count - 1))
                {
                    ListViewItem item = this.IYBIzZ89pGh.SelectedItems[0];
                    this.IYBIzZ89pGh.Items.Remove(item);
                    this.IYBIzZ89pGh.Items.Insert(num + 1, item);
                    HighlightCondition tag = item.Tag as HighlightCondition;
                    this.ttVIJPEYHWY.Remove(tag);
                    this.ttVIJPEYHWY.Insert(num + 1, tag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wgsIJFio2W2()
        {
            this.pBQIJQf5clt = new GroupBox();
            this.IYBIzZ89pGh = new ListView();
            this.horIJuDnHLn = new Button();
            this.z3uIJrS3vV9 = new Button();
            this.nOEIJcODTk5 = new Button();
            this.CVVIJJp1UX4 = new Button();
            this.RD8IJzG1smf = new Button();
            this.AAaIJdpmUEC = new GroupBox();
            this.idWIzoo9h1G = new CheckBox();
            this.XABIzglvlXx = new CheckBox();
            this.s44IzVe02jo = new CheckBox();
            this.Q7gIzpA5Knc = new CheckBox();
            this.Md4Iz2DywbB = new CheckBox();
            this.VQLIJBwckCe = new Panel();
            this.LQvIzIfknKu = new Button();
            this.uLAIJyxSNyt = new Button();
            this.prkIzYO9WlN = new Button();
            this.VYGIJ6JBRo3 = new Button();
            this.pBQIJQf5clt.SuspendLayout();
            this.AAaIJdpmUEC.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x134, 0x100);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x184, 0x100);
            this.pBQIJQf5clt.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.pBQIJQf5clt.Controls.Add(this.IYBIzZ89pGh);
            this.pBQIJQf5clt.Controls.Add(this.horIJuDnHLn);
            this.pBQIJQf5clt.Controls.Add(this.z3uIJrS3vV9);
            this.pBQIJQf5clt.Controls.Add(this.nOEIJcODTk5);
            this.pBQIJQf5clt.Controls.Add(this.CVVIJJp1UX4);
            this.pBQIJQf5clt.Controls.Add(this.RD8IJzG1smf);
            this.pBQIJQf5clt.Location = new Point(8, 4);
            this.pBQIJQf5clt.Name = "gbConditions";
            this.pBQIJQf5clt.Size = new Size(0x119, 0xf1);
            this.pBQIJQf5clt.TabIndex = 1;
            this.pBQIJQf5clt.TabStop = false;
            this.pBQIJQf5clt.Text = "Conditions";
            this.IYBIzZ89pGh.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.IYBIzZ89pGh.HideSelection = false;
            this.IYBIzZ89pGh.Location = new Point(12, 20);
            this.IYBIzZ89pGh.Name = "lvConditions";
            this.IYBIzZ89pGh.Size = new Size(0xab, 210);
            this.IYBIzZ89pGh.TabIndex = 6;
            this.IYBIzZ89pGh.UseCompatibleStateImageBehavior = false;
            this.IYBIzZ89pGh.View = View.List;
            this.IYBIzZ89pGh.SelectedIndexChanged += new EventHandler(this.JxcIJvHcSiU);
            this.horIJuDnHLn.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.horIJuDnHLn.Location = new Point(0xc1, 0xcd);
            this.horIJuDnHLn.Name = "btnDown";
            this.horIJuDnHLn.Size = new Size(0x18, 0x17);
            this.horIJuDnHLn.TabIndex = 5;
            this.horIJuDnHLn.UseVisualStyleBackColor = true;
            this.horIJuDnHLn.Click += new EventHandler(this.W5AIJtZphos);
            this.z3uIJrS3vV9.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.z3uIJrS3vV9.Location = new Point(0xc1, 0xb1);
            this.z3uIJrS3vV9.Name = "btnUp";
            this.z3uIJrS3vV9.Size = new Size(0x18, 0x17);
            this.z3uIJrS3vV9.TabIndex = 4;
            this.z3uIJrS3vV9.UseVisualStyleBackColor = true;
            this.z3uIJrS3vV9.Click += new EventHandler(this.qPtIJsA0vMD);
            this.nOEIJcODTk5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.nOEIJcODTk5.Location = new Point(0xc1, 0x4c);
            this.nOEIJcODTk5.Name = "btnEdit";
            this.nOEIJcODTk5.Size = new Size(0x4b, 0x17);
            this.nOEIJcODTk5.TabIndex = 3;
            this.nOEIJcODTk5.Text = "Edit";
            this.nOEIJcODTk5.UseVisualStyleBackColor = true;
            this.nOEIJcODTk5.Click += new EventHandler(this.OCpIJTATHgE);
            this.CVVIJJp1UX4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.CVVIJJp1UX4.Location = new Point(0xc1, 0x30);
            this.CVVIJJp1UX4.Name = "btnDelete";
            this.CVVIJJp1UX4.Size = new Size(0x4b, 0x17);
            this.CVVIJJp1UX4.TabIndex = 2;
            this.CVVIJJp1UX4.Text = "Delete";
            this.CVVIJJp1UX4.UseVisualStyleBackColor = true;
            this.CVVIJJp1UX4.Click += new EventHandler(this.OXdIJLo89OU);
            this.RD8IJzG1smf.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.RD8IJzG1smf.Location = new Point(0xc1, 20);
            this.RD8IJzG1smf.Name = "btnAdd";
            this.RD8IJzG1smf.Size = new Size(0x4b, 0x17);
            this.RD8IJzG1smf.TabIndex = 1;
            this.RD8IJzG1smf.Text = "Add";
            this.RD8IJzG1smf.UseVisualStyleBackColor = true;
            this.RD8IJzG1smf.Click += new EventHandler(this.deQIJNk6GV6);
            this.AAaIJdpmUEC.Anchor = AnchorStyles.Right | AnchorStyles.Bottom | AnchorStyles.Top;
            this.AAaIJdpmUEC.Controls.Add(this.idWIzoo9h1G);
            this.AAaIJdpmUEC.Controls.Add(this.XABIzglvlXx);
            this.AAaIJdpmUEC.Controls.Add(this.s44IzVe02jo);
            this.AAaIJdpmUEC.Controls.Add(this.Q7gIzpA5Knc);
            this.AAaIJdpmUEC.Controls.Add(this.Md4Iz2DywbB);
            this.AAaIJdpmUEC.Controls.Add(this.VQLIJBwckCe);
            this.AAaIJdpmUEC.Controls.Add(this.LQvIzIfknKu);
            this.AAaIJdpmUEC.Controls.Add(this.uLAIJyxSNyt);
            this.AAaIJdpmUEC.Controls.Add(this.prkIzYO9WlN);
            this.AAaIJdpmUEC.Controls.Add(this.VYGIJ6JBRo3);
            this.AAaIJdpmUEC.Location = new Point(0x129, 4);
            this.AAaIJdpmUEC.Name = "gbStyle";
            this.AAaIJdpmUEC.Size = new Size(0xa7, 0xf1);
            this.AAaIJdpmUEC.TabIndex = 2;
            this.AAaIJdpmUEC.TabStop = false;
            this.AAaIJdpmUEC.Text = "Style";
            this.idWIzoo9h1G.AutoSize = true;
            this.idWIzoo9h1G.Location = new Point(12, 0x88);
            this.idWIzoo9h1G.Name = "cbVisible";
            this.idWIzoo9h1G.Size = new Size(0x37, 0x11);
            this.idWIzoo9h1G.TabIndex = 5;
            this.idWIzoo9h1G.Text = "Visible";
            this.idWIzoo9h1G.UseVisualStyleBackColor = true;
            this.idWIzoo9h1G.CheckedChanged += new EventHandler(this.Fq7IJeHYWAk);
            this.XABIzglvlXx.AutoSize = true;
            this.XABIzglvlXx.Location = new Point(12, 0x6c);
            this.XABIzglvlXx.Name = "cbApplyFont";
            this.XABIzglvlXx.Size = new Size(15, 14);
            this.XABIzglvlXx.TabIndex = 4;
            this.XABIzglvlXx.UseVisualStyleBackColor = true;
            this.XABIzglvlXx.CheckedChanged += new EventHandler(this.i2cIJEgFmpA);
            this.s44IzVe02jo.AutoSize = true;
            this.s44IzVe02jo.Location = new Point(12, 80);
            this.s44IzVe02jo.Name = "cbApplyTextFill";
            this.s44IzVe02jo.Size = new Size(15, 14);
            this.s44IzVe02jo.TabIndex = 4;
            this.s44IzVe02jo.UseVisualStyleBackColor = true;
            this.s44IzVe02jo.CheckedChanged += new EventHandler(this.pqvIJjXFJLC);
            this.Q7gIzpA5Knc.AutoSize = true;
            this.Q7gIzpA5Knc.Location = new Point(12, 0x18);
            this.Q7gIzpA5Knc.Name = "cbApplyBorder";
            this.Q7gIzpA5Knc.Size = new Size(15, 14);
            this.Q7gIzpA5Knc.TabIndex = 4;
            this.Q7gIzpA5Knc.UseVisualStyleBackColor = true;
            this.Q7gIzpA5Knc.CheckedChanged += new EventHandler(this.vlOIJRbZ8wq);
            this.Md4Iz2DywbB.AutoSize = true;
            this.Md4Iz2DywbB.Location = new Point(12, 0x34);
            this.Md4Iz2DywbB.Name = "cbApplyFill";
            this.Md4Iz2DywbB.Size = new Size(15, 14);
            this.Md4Iz2DywbB.TabIndex = 4;
            this.Md4Iz2DywbB.UseVisualStyleBackColor = true;
            this.Md4Iz2DywbB.CheckedChanged += new EventHandler(this.J5xIJCXrguk);
            this.VQLIJBwckCe.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.VQLIJBwckCe.Location = new Point(12, 0xa1);
            this.VQLIJBwckCe.Name = "pnSample";
            this.VQLIJBwckCe.Size = new Size(0x90, 0x44);
            this.VQLIJBwckCe.TabIndex = 3;
            this.VQLIJBwckCe.Paint += new PaintEventHandler(this.VdhIJ11S83D);
            this.LQvIzIfknKu.ImageAlign = ContentAlignment.MiddleLeft;
            this.LQvIzIfknKu.Location = new Point(0x24, 0x68);
            this.LQvIzIfknKu.Name = "btnFont";
            this.LQvIzIfknKu.Size = new Size(120, 0x17);
            this.LQvIzIfknKu.TabIndex = 2;
            this.LQvIzIfknKu.TextAlign = ContentAlignment.MiddleLeft;
            this.LQvIzIfknKu.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.LQvIzIfknKu.UseVisualStyleBackColor = true;
            this.LQvIzIfknKu.Click += new EventHandler(this.wwwIJW3Z7o5);
            this.uLAIJyxSNyt.ImageAlign = ContentAlignment.MiddleLeft;
            this.uLAIJyxSNyt.Location = new Point(0x24, 0x4c);
            this.uLAIJyxSNyt.Name = "btnTextColor";
            this.uLAIJyxSNyt.Size = new Size(120, 0x17);
            this.uLAIJyxSNyt.TabIndex = 2;
            this.uLAIJyxSNyt.TextAlign = ContentAlignment.MiddleLeft;
            this.uLAIJyxSNyt.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.uLAIJyxSNyt.UseVisualStyleBackColor = true;
            this.uLAIJyxSNyt.Click += new EventHandler(this.mi5IJGkaRaa);
            this.prkIzYO9WlN.ImageAlign = ContentAlignment.MiddleLeft;
            this.prkIzYO9WlN.Location = new Point(0x24, 20);
            this.prkIzYO9WlN.Name = "btnBorder";
            this.prkIzYO9WlN.Size = new Size(120, 0x17);
            this.prkIzYO9WlN.TabIndex = 0;
            this.prkIzYO9WlN.Text = "Border";
            this.prkIzYO9WlN.TextAlign = ContentAlignment.MiddleLeft;
            this.prkIzYO9WlN.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.prkIzYO9WlN.UseVisualStyleBackColor = true;
            this.prkIzYO9WlN.Click += new EventHandler(this.yDiIJU1IRLi);
            this.VYGIJ6JBRo3.ImageAlign = ContentAlignment.MiddleLeft;
            this.VYGIJ6JBRo3.Location = new Point(0x24, 0x30);
            this.VYGIJ6JBRo3.Name = "btnFill";
            this.VYGIJ6JBRo3.Size = new Size(120, 0x17);
            this.VYGIJ6JBRo3.TabIndex = 0;
            this.VYGIJ6JBRo3.Text = "Fill";
            this.VYGIJ6JBRo3.TextAlign = ContentAlignment.MiddleLeft;
            this.VYGIJ6JBRo3.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.VYGIJ6JBRo3.UseVisualStyleBackColor = true;
            this.VYGIJ6JBRo3.Click += new EventHandler(this.eRuIJ9TqvIL);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1d8, 0x120);
            base.Controls.Add(this.pBQIJQf5clt);
            base.Controls.Add(this.AAaIJdpmUEC);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(480, 0x142);
            base.Name = "HighlightEditorForm";
            base.ShowIcon = false;
            this.Text = "Highlight Conditions";
            base.FormClosed += new FormClosedEventHandler(this.mdqIJb5ewdw);
            base.Controls.SetChildIndex(this.AAaIJdpmUEC, 0);
            base.Controls.SetChildIndex(this.pBQIJQf5clt, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            this.pBQIJQf5clt.ResumeLayout(false);
            this.AAaIJdpmUEC.ResumeLayout(false);
            this.AAaIJdpmUEC.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wwwIJW3Z7o5(object  , EventArgs  )
        {
            if (this.l8KIJKur2Up() != null)
            {
                using (FontDialog dialog = new FontDialog())
                {
                    dialog.Font = this.l8KIJKur2Up().Font;
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.IYBIzZ89pGh.SelectedItems)
                        {
                            HighlightCondition tag = item.Tag as HighlightCondition;
                            tag.Font = dialog.Font;
                            item.ImageIndex = this.VlYIJMje8io(tag);
                        }
                        this.SWbIJipQDlJ();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yDiIJU1IRLi(object  , EventArgs  )
        {
            if (this.l8KIJKur2Up() != null)
            {
                using (DqhDBLftZcAcrBtYfp yfp = new DqhDBLftZcAcrBtYfp())
                {
                    yfp.Border = this.l8KIJKur2Up().Border.Clone();
                    if (yfp.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.IYBIzZ89pGh.SelectedItems)
                        {
                            HighlightCondition tag = item.Tag as HighlightCondition;
                            tag.Border = yfp.Border.Clone();
                            item.ImageIndex = this.VlYIJMje8io(tag);
                        }
                        this.SWbIJipQDlJ();
                    }
                }
            }
        }

        public ConditionCollection Conditions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ttVIJPEYHWY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ttVIJPEYHWY = new ConditionCollection();
                this.ttVIJPEYHWY.Assign(value);
                this.kAQIJ4EvZZM();
            }
        }
    }
}

