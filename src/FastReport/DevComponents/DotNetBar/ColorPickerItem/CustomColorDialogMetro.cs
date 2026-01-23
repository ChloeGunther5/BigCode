namespace FastReport.DevComponents.DotNetBar.ColorPickerItem
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.ColorPickers;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class CustomColorDialogMetro : MetroForm
    {
        internal ButtonX buttonOK;
        internal ButtonX buttonCancel;
        internal Label labelNewColor;
        internal Label labelCurrentColor;
        private Color m_CurrentColor;
        private Color m_NewColor;
        private ColorCombControl colorCombControl1;
        internal Label labelStandardColors;
        internal Label labelCustomColors;
        internal Label labelGreen;
        internal Label labelBlue;
        private TabControl tabControl2;
        internal TabItem tabItemStandard;
        private TabControlPanel tabControlPanel1;
        internal TabItem tabItemCustom;
        private TabControlPanel tabControlPanel2;
        private CustomColorBlender customColorBlender3;
        internal Label labelRed;
        internal Label labelColorModel;
        internal ComboBoxEx comboColorModel;
        private IntegerInput numericBlue;
        private IntegerInput numericGreen;
        private IntegerInput numericRed;
        private ColorContrastControl colorContrastControl1;
        private ColorSelectionPreviewControl colorSelectionPreview;
        private IContainer components;
        private bool m_SettingColor;

        public CustomColorDialogMetro();
        private void colorCombControl1_SelectedColorChanged(object sender, EventArgs e);
        private void colorContrastControl1_SelectedColorChanged(object sender, EventArgs e);
        private void customColorBlender3_SelectedColorChanged(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void Form1_Load(object sender, EventArgs e);
        private void InitializeComponent();
        private void numericRGBValueChanged(object sender, EventArgs e);
        protected override void OnLoad(EventArgs e);
        private void SetNewColor(Color color);
        internal void SetStyle(eDotNetBarStyle style);

        public Color CurrentColor { get; set; }

        public Color NewColor { get; }
    }
}

