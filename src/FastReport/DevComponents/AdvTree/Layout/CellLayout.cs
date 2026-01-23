namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;

    internal class CellLayout
    {
        private FastReport.DevComponents.AdvTree.Layout.LayoutSettings _LayoutSettings;
        private Size _CheckBoxSize = new Size(12, 12);
        private LayoutCellInfo m_LayoutCellInfo;

        public CellLayout(FastReport.DevComponents.AdvTree.Layout.LayoutSettings layoutSettings)
        {
            this._LayoutSettings = layoutSettings;
        }

        protected Rectangle AlignContent(Size contentSize, ref Rectangle boundingRectangle, FastReport.DevComponents.AdvTree.eHorizontalAlign horizAlign, FastReport.DevComponents.AdvTree.eVerticalAlign vertAlign, int contentSpacing)
        {
            Rectangle rectangle = new Rectangle(Point.Empty, contentSize);
            switch (horizAlign)
            {
                case FastReport.DevComponents.AdvTree.eHorizontalAlign.Center:
                    rectangle.X = boundingRectangle.X + ((boundingRectangle.Width - rectangle.Width) / 2);
                    break;

                case FastReport.DevComponents.AdvTree.eHorizontalAlign.Right:
                    rectangle.X = boundingRectangle.Right - rectangle.Width;
                    boundingRectangle.Width -= rectangle.Width + contentSpacing;
                    break;

                default:
                    rectangle.X = boundingRectangle.X;
                    boundingRectangle.X = rectangle.Right + contentSpacing;
                    boundingRectangle.Width -= rectangle.Width + contentSpacing;
                    break;
            }
            switch (vertAlign)
            {
                case FastReport.DevComponents.AdvTree.eVerticalAlign.Top:
                    rectangle.Y = boundingRectangle.Y;
                    break;

                case FastReport.DevComponents.AdvTree.eVerticalAlign.Middle:
                    rectangle.Y = boundingRectangle.Y + ((boundingRectangle.Height - rectangle.Height) / 2);
                    break;

                case FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom:
                    rectangle.Y = boundingRectangle.Bottom - rectangle.Height;
                    break;

                default:
                    break;
            }
            return rectangle;
        }

        protected Rectangle AlignContentVertical(Size contentSize, ref Rectangle boundingRectangle, FastReport.DevComponents.AdvTree.eHorizontalAlign horizAlign, FastReport.DevComponents.AdvTree.eVerticalAlign vertAlign, int contentSpacing)
        {
            Rectangle rectangle = new Rectangle(Point.Empty, contentSize);
            switch (horizAlign)
            {
                case FastReport.DevComponents.AdvTree.eHorizontalAlign.Left:
                    rectangle.X = boundingRectangle.X;
                    break;

                case FastReport.DevComponents.AdvTree.eHorizontalAlign.Center:
                    rectangle.X = boundingRectangle.X + ((boundingRectangle.Width - rectangle.Width) / 2);
                    break;

                case FastReport.DevComponents.AdvTree.eHorizontalAlign.Right:
                    rectangle.X = boundingRectangle.Right - rectangle.Width;
                    break;

                default:
                    break;
            }
            if (vertAlign == FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom)
            {
                rectangle.Y = boundingRectangle.Bottom - rectangle.Height;
                boundingRectangle.Height -= rectangle.Height + contentSpacing;
            }
            else
            {
                rectangle.Y = boundingRectangle.Y;
                boundingRectangle.Y = rectangle.Bottom + contentSpacing;
                boundingRectangle.Height -= rectangle.Height + contentSpacing;
            }
            return rectangle;
        }

        public static FastReport.DevComponents.AdvTree.eHorizontalAlign GetCheckBoxHorizontalAlign(eCellPartAlignment align, bool leftToRight, eView view)
        {
            if (align == eCellPartAlignment.Default)
            {
                if (view == eView.Tree)
                {
                    align = eCellPartAlignment.NearCenter;
                }
                else if (view == eView.Tile)
                {
                    align = eCellPartAlignment.NearCenter;
                }
            }
            if ((((align == eCellPartAlignment.NearBottom) || ((align == eCellPartAlignment.NearCenter) || (align == eCellPartAlignment.NearTop))) && leftToRight) || (((align == eCellPartAlignment.FarBottom) || ((align == eCellPartAlignment.FarCenter) || (align == eCellPartAlignment.FarTop))) && !leftToRight))
            {
                return FastReport.DevComponents.AdvTree.eHorizontalAlign.Left;
            }
            return (((align == eCellPartAlignment.CenterBottom) || (align == eCellPartAlignment.CenterTop)) ? FastReport.DevComponents.AdvTree.eHorizontalAlign.Center : FastReport.DevComponents.AdvTree.eHorizontalAlign.Right);
        }

        public static FastReport.DevComponents.AdvTree.eVerticalAlign GetCheckBoxVerticalAlign(eCellPartAlignment align, eView view)
        {
            if (align == eCellPartAlignment.Default)
            {
                if (view == eView.Tree)
                {
                    align = eCellPartAlignment.NearCenter;
                }
                else if (view == eView.Tile)
                {
                    align = eCellPartAlignment.NearCenter;
                }
            }
            FastReport.DevComponents.AdvTree.eVerticalAlign middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Middle;
            switch (align)
            {
                case eCellPartAlignment.NearTop:
                case eCellPartAlignment.CenterTop:
                case eCellPartAlignment.FarTop:
                    middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Top;
                    break;

                case eCellPartAlignment.NearBottom:
                case eCellPartAlignment.CenterBottom:
                case eCellPartAlignment.FarBottom:
                    middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom;
                    break;

                default:
                    break;
            }
            return middle;
        }

        public static FastReport.DevComponents.AdvTree.eHorizontalAlign GetHorizontalAlign(eCellPartAlignment align, bool leftToRight, eView view)
        {
            if (align == eCellPartAlignment.Default)
            {
                if (view == eView.Tree)
                {
                    align = eCellPartAlignment.NearCenter;
                }
                else if (view == eView.Tile)
                {
                    align = eCellPartAlignment.NearCenter;
                }
            }
            if ((((align == eCellPartAlignment.NearBottom) || ((align == eCellPartAlignment.NearCenter) || (align == eCellPartAlignment.NearTop))) && leftToRight) || (((align == eCellPartAlignment.FarBottom) || ((align == eCellPartAlignment.FarCenter) || (align == eCellPartAlignment.FarTop))) && !leftToRight))
            {
                return FastReport.DevComponents.AdvTree.eHorizontalAlign.Left;
            }
            return (((align == eCellPartAlignment.CenterBottom) || (align == eCellPartAlignment.CenterTop)) ? FastReport.DevComponents.AdvTree.eHorizontalAlign.Center : FastReport.DevComponents.AdvTree.eHorizontalAlign.Right);
        }

        protected virtual LayoutCellInfo GetLayoutCellInfo()
        {
            this.m_LayoutCellInfo ??= new LayoutCellInfo();
            return this.m_LayoutCellInfo;
        }

        public static FastReport.DevComponents.AdvTree.eVerticalAlign GetVerticalAlign(eCellPartAlignment align, eView view)
        {
            if (align == eCellPartAlignment.Default)
            {
                if (view == eView.Tree)
                {
                    align = eCellPartAlignment.NearCenter;
                }
                else if (view == eView.Tile)
                {
                    align = eCellPartAlignment.NearCenter;
                }
            }
            FastReport.DevComponents.AdvTree.eVerticalAlign middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Middle;
            switch (align)
            {
                case eCellPartAlignment.NearTop:
                case eCellPartAlignment.CenterTop:
                case eCellPartAlignment.FarTop:
                    middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Top;
                    break;

                case eCellPartAlignment.NearBottom:
                case eCellPartAlignment.CenterBottom:
                case eCellPartAlignment.FarBottom:
                    middle = FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom;
                    break;

                default:
                    break;
            }
            return middle;
        }

        protected virtual bool HasImage(Cell cell) => 
            (cell.Images.Image != null) || ((cell.Images.ImageIndex >= 0) || !string.IsNullOrEmpty(cell.Images.ImageKey));

        public virtual Size LayoutCells(NodeLayoutContextInfo layoutInfo, int x, int y)
        {
            eCellLayout cellLayout = layoutInfo.CellLayout;
            if ((layoutInfo.ContextNode.CellLayout != layoutInfo.CellLayout) && (layoutInfo.ContextNode.CellLayout != eCellLayout.Default))
            {
                cellLayout = layoutInfo.ContextNode.CellLayout;
            }
            if (((cellLayout == eCellLayout.Horizontal) || ((cellLayout == eCellLayout.Default) && (layoutInfo.View == eView.Tree))) || ((layoutInfo.View == eView.Tile) && (layoutInfo.IsViewGroupping && layoutInfo.ContextNode.HasChildNodes)))
            {
                return this.LayoutCellsHorizontal(layoutInfo, x, y);
            }
            return this.LayoutCellsVertical(layoutInfo, x, y);
        }

        protected virtual Size LayoutCellsHorizontal(NodeLayoutContextInfo layoutInfo, int x, int y)
        {
            Node contextNode = layoutInfo.ContextNode;
            int height = 0;
            int num2 = 0;
            bool flag = false;
            int count = contextNode.Cells.Count;
            bool flag2 = true;
            int num4 = 0;
            for (int i = 0; i < count; i++)
            {
                Cell cell = null;
                cell = ((layoutInfo.ChildColumns == null) || (layoutInfo.ChildColumns.ColumnInfo.Count != count)) ? ((layoutInfo.DefaultColumns.ColumnInfo.Count != count) ? contextNode.Cells[i] : contextNode.Cells[layoutInfo.DefaultColumns.ColumnInfo[i].AbsoluteIndex]) : contextNode.Cells[layoutInfo.ChildColumns.ColumnInfo[i].AbsoluteIndex];
                bool visible = true;
                LayoutCellInfo layoutCellInfo = this.GetLayoutCellInfo();
                layoutCellInfo.View = layoutInfo.View;
                layoutCellInfo.Top = y;
                layoutCellInfo.Left = x;
                layoutCellInfo.CellWidth = 0;
                layoutCellInfo.CellHeight = 0;
                layoutCellInfo.ContextCell = cell;
                layoutCellInfo.Graphics = layoutInfo.Graphics;
                layoutCellInfo.LeftToRight = layoutInfo.LeftToRight;
                layoutCellInfo.Font = layoutInfo.DefaultFont;
                if (cell.Layout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = cell.Layout == eCellPartLayout.Vertical;
                }
                else if (layoutInfo.CellPartLayout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = layoutInfo.CellPartLayout == eCellPartLayout.Vertical;
                }
                ColumnInfo info2 = null;
                if (((layoutInfo.DefaultColumns.ColumnInfo.Count <= 0) && ((layoutInfo.ChildColumns == null) || (layoutInfo.ChildColumns.ColumnInfo.Count <= 0))) || ((contextNode.Cells.Count <= 1) && ((contextNode.Cells.Count != layoutInfo.DefaultColumns.ColumnInfo.Count) && ((layoutInfo.ChildColumns == null) || (layoutInfo.ChildColumns.ColumnInfo.Count != contextNode.Cells.Count)))))
                {
                    if (layoutInfo.View == eView.Tile)
                    {
                        if (layoutInfo.IsViewGroupping && contextNode.HasChildNodes)
                        {
                            layoutCellInfo.CellWidth = ((layoutInfo.ClientRectangle.Width - layoutInfo.Left) - layoutInfo.ExpandPartWidth) - 1;
                        }
                        else
                        {
                            layoutCellInfo.CellWidth = layoutInfo.TileSize.Width;
                            layoutCellInfo.CellHeight = layoutInfo.TileSize.Height;
                        }
                    }
                }
                else
                {
                    bool flag4 = false;
                    if ((layoutInfo.ChildColumns != null) && ((layoutInfo.ChildColumns.ColumnInfo.Count > 0) && (i < layoutInfo.ChildColumns.ColumnInfo.Count)))
                    {
                        info2 = layoutInfo.ChildColumns.ColumnInfo[i];
                    }
                    else if (i < layoutInfo.DefaultColumns.ColumnInfo.Count)
                    {
                        info2 = layoutInfo.DefaultColumns.ColumnInfo[i];
                        flag4 = true;
                    }
                    if (info2 != null)
                    {
                        visible = info2.Visible;
                        if (info2.AutoSize && (cell.HostedControl == null))
                        {
                            layoutCellInfo.CellWidth = 0;
                        }
                        else
                        {
                            layoutCellInfo.CellWidth = info2.Width;
                            if (flag4 && ((layoutCellInfo.CellWidth > 0) && (num4 < (layoutInfo.Left + x))))
                            {
                                layoutCellInfo.CellWidth = Math.Max(-1, layoutCellInfo.CellWidth - ((layoutInfo.Left + x) - num4));
                                layoutCellInfo.CellWidth ??= -1;
                            }
                            num4 += info2.Width + this.LayoutSettings.CellHorizontalSpacing;
                        }
                    }
                }
                if (cell.StyleNormal != null)
                {
                    layoutCellInfo.LayoutStyle = cell.StyleNormal;
                }
                else if (layoutInfo.ContextNode.Style == null)
                {
                    layoutCellInfo.LayoutStyle = layoutInfo.DefaultCellStyle;
                }
                else
                {
                    ElementStyle style = layoutInfo.DefaultCellStyle.Copy();
                    style.ApplyStyle(layoutInfo.ContextNode.Style);
                    layoutCellInfo.LayoutStyle = style;
                }
                this.LayoutSingleCell(layoutCellInfo);
                cell.SetVisible(visible);
                if (visible)
                {
                    if ((info2 != null) && (info2.AutoSize && (cell.HostedControl == null)))
                    {
                        info2.MaxWidth = ((info2.ColumnHeader.Parent.ParentNode != null) || !flag2) ? Math.Max(info2.MaxWidth, cell.BoundsRelative.Width + this.LayoutSettings.CellHorizontalSpacing) : Math.Max(info2.MaxWidth, (cell.BoundsRelative.Width + (layoutInfo.Left + x)) + this.LayoutSettings.CellHorizontalSpacing);
                    }
                    x += Math.Max(0, cell.BoundsRelative.Width);
                    num2 += Math.Max(0, cell.BoundsRelative.Width);
                    x += this.LayoutSettings.CellHorizontalSpacing;
                    num2 += this.LayoutSettings.CellHorizontalSpacing;
                    if (cell.BoundsRelative.Height <= height)
                    {
                        if (!flag2 && ((cell.BoundsRelative.Height < height) && !cell.TextContentBounds.IsEmpty))
                        {
                            flag = true;
                        }
                    }
                    else
                    {
                        if (height != 0)
                        {
                            flag = true;
                        }
                        height = cell.BoundsRelative.Height;
                    }
                    flag2 = false;
                }
            }
            if (flag)
            {
                for (int j = 0; j < contextNode.Cells.Count; j++)
                {
                    Cell cell2 = contextNode.Cells[j];
                    Rectangle boundsRelative = cell2.BoundsRelative;
                    if ((boundsRelative.Height != height) && !cell2.TextContentBounds.IsEmpty)
                    {
                        cell2.TextContentBounds = new Rectangle(cell2.TextContentBounds.X, cell2.TextContentBounds.Y, cell2.TextContentBounds.Width, cell2.TextContentBounds.Height + (height - cell2.BoundsRelative.Height));
                        int num7 = height - cell2.BoundsRelative.Height;
                        if (!cell2.CheckBoxBoundsRelative.IsEmpty)
                        {
                            FastReport.DevComponents.AdvTree.eVerticalAlign checkBoxVerticalAlign = GetCheckBoxVerticalAlign(cell2.CheckBoxAlignment, layoutInfo.View);
                            if (checkBoxVerticalAlign == FastReport.DevComponents.AdvTree.eVerticalAlign.Middle)
                            {
                                cell2.SetCheckBoxBounds(new Rectangle(cell2.CheckBoxBoundsRelative.X, cell2.CheckBoxBoundsRelative.Y + ((int) Math.Ceiling((double) (((double) num7) / 2.0))), cell2.CheckBoxBoundsRelative.Width, cell2.CheckBoxBoundsRelative.Height));
                            }
                            if (checkBoxVerticalAlign == FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom)
                            {
                                cell2.SetCheckBoxBounds(new Rectangle(cell2.CheckBoxBoundsRelative.X, cell2.CheckBoxBoundsRelative.Y + num7, cell2.CheckBoxBoundsRelative.Width, cell2.CheckBoxBoundsRelative.Height));
                            }
                        }
                        if (!cell2.ImageBoundsRelative.IsEmpty)
                        {
                            FastReport.DevComponents.AdvTree.eVerticalAlign verticalAlign = GetVerticalAlign(cell2.ImageAlignment, layoutInfo.View);
                            if (verticalAlign == FastReport.DevComponents.AdvTree.eVerticalAlign.Middle)
                            {
                                cell2.SetImageBounds(new Rectangle(cell2.ImageBoundsRelative.X, cell2.ImageBoundsRelative.Y + ((int) Math.Ceiling((double) (((double) num7) / 2.0))), cell2.ImageBoundsRelative.Width, cell2.ImageBoundsRelative.Height));
                            }
                            else if (verticalAlign == FastReport.DevComponents.AdvTree.eVerticalAlign.Bottom)
                            {
                                cell2.SetImageBounds(new Rectangle(cell2.ImageBoundsRelative.X, cell2.ImageBoundsRelative.Y + num7, cell2.ImageBoundsRelative.Width, cell2.ImageBoundsRelative.Height));
                            }
                        }
                        cell2.SetBounds(new Rectangle(cell2.BoundsRelative.X, cell2.BoundsRelative.Y, cell2.BoundsRelative.Width, height));
                    }
                }
            }
            x -= this.LayoutSettings.CellHorizontalSpacing;
            return new Size(num2 - this.LayoutSettings.CellHorizontalSpacing, height);
        }

        protected virtual Size LayoutCellsVertical(NodeLayoutContextInfo layoutInfo, int x, int y)
        {
            Node contextNode = layoutInfo.ContextNode;
            int height = 0;
            int width = 0;
            FastReport.DevComponents.AdvTree.eHorizontalAlign verticalCellLayoutAlignment = contextNode.VerticalCellLayoutAlignment;
            int num3 = 0;
            int count = contextNode.Cells.Count;
            for (int i = 0; i < count; i++)
            {
                Cell cell = null;
                cell = ((layoutInfo.ChildColumns == null) || (layoutInfo.ChildColumns.ColumnInfo.Count != count)) ? ((layoutInfo.DefaultColumns.ColumnInfo.Count != count) ? contextNode.Cells[i] : contextNode.Cells[layoutInfo.DefaultColumns.ColumnInfo[i].AbsoluteIndex]) : contextNode.Cells[layoutInfo.ChildColumns.ColumnInfo[i].AbsoluteIndex];
                bool visible = true;
                LayoutCellInfo layoutCellInfo = this.GetLayoutCellInfo();
                layoutCellInfo.Top = y;
                layoutCellInfo.Left = x;
                layoutCellInfo.CellWidth = 0;
                layoutCellInfo.ContextCell = cell;
                layoutCellInfo.Graphics = layoutInfo.Graphics;
                layoutCellInfo.LeftToRight = layoutInfo.LeftToRight;
                layoutCellInfo.Font = layoutInfo.DefaultFont;
                if (cell.Layout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = cell.Layout == eCellPartLayout.Vertical;
                }
                else if (layoutInfo.CellPartLayout != eCellPartLayout.Default)
                {
                    layoutCellInfo.VerticalPartAlignment = layoutInfo.CellPartLayout == eCellPartLayout.Vertical;
                }
                if ((layoutInfo.DefaultColumns.ColumnInfo.Count > 0) || ((layoutInfo.ChildColumns != null) && (layoutInfo.ChildColumns.ColumnInfo.Count > 0)))
                {
                    ColumnInfo info2 = null;
                    info2 = ((layoutInfo.ChildColumns == null) || (layoutInfo.ChildColumns.ColumnInfo.Count <= 0)) ? layoutInfo.DefaultColumns.ColumnInfo[i] : layoutInfo.ChildColumns.ColumnInfo[i];
                    visible = info2.Visible;
                    layoutCellInfo.CellWidth = info2.Width;
                }
                else if (layoutInfo.View == eView.Tile)
                {
                    layoutCellInfo.CellWidth = layoutInfo.TileSize.Width;
                    layoutCellInfo.CellHeight = layoutInfo.TileSize.Height;
                }
                layoutCellInfo.LayoutStyle = (cell.StyleNormal == null) ? layoutInfo.DefaultCellStyle : cell.StyleNormal;
                this.LayoutSingleCell(layoutCellInfo);
                cell.SetVisible(visible);
                if (visible)
                {
                    num3++;
                    y += cell.BoundsRelative.Height;
                    height += cell.BoundsRelative.Height;
                    if (cell.BoundsRelative.Height > 0)
                    {
                        y += this.CellVerticalSpacing;
                        height += this.CellVerticalSpacing;
                    }
                    if (cell.BoundsRelative.Width > width)
                    {
                        width = cell.BoundsRelative.Width;
                    }
                }
            }
            y -= this.CellVerticalSpacing;
            height -= this.CellVerticalSpacing;
            if ((verticalCellLayoutAlignment != FastReport.DevComponents.AdvTree.eHorizontalAlign.Left) && (num3 > 1))
            {
                foreach (Cell cell2 in contextNode.Cells)
                {
                    if (cell2.IsVisible)
                    {
                        if (verticalCellLayoutAlignment == FastReport.DevComponents.AdvTree.eHorizontalAlign.Center)
                        {
                            this.Offset(cell2, (width - cell2.BoundsRelative.Width) / 2, 0);
                            continue;
                        }
                        this.Offset(cell2, width - cell2.BoundsRelative.Width, 0);
                    }
                }
            }
            return new Size(width, height);
        }

        protected virtual unsafe void LayoutSingleCell(LayoutCellInfo info)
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
            else
            {
                string displayText = info.ContextCell.DisplayText;
                if (info.CellWidth == 0)
                {
                    if (info.ContextCell.TextMarkupBody == null)
                    {
                        string text = displayText;
                        if (text == "")
                        {
                            if (info.ContextCell.Images.LargestImageSize.IsEmpty && !info.ContextCell.CheckBoxVisible)
                            {
                                empty = new Size(5, fontHeight);
                            }
                        }
                        else
                        {
                            empty = (!info.LayoutStyle.WordWrap || (info.LayoutStyle.MaximumWidth <= 0)) ? (((info.ContextCell.Parent == null) || ((info.ContextCell.Parent.Style == null) || (!info.ContextCell.Parent.Style.WordWrap || (info.ContextCell.Parent.Style.MaximumWidth <= 0)))) ? TextDrawing.MeasureString(info.Graphics, text, font, 0, eTextFormat.LeftAndRightPadding | eTextFormat.NoPrefix) : TextDrawing.MeasureString(info.Graphics, text, font, info.ContextCell.Parent.Style.MaximumWidth)) : TextDrawing.MeasureString(info.Graphics, text, font, info.LayoutStyle.MaximumWidth);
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
                }
                else
                {
                    int width = (info.CellWidth - ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle)) - (info.ContextCell.Images.LargestImageSize.Width + ((info.ContextCell.Images.LargestImageSize.Width > 0) ? (this.ImageTextSpacing * 2) : 0));
                    if (info.ContextCell.CheckBoxVisible)
                    {
                        width -= this.CheckBoxSize.Width + (this.ImageTextSpacing * 2);
                    }
                    int num6 = fontHeight;
                    if (!info.LayoutStyle.WordWrap && (info.ContextCell.TextMarkupBody == null))
                    {
                        empty = new Size(width, num6);
                    }
                    else
                    {
                        num6 = (((info.LayoutStyle.MaximumHeight - info.LayoutStyle.MarginTop) - info.LayoutStyle.MarginBottom) - info.LayoutStyle.PaddingTop) - info.LayoutStyle.PaddingBottom;
                        if (info.ContextCell.TextMarkupBody != null)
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
                        else if (width > 0)
                        {
                            if (num6 > 0)
                            {
                                empty = TextDrawing.MeasureString(info.Graphics, displayText, font, new Size(width, num6), info.LayoutStyle.TextFormat);
                                empty.Height ??= num6;
                            }
                            else if (!string.IsNullOrEmpty(displayText))
                            {
                                empty = TextDrawing.MeasureString(info.Graphics, displayText, font, width, info.LayoutStyle.TextFormat);
                            }
                            else
                            {
                                empty = new Size(width, fontHeight);
                            }
                        }
                    }
                }
            }
            info.ContextCell.WordWrap = info.LayoutStyle.WordWrap;
            height = (int) Math.Max((double) height, Math.Ceiling((double) empty.Height));
            if (info.VerticalPartAlignment)
            {
                if (info.ContextCell.Images.LargestImageSize.Height > 0)
                {
                    height += info.ContextCell.Images.LargestImageSize.Height + this.ImageTextSpacing;
                }
                if (info.ContextCell.CheckBoxVisible)
                {
                    height += this.CheckBoxSize.Height + this.ImageCheckBoxSpacing;
                }
            }
            else
            {
                if (info.ContextCell.Images.LargestImageSize.Height > height)
                {
                    height = info.ContextCell.Images.LargestImageSize.Height;
                }
                if (info.ContextCell.CheckBoxVisible && (this.CheckBoxSize.Height > height))
                {
                    height = this.CheckBoxSize.Height;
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
                        boundingRectangle.Width = info.ContextCell.Images.LargestImageSize.Width + this.ImageTextSpacing;
                    }
                    if (info.ContextCell.CheckBoxVisible && (this.CheckBoxSize.Width > boundingRectangle.Width))
                    {
                        Rectangle* rectanglePtr1 = &boundingRectangle;
                        rectanglePtr1.Width += this.CheckBoxSize.Width + this.ImageTextSpacing;
                    }
                }
                else
                {
                    boundingRectangle.Width = (int) Math.Ceiling((double) empty.Width);
                    if (info.ContextCell.Images.LargestImageSize.Width > 0)
                    {
                        Rectangle* rectanglePtr2 = &boundingRectangle;
                        rectanglePtr2.Width += info.ContextCell.Images.LargestImageSize.Width + this.ImageTextSpacing;
                    }
                    if (info.ContextCell.CheckBoxVisible)
                    {
                        Rectangle* rectanglePtr3 = &boundingRectangle;
                        rectanglePtr3.Width += this.CheckBoxSize.Width + this.ImageTextSpacing;
                    }
                }
            }
            Rectangle bounds = new Rectangle(info.Left, info.Top, info.CellWidth, (((boundingRectangle.Height + info.LayoutStyle.MarginTop) + info.LayoutStyle.MarginBottom) + info.LayoutStyle.PaddingTop) + info.LayoutStyle.PaddingBottom) {
                Width = boundingRectangle.Width + ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle)
            };
            info.ContextCell.SetBounds(bounds);
            if (!info.ContextCell.CheckBoxVisible || (bounds.Width < this.CheckBoxSize.Width))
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
                    info.ContextCell.SetCheckBoxBounds(this.AlignContentVertical(this.CheckBoxSize, ref boundingRectangle, horizAlign, checkBoxVerticalAlign, this.ImageTextSpacing));
                }
                else
                {
                    info.ContextCell.SetCheckBoxBounds(this.AlignContent(this.CheckBoxSize, ref boundingRectangle, horizAlign, checkBoxVerticalAlign, this.ImageTextSpacing));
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
                if (((horizAlign == FastReport.DevComponents.AdvTree.eHorizontalAlign.Center) && (!string.IsNullOrEmpty(info.ContextCell.Text) || info.ContextCell.CheckBoxVisible)) && !info.VerticalPartAlignment)
                {
                    horizAlign = FastReport.DevComponents.AdvTree.eHorizontalAlign.Left;
                }
                if (info.VerticalPartAlignment)
                {
                    info.ContextCell.SetImageBounds(this.AlignContentVertical(info.ContextCell.Images.LargestImageSize, ref boundingRectangle, horizAlign, verticalAlign, this.ImageTextSpacing));
                }
                else
                {
                    info.ContextCell.SetImageBounds(this.AlignContent(info.ContextCell.Images.LargestImageSize, ref boundingRectangle, horizAlign, verticalAlign, this.ImageTextSpacing));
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
                    rectanglePtr4.Width -= 2 + ElementStyleLayout.HorizontalStyleWhiteSpace(info.LayoutStyle);
                }
                info.ContextCell.TextContentBounds = boundingRectangle;
            }
        }

        protected void Offset(Cell cell, int x, int y)
        {
            if ((x != 0) || (y != 0))
            {
                cell.SetBounds(new Rectangle(cell.BoundsRelative.X + x, cell.BoundsRelative.Y + y, cell.BoundsRelative.Width, cell.BoundsRelative.Height));
                if (!cell.CheckBoxBoundsRelative.IsEmpty)
                {
                    cell.SetCheckBoxBounds(new Rectangle(cell.CheckBoxBoundsRelative.X + x, cell.CheckBoxBoundsRelative.Y + y, cell.CheckBoxBoundsRelative.Width, cell.CheckBoxBoundsRelative.Height));
                }
                if (!cell.ImageBoundsRelative.IsEmpty)
                {
                    cell.SetImageBounds(new Rectangle(cell.ImageBoundsRelative.X + x, cell.ImageBoundsRelative.Y + y, cell.ImageBoundsRelative.Width, cell.ImageBoundsRelative.Height));
                }
                if (!cell.TextContentBounds.IsEmpty)
                {
                    cell.TextContentBounds = new Rectangle(cell.TextContentBounds.X + x, cell.TextContentBounds.Y + y, cell.TextContentBounds.Width, cell.TextContentBounds.Height);
                }
            }
        }

        internal void ResetCheckBoxSize()
        {
            this._CheckBoxSize = new Size(12, 12);
        }

        public FastReport.DevComponents.AdvTree.Layout.LayoutSettings LayoutSettings
        {
            get => 
                this._LayoutSettings;
            set => 
                this._LayoutSettings = value;
        }

        internal Size CheckBoxSize
        {
            get => 
                this._CheckBoxSize;
            set => 
                this._CheckBoxSize = value;
        }

        protected int ImageCheckBoxSpacing =>
            4;

        protected int ImageTextSpacing =>
            4;

        public int CellVerticalSpacing =>
            1;

        public int CellPartSpacing =>
            1;
    }
}

