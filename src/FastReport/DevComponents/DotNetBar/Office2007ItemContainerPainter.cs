namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2007ItemContainerPainter : ItemContainerPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override unsafe void PaintBackground(ItemContainerRendererEventArgs e)
        {
            if (BarFunctions.IsOffice2007Style(e.ItemContainer.EffectiveStyle))
            {
                ItemContainer itemContainer = e.ItemContainer;
                Office2007ItemGroupColorTable itemGroup = this.m_ColorTable.ItemGroup;
                if (((itemContainer.SubItems.Count != 0) || ((itemContainer.WidthInternal > 0) && (itemContainer.HeightInternal > 0))) && (itemGroup != null))
                {
                    Rectangle displayRectangle = itemContainer.DisplayRectangle;
                    if (!itemContainer.BeginGroup || (itemContainer.IsOnMenu && !(itemContainer.Parent is ItemContainer)))
                    {
                        if ((itemContainer.BackgroundStyle.Class == ElementStyleClassKeys.Office2007StatusBarBackground2Key) && ((e.ItemPaintArgs != null) && ((e.ItemPaintArgs.ContainerControl is Bar) && (((Bar) e.ItemPaintArgs.ContainerControl).BarType == eBarType.StatusBar))))
                        {
                            displayRectangle.Y = 1;
                            if (!this.m_ColorTable.Bar.StatusBarTopBorderLight.IsEmpty)
                            {
                                Rectangle* rectanglePtr1 = &displayRectangle;
                                rectanglePtr1.Y++;
                            }
                            displayRectangle.Height = e.ItemPaintArgs.ContainerControl.Height - 1;
                            if (itemContainer.Parent.SubItems.IndexOf(itemContainer) == (itemContainer.Parent.SubItems.Count - 1))
                            {
                                if (!e.ItemPaintArgs.RightToLeft)
                                {
                                    Rectangle* rectanglePtr3 = &displayRectangle;
                                    rectanglePtr3.Width += e.ItemPaintArgs.ContainerControl.Width - displayRectangle.Right;
                                }
                                else
                                {
                                    Rectangle* rectanglePtr2 = &displayRectangle;
                                    rectanglePtr2.Width += displayRectangle.X;
                                    displayRectangle.X = 0;
                                }
                            }
                        }
                        Region clip = e.Graphics.Clip;
                        e.Graphics.SetClip(displayRectangle);
                        ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(itemContainer.BackgroundStyle, e.Graphics, displayRectangle));
                        e.Graphics.Clip = clip;
                        if (clip != null)
                        {
                            clip.Dispose();
                        }
                    }
                    else
                    {
                        Rectangle* rectanglePtr4 = &displayRectangle;
                        rectanglePtr4.Width -= itemContainer.BackgroundStyle.MarginHorizontal;
                        Rectangle* rectanglePtr5 = &displayRectangle;
                        rectanglePtr5.Height -= itemContainer.BackgroundStyle.MarginVertical;
                        Rectangle* rectanglePtr6 = &displayRectangle;
                        rectanglePtr6.X += itemContainer.BackgroundStyle.MarginLeft;
                        Rectangle* rectanglePtr7 = &displayRectangle;
                        rectanglePtr7.Y += itemContainer.BackgroundStyle.MarginTop;
                        Graphics g = e.Graphics;
                        int roundCornerSize = 2;
                        if ((itemGroup.OuterBorder != null) && !itemGroup.OuterBorder.IsEmpty)
                        {
                            DisplayHelp.DrawRoundGradientRectangle(g, displayRectangle, itemGroup.OuterBorder, 1, roundCornerSize);
                        }
                        if ((itemGroup.InnerBorder != null) && !itemGroup.InnerBorder.IsEmpty)
                        {
                            displayRectangle.Inflate(-1, -1);
                            DisplayHelp.DrawRoundGradientRectangle(g, displayRectangle, itemGroup.InnerBorder, 1, roundCornerSize);
                        }
                        float num2 = 0.4f;
                        Rectangle r = displayRectangle;
                        r.Inflate(-1, -1);
                        SmoothingMode smoothingMode = g.SmoothingMode;
                        g.SmoothingMode = SmoothingMode.Default;
                        if ((itemGroup.TopBackground != null) && !itemGroup.TopBackground.IsEmpty)
                        {
                            DisplayHelp.FillRectangle(g, r, itemGroup.TopBackground);
                        }
                        int num3 = (int) (r.Height * num2);
                        Rectangle* rectanglePtr8 = &r;
                        rectanglePtr8.Height -= num3;
                        Rectangle* rectanglePtr9 = &r;
                        rectanglePtr9.Y += num3;
                        if ((itemGroup.BottomBackground != null) && !itemGroup.BottomBackground.IsEmpty)
                        {
                            DisplayHelp.FillRectangle(g, r, itemGroup.BottomBackground);
                        }
                        g.SmoothingMode = smoothingMode;
                        bool flag = itemContainer.LayoutOrientation == eOrientation.Vertical;
                        using (Pen pen = new Pen(itemGroup.ItemGroupDividerLight, 1f))
                        {
                            using (Pen pen2 = new Pen(itemGroup.ItemGroupDividerDark))
                            {
                                int num4 = itemContainer.SubItems.Count - 1;
                                for (int i = 0; i <= num4; i++)
                                {
                                    BaseItem item = itemContainer.SubItems[i];
                                    if (item.Visible && ((item.DisplayRectangle.Right != itemContainer.DisplayRectangle.Right) && (i != num4)))
                                    {
                                        if (flag)
                                        {
                                            g.DrawLine(pen2, (int) (itemContainer.DisplayRectangle.X + 1), (int) (item.DisplayRectangle.Bottom - 1), (int) (itemContainer.DisplayRectangle.Right - 1), (int) (item.DisplayRectangle.Bottom - 1));
                                            g.DrawLine(pen, itemContainer.DisplayRectangle.X + 1, item.DisplayRectangle.Bottom, itemContainer.DisplayRectangle.Right, item.DisplayRectangle.Bottom);
                                        }
                                        else
                                        {
                                            g.DrawLine(pen2, (int) (item.DisplayRectangle.Right - 1), (int) (item.DisplayRectangle.Y + 1), (int) (item.DisplayRectangle.Right - 1), (int) (item.DisplayRectangle.Bottom - 2));
                                            g.DrawLine(pen, item.DisplayRectangle.Right, item.DisplayRectangle.Y + 1, item.DisplayRectangle.Right, item.DisplayRectangle.Bottom - 2);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public override void PaintItemSeparator(ItemContainerSeparatorRendererEventArgs e)
        {
            if (!(e.Item is ItemContainer))
            {
                Graphics g = e.Graphics;
                BaseItem item = e.Item;
                Size empty = Size.Empty;
                if (item is ImageItem)
                {
                    empty = ((ImageItem) item).ImageSize;
                }
                Color itemSeparator = this.m_ColorTable.LegacyColors.ItemSeparator;
                Color itemSeparatorShade = this.m_ColorTable.LegacyColors.ItemSeparatorShade;
                Point start = Point.Empty;
                Point end = Point.Empty;
                Point point3 = Point.Empty;
                Point point4 = Point.Empty;
                if (e.ItemContainer.LayoutOrientation == eOrientation.Horizontal)
                {
                    start = new Point(item.DisplayRectangle.X - 2, item.DisplayRectangle.Y + 3);
                    end = new Point(start.X, item.DisplayRectangle.Bottom - 4);
                    point3 = new Point(start.X + 1, start.Y);
                    point4 = new Point(end.X + 1, end.Y);
                }
                else if (item.IsOnMenu)
                {
                    start = new Point(item.DisplayRectangle.X + empty.Width, item.DisplayRectangle.Y - 2);
                    end = new Point(item.DisplayRectangle.Right - 1, start.Y);
                    point3 = new Point(start.X, start.Y + 1);
                    point4 = new Point(end.X, end.Y + 1);
                }
                else
                {
                    start = new Point(item.DisplayRectangle.X + 3, item.DisplayRectangle.Y - 2);
                    end = new Point(item.DisplayRectangle.Right - 4, start.Y);
                    point3 = new Point(start.X, start.Y + 1);
                    point4 = new Point(end.X, end.Y + 1);
                }
                DisplayHelp.DrawLine(g, start, end, itemSeparator, 1);
                DisplayHelp.DrawLine(g, point3, point4, itemSeparatorShade, 1);
            }
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }
    }
}

