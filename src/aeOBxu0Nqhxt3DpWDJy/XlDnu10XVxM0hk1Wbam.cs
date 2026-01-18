namespace aeOBxu0Nqhxt3DpWDJy
{
    using ADRkT6Hxf0HuivVi6iq;
    using FastReport;
    using FastReport.Forms;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class XlDnu10XVxM0hk1Wbam : BaseDialogForm
    {
        private XmlDocument qbC2dx2BpIY;
        private Report DP22dfSYPSV;
        private IContainer a862dQ2RrTR;
        private ComboBox ShG2dddKr8V;
        private ListBox rMA2d6CcC5a;
        private Label k982dB9X1GI;
        private Label IOE2dyvvVhU;
        private GroupBox Adi2duCkMKV;
        private GroupBox IMw2drwcPgX;
        private Label rOq2dcdk9aA;
        private Label RIG2dJ9XV8i;
        private Label zfH2dzBYevq;
        private Label qav26Zi876M;
        private Label ylc262QR7L3;
        private Label tFX26IvLkBZ;
        private Label VEH26gNWo6A;
        private Label EeD26VYT0bl;
        private Button rO626ojgD6f;
        private Label gxf26pJmHvA;
        private Button oty26Yhxf9Y;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XlDnu10XVxM0hk1Wbam()
        {
            this.yR22dqntxDQ();
            this.PtI2dwwPata();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlItem a5F2dP8Sy34() => 
            this.rMA2d6CcC5a.SelectedItem as XmlItem;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CJF2deEkBNe(object  , EventArgs  )
        {
            this.qbC2dx2BpIY.Root[this.qbC2dx2BpIY.Root.Count - 1].Items.RemoveAt(this.rMA2d6CcC5a.SelectedIndex);
            this.ShG2dddKr8V.SelectedIndex = this.ShG2dddKr8V.Items.Count - 1;
            this.wYK2d9SrEbE(this, EventArgs.Empty);
            this.rMA2d6CcC5a.SelectedIndex = this.rMA2d6CcC5a.Items.Count - 1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.a862dQ2RrTR != null))
            {
                this.a862dQ2RrTR.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string hXT2dmEGx6C() => 
            this.a5F2dP8Sy34().GetProp("Name");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string i7N2dKlV4Oo() => 
            (string) this.ShG2dddKr8V.SelectedItem;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jse2d3gQ6Pf(object  , EventArgs  )
        {
            XmlItem selectedItem = this.rMA2d6CcC5a.SelectedItem as XmlItem;
            if (selectedItem != null)
            {
                float num = Converter.StringToFloat(selectedItem.GetProp("Width")) * Units.Inches;
                float num2 = Converter.StringToFloat(selectedItem.GetProp("Height")) * Units.Inches;
                float num3 = Converter.StringToFloat(selectedItem.GetProp("PaperWidth")) * Units.Inches;
                float num4 = Converter.StringToFloat(selectedItem.GetProp("PaperHeight")) * Units.Inches;
                string prop = selectedItem.GetProp("Rows");
                if (string.IsNullOrEmpty(prop))
                {
                    prop = "1";
                }
                string str2 = selectedItem.GetProp("Columns");
                if (string.IsNullOrEmpty(str2))
                {
                    str2 = "1";
                }
                this.RIG2dJ9XV8i.Text = Converter.ToString(num, typeof(UnitsConverter)) + " x " + Converter.ToString(num2, typeof(UnitsConverter));
                this.rOq2dcdk9aA.Text = Converter.ToString(num3, typeof(UnitsConverter)) + " x " + Converter.ToString(num4, typeof(UnitsConverter));
                this.tFX26IvLkBZ.Text = prop;
                this.ylc262QR7L3.Text = str2;
            }
            this.oty26Yhxf9Y.Enabled = !ReferenceEquals(selectedItem, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kVI2dbD41Ao(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.nPr2dhNO0iX();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,LabelWizard");
            this.Text = res.Get("");
            this.gxf26pJmHvA.Text = res.Get("Hint");
            this.Adi2duCkMKV.Text = res.Get("Label");
            this.k982dB9X1GI.Text = res.Get("Manufacturer");
            this.IOE2dyvvVhU.Text = res.Get("Product");
            this.IMw2drwcPgX.Text = res.Get("Parameters");
            this.qav26Zi876M.Text = res.Get("Size");
            this.zfH2dzBYevq.Text = res.Get("PaperSize");
            this.EeD26VYT0bl.Text = res.Get("Rows");
            this.VEH26gNWo6A.Text = res.Get("Columns");
            this.rO626ojgD6f.Text = res.Get("CustomLabel");
            this.oty26Yhxf9Y.Text = res.Get("Delete");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LZp2dDme3L1(Report  )
        {
            this.DP22dfSYPSV =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nPr2dhNO0iX()
        {
            XmlItem selectedItem = this.rMA2d6CcC5a.SelectedItem as XmlItem;
            this.WJI2dFUPpPu(selectedItem, this.DP22dfSYPSV.Pages[0] as ReportPage);
            XmlItem item2 = this.qbC2dx2BpIY.Root[this.qbC2dx2BpIY.Root.Count - 1];
            XmlItem item3 = Config.Root.FindItem("LabelWizard");
            item3.Clear();
            for (int i = 0; i < item2.Count; i++)
            {
                XmlItem item4 = item3.Add();
                item4.Name = "CustomLabel";
                item4.Text = item2[i].Text;
            }
            item3.SetProp("Manufacturer", this.i7N2dKlV4Oo());
            item3.SetProp("Label", this.hXT2dmEGx6C());
            this.DP22dfSYPSV.Designer.SetModified(null, "ChangeReport");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pL92dG9Xvos(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                XmlItem item = this.rMA2d6CcC5a.Items[ .Index] as XmlItem;
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                     .Graphics.DrawString(item.GetProp("Name"),  .Font, brush, (float)  .Bounds.X, (float)  .Bounds.Y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PtI2dwwPata()
        {
            this.qbC2dx2BpIY = new XmlDocument();
            using (Stream stream = ResourceLoader.UnpackStream("labels.dat"))
            {
                this.qbC2dx2BpIY.Load(stream);
            }
            MyRes res = new MyRes("Forms,LabelWizard,Manufacturers");
            MyRes res2 = new MyRes("Forms,LabelWizard,Labels");
            int num = 0;
            while (num < this.qbC2dx2BpIY.Root.Count)
            {
                XmlItem item = this.qbC2dx2BpIY.Root[num];
                item.SetProp("Name", res.Get(item.GetProp("Name")));
                int num2 = 0;
                while (true)
                {
                    if (num2 >= item.Count)
                    {
                        num++;
                        break;
                    }
                    XmlItem item2 = item[num2];
                    string prop = item2.GetProp("Name");
                    if (prop.Contains("["))
                    {
                        int startIndex = prop.IndexOf('[');
                        int num4 = prop.IndexOf(']');
                        prop = prop.Remove(startIndex, (num4 - startIndex) + 1).Insert(startIndex, res2.Get(prop.Substring(startIndex + 1, (num4 - startIndex) - 1)));
                        item2.SetProp("Name", prop);
                    }
                    num2++;
                }
            }
            XmlItem item3 = this.qbC2dx2BpIY.Root.Add();
            item3.SetProp("Name", Res.Get("Forms,LabelWizard,Custom"));
            XmlItem item4 = Config.Root.FindItem("LabelWizard");
            for (int i = 0; i < item4.Count; i++)
            {
                XmlItem item5 = item3.Add();
                item5.Text = item4[i].Text;
            }
            this.rMA2d6CcC5a.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i();
            for (int j = 0; j < this.qbC2dx2BpIY.Root.Count; j++)
            {
                this.ShG2dddKr8V.Items.Add(this.qbC2dx2BpIY.Root[j].GetProp("Name"));
            }
            this.ShG2dddKr8V.DropDownHeight = this.ShG2dddKr8V.ItemHeight * this.ShG2dddKr8V.Items.Count;
            int index = this.ShG2dddKr8V.Items.IndexOf(item4.GetProp("Manufacturer"));
            if (index < 0)
            {
                this.ShG2dddKr8V.SelectedIndex = 0;
            }
            else
            {
                this.ShG2dddKr8V.SelectedIndex = index;
                for (int k = 0; k < this.rMA2d6CcC5a.Items.Count; k++)
                {
                    XmlItem item6 = this.rMA2d6CcC5a.Items[k] as XmlItem;
                    if (item6.GetProp("Name") == item4.GetProp("Label"))
                    {
                        this.rMA2d6CcC5a.SelectedIndex = k;
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QJ82dWxnj2g(object  , EventArgs  )
        {
            using (hiocdMHsPo3BWIH2U8a pobwihua = new hiocdMHsPo3BWIH2U8a())
            {
                XmlItem item = this.qbC2dx2BpIY.Root[this.qbC2dx2BpIY.Root.Count - 1];
                pobwihua.uJVafm7Sus(Res.Get("Forms,LabelWizard,Label") + (item.Count + 1).ToString());
                if (pobwihua.ShowDialog() == DialogResult.OK)
                {
                    item.AddItem(pobwihua.jRfadwnbS9());
                    this.ShG2dddKr8V.SelectedIndex = this.ShG2dddKr8V.Items.Count - 1;
                    this.wYK2d9SrEbE(this, EventArgs.Empty);
                    this.rMA2d6CcC5a.SelectedIndex = this.rMA2d6CcC5a.Items.Count - 1;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WJI2dFUPpPu(XmlItem  , ReportPage  )
        {
            float num = Converter.StringToFloat( .GetProp("PaperWidth"), true) * 25.4f;
            float num2 = Converter.StringToFloat( .GetProp("PaperHeight"), true) * 25.4f;
            float num3 = Converter.StringToFloat( .GetProp("LeftMargin"), true) * 25.4f;
            float num4 = Converter.StringToFloat( .GetProp("TopMargin"), true) * 25.4f;
            float num5 = Converter.StringToFloat( .GetProp("Width"), true) * 25.4f;
            float num6 = Converter.StringToFloat( .GetProp("Height"), true) * 25.4f;
            int num7 = (int) Converter.StringToFloat( .GetProp("Rows"), true);
            num7 ??= 1;
            int num8 = (int) Converter.StringToFloat( .GetProp("Columns"), true);
            num8 ??= 1;
            float num9 = Converter.StringToFloat( .GetProp("RowGap"), true) * 25.4f;
            float num10 = Converter.StringToFloat( .GetProp("ColumnGap"), true) * 25.4f;
             .Clear();
             .Landscape =  .GetProp("Landscape") == "true";
             .PaperWidth = num;
             .PaperHeight = num2;
             .LeftMargin = num3;
             .RightMargin = 0f;
             .TopMargin = num4;
             .BottomMargin = 0f;
             .Columns.Count = num8;
             .Columns.Width = num5;
             .Columns.Positions.Clear();
            for (int i = 0; i < num8; i++)
            {
                 .Columns.Positions.Add(i * (num5 + num10));
            }
            DataBand band = new DataBand();
             .Bands.Add(band);
            band.CreateUniqueName();
            band.Width = num5 * Units.Millimeters;
            band.Height = num6 * Units.Millimeters;
            if (num9 > 0f)
            {
                band.Child = new ChildBand();
                band.Child.CreateUniqueName();
                band.Child.Height = num9 * Units.Millimeters;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wYK2d9SrEbE(object  , EventArgs  )
        {
            XmlItem item = null;
            string selectedItem = (string) this.ShG2dddKr8V.SelectedItem;
            int num = 0;
            while (true)
            {
                if (num < this.qbC2dx2BpIY.Root.Count)
                {
                    if (this.qbC2dx2BpIY.Root[num].GetProp("Name") != selectedItem)
                    {
                        num++;
                        continue;
                    }
                    item = this.qbC2dx2BpIY.Root[num];
                }
                this.rMA2d6CcC5a.Items.Clear();
                if (item != null)
                {
                    for (int i = 0; i < item.Count; i++)
                    {
                        this.rMA2d6CcC5a.Items.Add(item[i]);
                    }
                }
                if (this.rMA2d6CcC5a.Items.Count > 0)
                {
                    this.rMA2d6CcC5a.SelectedIndex = 0;
                }
                else
                {
                    this.Jse2d3gQ6Pf(null, EventArgs.Empty);
                }
                base.btnOk.Enabled = this.rMA2d6CcC5a.Items.Count > 0;
                this.oty26Yhxf9Y.Visible = this.ShG2dddKr8V.SelectedIndex == (this.ShG2dddKr8V.Items.Count - 1);
                return;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yR22dqntxDQ()
        {
            this.ShG2dddKr8V = new ComboBox();
            this.rMA2d6CcC5a = new ListBox();
            this.k982dB9X1GI = new Label();
            this.IOE2dyvvVhU = new Label();
            this.Adi2duCkMKV = new GroupBox();
            this.oty26Yhxf9Y = new Button();
            this.IMw2drwcPgX = new GroupBox();
            this.ylc262QR7L3 = new Label();
            this.rOq2dcdk9aA = new Label();
            this.tFX26IvLkBZ = new Label();
            this.VEH26gNWo6A = new Label();
            this.RIG2dJ9XV8i = new Label();
            this.EeD26VYT0bl = new Label();
            this.zfH2dzBYevq = new Label();
            this.qav26Zi876M = new Label();
            this.rO626ojgD6f = new Button();
            this.gxf26pJmHvA = new Label();
            this.Adi2duCkMKV.SuspendLayout();
            this.IMw2drwcPgX.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(200, 0x13c);
            base.btnCancel.Location = new Point(280, 0x13c);
            this.ShG2dddKr8V.DropDownHeight = 200;
            this.ShG2dddKr8V.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ShG2dddKr8V.FormattingEnabled = true;
            this.ShG2dddKr8V.IntegralHeight = false;
            this.ShG2dddKr8V.Location = new Point(100, 20);
            this.ShG2dddKr8V.Name = "cbxLabels";
            this.ShG2dddKr8V.Size = new Size(0xec, 0x15);
            this.ShG2dddKr8V.TabIndex = 1;
            this.ShG2dddKr8V.SelectedIndexChanged += new EventHandler(this.wYK2d9SrEbE);
            this.rMA2d6CcC5a.DrawMode = DrawMode.OwnerDrawFixed;
            this.rMA2d6CcC5a.FormattingEnabled = true;
            this.rMA2d6CcC5a.Location = new Point(100, 0x30);
            this.rMA2d6CcC5a.Name = "lbxLabels";
            this.rMA2d6CcC5a.Size = new Size(0xec, 0x79);
            this.rMA2d6CcC5a.TabIndex = 2;
            this.rMA2d6CcC5a.DrawItem += new DrawItemEventHandler(this.pL92dG9Xvos);
            this.rMA2d6CcC5a.SelectedIndexChanged += new EventHandler(this.Jse2d3gQ6Pf);
            this.k982dB9X1GI.AutoSize = true;
            this.k982dB9X1GI.Location = new Point(8, 0x18);
            this.k982dB9X1GI.Name = "lblManufacturer";
            this.k982dB9X1GI.Size = new Size(0x4c, 13);
            this.k982dB9X1GI.TabIndex = 3;
            this.k982dB9X1GI.Text = "Manufacturer:";
            this.IOE2dyvvVhU.AutoSize = true;
            this.IOE2dyvvVhU.Location = new Point(8, 0x30);
            this.IOE2dyvvVhU.Name = "lblProduct";
            this.IOE2dyvvVhU.Size = new Size(0x30, 13);
            this.IOE2dyvvVhU.TabIndex = 3;
            this.IOE2dyvvVhU.Text = "Product:";
            this.Adi2duCkMKV.Controls.Add(this.oty26Yhxf9Y);
            this.Adi2duCkMKV.Controls.Add(this.rMA2d6CcC5a);
            this.Adi2duCkMKV.Controls.Add(this.ShG2dddKr8V);
            this.Adi2duCkMKV.Controls.Add(this.k982dB9X1GI);
            this.Adi2duCkMKV.Controls.Add(this.IOE2dyvvVhU);
            this.Adi2duCkMKV.Location = new Point(8, 0x2c);
            this.Adi2duCkMKV.Name = "gbLabel";
            this.Adi2duCkMKV.Size = new Size(0x15c, 0xb8);
            this.Adi2duCkMKV.TabIndex = 4;
            this.Adi2duCkMKV.TabStop = false;
            this.Adi2duCkMKV.Text = "Label";
            this.oty26Yhxf9Y.Location = new Point(12, 0x94);
            this.oty26Yhxf9Y.Name = "btnDelete";
            this.oty26Yhxf9Y.Size = new Size(0x4b, 0x17);
            this.oty26Yhxf9Y.TabIndex = 5;
            this.oty26Yhxf9Y.Text = "Delete";
            this.oty26Yhxf9Y.UseVisualStyleBackColor = true;
            this.oty26Yhxf9Y.Click += new EventHandler(this.CJF2deEkBNe);
            this.IMw2drwcPgX.Controls.Add(this.ylc262QR7L3);
            this.IMw2drwcPgX.Controls.Add(this.rOq2dcdk9aA);
            this.IMw2drwcPgX.Controls.Add(this.tFX26IvLkBZ);
            this.IMw2drwcPgX.Controls.Add(this.VEH26gNWo6A);
            this.IMw2drwcPgX.Controls.Add(this.RIG2dJ9XV8i);
            this.IMw2drwcPgX.Controls.Add(this.EeD26VYT0bl);
            this.IMw2drwcPgX.Controls.Add(this.zfH2dzBYevq);
            this.IMw2drwcPgX.Controls.Add(this.qav26Zi876M);
            this.IMw2drwcPgX.Location = new Point(8, 0xe8);
            this.IMw2drwcPgX.Name = "gbParameters";
            this.IMw2drwcPgX.Size = new Size(0x15c, 0x48);
            this.IMw2drwcPgX.TabIndex = 5;
            this.IMw2drwcPgX.TabStop = false;
            this.IMw2drwcPgX.Text = "Parameters";
            this.ylc262QR7L3.AutoSize = true;
            this.ylc262QR7L3.Location = new Point(300, 0x2c);
            this.ylc262QR7L3.Name = "lblColumns1";
            this.ylc262QR7L3.Size = new Size(0x23, 13);
            this.ylc262QR7L3.TabIndex = 3;
            this.ylc262QR7L3.Text = "label4";
            this.rOq2dcdk9aA.AutoSize = true;
            this.rOq2dcdk9aA.Location = new Point(0x60, 0x2c);
            this.rOq2dcdk9aA.Name = "lblPaperSize1";
            this.rOq2dcdk9aA.Size = new Size(0x23, 13);
            this.rOq2dcdk9aA.TabIndex = 3;
            this.rOq2dcdk9aA.Text = "label4";
            this.tFX26IvLkBZ.AutoSize = true;
            this.tFX26IvLkBZ.Location = new Point(300, 20);
            this.tFX26IvLkBZ.Name = "lblRows1";
            this.tFX26IvLkBZ.Size = new Size(0x23, 13);
            this.tFX26IvLkBZ.TabIndex = 2;
            this.tFX26IvLkBZ.Text = "label3";
            this.VEH26gNWo6A.AutoSize = true;
            this.VEH26gNWo6A.Location = new Point(220, 0x2c);
            this.VEH26gNWo6A.Name = "lblColumns";
            this.VEH26gNWo6A.Size = new Size(0x33, 13);
            this.VEH26gNWo6A.TabIndex = 1;
            this.VEH26gNWo6A.Text = "Columns:";
            this.RIG2dJ9XV8i.AutoSize = true;
            this.RIG2dJ9XV8i.Location = new Point(0x60, 20);
            this.RIG2dJ9XV8i.Name = "lblSize1";
            this.RIG2dJ9XV8i.Size = new Size(0x23, 13);
            this.RIG2dJ9XV8i.TabIndex = 2;
            this.RIG2dJ9XV8i.Text = "label3";
            this.EeD26VYT0bl.AutoSize = true;
            this.EeD26VYT0bl.Location = new Point(220, 20);
            this.EeD26VYT0bl.Name = "lblRows";
            this.EeD26VYT0bl.Size = new Size(0x25, 13);
            this.EeD26VYT0bl.TabIndex = 0;
            this.EeD26VYT0bl.Text = "Rows:";
            this.zfH2dzBYevq.AutoSize = true;
            this.zfH2dzBYevq.Location = new Point(8, 0x2c);
            this.zfH2dzBYevq.Name = "lblPaperSize";
            this.zfH2dzBYevq.Size = new Size(60, 13);
            this.zfH2dzBYevq.TabIndex = 1;
            this.zfH2dzBYevq.Text = "Paper size:";
            this.qav26Zi876M.AutoSize = true;
            this.qav26Zi876M.Location = new Point(8, 20);
            this.qav26Zi876M.Name = "lblSize";
            this.qav26Zi876M.Size = new Size(30, 13);
            this.qav26Zi876M.TabIndex = 0;
            this.qav26Zi876M.Text = "Size:";
            this.rO626ojgD6f.AutoSize = true;
            this.rO626ojgD6f.Location = new Point(8, 0x13c);
            this.rO626ojgD6f.Name = "btnCustom";
            this.rO626ojgD6f.Size = new Size(90, 0x17);
            this.rO626ojgD6f.TabIndex = 6;
            this.rO626ojgD6f.Text = "Custom label...";
            this.rO626ojgD6f.UseVisualStyleBackColor = true;
            this.rO626ojgD6f.Click += new EventHandler(this.QJ82dWxnj2g);
            this.gxf26pJmHvA.Location = new Point(8, 8);
            this.gxf26pJmHvA.Name = "lblHint";
            this.gxf26pJmHvA.Size = new Size(0x15c, 0x20);
            this.gxf26pJmHvA.TabIndex = 7;
            this.gxf26pJmHvA.Text = "Select one of the predefined labels, or press \"Custom label...\" button to define own label size.";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x16b, 0x15c);
            base.Controls.Add(this.gxf26pJmHvA);
            base.Controls.Add(this.rO626ojgD6f);
            base.Controls.Add(this.IMw2drwcPgX);
            base.Controls.Add(this.Adi2duCkMKV);
            base.Name = "LabelWizardForm";
            this.Text = "Label Wizard";
            base.FormClosed += new FormClosedEventHandler(this.kVI2dbD41Ao);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.Adi2duCkMKV, 0);
            base.Controls.SetChildIndex(this.IMw2drwcPgX, 0);
            base.Controls.SetChildIndex(this.rO626ojgD6f, 0);
            base.Controls.SetChildIndex(this.gxf26pJmHvA, 0);
            this.Adi2duCkMKV.ResumeLayout(false);
            this.Adi2duCkMKV.PerformLayout();
            this.IMw2drwcPgX.ResumeLayout(false);
            this.IMw2drwcPgX.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

