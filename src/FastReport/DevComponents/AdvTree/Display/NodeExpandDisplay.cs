namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public abstract class NodeExpandDisplay
    {
        private TreeColorTable _ColorTable;

        public abstract void DrawExpandButton(NodeExpandPartRendererEventArgs e);
        protected Brush GetBackgroundBrush(NodeExpandPartRendererEventArgs e)
        {
            if (!e.BackColor.IsEmpty || !e.BackColor2.IsEmpty)
            {
                return (!e.BackColor2.IsEmpty ? ((Brush) DisplayHelp.CreateLinearGradientBrush(e.ExpandPartBounds, e.BackColor, e.BackColor2, (float) e.BackColorGradientAngle)) : ((Brush) new SolidBrush(e.BackColor)));
            }
            bool expanded = e.Node.Expanded;
            TreeExpandColorTable expandColorTable = this.GetExpandColorTable(e);
            if (expandColorTable != null)
            {
                if (expanded)
                {
                    if (!e.IsMouseOver && (expandColorTable.CollapseFill != null))
                    {
                        return expandColorTable.CollapseFill.CreateBrush(e.ExpandPartBounds);
                    }
                    if (e.IsMouseOver && (expandColorTable.CollapseMouseOverFill != null))
                    {
                        return expandColorTable.CollapseMouseOverFill.CreateBrush(e.ExpandPartBounds);
                    }
                }
                else
                {
                    if (!e.IsMouseOver && (expandColorTable.ExpandFill != null))
                    {
                        return expandColorTable.ExpandFill.CreateBrush(e.ExpandPartBounds);
                    }
                    if (e.IsMouseOver && (expandColorTable.ExpandMouseOverFill != null))
                    {
                        return expandColorTable.ExpandMouseOverFill.CreateBrush(e.ExpandPartBounds);
                    }
                }
            }
            return null;
        }

        protected Pen GetBorderPen(NodeExpandPartRendererEventArgs e)
        {
            if (!e.BorderColor.IsEmpty)
            {
                return new Pen(e.BorderColor, 1f);
            }
            if (this._ColorTable != null)
            {
                bool expanded = e.Node.Expanded;
                TreeExpandColorTable expandColorTable = this.GetExpandColorTable(e);
                if (expandColorTable == null)
                {
                    return null;
                }
                if (expanded)
                {
                    if (!e.IsMouseOver && (expandColorTable.CollapseBorder != null))
                    {
                        return expandColorTable.CollapseBorder.CreatePen();
                    }
                    if (e.IsMouseOver && (expandColorTable.CollapseMouseOverBorder != null))
                    {
                        return expandColorTable.CollapseMouseOverBorder.CreatePen();
                    }
                }
                else
                {
                    if (!e.IsMouseOver && (expandColorTable.ExpandBorder != null))
                    {
                        return expandColorTable.ExpandBorder.CreatePen();
                    }
                    if (e.IsMouseOver && (expandColorTable.ExpandMouseOverBorder != null))
                    {
                        return expandColorTable.ExpandMouseOverBorder.CreatePen();
                    }
                }
            }
            return null;
        }

        private TreeExpandColorTable GetExpandColorTable(NodeExpandPartRendererEventArgs e)
        {
            TreeExpandColorTable expandRectangle = null;
            if (e.ExpandButtonType == eExpandButtonType.Rectangle)
            {
                expandRectangle = this._ColorTable.ExpandRectangle;
            }
            else if (e.ExpandButtonType == eExpandButtonType.Triangle)
            {
                expandRectangle = this._ColorTable.ExpandTriangle;
            }
            else if (e.ExpandButtonType == eExpandButtonType.Ellipse)
            {
                expandRectangle = this._ColorTable.ExpandEllipse;
            }
            return expandRectangle;
        }

        protected Pen GetExpandPen(NodeExpandPartRendererEventArgs e)
        {
            if (!e.ExpandLineColor.IsEmpty)
            {
                return new Pen(e.ExpandLineColor, 1f);
            }
            TreeExpandColorTable expandColorTable = this.GetExpandColorTable(e);
            if (expandColorTable != null)
            {
                if (e.Node.Expanded)
                {
                    if (!e.IsMouseOver && (expandColorTable.CollapseForeground != null))
                    {
                        return expandColorTable.CollapseForeground.CreatePen(1);
                    }
                    if (e.IsMouseOver && (expandColorTable.CollapseMouseOverForeground != null))
                    {
                        return expandColorTable.CollapseMouseOverForeground.CreatePen(1);
                    }
                }
                else
                {
                    if (!e.IsMouseOver && (expandColorTable.ExpandForeground != null))
                    {
                        return expandColorTable.ExpandForeground.CreatePen(1);
                    }
                    if (e.IsMouseOver && (expandColorTable.ExpandMouseOverForeground != null))
                    {
                        return expandColorTable.ExpandMouseOverForeground.CreatePen(1);
                    }
                }
            }
            return this.GetBorderPen(e);
        }

        public TreeColorTable ColorTable
        {
            get => 
                this._ColorTable;
            set => 
                this._ColorTable = value;
        }
    }
}

