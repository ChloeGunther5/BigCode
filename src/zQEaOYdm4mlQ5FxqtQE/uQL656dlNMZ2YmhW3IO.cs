namespace zQEaOYdm4mlQ5FxqtQE
{
    using FastReport.Utils;
    using seYGkXdVlWSj5FSbTry;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class uQL656dlNMZ2YmhW3IO : Form
    {
        private System.Drawing.Image PNpDrDKs1h;
        private System.Drawing.Image E2MDcbnK1Y;
        private System.Drawing.Image mXHDJhUnVv;
        private ToolStripLabel r7vDzSTOoR;
        private aDXsI9d5xUBhwRiu2SZ RAGqZsILTR;
        private aDXsI9d5xUBhwRiu2SZ KpHq29VDdl;
        private IContainer YwJqIUUJnK;
        private Button WTDqgGbWdl;
        private Button wdpqVolD5g;
        private Panel Q8hqoWrt5h;
        private Panel G1jqpgOcv3;
        private GroupBox gKYqYdbkGk;
        private GroupBox HhbqAvQTBE;
        private GroupBox Tatql4cZtS;
        private NumericUpDown d9FqkZODOK;
        private CheckBox Dtfq8R1YjH;
        private Label IUiq5BqVo8;
        private Label SDbqnFVDvM;
        private NumericUpDown E1xqX4WxMN;
        private Label sT3qMhTVJs;
        private RadioButton IvSqi0w8FV;
        private RadioButton i8JqShZmq1;
        private Panel nVbq7abfct;
        private PictureBox mclq4gylaC;
        private NumericUpDown jYcq1PKaqh;
        private Label E2sqOEWjI5;
        private RadioButton uMpqv5kupA;
        private RadioButton ywwqNNOOFy;
        private StatusStrip H8TqLG9N5d;
        private Button kSmqTdijcH;
        private Label dkMqsZ9ZuX;
        private Label ilDqtqLyJq;
        private Label s20qR50oy9;
        private Label wlBqCEK8Uf;
        private NumericUpDown T76qjyywcZ;
        private NumericUpDown xaiqEZc4vB;
        private NumericUpDown HaDqUBJAUi;
        private RadioButton GkQq98s9v2;
        private RadioButton a3eqGEGYw0;
        private RadioButton Yydq3aT6ab;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uQL656dlNMZ2YmhW3IO(System.Drawing.Image  )
        {
            EventHandler handler = null;
            this.k9kDduDRNA();
            this.z4uDRGTbYE();
            this.PNpDrDKs1h =  ;
            this.mclq4gylaC.Image =  ;
            this.RjUDCGpUeV();
            this.uasDjv2oqg();
            if (( .Width < this.nVbq7abfct.Width) && ( .Height < this.nVbq7abfct.Height))
            {
                this.KpHq29VDdl.PerformClick();
            }
            else
            {
                this.RAGqZsILTR.PerformClick();
            }
            this.i8JqShZmq1.CheckedChanged += new EventHandler(this.N4QDGeZo11);
            this.d9FqkZODOK.ValueChanged += new EventHandler(this.C74DefgLFb);
            this.E1xqX4WxMN.ValueChanged += new EventHandler(this.C74DefgLFb);
            this.ywwqNNOOFy.CheckedChanged += new EventHandler(this.mooDDa7tbR);
            this.jYcq1PKaqh.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.HaDqUBJAUi.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.xaiqEZc4vB.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.T76qjyywcZ.ValueChanged += new EventHandler(this.JFRDqaA9im);
            if (handler == null)
            {
                handler = new EventHandler(this.RW8D6wxEAi);
            }
            this.SizeChanged += handler;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aoUDfhsr8V(object  , EventArgs  )
        {
            this.uasDjv2oqg();
            this.hD3D0iagJJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BDeDUMxK0I()
        {
            this.ywwqNNOOFy.Checked = true;
            this.jYcq1PKaqh.Minimum = 0M;
            this.jYcq1PKaqh.Maximum = 99M;
            this.jYcq1PKaqh.Value = 0M;
            this.HaDqUBJAUi.Minimum = 0M;
            this.HaDqUBJAUi.Maximum = 99M;
            this.HaDqUBJAUi.Value = 0M;
            this.xaiqEZc4vB.Minimum = 0M;
            this.xaiqEZc4vB.Maximum = 99M;
            this.xaiqEZc4vB.Value = 0M;
            this.T76qjyywcZ.Minimum = 0M;
            this.T76qjyywcZ.Maximum = 99M;
            this.T76qjyywcZ.Value = 0M;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C74DefgLFb(object  , EventArgs  )
        {
            if (this.Dtfq8R1YjH.Checked)
            {
                float num = ((float) this.TKQD3LLV3L()) / ((float) this.PNpDrDKs1h.Width);
                float num2 = ((float) this.dBCDWGtsFj()) / ((float) this.PNpDrDKs1h.Height);
                if (  == this.d9FqkZODOK)
                {
                    this.E1xqX4WxMN.Value = !this.i8JqShZmq1.Checked ? ((int) Math.Round((double) (num * this.PNpDrDKs1h.Height))) : ((int) Math.Round((double) (num * 100f)));
                }
                else if (  == this.E1xqX4WxMN)
                {
                    this.d9FqkZODOK.Value = !this.i8JqShZmq1.Checked ? ((int) Math.Round((double) (num2 * this.PNpDrDKs1h.Width))) : ((int) Math.Round((double) (num2 * 100f)));
                }
            }
            this.hD3D0iagJJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d9SD9rmqRj()
        {
            this.Yydq3aT6ab.Checked = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int dBCDWGtsFj() => 
            !this.i8JqShZmq1.Checked ? ((int) this.E1xqX4WxMN.Value) : ((int) Math.Round((double) ((((float) this.E1xqX4WxMN.Value) / 100f) * this.PNpDrDKs1h.Height)));

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.YwJqIUUJnK != null))
            {
                this.YwJqIUUJnK.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void frqDPpR5sx()
        {
            this.mclq4gylaC.Left = Math.Max(0, (this.mclq4gylaC.Parent.Width - this.mclq4gylaC.Width) / 2);
            this.mclq4gylaC.Top = Math.Max(0, (this.mclq4gylaC.Parent.Height - this.mclq4gylaC.Height) / 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe Bitmap gbGDmQ7Lni(Bitmap  )
        {
            int width =  .Width;
            int height =  .Height;
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format1bppIndexed);
            BitmapData bitmapdata = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format1bppIndexed);
            int y = 0;
            while (y < height)
            {
                byte[] source = new byte[(width + 7) / 8];
                int x = 0;
                while (true)
                {
                    if (x >= width)
                    {
                        Marshal.Copy(source, 0, (IntPtr) (((int) bitmapdata.Scan0) + (bitmapdata.Stride * y)), source.Length);
                        y++;
                        break;
                    }
                    Color pixel =  .GetPixel(x, y);
                    if (pixel.GetBrightness() >= 0.5)
                    {
                        byte* numPtr1 = &(source[x / 8]);
                        numPtr1[0] = (byte) (numPtr1[0] | ((byte) (0x80 >> ((x % 8) & 0x1f))));
                    }
                    x++;
                }
            }
            bitmap.UnlockBits(bitmapdata);
            return bitmap;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hD3D0iagJJ()
        {
            this.mclq4gylaC.Image = this.TiXDxbgcwM(this.TKQD3LLV3L(), this.dBCDWGtsFj());
            this.PVnDHru9F3(this.Image.Width, this.Image.Height);
            this.frqDPpR5sx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JFRDqaA9im(object  , EventArgs  )
        {
            if (this.ywwqNNOOFy.Checked)
            {
                this.jYcq1PKaqh.Maximum = 99M - this.T76qjyywcZ.Value;
                this.T76qjyywcZ.Maximum = 99M - this.jYcq1PKaqh.Value;
                this.HaDqUBJAUi.Maximum = 99M - this.xaiqEZc4vB.Value;
                this.xaiqEZc4vB.Maximum = 99M - this.HaDqUBJAUi.Value;
            }
            else
            {
                this.jYcq1PKaqh.Maximum = (this.dBCDWGtsFj() - this.T76qjyywcZ.Value) - 1;
                this.T76qjyywcZ.Maximum = (this.dBCDWGtsFj() - this.jYcq1PKaqh.Value) - 1;
                this.HaDqUBJAUi.Maximum = (this.TKQD3LLV3L() - this.xaiqEZc4vB.Value) - 1;
                this.xaiqEZc4vB.Maximum = (this.TKQD3LLV3L() - this.HaDqUBJAUi.Value) - 1;
            }
            this.hD3D0iagJJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining), CompilerGenerated]
        private void JjiDy2DOPx(object  , EventArgs  )
        {
            this.mclq4gylaC.SizeMode = PictureBoxSizeMode.AutoSize;
            this.mclq4gylaC.Dock = DockStyle.None;
            this.frqDPpR5sx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private System.Drawing.Image JnuDa2aRmy(System.Drawing.Image  )
        {
            Bitmap bitmap = ((Bitmap)  ).Clone(new Rectangle(0, 0,  .Width,  .Height),  .PixelFormat);
            int x = 0;
            while (x < bitmap.Width)
            {
                int y = 0;
                while (true)
                {
                    if (y >= bitmap.Height)
                    {
                        x++;
                        break;
                    }
                    Color pixel = bitmap.GetPixel(x, y);
                    pixel = (pixel.GetBrightness() < 0.5) ? Color.FromArgb(pixel.A, 0, 0, 0) : Color.FromArgb(pixel.A, 0xff, 0xff, 0xff);
                    bitmap.SetPixel(x, y, pixel);
                    y++;
                }
            }
            return bitmap;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k9kDduDRNA()
        {
            this.WTDqgGbWdl = new Button();
            this.wdpqVolD5g = new Button();
            this.Q8hqoWrt5h = new Panel();
            this.kSmqTdijcH = new Button();
            this.G1jqpgOcv3 = new Panel();
            this.gKYqYdbkGk = new GroupBox();
            this.GkQq98s9v2 = new RadioButton();
            this.a3eqGEGYw0 = new RadioButton();
            this.Yydq3aT6ab = new RadioButton();
            this.HhbqAvQTBE = new GroupBox();
            this.T76qjyywcZ = new NumericUpDown();
            this.xaiqEZc4vB = new NumericUpDown();
            this.HaDqUBJAUi = new NumericUpDown();
            this.dkMqsZ9ZuX = new Label();
            this.ilDqtqLyJq = new Label();
            this.s20qR50oy9 = new Label();
            this.wlBqCEK8Uf = new Label();
            this.jYcq1PKaqh = new NumericUpDown();
            this.E2sqOEWjI5 = new Label();
            this.uMpqv5kupA = new RadioButton();
            this.ywwqNNOOFy = new RadioButton();
            this.Tatql4cZtS = new GroupBox();
            this.d9FqkZODOK = new NumericUpDown();
            this.Dtfq8R1YjH = new CheckBox();
            this.IUiq5BqVo8 = new Label();
            this.SDbqnFVDvM = new Label();
            this.E1xqX4WxMN = new NumericUpDown();
            this.sT3qMhTVJs = new Label();
            this.IvSqi0w8FV = new RadioButton();
            this.i8JqShZmq1 = new RadioButton();
            this.nVbq7abfct = new Panel();
            this.mclq4gylaC = new PictureBox();
            this.H8TqLG9N5d = new StatusStrip();
            this.Q8hqoWrt5h.SuspendLayout();
            this.G1jqpgOcv3.SuspendLayout();
            this.gKYqYdbkGk.SuspendLayout();
            this.HhbqAvQTBE.SuspendLayout();
            this.T76qjyywcZ.BeginInit();
            this.xaiqEZc4vB.BeginInit();
            this.HaDqUBJAUi.BeginInit();
            this.jYcq1PKaqh.BeginInit();
            this.Tatql4cZtS.SuspendLayout();
            this.d9FqkZODOK.BeginInit();
            this.E1xqX4WxMN.BeginInit();
            this.nVbq7abfct.SuspendLayout();
            ((ISupportInitialize) this.mclq4gylaC).BeginInit();
            base.SuspendLayout();
            this.WTDqgGbWdl.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.WTDqgGbWdl.DialogResult = DialogResult.OK;
            this.WTDqgGbWdl.Location = new Point(470, 13);
            this.WTDqgGbWdl.Name = "btnOK";
            this.WTDqgGbWdl.Size = new Size(0x4b, 0x17);
            this.WTDqgGbWdl.TabIndex = 9;
            this.WTDqgGbWdl.Text = "OK";
            this.WTDqgGbWdl.UseVisualStyleBackColor = true;
            this.wdpqVolD5g.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.wdpqVolD5g.DialogResult = DialogResult.Cancel;
            this.wdpqVolD5g.Location = new Point(0x293, 13);
            this.wdpqVolD5g.Name = "btnCancel";
            this.wdpqVolD5g.Size = new Size(0x4b, 0x17);
            this.wdpqVolD5g.TabIndex = 10;
            this.wdpqVolD5g.Text = "Cancel";
            this.wdpqVolD5g.UseVisualStyleBackColor = true;
            this.Q8hqoWrt5h.BackColor = SystemColors.ButtonHighlight;
            this.Q8hqoWrt5h.Controls.Add(this.kSmqTdijcH);
            this.Q8hqoWrt5h.Controls.Add(this.WTDqgGbWdl);
            this.Q8hqoWrt5h.Controls.Add(this.wdpqVolD5g);
            this.Q8hqoWrt5h.Dock = DockStyle.Bottom;
            this.Q8hqoWrt5h.Location = new Point(0, 0x1f3);
            this.Q8hqoWrt5h.Name = "panelBottom";
            this.Q8hqoWrt5h.Size = new Size(0x2ea, 0x30);
            this.Q8hqoWrt5h.TabIndex = 11;
            this.kSmqTdijcH.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.kSmqTdijcH.Location = new Point(0x227, 13);
            this.kSmqTdijcH.Name = "btnReset";
            this.kSmqTdijcH.Size = new Size(0x66, 0x17);
            this.kSmqTdijcH.TabIndex = 11;
            this.kSmqTdijcH.Text = "Reset";
            this.kSmqTdijcH.UseVisualStyleBackColor = true;
            this.kSmqTdijcH.Click += new EventHandler(this.aoUDfhsr8V);
            this.G1jqpgOcv3.AutoScroll = true;
            this.G1jqpgOcv3.BackColor = SystemColors.ButtonHighlight;
            this.G1jqpgOcv3.Controls.Add(this.gKYqYdbkGk);
            this.G1jqpgOcv3.Controls.Add(this.HhbqAvQTBE);
            this.G1jqpgOcv3.Controls.Add(this.Tatql4cZtS);
            this.G1jqpgOcv3.Dock = DockStyle.Top;
            this.G1jqpgOcv3.Location = new Point(0, 0);
            this.G1jqpgOcv3.Name = "panelTop";
            this.G1jqpgOcv3.Size = new Size(0x2ea, 0xaf);
            this.G1jqpgOcv3.TabIndex = 12;
            this.gKYqYdbkGk.Controls.Add(this.GkQq98s9v2);
            this.gKYqYdbkGk.Controls.Add(this.a3eqGEGYw0);
            this.gKYqYdbkGk.Controls.Add(this.Yydq3aT6ab);
            this.gKYqYdbkGk.Location = new Point(0x22a, 12);
            this.gKYqYdbkGk.Name = "gbColor";
            this.gKYqYdbkGk.Padding = new Padding(10);
            this.gKYqYdbkGk.Size = new Size(180, 0x92);
            this.gKYqYdbkGk.TabIndex = 0x13;
            this.gKYqYdbkGk.TabStop = false;
            this.gKYqYdbkGk.Text = "Color";
            this.GkQq98s9v2.AutoSize = true;
            this.GkQq98s9v2.Location = new Point(13, 0x2e);
            this.GkQq98s9v2.Name = "rbGrayscale";
            this.GkQq98s9v2.Size = new Size(0x48, 0x11);
            this.GkQq98s9v2.TabIndex = 2;
            this.GkQq98s9v2.Text = "Grayscale";
            this.GkQq98s9v2.UseVisualStyleBackColor = true;
            this.GkQq98s9v2.CheckedChanged += new EventHandler(this.TZhDQN0Bxs);
            this.a3eqGEGYw0.AutoSize = true;
            this.a3eqGEGYw0.Location = new Point(13, 0x45);
            this.a3eqGEGYw0.Name = "rbMonochrome";
            this.a3eqGEGYw0.Size = new Size(0x57, 0x11);
            this.a3eqGEGYw0.TabIndex = 1;
            this.a3eqGEGYw0.Text = "Monochrome";
            this.a3eqGEGYw0.UseVisualStyleBackColor = true;
            this.a3eqGEGYw0.CheckedChanged += new EventHandler(this.TZhDQN0Bxs);
            this.Yydq3aT6ab.AutoSize = true;
            this.Yydq3aT6ab.Checked = true;
            this.Yydq3aT6ab.Location = new Point(13, 0x17);
            this.Yydq3aT6ab.Name = "rbNone";
            this.Yydq3aT6ab.Size = new Size(0x33, 0x11);
            this.Yydq3aT6ab.TabIndex = 0;
            this.Yydq3aT6ab.TabStop = true;
            this.Yydq3aT6ab.Text = "None";
            this.Yydq3aT6ab.UseVisualStyleBackColor = true;
            this.Yydq3aT6ab.CheckedChanged += new EventHandler(this.TZhDQN0Bxs);
            this.HhbqAvQTBE.Controls.Add(this.T76qjyywcZ);
            this.HhbqAvQTBE.Controls.Add(this.xaiqEZc4vB);
            this.HhbqAvQTBE.Controls.Add(this.HaDqUBJAUi);
            this.HhbqAvQTBE.Controls.Add(this.dkMqsZ9ZuX);
            this.HhbqAvQTBE.Controls.Add(this.ilDqtqLyJq);
            this.HhbqAvQTBE.Controls.Add(this.s20qR50oy9);
            this.HhbqAvQTBE.Controls.Add(this.wlBqCEK8Uf);
            this.HhbqAvQTBE.Controls.Add(this.jYcq1PKaqh);
            this.HhbqAvQTBE.Controls.Add(this.E2sqOEWjI5);
            this.HhbqAvQTBE.Controls.Add(this.uMpqv5kupA);
            this.HhbqAvQTBE.Controls.Add(this.ywwqNNOOFy);
            this.HhbqAvQTBE.Location = new Point(0x11b, 12);
            this.HhbqAvQTBE.Name = "gbCrop";
            this.HhbqAvQTBE.Padding = new Padding(10);
            this.HhbqAvQTBE.Size = new Size(0x109, 0x92);
            this.HhbqAvQTBE.TabIndex = 0x12;
            this.HhbqAvQTBE.TabStop = false;
            this.HhbqAvQTBE.Text = "Crop";
            this.T76qjyywcZ.Location = new Point(100, 0x73);
            this.T76qjyywcZ.Name = "nudBottom";
            this.T76qjyywcZ.Size = new Size(0x3e, 20);
            this.T76qjyywcZ.TabIndex = 0x29;
            this.xaiqEZc4vB.Location = new Point(0xa3, 0x53);
            this.xaiqEZc4vB.Name = "nudRight";
            this.xaiqEZc4vB.Size = new Size(0x3e, 20);
            this.xaiqEZc4vB.TabIndex = 40;
            this.HaDqUBJAUi.Location = new Point(0x24, 0x53);
            this.HaDqUBJAUi.Name = "nudLeft";
            this.HaDqUBJAUi.Size = new Size(0x3e, 20);
            this.HaDqUBJAUi.TabIndex = 0x27;
            this.dkMqsZ9ZuX.AutoSize = true;
            this.dkMqsZ9ZuX.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.dkMqsZ9ZuX.Location = new Point(0x7c, 0x5f);
            this.dkMqsZ9ZuX.Name = "label4";
            this.dkMqsZ9ZuX.Size = new Size(15, 0x10);
            this.dkMqsZ9ZuX.TabIndex = 0x26;
            this.dkMqsZ9ZuX.Text = "↑";
            this.ilDqtqLyJq.AutoSize = true;
            this.ilDqtqLyJq.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.ilDqtqLyJq.Location = new Point(0x88, 0x55);
            this.ilDqtqLyJq.Name = "label3";
            this.ilDqtqLyJq.Size = new Size(0x15, 0x10);
            this.ilDqtqLyJq.TabIndex = 0x25;
            this.ilDqtqLyJq.Text = "←";
            this.s20qR50oy9.AutoSize = true;
            this.s20qR50oy9.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.s20qR50oy9.Location = new Point(0x68, 0x55);
            this.s20qR50oy9.Name = "label2";
            this.s20qR50oy9.Size = new Size(0x15, 0x10);
            this.s20qR50oy9.TabIndex = 0x24;
            this.s20qR50oy9.Text = "→";
            this.wlBqCEK8Uf.AutoSize = true;
            this.wlBqCEK8Uf.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.wlBqCEK8Uf.Location = new Point(0x7c, 0x4c);
            this.wlBqCEK8Uf.Name = "label1";
            this.wlBqCEK8Uf.Size = new Size(15, 0x10);
            this.wlBqCEK8Uf.TabIndex = 0x23;
            this.wlBqCEK8Uf.Text = "↓";
            this.jYcq1PKaqh.Location = new Point(100, 0x35);
            this.jYcq1PKaqh.Name = "nudTop";
            this.jYcq1PKaqh.Size = new Size(0x3e, 20);
            this.jYcq1PKaqh.TabIndex = 0x17;
            this.E2sqOEWjI5.AutoSize = true;
            this.E2sqOEWjI5.Location = new Point(13, 0x19);
            this.E2sqOEWjI5.Name = "lblChange2";
            this.E2sqOEWjI5.Size = new Size(0x2f, 13);
            this.E2sqOEWjI5.TabIndex = 0x13;
            this.E2sqOEWjI5.Text = "Change:";
            this.uMpqv5kupA.AutoSize = true;
            this.uMpqv5kupA.Location = new Point(0xb9, 0x17);
            this.uMpqv5kupA.Name = "rbPixelsCrop";
            this.uMpqv5kupA.Size = new Size(0x33, 0x11);
            this.uMpqv5kupA.TabIndex = 0x12;
            this.uMpqv5kupA.Text = "pixels";
            this.uMpqv5kupA.UseVisualStyleBackColor = true;
            this.ywwqNNOOFy.AutoSize = true;
            this.ywwqNNOOFy.Checked = true;
            this.ywwqNNOOFy.Location = new Point(100, 0x17);
            this.ywwqNNOOFy.Name = "rbPercentCrop";
            this.ywwqNNOOFy.Size = new Size(0x3d, 0x11);
            this.ywwqNNOOFy.TabIndex = 0x11;
            this.ywwqNNOOFy.TabStop = true;
            this.ywwqNNOOFy.Text = "percent";
            this.ywwqNNOOFy.UseVisualStyleBackColor = true;
            this.Tatql4cZtS.Controls.Add(this.d9FqkZODOK);
            this.Tatql4cZtS.Controls.Add(this.Dtfq8R1YjH);
            this.Tatql4cZtS.Controls.Add(this.IUiq5BqVo8);
            this.Tatql4cZtS.Controls.Add(this.SDbqnFVDvM);
            this.Tatql4cZtS.Controls.Add(this.E1xqX4WxMN);
            this.Tatql4cZtS.Controls.Add(this.sT3qMhTVJs);
            this.Tatql4cZtS.Controls.Add(this.IvSqi0w8FV);
            this.Tatql4cZtS.Controls.Add(this.i8JqShZmq1);
            this.Tatql4cZtS.Location = new Point(12, 12);
            this.Tatql4cZtS.Name = "gbResize";
            this.Tatql4cZtS.Padding = new Padding(10);
            this.Tatql4cZtS.Size = new Size(0x109, 0x92);
            this.Tatql4cZtS.TabIndex = 0x11;
            this.Tatql4cZtS.TabStop = false;
            this.Tatql4cZtS.Text = "Resize";
            this.d9FqkZODOK.Location = new Point(100, 0x35);
            this.d9FqkZODOK.Name = "nudHor";
            this.d9FqkZODOK.Size = new Size(0x3e, 20);
            this.d9FqkZODOK.TabIndex = 15;
            this.Dtfq8R1YjH.AutoSize = true;
            this.Dtfq8R1YjH.Checked = true;
            this.Dtfq8R1YjH.CheckState = CheckState.Checked;
            this.Dtfq8R1YjH.Location = new Point(0x10, 0x73);
            this.Dtfq8R1YjH.Name = "cbAspectRatio";
            this.Dtfq8R1YjH.Size = new Size(0x6d, 0x11);
            this.Dtfq8R1YjH.TabIndex = 0x10;
            this.Dtfq8R1YjH.Text = "Keep aspect ratio";
            this.Dtfq8R1YjH.UseVisualStyleBackColor = true;
            this.IUiq5BqVo8.AutoSize = true;
            this.IUiq5BqVo8.Location = new Point(13, 0x37);
            this.IUiq5BqVo8.Name = "lblHor";
            this.IUiq5BqVo8.Size = new Size(0x39, 13);
            this.IUiq5BqVo8.TabIndex = 12;
            this.IUiq5BqVo8.Text = "Horizontal:";
            this.SDbqnFVDvM.AutoSize = true;
            this.SDbqnFVDvM.Location = new Point(13, 0x19);
            this.SDbqnFVDvM.Name = "lblChange";
            this.SDbqnFVDvM.Size = new Size(0x2f, 13);
            this.SDbqnFVDvM.TabIndex = 11;
            this.SDbqnFVDvM.Text = "Change:";
            this.E1xqX4WxMN.Location = new Point(100, 0x53);
            this.E1xqX4WxMN.Name = "nudVer";
            this.E1xqX4WxMN.Size = new Size(0x3e, 20);
            this.E1xqX4WxMN.TabIndex = 14;
            this.sT3qMhTVJs.AutoSize = true;
            this.sT3qMhTVJs.Location = new Point(13, 0x55);
            this.sT3qMhTVJs.Name = "lblVer";
            this.sT3qMhTVJs.Size = new Size(0x2d, 13);
            this.sT3qMhTVJs.TabIndex = 13;
            this.sT3qMhTVJs.Text = "Vertical:";
            this.IvSqi0w8FV.AutoSize = true;
            this.IvSqi0w8FV.Location = new Point(0xb9, 0x17);
            this.IvSqi0w8FV.Name = "rbPixelsResize";
            this.IvSqi0w8FV.Size = new Size(0x33, 0x11);
            this.IvSqi0w8FV.TabIndex = 10;
            this.IvSqi0w8FV.Text = "pixels";
            this.IvSqi0w8FV.UseVisualStyleBackColor = true;
            this.i8JqShZmq1.AutoSize = true;
            this.i8JqShZmq1.Checked = true;
            this.i8JqShZmq1.Location = new Point(100, 0x17);
            this.i8JqShZmq1.Name = "rbPercentResize";
            this.i8JqShZmq1.Size = new Size(0x3d, 0x11);
            this.i8JqShZmq1.TabIndex = 9;
            this.i8JqShZmq1.TabStop = true;
            this.i8JqShZmq1.Text = "percent";
            this.i8JqShZmq1.UseVisualStyleBackColor = true;
            this.nVbq7abfct.AutoScroll = true;
            this.nVbq7abfct.Controls.Add(this.mclq4gylaC);
            this.nVbq7abfct.Dock = DockStyle.Fill;
            this.nVbq7abfct.Location = new Point(0, 0xaf);
            this.nVbq7abfct.Name = "panelMiddle";
            this.nVbq7abfct.Size = new Size(0x2ea, 0x144);
            this.nVbq7abfct.TabIndex = 13;
            this.mclq4gylaC.Dock = DockStyle.Fill;
            this.mclq4gylaC.Location = new Point(0, 0);
            this.mclq4gylaC.Name = "pictureBox";
            this.mclq4gylaC.Size = new Size(0x2ea, 0x144);
            this.mclq4gylaC.SizeMode = PictureBoxSizeMode.Zoom;
            this.mclq4gylaC.TabIndex = 0;
            this.mclq4gylaC.TabStop = false;
            this.H8TqLG9N5d.Location = new Point(0, 0x223);
            this.H8TqLG9N5d.Name = "statusBar";
            this.H8TqLG9N5d.Size = new Size(0x2ea, 0x16);
            this.H8TqLG9N5d.TabIndex = 14;
            this.H8TqLG9N5d.Text = "statusStrip1";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.CancelButton = this.wdpqVolD5g;
            base.ClientSize = new Size(0x2ea, 0x239);
            base.Controls.Add(this.nVbq7abfct);
            base.Controls.Add(this.G1jqpgOcv3);
            base.Controls.Add(this.Q8hqoWrt5h);
            base.Controls.Add(this.H8TqLG9N5d);
            base.Name = "PictureEditorAdvancedForm";
            base.ShowIcon = false;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Title";
            this.Q8hqoWrt5h.ResumeLayout(false);
            this.G1jqpgOcv3.ResumeLayout(false);
            this.gKYqYdbkGk.ResumeLayout(false);
            this.gKYqYdbkGk.PerformLayout();
            this.HhbqAvQTBE.ResumeLayout(false);
            this.HhbqAvQTBE.PerformLayout();
            this.T76qjyywcZ.EndInit();
            this.xaiqEZc4vB.EndInit();
            this.HaDqUBJAUi.EndInit();
            this.jYcq1PKaqh.EndInit();
            this.Tatql4cZtS.ResumeLayout(false);
            this.Tatql4cZtS.PerformLayout();
            this.d9FqkZODOK.EndInit();
            this.E1xqX4WxMN.EndInit();
            this.nVbq7abfct.ResumeLayout(false);
            ((ISupportInitialize) this.mclq4gylaC).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m3uDEWC7Ku()
        {
            this.i8JqShZmq1.Checked = true;
            this.Dtfq8R1YjH.Checked = true;
            this.d9FqkZODOK.Minimum = 1M;
            this.d9FqkZODOK.Maximum = 100M;
            this.d9FqkZODOK.Value = 100M;
            this.E1xqX4WxMN.Minimum = 1M;
            this.E1xqX4WxMN.Maximum = 100M;
            this.E1xqX4WxMN.Value = 100M;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mooDDa7tbR(object  , EventArgs  )
        {
            this.jYcq1PKaqh.ValueChanged -= new EventHandler(this.JFRDqaA9im);
            this.HaDqUBJAUi.ValueChanged -= new EventHandler(this.JFRDqaA9im);
            this.xaiqEZc4vB.ValueChanged -= new EventHandler(this.JFRDqaA9im);
            this.T76qjyywcZ.ValueChanged -= new EventHandler(this.JFRDqaA9im);
            if (this.ywwqNNOOFy.Checked)
            {
                this.jYcq1PKaqh.Maximum = 99M;
                this.T76qjyywcZ.Maximum = 99M;
                this.HaDqUBJAUi.Maximum = 99M;
                this.xaiqEZc4vB.Maximum = 99M;
                this.jYcq1PKaqh.Value = 0M;
                this.T76qjyywcZ.Value = 0M;
                this.HaDqUBJAUi.Value = 0M;
                this.xaiqEZc4vB.Value = 0M;
            }
            else
            {
                this.jYcq1PKaqh.Maximum = this.dBCDWGtsFj() - 1;
                this.T76qjyywcZ.Maximum = this.dBCDWGtsFj() - 1;
                this.HaDqUBJAUi.Maximum = this.TKQD3LLV3L() - 1;
                this.xaiqEZc4vB.Maximum = this.TKQD3LLV3L() - 1;
                this.jYcq1PKaqh.Value = 0M;
                this.T76qjyywcZ.Value = 0M;
                this.HaDqUBJAUi.Value = 0M;
                this.xaiqEZc4vB.Value = 0M;
            }
            this.jYcq1PKaqh.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.HaDqUBJAUi.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.xaiqEZc4vB.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.T76qjyywcZ.ValueChanged += new EventHandler(this.JFRDqaA9im);
            this.hD3D0iagJJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N4QDGeZo11(object  , EventArgs  )
        {
            this.d9FqkZODOK.ValueChanged -= new EventHandler(this.C74DefgLFb);
            this.E1xqX4WxMN.ValueChanged -= new EventHandler(this.C74DefgLFb);
            if (this.i8JqShZmq1.Checked)
            {
                this.d9FqkZODOK.Maximum = 100M;
                this.E1xqX4WxMN.Maximum = 100M;
                this.d9FqkZODOK.Value = 100M;
                this.E1xqX4WxMN.Value = 100M;
            }
            else
            {
                this.d9FqkZODOK.Maximum = this.PNpDrDKs1h.Width;
                this.E1xqX4WxMN.Maximum = this.PNpDrDKs1h.Height;
                this.d9FqkZODOK.Value = this.PNpDrDKs1h.Width;
                this.E1xqX4WxMN.Value = this.PNpDrDKs1h.Height;
            }
            this.d9FqkZODOK.ValueChanged += new EventHandler(this.C74DefgLFb);
            this.E1xqX4WxMN.ValueChanged += new EventHandler(this.C74DefgLFb);
            this.hD3D0iagJJ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int oJiDbQsyOs() => 
            !this.ywwqNNOOFy.Checked ? ((int) this.jYcq1PKaqh.Value) : ((int) Math.Round((double) ((((float) this.jYcq1PKaqh.Value) / 100f) * this.dBCDWGtsFj())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PVnDHru9F3(int  , int  )
        {
            object[] objArray = new object[] { " ",  , " \x00d7 ",  , " " };
            this.r7vDzSTOoR.Text = string.Concat(objArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int QVaDw0qUuc() => 
            !this.ywwqNNOOFy.Checked ? ((int) this.HaDqUBJAUi.Value) : ((int) Math.Round((double) ((((float) this.HaDqUBJAUi.Value) / 100f) * this.TKQD3LLV3L())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int reuDhILZP5() => 
            !this.ywwqNNOOFy.Checked ? ((int) this.xaiqEZc4vB.Value) : ((int) Math.Round((double) ((((float) this.xaiqEZc4vB.Value) / 100f) * this.TKQD3LLV3L())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RjUDCGpUeV()
        {
            this.r7vDzSTOoR = new ToolStripLabel();
            this.PVnDHru9F3(this.mclq4gylaC.Image.Width, this.mclq4gylaC.Image.Height);
            this.H8TqLG9N5d.Items.Add(this.r7vDzSTOoR);
            this.RAGqZsILTR = new aDXsI9d5xUBhwRiu2SZ();
            this.RAGqZsILTR.Image = Res.GetImage(0xeb);
            this.RAGqZsILTR.Click += new EventHandler(this.s6iDBHDBB7);
            this.H8TqLG9N5d.Items.Add(this.RAGqZsILTR);
            this.KpHq29VDdl = new aDXsI9d5xUBhwRiu2SZ();
            this.KpHq29VDdl.Image = Res.GetImage(0xec);
            this.KpHq29VDdl.Click += new EventHandler(this.JjiDy2DOPx);
            this.H8TqLG9N5d.Items.Add(this.KpHq29VDdl);
        }

        [MethodImpl(MethodImplOptions.NoInlining), CompilerGenerated]
        private void RW8D6wxEAi(object  , EventArgs  )
        {
            this.frqDPpR5sx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private System.Drawing.Image rxfDK6VqfK(System.Drawing.Image  )
        {
            float[] singleArray1;
            float[] singleArray2;
            float[] singleArray3;
            Bitmap image = new Bitmap( .Width,  .Height,  .PixelFormat);
            ImageAttributes imageAttr = new ImageAttributes();
            float[][] newColorMatrix = new float[][] { singleArray1, singleArray2, singleArray3 };
            singleArray1 = new float[] { 0.299f, 0.299f, 0.299f, 0f, 0f };
            singleArray2 = new float[] { 0.587f, 0.587f, 0.587f, 0f, 0f };
            singleArray3 = new float[] { 0.114f, 0.114f, 0.114f, 0f, 0f };
            float[] numArray2 = new float[5];
            numArray2[3] = 1f;
            newColorMatrix[3] = numArray2;
            float[] numArray3 = new float[5];
            numArray3[4] = 1f;
            newColorMatrix[4] = numArray3;
            imageAttr.SetColorMatrix(new ColorMatrix(newColorMatrix));
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.DrawImage( , new Rectangle(0, 0, image.Width, image.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttr);
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining), CompilerGenerated]
        private void s6iDBHDBB7(object  , EventArgs  )
        {
            this.mclq4gylaC.SizeMode = PictureBoxSizeMode.Zoom;
            this.mclq4gylaC.Dock = DockStyle.Fill;
            this.frqDPpR5sx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private System.Drawing.Image TiXDxbgcwM(int  , int  )
        {
            System.Drawing.Image mXHDJhUnVv = this.PNpDrDKs1h;
            if (this.GkQq98s9v2.Checked)
            {
                this.E2MDcbnK1Y ??= this.rxfDK6VqfK(mXHDJhUnVv);
                mXHDJhUnVv = this.E2MDcbnK1Y;
            }
            else if (this.a3eqGEGYw0.Checked)
            {
                this.mXHDJhUnVv ??= this.JnuDa2aRmy(mXHDJhUnVv);
                mXHDJhUnVv = this.mXHDJhUnVv;
            }
            Rectangle destRect = new Rectangle(0, 0,  ,  );
            Bitmap bitmap = new Bitmap( ,  );
            bitmap.SetResolution(mXHDJhUnVv.HorizontalResolution, mXHDJhUnVv.VerticalResolution);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (ImageAttributes attributes = new ImageAttributes())
                {
                    attributes.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(mXHDJhUnVv, destRect, 0, 0, mXHDJhUnVv.Width, mXHDJhUnVv.Height, GraphicsUnit.Pixel, attributes);
                }
            }
            Rectangle rect = new Rectangle(this.QVaDw0qUuc(), this.oJiDbQsyOs(), Math.Max(1, (  - this.QVaDw0qUuc()) - this.reuDhILZP5()), Math.Max(1, (  - this.oJiDbQsyOs()) - this.wXbDFZCpet()));
            try
            {
                bitmap = bitmap.Clone(rect, bitmap.PixelFormat);
            }
            catch
            {
                this.BDeDUMxK0I();
            }
            return bitmap;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int TKQD3LLV3L() => 
            !this.i8JqShZmq1.Checked ? ((int) this.d9FqkZODOK.Value) : ((int) Math.Round((double) ((((float) this.d9FqkZODOK.Value) / 100f) * this.PNpDrDKs1h.Width)));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TZhDQN0Bxs(object  , EventArgs  )
        {
            RadioButton button =   as RadioButton;
            if ((button != null) && button.Checked)
            {
                this.hD3D0iagJJ();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uasDjv2oqg()
        {
            this.m3uDEWC7Ku();
            this.BDeDUMxK0I();
            this.d9SD9rmqRj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int wXbDFZCpet() => 
            !this.ywwqNNOOFy.Checked ? ((int) this.T76qjyywcZ.Value) : ((int) Math.Round((double) ((((float) this.T76qjyywcZ.Value) / 100f) * this.dBCDWGtsFj())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void z4uDRGTbYE()
        {
            MyRes res = new MyRes("Forms,PictureEditorAdvanced");
            this.Text = res.Get("");
            this.WTDqgGbWdl.Text = Res.Get("Buttons,Ok");
            this.wdpqVolD5g.Text = Res.Get("Buttons,Cancel");
            this.kSmqTdijcH.Text = res.Get("Reset");
            this.Tatql4cZtS.Text = res.Get("Resize");
            this.HhbqAvQTBE.Text = res.Get("Crop");
            this.gKYqYdbkGk.Text = res.Get("Color");
            this.SDbqnFVDvM.Text = res.Get("Change");
            this.E2sqOEWjI5.Text = res.Get("Change");
            this.i8JqShZmq1.Text = res.Get("Percentage");
            this.ywwqNNOOFy.Text = res.Get("Percentage");
            this.IvSqi0w8FV.Text = res.Get("Pixels");
            this.uMpqv5kupA.Text = res.Get("Pixels");
            this.IUiq5BqVo8.Text = res.Get("Horizontal");
            this.sT3qMhTVJs.Text = res.Get("Vertical");
            this.Dtfq8R1YjH.Text = res.Get("AspectRatio");
            this.Yydq3aT6ab.Text = Res.Get("Misc,None");
            this.GkQq98s9v2.Text = res.Get("Grayscale");
            this.a3eqGEGYw0.Text = res.Get("Monochrome");
        }

        public System.Drawing.Image Image =>
            this.mclq4gylaC.Image;
    }
}

