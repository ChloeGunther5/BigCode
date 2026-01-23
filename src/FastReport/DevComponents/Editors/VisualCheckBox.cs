namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class VisualCheckBox : VisualToggleButton
    {
        private Size _DefaultSize = new Size(13, 13);

        private Office2007CheckBoxColorTable GetCheckBoxColorTable()
        {
            Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
            return ((renderer == null) ? null : renderer.ColorTable.CheckBoxItem);
        }

        private BaseRenderer GetRenderer() => 
            GlobalManager.Renderer;

        protected override void OnPaint(PaintInfo p)
        {
            Graphics g = p.Graphics;
            Rectangle checkBoxPosition = new Rectangle(base.RenderBounds.X + 1, base.RenderBounds.Y + ((base.RenderBounds.Height - this._DefaultSize.Height) / 2), this._DefaultSize.Width, this._DefaultSize.Height);
            Office2007CheckBoxItemPainter painter = PainterFactory.CreateCheckBoxItemPainter(null);
            Office2007CheckBoxColorTable checkBoxColorTable = this.GetCheckBoxColorTable();
            Office2007CheckBoxStateColorTable ct = checkBoxColorTable.Default;
            if (!this.GetIsEnabled(p))
            {
                ct = checkBoxColorTable.Disabled;
            }
            else if (base.IsMouseDown)
            {
                ct = checkBoxColorTable.Pressed;
            }
            else if (base.IsMouseOver)
            {
                ct = checkBoxColorTable.MouseOver;
            }
            painter.PaintCheckBox(g, checkBoxPosition, ct, this.Checked ? CheckState.Checked : CheckState.Unchecked);
            base.OnPaint(p);
        }

        public override void PerformLayout(PaintInfo pi)
        {
            base.Size = new Size(this._DefaultSize.Width + 2, this._DefaultSize.Height);
            base.CalculatedSize = base.Size;
            base.PerformLayout(pi);
        }
    }
}

