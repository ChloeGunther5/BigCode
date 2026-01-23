namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;

    internal class CellTileLayout : CellLayout
    {
        public CellTileLayout(LayoutSettings layoutSettings) : base(layoutSettings)
        {
        }

        public override Size LayoutCells(NodeLayoutContextInfo layoutInfo, int x, int y)
        {
            eCellLayout cellLayout = layoutInfo.CellLayout;
            if ((layoutInfo.ContextNode.CellLayout != layoutInfo.CellLayout) && (layoutInfo.ContextNode.CellLayout != eCellLayout.Default))
            {
                cellLayout = layoutInfo.ContextNode.CellLayout;
            }
            if (((cellLayout != eCellLayout.Default) || (layoutInfo.ContextNode.HasChildNodes && layoutInfo.IsViewGroupping)) || (layoutInfo.ContextNode.ImageAlignment != eCellPartAlignment.Default))
            {
                return base.LayoutCells(layoutInfo, x, y);
            }
            return this.TileLayout(layoutInfo, x, y);
        }

        protected virtual unsafe void LayoutSingleTileCell(LayoutCellInfo info)
        {
            Size empty = Size.Empty;
            Font font = info.Font;
            int fontHeight = info.FontHeight;
            int height = 0;
            if (info.LayoutStyle.Font != null)
            {
                font = info.LayoutStyle.Font;
                fontHeight = font.Height;
            }
            info.ContextCell.OnLayoutCell();
            if (info.ContextCell.Images.LargestImageSize.IsEmpty && this.HasImage(info.ContextCell))
            {
                info.ContextCell.Images.RefreshLargestImageSize();
            }
            if (info.ContextCell.HostedControl != null)
            {
                Size size = info.ContextCell.HostedControl.Size;
                if (!info.ContextCell.HostedControlSize.IsEmpty)
                {
                    size = info.ContextCell.HostedControlSize;
                }
                if (info.CellWidth == 0)
                {
                    empty = new Size(size.Width, size.Height);
                }
                else
                {
                    empty = new Size(info.CellWidth - ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle), size.Height);
                }
            }
            else if (info.ContextCell.HostedItem != null)
            {
                if (info.CellWidth != 0)
                {
                    info.ContextCell.HostedItem.WidthInternal = info.CellWidth;
                }
                info.ContextCell.HostedItem.RecalcSize();
                Size size = info.ContextCell.HostedItem.Size;
                if (info.CellWidth == 0)
                {
                    empty = new Size(size.Width, size.Height);
                }
                else
                {
                    int width = info.CellWidth - ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle);
                    empty = new Size(width, size.Height);
                    info.ContextCell.HostedItem.WidthInternal = width;
                }
            }
            else if (info.CellWidth != 0)
            {
                int width = (info.CellWidth - ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle)) - (info.ContextCell.Images.LargestImageSize.Width + ((info.ContextCell.Images.LargestImageSize.Width > 0) ? (base.ImageTextSpacing * 2) : 0));
                if (info.ContextCell.CheckBoxVisible)
                {
                    width -= base.CheckBoxSize.Width + (base.ImageTextSpacing * 2);
                }
                int num6 = fontHeight;
                if (!info.LayoutStyle.WordWrap && (info.ContextCell.TextMarkupBody == null))
                {
                    empty = new Size(width, num6);
                }
                else
                {
                    num6 = (((info.LayoutStyle.MaximumHeight - info.LayoutStyle.MarginTop) - info.LayoutStyle.MarginBottom) - info.LayoutStyle.PaddingTop) - info.LayoutStyle.PaddingBottom;
                    if (info.ContextCell.TextMarkupBody == null)
                    {
                        if (width > 0)
                        {
                            empty = (num6 <= 0) ? TextDrawing.MeasureString(info.Graphics, info.ContextCell.DisplayText, font, width, info.LayoutStyle.TextFormat) : TextDrawing.MeasureString(info.Graphics, info.ContextCell.DisplayText, font, new Size(width, num6), info.LayoutStyle.TextFormat);
                        }
                    }
                    else
                    {
                        Size availableSize = new Size(width, 1);
                        MarkupDrawContext d = new MarkupDrawContext(info.Graphics, font, Color.Empty, false);
                        info.ContextCell.TextMarkupBody.Measure(availableSize, d);
                        availableSize = info.ContextCell.TextMarkupBody.Bounds.Size;
                        availableSize.Width = width;
                        d.RightToLeft = !info.LeftToRight;
                        info.ContextCell.TextMarkupBody.Arrange(new Rectangle(0, 0, availableSize.Width, availableSize.Height), d);
                        empty = info.ContextCell.TextMarkupBody.Bounds.Size;
                    }
                }
            }
            else if (info.ContextCell.TextMarkupBody == null)
            {
                string displayText = info.ContextCell.DisplayText;
                if (displayText == "")
                {
                    if (info.ContextCell.Images.LargestImageSize.IsEmpty && !info.ContextCell.CheckBoxVisible)
                    {
                        empty = new Size(5, fontHeight);
                    }
                }
                else
                {
                    empty = (!info.LayoutStyle.WordWrap || (info.LayoutStyle.MaximumWidth <= 0)) ? (((info.ContextCell.Parent == null) || ((info.ContextCell.Parent.Style == null) || (!info.ContextCell.Parent.Style.WordWrap || (info.ContextCell.Parent.Style.MaximumWidth <= 0)))) ? TextDrawing.MeasureString(info.Graphics, displayText, font, 0, eTextFormat.LeftAndRightPadding | eTextFormat.NoPrefix) : TextDrawing.MeasureString(info.Graphics, displayText, font, info.ContextCell.Parent.Style.MaximumWidth)) : TextDrawing.MeasureString(info.Graphics, displayText, font, info.LayoutStyle.MaximumWidth);
                    if (!BarFunctions.IsVista && BarUtilities.UseTextRenderer)
                    {
                        Size* sizePtr1 = &empty;
                        sizePtr1.Width += 4;
                    }
                }
            }
            else
            {
                Size availableSize = new Size(0x640, 1);
                if (info.LayoutStyle.WordWrap && (info.LayoutStyle.MaximumWidth > 0))
                {
                    availableSize.Width = info.LayoutStyle.MaximumWidth;
                }
                else if ((info.ContextCell.Parent != null) && ((info.ContextCell.Parent.Style != null) && (info.ContextCell.Parent.Style.WordWrap && (info.ContextCell.Parent.Style.MaximumWidth > 0))))
                {
                    availableSize.Width = info.ContextCell.Parent.Style.MaximumWidth;
                }
                MarkupDrawContext d = new MarkupDrawContext(info.Graphics, font, Color.Empty, false);
                info.ContextCell.TextMarkupBody.Measure(availableSize, d);
                availableSize = info.ContextCell.TextMarkupBody.Bounds.Size;
                d.RightToLeft = !info.LeftToRight;
                info.ContextCell.TextMarkupBody.Arrange(new Rectangle(0, 0, availableSize.Width, availableSize.Height), d);
                empty = info.ContextCell.TextMarkupBody.Bounds.Size;
            }
            info.ContextCell.WordWrap = info.LayoutStyle.WordWrap;
            height = (int) Math.Max((double) height, Math.Ceiling((double) empty.Height));
            if (info.VerticalPartAlignment)
            {
                if (info.ContextCell.Images.LargestImageSize.Height > 0)
                {
                    height += info.ContextCell.Images.LargestImageSize.Height + base.ImageTextSpacing;
                }
                if (info.ContextCell.CheckBoxVisible)
                {
                    height += base.CheckBoxSize.Height + base.ImageCheckBoxSpacing;
                }
            }
            else
            {
                if (info.ContextCell.Images.LargestImageSize.Height > height)
                {
                    height = info.ContextCell.Images.LargestImageSize.Height;
                }
                if (info.ContextCell.CheckBoxVisible && (base.CheckBoxSize.Height > height))
                {
                    height = base.CheckBoxSize.Height;
                }
            }
            Rectangle boundingRectangle = new Rectangle(info.Left + ElementStyleLayout.LeftWhiteSpace(info.LayoutStyle), info.Top + ElementStyleLayout.TopWhiteSpace(info.LayoutStyle), info.CellWidth, height);
            if (boundingRectangle.Width == 0)
            {
                if (info.VerticalPartAlignment)
                {
                    boundingRectangle.Width = (int) Math.Ceiling((double) empty.Width);
                    if (info.ContextCell.Images.LargestImageSize.Width > boundingRectangle.Width)
                    {
                        boundingRectangle.Width = info.ContextCell.Images.LargestImageSize.Width + base.ImageTextSpacing;
                    }
                    if (info.ContextCell.CheckBoxVisible && (base.CheckBoxSize.Width > boundingRectangle.Width))
                    {
                        Rectangle* rectanglePtr1 = &boundingRectangle;
                        rectanglePtr1.Width += base.CheckBoxSize.Width + base.ImageTextSpacing;
                    }
                }
                else
                {
                    boundingRectangle.Width = (int) Math.Ceiling((double) empty.Width);
                    if (info.ContextCell.Images.LargestImageSize.Width > 0)
                    {
                        Rectangle* rectanglePtr2 = &boundingRectangle;
                        rectanglePtr2.Width += info.ContextCell.Images.LargestImageSize.Width + base.ImageTextSpacing;
                    }
                    if (info.ContextCell.CheckBoxVisible)
                    {
                        Rectangle* rectanglePtr3 = &boundingRectangle;
                        rectanglePtr3.Width += base.CheckBoxSize.Width + base.ImageTextSpacing;
                    }
                }
            }
            Rectangle bounds = new Rectangle(info.Left, info.Top, info.CellWidth, (((boundingRectangle.Height + info.LayoutStyle.MarginTop) + info.LayoutStyle.MarginBottom) + info.LayoutStyle.PaddingTop) + info.LayoutStyle.PaddingBottom) {
                Width = boundingRectangle.Width + ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle)
            };
            info.ContextCell.SetBounds(bounds);
            if (!info.ContextCell.CheckBoxVisible || (bounds.Width < base.CheckBoxSize.Width))
            {
                info.ContextCell.SetCheckBoxBounds(Rectangle.Empty);
            }
            else
            {
                FastReport.DevComponents.AdvTree.eVerticalAlign checkBoxVerticalAlign = GetCheckBoxVerticalAlign(info.ContextCell.CheckBoxAlignment, info.View);
                FastReport.DevComponents.AdvTree.eHorizontalAlign horizAlign = GetCheckBoxHorizontalAlign(info.ContextCell.CheckBoxAlignment, info.LeftToRight, info.View);
                if ((horizAlign == FastReport.DevComponents.AdvTree.eHorizontalAlign.Center) && (!string.IsNullOrEmpty(info.ContextCell.Text) || !info.ContextCell.Images.LargestImageSize.IsEmpty))
                {
                    horizAlign = FastReport.DevComponents.AdvTree.eHorizontalAlign.Left;
                }
                if (info.VerticalPartAlignment)
                {
                    info.ContextCell.SetCheckBoxBounds(base.AlignContentVertical(base.CheckBoxSize, ref boundingRectangle, horizAlign, checkBoxVerticalAlign, base.ImageTextSpacing));
                }
                else
                {
                    info.ContextCell.SetCheckBoxBounds(base.AlignContent(base.CheckBoxSize, ref boundingRectangle, horizAlign, checkBoxVerticalAlign, base.ImageTextSpacing));
                }
            }
            if (info.ContextCell.Images.LargestImageSize.IsEmpty || (bounds.Width < info.ContextCell.Images.LargestImageSize.Width))
            {
                info.ContextCell.SetImageBounds(Rectangle.Empty);
            }
            else
            {
                FastReport.DevComponents.AdvTree.eVerticalAlign verticalAlign = GetVerticalAlign(info.ContextCell.ImageAlignment, info.View);
                FastReport.DevComponents.AdvTree.eHorizontalAlign horizAlign = GetHorizontalAlign(info.ContextCell.ImageAlignment, info.LeftToRight, info.View);
                if ((horizAlign == FastReport.DevComponents.AdvTree.eHorizontalAlign.Center) && (!string.IsNullOrEmpty(info.ContextCell.Text) || info.ContextCell.CheckBoxVisible))
                {
                    horizAlign = FastReport.DevComponents.AdvTree.eHorizontalAlign.Left;
                }
                if (info.VerticalPartAlignment)
                {
                    info.ContextCell.SetImageBounds(base.AlignContentVertical(info.ContextCell.Images.LargestImageSize, ref boundingRectangle, horizAlign, verticalAlign, base.ImageTextSpacing));
                }
                else
                {
                    info.ContextCell.SetImageBounds(base.AlignContent(info.ContextCell.Images.LargestImageSize, ref boundingRectangle, horizAlign, verticalAlign, base.ImageTextSpacing));
                }
            }
            if (empty.IsEmpty)
            {
                info.ContextCell.TextContentBounds = Rectangle.Empty;
            }
            else
            {
                if (info.CellWidth > 0)
                {
                    Rectangle* rectanglePtr4 = &boundingRectangle;
                    rectanglePtr4.Width -= 2;
                }
                if ((info.View == eView.Tile) && (info.CellIndex == 0))
                {
                    info.ContextCell.TextContentBounds = new Rectangle(boundingRectangle.X, boundingRectangle.Y, empty.Width, empty.Height + 1);
                }
                else
                {
                    info.ContextCell.TextContentBounds = boundingRectangle;
                }
            }
        }

        private Size TileLayout(NodeLayoutContextInfo layoutInfo, int x, int y)
        {
            Node contextNode = layoutInfo.ContextNode;
            int num = 0;
            int width = 0;
            int height = 0;
            Size tileSize = layoutInfo.TileSize;
            int num4 = 0;
            int count = contextNode.Cells.Count;
            bool flag = false;
            for (int i = 0; i < count; i++)
            {
                Cell cell = contextNode.Cells[i];
                bool visible = !flag;
                LayoutCellInfo layoutCellInfo = this.GetLayoutCellInfo();
                layoutCellInfo.Top = y;
                layoutCellInfo.Left = x;
                layoutCellInfo.CellWidth = tileSize.Width;
                layoutCellInfo.ContextCell = cell;
                layoutCellInfo.Graphics = layoutInfo.Graphics;
                layoutCellInfo.LeftToRight = layoutInfo.LeftToRight;
                layoutCellInfo.Font = layoutInfo.DefaultFont;
                layoutCellInfo.View = layoutInfo.View;
                layoutCellInfo.CellIndex = i;
                if (cell.Layout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = cell.Layout == eCellPartLayout.Vertical;
                }
                else if (layoutInfo.CellPartLayout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = layoutInfo.CellPartLayout == eCellPartLayout.Vertical;
                }
                layoutCellInfo.LayoutStyle = (cell.StyleNormal == null) ? layoutInfo.DefaultCellStyle : cell.StyleNormal;
                this.LayoutSingleTileCell(layoutCellInfo);
                if (visible && (((y + cell.BoundsRelative.Height) > tileSize.Height) && (i > 0)))
                {
                    flag = true;
                    visible = false;
                }
                cell.SetVisible(visible);
                if (visible)
                {
                    num4++;
                    y += cell.BoundsRelative.Height;
                    num += cell.BoundsRelative.Height;
                    if (cell.BoundsRelative.Height > 0)
                    {
                        y += base.CellVerticalSpacing;
                        num += base.CellVerticalSpacing;
                    }
                    if (cell.BoundsRelative.Width > width)
                    {
                        width = cell.BoundsRelative.Width;
                    }
                    if (i != 0)
                    {
                        height = Math.Max(height, num);
                    }
                    else
                    {
                        height += cell.BoundsRelative.Height;
                        if (cell.BoundsRelative.Height > 0)
                        {
                            height += base.CellVerticalSpacing;
                        }
                    }
                    if ((i == 0) && (!cell.Images.LargestImageSize.IsEmpty && (count > 1)))
                    {
                        x = !cell.TextContentBounds.IsEmpty ? (x + (cell.TextContentBounds.X - x)) : (x + (cell.Images.LargestImageSize.Width + base.ImageTextSpacing));
                        tileSize.Width = cell.TextContentBounds.Width;
                        num = (num - cell.BoundsRelative.Height) + cell.TextContentBounds.Height;
                        y -= cell.BoundsRelative.Height;
                        y += cell.TextContentBounds.Height;
                    }
                }
            }
            y -= base.CellVerticalSpacing;
            num -= base.CellVerticalSpacing;
            height -= base.CellVerticalSpacing;
            if ((contextNode.Cells[0].BoundsRelative.Height <= num) || contextNode.Cells[0].Images.LargestImageSize.IsEmpty)
            {
                if (num4 == 1)
                {
                    Rectangle textContentBounds = contextNode.Cells[0].TextContentBounds;
                    contextNode.Cells[0].TextContentBounds = new Rectangle(textContentBounds.X, textContentBounds.Y, textContentBounds.Width, contextNode.Cells[0].BoundsRelative.Height);
                }
            }
            else
            {
                int num7 = ((height - num) / num4) / 2;
                if (num7 > 0)
                {
                    foreach (Cell cell2 in contextNode.Cells)
                    {
                        if (cell2.IsVisible)
                        {
                            cell2.TextContentBounds = new Rectangle(cell2.TextContentBounds.X, cell2.TextContentBounds.Y + num7, cell2.TextContentBounds.Width, cell2.TextContentBounds.Height);
                        }
                    }
                }
            }
            if (width < layoutInfo.TileSize.Width)
            {
                width = layoutInfo.TileSize.Width;
            }
            if (height < layoutInfo.TileSize.Height)
            {
                height = layoutInfo.TileSize.Height;
            }
            return new Size(width, height);
        }
    }
}

