namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    public class VisualDropDownButton : VisualButton
    {
        protected override void PaintButtonBackground(PaintInfo p, Office2007ButtonItemStateColorTable ct)
        {
            base.PaintButtonBackground(p, ct);
            if ((base.Text.Length == 0) && (base.Image == null))
            {
                using (SolidBrush brush = new SolidBrush(ct.Text))
                {
                    p.Graphics.FillPolygon(brush, ButtonItemPainter.GetExpandPolygon(base.RenderBounds, ePopupSide.Default));
                }
            }
        }
    }
}

