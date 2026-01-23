namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class ColumnHeaderLayout
    {
        public static unsafe int LayoutColumnHeader(NodeLayoutContextInfo layoutInfo, int x, int y, int clientWidth, int cellHorizontalSpacing)
        {
            ColumnHeaderCollection headers = null;
            Node contextNode = layoutInfo.ContextNode;
            headers = (contextNode != null) ? contextNode.NodesColumns : layoutInfo.TreeColumns;
            headers.UsesRelativeSize = false;
            int height = 0;
            bool flag = false;
            Rectangle empty = Rectangle.Empty;
            ColumnHeader header = null;
            ColumnHeader column = null;
            bool flag2 = true;
            bool flag3 = true;
            for (int i = 0; i < headers.Count; i++)
            {
                ColumnHeader header3 = headers.ColumnAtDisplayIndex(i);
                header3.IsLastVisible = false;
                if (header3.Visible)
                {
                    header3.IsFirstVisible = flag3;
                    flag3 = false;
                    Rectangle bounds = Rectangle.Empty;
                    bounds.X = x;
                    bounds.Y = y;
                    if (header3.Width.AutoSize)
                    {
                        int autoSizeWidth = header3.Width.AutoSizeWidth;
                        if (header3.Width.AutoSizeMinHeader)
                        {
                            Font defaultFont = layoutInfo.DefaultFont;
                            if (string.IsNullOrEmpty(header3.StyleNormal))
                            {
                                if ((layoutInfo.ColumnStyle != null) && (layoutInfo.ColumnStyle.Font != null))
                                {
                                    defaultFont = layoutInfo.ColumnStyle.Font;
                                }
                            }
                            else
                            {
                                ElementStyle style = layoutInfo.Styles[header3.StyleNormal];
                                if ((style != null) && (style.Font != null))
                                {
                                    defaultFont = style.Font;
                                }
                            }
                            if (defaultFont != null)
                            {
                                autoSizeWidth = Math.Max(autoSizeWidth, ((int) Math.Ceiling((double) layoutInfo.Graphics.MeasureString(header3.Text, defaultFont).Width)) + 2);
                            }
                        }
                        bounds.Width = autoSizeWidth;
                        flag2 = false;
                    }
                    else if (header3.Width.Absolute > 0)
                    {
                        bounds.Width = header3.Width.Absolute;
                        flag2 = false;
                    }
                    else if (header3.Width.Absolute == -1)
                    {
                        bounds.Width = 0;
                        flag2 = false;
                    }
                    else if (header3.Width.Relative > 0)
                    {
                        if (!header3.IsFirstVisible)
                        {
                            bounds.Width = ((clientWidth * header3.Width.Relative) / 100) - cellHorizontalSpacing;
                        }
                        else
                        {
                            clientWidth -= layoutInfo.ExpandPartWidth;
                            bounds.Width = ((clientWidth * header3.Width.Relative) / 100) - cellHorizontalSpacing;
                            Rectangle* rectanglePtr1 = &bounds;
                            rectanglePtr1.Width += layoutInfo.ExpandPartWidth;
                        }
                        headers.UsesRelativeSize = true;
                    }
                    header = header3;
                    if (header3.StretchToFill)
                    {
                        column = header3;
                        headers.UsesRelativeSize = true;
                    }
                    if ((header3.StyleNormal == "") && ((header3.StyleMouseDown == "") && (header3.StyleMouseOver == "")))
                    {
                        bounds.Height = layoutInfo.DefaultHeaderSize.Height;
                    }
                    else
                    {
                        Size size = Size.Empty;
                        if (header3.StyleNormal != "")
                        {
                            ElementStyleLayout.CalculateStyleSize(layoutInfo.Styles[header3.StyleNormal], layoutInfo.DefaultFont);
                            size = layoutInfo.Styles[header3.StyleNormal].Size;
                        }
                        bounds.Height = (size.Height != 0) ? size.Height : layoutInfo.DefaultHeaderSize.Height;
                    }
                    if ((header3.Image != null) && ((header3.Image.Height + 4) > bounds.Height))
                    {
                        bounds.Height = header3.Image.Height + 4;
                    }
                    header3.SetBounds(bounds);
                    header3.SizeChanged = false;
                    x += bounds.Width + cellHorizontalSpacing;
                    if (bounds.Height <= height)
                    {
                        if (bounds.Height < height)
                        {
                            flag = true;
                        }
                    }
                    else
                    {
                        if (height > 0)
                        {
                            flag = true;
                        }
                        height = bounds.Height;
                    }
                    empty = !empty.IsEmpty ? Rectangle.Union(empty, header3.Bounds) : header3.Bounds;
                }
            }
            if (flag)
            {
                foreach (ColumnHeader header4 in headers)
                {
                    Rectangle bounds = header4.Bounds;
                    Rectangle rectangle4 = header4.Bounds;
                    Rectangle rectangle5 = header4.Bounds;
                    header4.SetBounds(new Rectangle(bounds.X, rectangle4.Y, rectangle5.Width, height));
                }
            }
            if ((header != null) && flag2)
            {
                header.SetBounds(new Rectangle(header.Bounds.X, header.Bounds.Y, header.Bounds.Width + cellHorizontalSpacing, header.Bounds.Height));
                empty = Rectangle.Union(empty, header.Bounds);
            }
            if (header != null)
            {
                header.IsLastVisible = true;
            }
            if ((column != null) && (empty.Width < clientWidth))
            {
                int num5 = clientWidth - empty.Width;
                if (column.IsFirstVisible && column.IsLastVisible)
                {
                    num5 -= layoutInfo.Indent;
                }
                else if ((column.Parent != null) && (column.Parent.ParentNode != null))
                {
                    num5 -= layoutInfo.Indent;
                }
                column.SetBounds(new Rectangle(column.Bounds.X, column.Bounds.Y, column.Bounds.Width + num5, column.Bounds.Height));
                empty = Rectangle.Union(empty, column.Bounds);
                if (!column.IsLastVisible)
                {
                    for (int j = headers.GetDisplayIndex(column) + 1; j < headers.Count; j++)
                    {
                        ColumnHeader header5 = headers.ColumnAtDisplayIndex(j);
                        if (header5.Visible)
                        {
                            header5.SetBounds(new Rectangle(header5.Bounds.X + num5, header5.Bounds.Y, header5.Bounds.Width, header5.Bounds.Height));
                            empty = Rectangle.Union(empty, header5.Bounds);
                        }
                    }
                }
            }
            headers.SetBounds(empty);
            return height;
        }
    }
}

