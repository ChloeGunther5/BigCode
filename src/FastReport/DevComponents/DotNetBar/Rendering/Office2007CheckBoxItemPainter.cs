namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class Office2007CheckBoxItemPainter : CheckBoxItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private Office2007CheckBoxStateColorTable GetCheckBoxStateColorTable(CheckBoxItemRenderEventArgs e);
        private GraphicsPath GetCheckSign(Rectangle outterRect);
        protected virtual Office2007CheckBoxColorTable GetColorTable(CheckBoxItem item, Control container);
        public override void Paint(CheckBoxItemRenderEventArgs e);
        public void PaintCheckBox(Graphics g, Rectangle checkBoxPosition, Office2007CheckBoxStateColorTable ct, CheckState checkState);
        public void PaintRadioButton(Graphics g, Rectangle checkBoxPosition, Office2007CheckBoxStateColorTable ct, bool isChecked);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

