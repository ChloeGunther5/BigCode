namespace FastReport.DevComponents.UI
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    [ToolboxItem(false)]
    internal class ColorPicker : UserControl
    {
        private Color[] m_CustomColors;
        private Rectangle[] m_CustomColorsPos;
        private object m_ColorScheme;
        private string m_TransText;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label1;
        private ListBox listScheme;
        private Button btnOK;
        private Button btnCancel;
        private Panel colorPanel;
        private ListBox listSystem;
        private ListBox listWeb;
        private Color m_SelectedColor;
        private string m_SelectedColorSchemeName;
        private Panel colorPreview;
        private TrackBar transparencyTrack;
        private bool m_Canceled;
        private IWindowsFormsEditorService m_EditorService;
        private Container components;

        public ColorPicker();
        private void btnCancel_Click(object sender, EventArgs e);
        private void btnOK_Click(object sender, EventArgs e);
        private void ClosePicker();
        private void ColorPicker_Paint(object sender, PaintEventArgs e);
        private void colorPreview_Paint(object sender, PaintEventArgs e);
        private void CustomColorMouseUp(object sender, MouseEventArgs e);
        protected override void Dispose(bool disposing);
        private void DrawColorItem(object sender, DrawItemEventArgs e);
        private void InitColorSchemeColors();
        private void InitCustomColors();
        private void InitializeComponent();
        private void InitOtherColors();
        private void ListSelectionChange(object sender, EventArgs e);
        private void OnSelectedColorChanged();
        private void PaintCustomColors(object sender, PaintEventArgs e);
        private void SelectListBoxItem(ListBox listBox, string item);
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e);
        private void transparencyTrack_ValueChanged(object sender, EventArgs e);
        private void UpdateTransparencyText();
        public void UpdateUIWithSelection();

        internal IWindowsFormsEditorService EditorService { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public object ColorScheme { get; set; }

        public Color SelectedColor { get; set; }

        public string SelectedColorSchemeName { get; set; }

        public bool Canceled { get; }
    }
}

