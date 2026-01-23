namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.IO;
    using System.Windows.Forms;
    using System.Xml;

    public class ColorSchemeEditor : Form
    {
        private PropertyGrid propertyGrid1;
        private GroupBox groupBox1;
        private Container components;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private Button button1;
        private Button button2;
        private MenuPanel m_Menu;
        private Bar m_SimpleBar;
        private Bar m_FloatBar;
        private Button button3;
        private Bar m_PopupBar;
        private Button btnSaveScheme;
        private Button btnLoadScheme;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        public bool ColorSchemeChanged;

        public ColorSchemeEditor()
        {
            this.InitializeComponent();
            base.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddDotNetBarControls()
        {
            if (this.m_Menu != null)
            {
                this.m_Menu.RecalcSize();
                this.m_SimpleBar.Size = new Size(this.groupBox1.ClientRectangle.Width - 12, 0x10);
                this.m_SimpleBar.RecalcSize();
                this.m_FloatBar.Size = new Size(this.groupBox1.ClientRectangle.Width, 0x10);
                this.m_FloatBar.RecalcSize();
                this.m_PopupBar.Size = new Size(this.groupBox1.ClientRectangle.Width, 0x18);
                this.m_PopupBar.RecalcSize();
            }
            else
            {
                this.m_Menu = new MenuPanel();
                this.m_Menu.PopupMenu = false;
                this.m_Menu.Location = new Point(8, 0x87);
                this.m_SimpleBar = new Bar();
                this.m_SimpleBar.PassiveBar = true;
                this.m_SimpleBar.Location = new Point(4, 0x10);
                this.m_SimpleBar.ThemeAware = false;
                this.m_FloatBar = new Bar();
                this.m_FloatBar.PassiveBar = true;
                this.m_FloatBar.Location = new Point(4, 0x2e);
                this.m_FloatBar.ThemeAware = false;
                this.m_PopupBar = new Bar();
                this.m_PopupBar.PassiveBar = true;
                this.m_PopupBar.Location = new Point(4, 0x60);
                this.m_PopupBar.ThemeAware = false;
                ButtonItem item = new ButtonItem();
                Bitmap bitmap = null;
                ButtonItem item2 = new ButtonItem("new", "&New...");
                bitmap = BarFunctions.LoadBitmap("BarEditorImages.FileNew.bmp");
                bitmap.MakeTransparent(Color.Magenta);
                item2.Image = bitmap;
                this.m_SimpleBar.Items.Add(item2.Copy());
                this.m_FloatBar.Items.Add(item2.Copy());
                this.m_PopupBar.Items.Add(item2.Copy());
                item.SubItems.Add(item2);
                item2 = new ButtonItem("open", "&Open");
                bitmap = BarFunctions.LoadBitmap("BarEditorImages.FileOpen.bmp");
                bitmap.MakeTransparent(Color.Magenta);
                item2.Image = bitmap;
                ButtonItem item3 = (ButtonItem) item2.Copy();
                item3.ButtonStyle = eButtonStyle.ImageAndText;
                this.m_SimpleBar.Items.Add(item3);
                this.m_FloatBar.Items.Add(item3.Copy());
                this.m_PopupBar.Items.Add(item3.Copy());
                item.SubItems.Add(item2);
                item2 = new ButtonItem("close", "&Close");
                bitmap = BarFunctions.LoadBitmap("BarEditorImages.FileClose.bmp");
                bitmap.MakeTransparent(Color.Magenta);
                item2.Image = bitmap;
                item3 = (ButtonItem) item2.Copy();
                item3.Checked = true;
                item3.ButtonStyle = eButtonStyle.ImageAndText;
                this.m_SimpleBar.Items.Add(item3);
                this.m_PopupBar.Items.Add(item3.Copy());
                item3 = (ButtonItem) item3.Copy();
                item3.Enabled = false;
                this.m_FloatBar.Items.Add(item3.Copy());
                item.SubItems.Add(item2);
                item2 = new ButtonItem("open", "Add Ne&w Item...");
                item.SubItems.Add(item2);
                item2 = new ButtonItem("open", "Add Existin&g Item...");
                item.SubItems.Add(item2);
                item2 = new ButtonItem("opensol", "Open Solution...") {
                    BeginGroup = true
                };
                bitmap = BarFunctions.LoadBitmap("BarEditorImages.FileOpenSol.bmp");
                bitmap.MakeTransparent(Color.Magenta);
                item2.Image = bitmap;
                item3 = (ButtonItem) item2.Copy();
                item3.Enabled = false;
                this.m_SimpleBar.Items.Add(item3);
                this.m_FloatBar.Items.Add(item3.Copy());
                this.m_PopupBar.Items.Add(item3.Copy());
                item.SubItems.Add(item2);
                item2 = new ButtonItem("open", "Close Solution");
                bitmap = BarFunctions.LoadBitmap("BarEditorImages.FileCloseSol.bmp");
                bitmap.MakeTransparent(Color.Magenta);
                item2.Image = bitmap;
                item2.Enabled = false;
                item.SubItems.Add(item2);
                this.m_Menu.ParentItem = item;
                this.groupBox1.Controls.Add(this.m_Menu);
                this.m_Menu.RecalcSize();
                this.m_Menu.Show();
                this.m_SimpleBar.Size = new Size(this.groupBox1.ClientRectangle.Width, 0x10);
                this.m_SimpleBar.GrabHandleStyle = eGrabHandleStyle.StripeFlat;
                this.groupBox1.Controls.Add(this.m_SimpleBar);
                this.m_SimpleBar.RecalcSize();
                this.m_SimpleBar.Show();
                this.m_FloatBar.SetBarState(eBarState.Floating);
                this.m_FloatBar.Size = new Size(this.groupBox1.ClientRectangle.Width, 0x10);
                this.groupBox1.Controls.Add(this.m_FloatBar);
                this.m_FloatBar.Text = "Bar Caption";
                this.m_FloatBar.RecalcSize();
                this.m_FloatBar.Show();
                this.m_PopupBar.SetBarState(eBarState.Popup);
                this.m_PopupBar.Size = new Size(this.groupBox1.ClientRectangle.Width, 0x18);
                this.m_PopupBar.PopupWidth = this.groupBox1.ClientRectangle.Width;
                this.groupBox1.Controls.Add(this.m_PopupBar);
                this.m_PopupBar.RecalcSize();
                this.m_PopupBar.Show();
            }
        }

        private void btnLoadScheme_Click(object sender, EventArgs e)
        {
            if ((this.openFileDialog1.ShowDialog() == DialogResult.OK) && File.Exists(this.openFileDialog1.FileName))
            {
                FastReport.DevComponents.DotNetBar.ColorScheme scheme = new FastReport.DevComponents.DotNetBar.ColorScheme();
                XmlDocument document = new XmlDocument();
                document.Load(this.openFileDialog1.FileName);
                scheme.Deserialize(document.FirstChild.FirstChild as XmlElement);
                this.ColorScheme = scheme;
                this.ColorSchemeChanged = true;
            }
        }

        private void btnSaveScheme_Click(object sender, EventArgs e)
        {
            if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                XmlDocument document = new XmlDocument();
                XmlElement newChild = document.CreateElement("colorschemes");
                document.AppendChild(newChild);
                XmlElement element2 = document.CreateElement("colorscheme");
                newChild.AppendChild(element2);
                this.m_ColorScheme.Serialize(element2);
                document.Save(this.saveFileDialog1.FileName);
                MessageBox.Show("Color Scheme has been saved.", "DotNetBar Color Scheme Editor", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            base.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reseting the Color Scheme will destroy any changes you made. Are you sure you want to reset the Color Scheme?", "Color Scheme Editor", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(this.ColorScheme.Style);
                this.ColorSchemeChanged = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.ColorSchemeChanged = false;
            base.Hide();
        }

        private void ColorSchemeEditorLoad(object sender, EventArgs e)
        {
            this.AddDotNetBarControls();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.propertyGrid1 = new PropertyGrid();
            this.groupBox1 = new GroupBox();
            this.button1 = new Button();
            this.button2 = new Button();
            this.button3 = new Button();
            this.btnSaveScheme = new Button();
            this.btnLoadScheme = new Button();
            this.openFileDialog1 = new OpenFileDialog();
            this.saveFileDialog1 = new SaveFileDialog();
            base.SuspendLayout();
            this.propertyGrid1.CommandsVisibleIfAvailable = true;
            this.propertyGrid1.LargeButtons = false;
            this.propertyGrid1.LineColor = SystemColors.ScrollBar;
            this.propertyGrid1.Location = new Point(0xd0, 4);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new Size(0x160, 0x12b);
            this.propertyGrid1.TabIndex = 0;
            this.propertyGrid1.Text = "propertyGrid1";
            this.propertyGrid1.ViewBackColor = SystemColors.Window;
            this.propertyGrid1.ViewForeColor = SystemColors.WindowText;
            this.propertyGrid1.PropertyValueChanged += new PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
            this.groupBox1.Location = new Point(10, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(190, 0x12f);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Color Scheme Preview:";
            this.button1.FlatStyle = FlatStyle.System;
            this.button1.Location = new Point(0x194, 0x133);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x4c, 0x18);
            this.button1.TabIndex = 2;
            this.button1.Text = "OK";
            this.button1.Click += new EventHandler(this.button1_Click);
            this.button2.FlatStyle = FlatStyle.System;
            this.button2.Location = new Point(0x13c, 0x133);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x4c, 0x18);
            this.button2.TabIndex = 3;
            this.button2.Text = "&Reset";
            this.button2.Click += new EventHandler(this.button2_Click);
            this.button3.FlatStyle = FlatStyle.System;
            this.button3.Location = new Point(0x1e4, 0x133);
            this.button3.Name = "button3";
            this.button3.Size = new Size(0x4c, 0x18);
            this.button3.TabIndex = 4;
            this.button3.Text = "Cancel";
            this.button3.Click += new EventHandler(this.button3_Click);
            this.btnSaveScheme.FlatStyle = FlatStyle.System;
            this.btnSaveScheme.Location = new Point(10, 0x134);
            this.btnSaveScheme.Name = "btnSaveScheme";
            this.btnSaveScheme.Size = new Size(0x5c, 0x18);
            this.btnSaveScheme.TabIndex = 5;
            this.btnSaveScheme.Text = "Save Scheme...";
            this.btnSaveScheme.Click += new EventHandler(this.btnSaveScheme_Click);
            this.btnLoadScheme.FlatStyle = FlatStyle.System;
            this.btnLoadScheme.Location = new Point(0x6b, 0x134);
            this.btnLoadScheme.Name = "btnLoadScheme";
            this.btnLoadScheme.Size = new Size(0x5c, 0x18);
            this.btnLoadScheme.TabIndex = 6;
            this.btnLoadScheme.Text = "Load Scheme...";
            this.btnLoadScheme.Click += new EventHandler(this.btnLoadScheme_Click);
            this.openFileDialog1.DefaultExt = "*.dcs";
            this.openFileDialog1.Filter = "DotNetBar Color Scheme files|*.dcs|All files|*.*";
            this.openFileDialog1.Title = "Open DotNetBar Color Scheme File";
            this.saveFileDialog1.DefaultExt = "dcs";
            this.saveFileDialog1.FileName = "colorscheme1";
            this.saveFileDialog1.Filter = "DotNetBar Color Scheme files|*.dcs|All files|*.*";
            this.saveFileDialog1.Title = "Save DotNetBar Color Scheme File";
            this.AutoScaleBaseSize = new Size(5, 13);
            base.ClientSize = new Size(0x237, 0x152);
            Control[] controls = new Control[] { this.btnLoadScheme, this.btnSaveScheme, this.button3, this.button2, this.button1, this.groupBox1, this.propertyGrid1 };
            base.Controls.AddRange(controls);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "ColorSchemeEditor";
            this.Text = "ColorScheme Editor";
            base.Load += new EventHandler(this.ColorSchemeEditorLoad);
            base.ResumeLayout(false);
        }

        private void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            this.m_Menu.Refresh();
            this.m_SimpleBar.Refresh();
            this.m_FloatBar.Refresh();
            this.m_PopupBar.Refresh();
            this.ColorSchemeChanged = true;
        }

        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme
        {
            get => 
                this.m_ColorScheme;
            set
            {
                if (this.m_Menu == null)
                {
                    this.AddDotNetBarControls();
                }
                this.m_ColorScheme = value;
                this.propertyGrid1.SelectedObject = this.m_ColorScheme;
                this.m_Menu.ColorScheme = this.m_ColorScheme;
                this.m_SimpleBar.ColorScheme = this.m_ColorScheme;
                this.m_FloatBar.ColorScheme = this.m_ColorScheme;
                this.m_PopupBar.ColorScheme = this.m_ColorScheme;
                this.ColorSchemeChanged = false;
            }
        }
    }
}

