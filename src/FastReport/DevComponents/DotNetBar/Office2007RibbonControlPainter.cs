namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Windows.Forms.VisualStyles;

    internal class Office2007RibbonControlPainter : RibbonControlPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private GraphicsPath GetBottomLinePath(Rectangle bottomBounds, int cornerSize)
        {
            GraphicsPath path = new GraphicsPath();
            if (cornerSize <= 1)
            {
                path.AddLine(bottomBounds.X, bottomBounds.Y, bottomBounds.Right, bottomBounds.Y);
            }
            else
            {
                if (bottomBounds.Height > cornerSize)
                {
                    path.AddLine(bottomBounds.X, bottomBounds.Bottom, bottomBounds.X, bottomBounds.Y + cornerSize);
                }
                ElementStyleDisplay.AddCornerArc(path, bottomBounds, cornerSize, eCornerArc.TopLeft);
                path.AddLine(bottomBounds.X + cornerSize, bottomBounds.Y, bottomBounds.Right - cornerSize, bottomBounds.Y);
                ElementStyleDisplay.AddCornerArc(path, bottomBounds, cornerSize, eCornerArc.TopRight);
                if (bottomBounds.Height > cornerSize)
                {
                    path.AddLine(bottomBounds.Right, bottomBounds.Y + cornerSize, bottomBounds.Right, bottomBounds.Bottom);
                }
            }
            return path;
        }

        private unsafe GraphicsPath GetQuickToolbarBackPath(Rectangle r, bool rightToLeft)
        {
            r.Offset(-1, 0);
            Rectangle* rectanglePtr1 = &r;
            rectanglePtr1.Height--;
            Rectangle* rectanglePtr2 = &r;
            rectanglePtr2.Width--;
            if ((r.Width < 2) || (r.Height < 2))
            {
                return null;
            }
            GraphicsPath path = new GraphicsPath();
            int num = 11;
            if (rightToLeft)
            {
                Point[] points = new Point[] { new Point(r.Right + num, r.Y), new Point(r.Right + 2, r.Y + 10), new Point(r.Right, r.Bottom) };
                path.AddCurve(points, 0.6f);
                path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                path.AddArc(r.X - (num + 1), r.Y, 20, r.Height, 90f, 180f);
                path.AddLine(r.X, r.Y, r.Right + num, r.Y);
            }
            else
            {
                Point[] points = new Point[] { new Point(r.X - num, r.Y), new Point(r.X - 2, r.Y + 10), new Point(r.X, r.Bottom) };
                path.AddCurve(points, 0.6f);
                path.AddLine(r.X, r.Bottom, r.Right, r.Bottom);
                path.AddArc(r.Right - (num + 1), r.Y, 20, r.Height, 90f, -180f);
                path.AddLine(r.Right, r.Y, r.X - num, r.Y);
            }
            path.CloseAllFigures();
            return path;
        }

        private int GetTabYPosition(SubItemsCollection c)
        {
            int top;
            using (IEnumerator enumerator = c.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!(current is RibbonTabItem) || !current.Visible)
                        {
                            continue;
                        }
                        top = current.Bounds.Top;
                    }
                    else
                    {
                        return -1;
                    }
                    break;
                }
            }
            return top;
        }

        public override unsafe void PaintBackground(RibbonControlRendererEventArgs e)
        {
            Graphics graphics = e.Graphics;
            RibbonControl ribbonControl = e.RibbonControl;
            Office2007RibbonColorTable table = this.m_ColorTable.RibbonControl;
            Office2007RibbonTabItemStateColorTable table2 = null;
            this.PaintCaptionBackground(e, ribbonControl.DisplayRectangle);
            if (!ribbonControl.Expanded || !ribbonControl.RibbonStrip.HasVisibleTabs)
            {
                int num2 = ribbonControl.ClientRectangle.Bottom - 2;
                if (!table.TabDividerBorder.IsEmpty)
                {
                    using (Pen pen4 = new Pen(table.TabDividerBorder, 1f))
                    {
                        graphics.DrawLine(pen4, 0, num2, ribbonControl.ClientRectangle.Right, num2);
                    }
                    num2++;
                }
                if (!table.TabDividerBorderLight.IsEmpty)
                {
                    using (Pen pen5 = new Pen(table.TabDividerBorderLight, 1f))
                    {
                        graphics.DrawLine(pen5, 0, num2, ribbonControl.ClientRectangle.Right, num2);
                    }
                }
            }
            else
            {
                int cornerSize = table.CornerSize;
                Rectangle empty = Rectangle.Empty;
                if ((ribbonControl.SelectedRibbonTabItem == null) || !ribbonControl.Expanded)
                {
                    empty = Rectangle.Empty;
                }
                else
                {
                    empty = ribbonControl.SelectedRibbonTabItem.DisplayRectangle;
                    table2 = Office2007RibbonTabItemPainter.GetStateColorTable(Office2007RibbonTabItemPainter.GetColorTable(this.ColorTable, ribbonControl.SelectedRibbonTabItem), ribbonControl.SelectedRibbonTabItem, ribbonControl.Expanded);
                }
                Rectangle bottomBounds = new Rectangle(ribbonControl.ClientRectangle.X, ribbonControl.ClientRectangle.Bottom - cornerSize, ribbonControl.ClientRectangle.Width - 1, cornerSize);
                if (!empty.IsEmpty)
                {
                    bottomBounds = new Rectangle(ribbonControl.ClientRectangle.X, empty.Bottom, ribbonControl.ClientRectangle.Width - 1, ribbonControl.ClientRectangle.Bottom - empty.Bottom);
                }
                using (GraphicsPath path = this.GetBottomLinePath(bottomBounds, cornerSize))
                {
                    Region clip = null;
                    if (graphics.Clip != null)
                    {
                        clip = graphics.Clip;
                    }
                    if (!empty.IsEmpty)
                    {
                        if (table2 != null)
                        {
                            using (Pen pen = new Pen(table2.Background.End.IsEmpty ? table2.Background.Start : table2.Background.End, 1f))
                            {
                                graphics.DrawLine(pen, empty.X + 1, empty.Bottom, empty.Right - 1, empty.Bottom);
                            }
                        }
                        graphics.SetClip(new Rectangle(empty.X + 1, empty.Bottom, empty.Width - 1, 1), CombineMode.Exclude);
                        if (StyleManager.IsMetro(ribbonControl.EffectiveStyle))
                        {
                            ApplicationButton applicationButton = ribbonControl.GetApplicationButton() as ApplicationButton;
                            if ((applicationButton != null) && applicationButton.Displayed)
                            {
                                Rectangle bounds = applicationButton.Bounds;
                                graphics.TranslateTransform(0f, 1f);
                                applicationButton.Paint(e.ItemPaintArgs);
                                graphics.TranslateTransform(0f, -1f);
                                bounds.Inflate(0, 2);
                                Rectangle* rectanglePtr1 = &bounds;
                                rectanglePtr1.Width -= 3;
                                graphics.SetClip(bounds, CombineMode.Exclude);
                            }
                        }
                    }
                    using (Pen pen2 = new Pen(table.OuterBorder.Start, 1f))
                    {
                        graphics.DrawPath(pen2, path);
                    }
                    if (!empty.IsEmpty)
                    {
                        if (clip != null)
                        {
                            graphics.Clip = clip;
                        }
                        else
                        {
                            graphics.ResetClip();
                        }
                    }
                    if (clip != null)
                    {
                        clip.Dispose();
                    }
                }
                Rectangle* rectanglePtr2 = &bottomBounds;
                rectanglePtr2.Y++;
                if (table.InnerBorder != null)
                {
                    using (GraphicsPath path2 = this.GetBottomLinePath(bottomBounds, cornerSize))
                    {
                        using (Pen pen3 = new Pen(table.InnerBorder.Start, 1f))
                        {
                            graphics.DrawPath(pen3, path2);
                        }
                    }
                }
            }
        }

        public override void PaintCaptionBackground(RibbonControlRendererEventArgs e, Rectangle displayRect)
        {
            Graphics graphics = e.Graphics;
            RibbonControl ribbonControl = e.RibbonControl;
            Office2007RibbonColorTable table = this.m_ColorTable.RibbonControl;
            int tabYPosition = this.GetTabYPosition(ribbonControl.Items);
            if (tabYPosition == -1)
            {
                tabYPosition = ribbonControl.RibbonStrip.GetAbsoluteCaptionHeight() + 2;
            }
            if (tabYPosition > 2)
            {
                tabYPosition = (!e.GlassEnabled || (ribbonControl.EffectiveStyle != eDotNetBarStyle.Windows7)) ? (tabYPosition - 3) : (tabYPosition - 2);
                if (e.GlassEnabled)
                {
                    if ((ribbonControl.EffectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(ribbonControl.EffectiveStyle))
                    {
                        using (Pen pen3 = new Pen(this.m_ColorTable.Form.Active.BorderColors[0], 1f))
                        {
                            graphics.DrawLine(pen3, 0, tabYPosition, displayRect.Right + 12, tabYPosition);
                        }
                    }
                }
                else
                {
                    if (!table.TabDividerBorder.IsEmpty)
                    {
                        using (Pen pen = new Pen(table.TabDividerBorder, 1f))
                        {
                            graphics.DrawLine(pen, 0, tabYPosition, displayRect.Right + 12, tabYPosition);
                        }
                        tabYPosition++;
                    }
                    if (!table.TabDividerBorderLight.IsEmpty)
                    {
                        using (Pen pen2 = new Pen(table.TabDividerBorderLight, 1f))
                        {
                            graphics.DrawLine(pen2, 0, tabYPosition, displayRect.Right + 12, tabYPosition);
                        }
                    }
                }
            }
            if (ribbonControl.RibbonStrip.CaptionVisible)
            {
                Office2007FormStateColorTable active = this.m_ColorTable.Form.Active;
                Form objA = ribbonControl.FindForm();
                if ((!ribbonControl.IsDesignMode && (objA != null)) && ((!ReferenceEquals(objA, Form.ActiveForm) && (objA.MdiParent == null)) || ((objA.MdiParent != null) && !ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA))))
                {
                    active = this.m_ColorTable.Form.Inactive;
                }
                Rectangle rectangle = new Rectangle(displayRect.X, displayRect.Y, displayRect.Width, tabYPosition - 1);
                if (rectangle.Height <= 0)
                {
                    rectangle.Height = ribbonControl.RibbonStrip.GetAbsoluteCaptionHeight();
                }
                if (!e.GlassEnabled)
                {
                    Rectangle rect = rectangle;
                    if (objA is RibbonForm)
                    {
                        rect.Width = ((RibbonForm) objA).Width;
                    }
                    SmoothingMode smoothingMode = graphics.SmoothingMode;
                    graphics.SmoothingMode = SmoothingMode.Default;
                    if (active.CaptionTopBackground.End.IsEmpty || active.CaptionBottomBackground.End.IsEmpty)
                    {
                        using (LinearGradientBrush brush2 = new LinearGradientBrush(rect, active.CaptionTopBackground.Start, active.CaptionBottomBackground.Start, (float) active.CaptionTopBackground.GradientAngle))
                        {
                            graphics.FillRectangle(brush2, rect);
                        }
                    }
                    else
                    {
                        using (LinearGradientBrush brush = new LinearGradientBrush(rect, active.CaptionTopBackground.Start, active.CaptionBottomBackground.End, (float) active.CaptionTopBackground.GradientAngle))
                        {
                            ColorBlend blend = new ColorBlend(4);
                            blend.Colors = new Color[] { active.CaptionTopBackground.Start, active.CaptionTopBackground.End, active.CaptionBottomBackground.Start, active.CaptionBottomBackground.End };
                            blend.Positions = new float[] { 0f, 0.4f, 0.4f, 1f };
                            brush.InterpolationColors = blend;
                            graphics.FillRectangle(brush, rect);
                        }
                    }
                    graphics.SmoothingMode = smoothingMode;
                }
                ribbonControl.RibbonStrip.CaptionBounds = rectangle;
            }
        }

        public override void PaintCaptionText(RibbonControlRendererEventArgs e)
        {
            RibbonStrip ribbonStrip = e.RibbonControl.RibbonStrip;
            if (ribbonStrip.CaptionVisible && !ribbonStrip.CaptionBounds.IsEmpty)
            {
                Graphics g = e.Graphics;
                bool isMaximized = false;
                bool flag2 = true;
                Office2007FormStateColorTable active = this.m_ColorTable.Form.Active;
                Form objA = ribbonStrip.FindForm();
                bool flag3 = true;
                if ((objA is RibbonForm) && !((RibbonForm) objA).RenderFormText)
                {
                    flag3 = false;
                }
                if ((objA != null) && ((!ReferenceEquals(objA, Form.ActiveForm) && (objA.MdiParent == null)) || ((objA.MdiParent != null) && !ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA))))
                {
                    active = this.m_ColorTable.Form.Inactive;
                    flag2 = false;
                }
                string titleText = e.RibbonControl.TitleText;
                string text = titleText;
                bool flag4 = !ReferenceEquals(e.RibbonControl.RibbonStrip.TitleTextMarkupBody, null);
                if (flag4)
                {
                    text = e.RibbonControl.RibbonStrip.TitleTextMarkupBody.PlainText;
                }
                if (objA != null)
                {
                    if (titleText == "")
                    {
                        text = objA.Text;
                    }
                    isMaximized = objA.WindowState == FormWindowState.Maximized;
                }
                Rectangle captionBounds = ribbonStrip.CaptionBounds;
                if (!ribbonStrip.QuickToolbarBounds.IsEmpty)
                {
                    DisplayHelp.ExcludeEdgeRect(ref captionBounds, ribbonStrip.QuickToolbarBounds);
                }
                else
                {
                    BaseItem applicationButton = e.RibbonControl.GetApplicationButton();
                    if ((applicationButton != null) && (applicationButton.Visible && applicationButton.Displayed))
                    {
                        DisplayHelp.ExcludeEdgeRect(ref captionBounds, applicationButton.Bounds);
                    }
                    else
                    {
                        DisplayHelp.ExcludeEdgeRect(ref captionBounds, new Rectangle(0, 0, 0x16, 0x16));
                    }
                }
                if (!ribbonStrip.SystemCaptionItemBounds.IsEmpty)
                {
                    DisplayHelp.ExcludeEdgeRect(ref captionBounds, ribbonStrip.SystemCaptionItemBounds);
                }
                ArrayList list = new ArrayList(5);
                ArrayList list2 = new ArrayList(5);
                if (ribbonStrip.TabGroupsVisible)
                {
                    foreach (RibbonTabItemGroup group in ribbonStrip.TabGroups)
                    {
                        foreach (Rectangle rectangle2 in group.DisplayPositions)
                        {
                            if (list.Count > 0)
                            {
                                list2.Clear();
                                Rectangle[] array = new Rectangle[list.Count];
                                list.CopyTo(array);
                                int index = 0;
                                while (true)
                                {
                                    if (index >= array.Length)
                                    {
                                        foreach (int num2 in list2)
                                        {
                                            list.RemoveAt(num2);
                                        }
                                        break;
                                    }
                                    if (array[index].IntersectsWith(rectangle2))
                                    {
                                        list2.Add(index);
                                        list.AddRange(DisplayHelp.ExcludeRectangle(array[index], rectangle2));
                                    }
                                    index++;
                                }
                                continue;
                            }
                            if (rectangle2.IntersectsWith(captionBounds))
                            {
                                Rectangle[] c = DisplayHelp.ExcludeRectangle(captionBounds, rectangle2);
                                if (c.Length > 0)
                                {
                                    list.AddRange(c);
                                    break;
                                }
                            }
                        }
                    }
                }
                Font captionFont = SystemFonts.CaptionFont;
                bool flag5 = true;
                if (ribbonStrip.CaptionFont != null)
                {
                    captionFont.Dispose();
                    captionFont = ribbonStrip.CaptionFont;
                    flag5 = false;
                }
                Size empty = Size.Empty;
                empty = !flag4 ? TextDrawing.MeasureString(g, text, captionFont) : e.RibbonControl.RibbonStrip.TitleTextMarkupBody.Bounds.Size;
                if (list.Count <= 0)
                {
                    ribbonStrip.CaptionTextBounds = new Rectangle[] { captionBounds };
                }
                else
                {
                    ribbonStrip.CaptionTextBounds = (Rectangle[]) list.ToArray(typeof(Rectangle));
                    if (e.RibbonControl.RightToLeft == RightToLeft.No)
                    {
                        list.Reverse();
                    }
                    captionBounds = Rectangle.Empty;
                    foreach (Rectangle rectangle3 in list)
                    {
                        if (rectangle3.Width >= empty.Width)
                        {
                            captionBounds = rectangle3;
                            break;
                        }
                        if (rectangle3.Width > captionBounds.Width)
                        {
                            captionBounds = rectangle3;
                        }
                    }
                }
                if ((captionBounds.Width > 6) && ((captionBounds.Height > 6) && flag3))
                {
                    if (e.GlassEnabled && ((e.ItemPaintArgs != null) && ((e.ItemPaintArgs.ThemeWindow != null) && !e.RibbonControl.IsDesignMode)))
                    {
                        if (!e.ItemPaintArgs.CachedPaint || isMaximized)
                        {
                            this.PaintGlassText(g, text, captionFont, captionBounds, isMaximized);
                        }
                    }
                    else if (!flag4)
                    {
                        TextDrawing.DrawString(g, text, captionFont, active.CaptionText, captionBounds, eTextFormat.EndEllipsis | eTextFormat.NoPrefix | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
                    }
                    else
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, captionFont, active.CaptionText, e.RibbonControl.RightToLeft == RightToLeft.Yes, captionBounds, false) {
                            AllowMultiLine = false,
                            IgnoreFormattingColors = !flag2
                        };
                        BodyElement titleTextMarkupBody = e.RibbonControl.RibbonStrip.TitleTextMarkupBody;
                        if (e.RibbonControl.RibbonStrip.TitleTextMarkupLastArrangeBounds != captionBounds)
                        {
                            titleTextMarkupBody.Measure(captionBounds.Size, d);
                            titleTextMarkupBody.Arrange(captionBounds, d);
                            e.RibbonControl.RibbonStrip.TitleTextMarkupLastArrangeBounds = captionBounds;
                            Rectangle bounds = titleTextMarkupBody.Bounds;
                            if (bounds.Width < captionBounds.Width)
                            {
                                bounds.Offset((captionBounds.Width - bounds.Width) / 2, 0);
                            }
                            if (bounds.Height < captionBounds.Height)
                            {
                                bounds.Offset(0, (captionBounds.Height - bounds.Height) / 2);
                            }
                            titleTextMarkupBody.Bounds = bounds;
                        }
                        Region clip = g.Clip;
                        g.SetClip(captionBounds, CombineMode.Intersect);
                        titleTextMarkupBody.Render(d);
                        g.Clip = clip;
                        if (clip != null)
                        {
                            clip.Dispose();
                        }
                    }
                }
                if (flag5)
                {
                    captionFont.Dispose();
                }
            }
        }

        private unsafe void PaintGlassText(Graphics g, string text, Font font, Rectangle captionRect, bool isMaximized)
        {
            if (isMaximized && !BarFunctions.IsWindows7)
            {
                captionRect.Offset(0, 3);
                TextDrawing.DrawString(g, text, font, Color.White, captionRect, eTextFormat.EndEllipsis | eTextFormat.NoPrefix | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
            }
            else
            {
                if (isMaximized && BarFunctions.IsWindows7)
                {
                    Rectangle* rectanglePtr1 = &captionRect;
                    rectanglePtr1.Y += 6;
                    Rectangle* rectanglePtr2 = &captionRect;
                    rectanglePtr2.Height -= 6;
                }
                ThemeTextFormat tf = ThemeTextFormat.EndEllipsis | ThemeTextFormat.SingleLine | ThemeTextFormat.VCenter | ThemeTextFormat.Center;
                PaintTextOnGlass(g, text, font, captionRect, tf);
            }
        }

        public override unsafe void PaintQuickAccessToolbarBackground(RibbonControlRendererEventArgs e)
        {
            Graphics graphics;
            bool flag;
            Office2007QuickAccessToolbarStateColorTable active;
            Rectangle captionBounds;
            GraphicsPath quickToolbarBackPath;
            Rectangle rectangle2;
            SmoothingMode smoothingMode;
            bool flag4;
            Region region;
            RibbonStrip ribbonStrip = e.RibbonControl.RibbonStrip;
            RibbonControl ribbonControl = e.RibbonControl;
            if (ribbonStrip.CaptionVisible)
            {
                eDotNetBarStyle effectiveStyle = ribbonControl.EffectiveStyle;
                graphics = e.Graphics;
                flag = ribbonStrip.RightToLeft == RightToLeft.Yes;
                bool flag2 = true;
                active = this.m_ColorTable.QuickAccessToolbar.Active;
                Form objA = ribbonStrip.FindForm();
                bool flag3 = false;
                if (objA != null)
                {
                    flag3 = objA.WindowState == FormWindowState.Maximized;
                }
                if (((objA != null) && !e.RibbonControl.IsDesignMode) && ((!ReferenceEquals(objA, Form.ActiveForm) && (objA.MdiParent == null)) || ((objA.MdiParent != null) && !ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA))))
                {
                    active = this.m_ColorTable.QuickAccessToolbar.Inactive;
                }
                int num = 0;
                int x = 0;
                Size empty = Size.Empty;
                for (int i = ribbonStrip.QuickToolbarItems.Count - 1; i >= 0; i--)
                {
                    BaseItem item = ribbonStrip.QuickToolbarItems[i];
                    if (item.Visible && (item.Displayed || ((RibbonStripContainerItem) ribbonStrip.GetBaseItemContainer()).MetroBackstageOpen))
                    {
                        if (item is QatCustomizeItem)
                        {
                            empty = item.DisplayRectangle.Size;
                        }
                        if ((item.ItemAlignment == eItemAlignment.Near) && (item.Visible && (i > 0)))
                        {
                            num = !flag ? item.DisplayRectangle.Right : item.DisplayRectangle.X;
                            break;
                        }
                        if ((item.ItemAlignment == eItemAlignment.Far) && item.Visible)
                        {
                            x = !flag ? item.DisplayRectangle.X : item.DisplayRectangle.Right;
                        }
                    }
                }
                if (num == 0)
                {
                    flag2 = false;
                }
                if ((ribbonStrip.CaptionContainerItem is CaptionItemContainer) && (((CaptionItemContainer) ribbonStrip.CaptionContainerItem).MoreItems != null))
                {
                    num = !flag ? ((CaptionItemContainer) ribbonStrip.CaptionContainerItem).MoreItems.DisplayRectangle.Right : ((CaptionItemContainer) ribbonStrip.CaptionContainerItem).MoreItems.DisplayRectangle.X;
                    empty = ((CaptionItemContainer) ribbonStrip.CaptionContainerItem).MoreItems.DisplayRectangle.Size;
                }
                captionBounds = ribbonStrip.CaptionBounds;
                if (x > 0)
                {
                    ribbonStrip.SystemCaptionItemBounds = !flag ? new Rectangle(x, captionBounds.Y, captionBounds.Right - x, captionBounds.Height) : new Rectangle(captionBounds.X, captionBounds.Y, x, captionBounds.Height);
                }
                if ((num != 0) && ((captionBounds.Height > 0) && (captionBounds.Width > 0)))
                {
                    if (!ribbonControl.QatPositionedBelowRibbon)
                    {
                        BaseItem applicationButton = ribbonControl.GetApplicationButton();
                        if (applicationButton != null)
                        {
                            int index = ribbonStrip.QuickToolbarItems.IndexOf(applicationButton);
                            if ((ribbonStrip.QuickToolbarItems.Count - 1) > index)
                            {
                                BaseItem item3 = ribbonStrip.QuickToolbarItems[index + 1];
                                if (flag)
                                {
                                    Rectangle* rectanglePtr1 = &captionBounds;
                                    rectanglePtr1.Width -= captionBounds.Right - item3.DisplayRectangle.Right;
                                }
                                else
                                {
                                    Rectangle* rectanglePtr2 = &captionBounds;
                                    rectanglePtr2.Width -= item3.DisplayRectangle.X - captionBounds.X;
                                    captionBounds.X = item3.DisplayRectangle.X;
                                }
                            }
                        }
                        captionBounds.Height = ((CaptionItemContainer) ribbonControl.RibbonStrip.CaptionContainerItem).MaxItemHeight + 6;
                    }
                    int num5 = captionBounds.Right - num;
                    if (!flag)
                    {
                        Rectangle* rectanglePtr4 = &captionBounds;
                        rectanglePtr4.Width -= num5;
                    }
                    else
                    {
                        captionBounds.Width = num5;
                        if (flag)
                        {
                            Rectangle* rectanglePtr3 = &captionBounds;
                            rectanglePtr3.X += num;
                        }
                    }
                    if (e.GlassEnabled)
                    {
                        captionBounds.Inflate(0, -3);
                        captionBounds.Offset(0, 2);
                    }
                    else
                    {
                        captionBounds.Inflate(0, -2);
                        if (flag3)
                        {
                            Rectangle* rectanglePtr5 = &captionBounds;
                            rectanglePtr5.Y++;
                            Rectangle* rectanglePtr6 = &captionBounds;
                            rectanglePtr6.Height--;
                        }
                    }
                    quickToolbarBackPath = this.GetQuickToolbarBackPath(captionBounds, flag);
                    if (quickToolbarBackPath != null)
                    {
                        rectangle2 = Rectangle.Ceiling(quickToolbarBackPath.GetBounds());
                        ribbonStrip.QuickToolbarBounds = rectangle2;
                        Rectangle* rectanglePtr7 = &captionBounds;
                        rectanglePtr7.Width -= empty.Width + (empty.Height / 2);
                        if (flag)
                        {
                            Rectangle* rectanglePtr8 = &captionBounds;
                            rectanglePtr8.X += (empty.Width + (empty.Height / 2)) + 3;
                        }
                        quickToolbarBackPath.Dispose();
                        quickToolbarBackPath = this.GetQuickToolbarBackPath(captionBounds, flag);
                        smoothingMode = graphics.SmoothingMode;
                        if (ribbonControl.QatPositionedBelowRibbon || (!flag2 || (captionBounds.Width <= 6)))
                        {
                            goto TR_0007;
                        }
                        else
                        {
                            flag4 = false;
                            if (!e.GlassEnabled)
                            {
                                if (active.OutterBorderColor.IsEmpty)
                                {
                                    goto TR_0013;
                                }
                                else
                                {
                                    graphics.SmoothingMode = SmoothingMode.HighQuality;
                                    Rectangle* rectanglePtr9 = &captionBounds;
                                    rectanglePtr9.X++;
                                    Rectangle* rectanglePtr10 = &captionBounds;
                                    rectanglePtr10.Y--;
                                    Rectangle* rectanglePtr11 = &captionBounds;
                                    rectanglePtr11.Height += 2;
                                    using (GraphicsPath path2 = this.GetQuickToolbarBackPath(captionBounds, flag))
                                    {
                                        using (Pen pen = new Pen(active.OutterBorderColor))
                                        {
                                            graphics.DrawPath(pen, path2);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                graphics.SmoothingMode = SmoothingMode.HighQuality;
                                if (e.GlassEnabled && (flag3 && (effectiveStyle == eDotNetBarStyle.Office2007)))
                                {
                                    DisplayHelp.FillPath(graphics, quickToolbarBackPath, Color.FromArgb(0x48, Color.LightGray), Color.Empty);
                                }
                                if (!active.GlassBorder.IsEmpty)
                                {
                                    DisplayHelp.DrawGradientPathBorder(graphics, quickToolbarBackPath, active.GlassBorder, 1);
                                }
                                graphics.SmoothingMode = smoothingMode;
                                if (e.GlassEnabled)
                                {
                                    flag4 = true;
                                }
                                goto TR_0013;
                            }
                        }
                        Rectangle* rectanglePtr12 = &captionBounds;
                        rectanglePtr12.X--;
                        Rectangle* rectanglePtr13 = &captionBounds;
                        rectanglePtr13.Y++;
                        Rectangle* rectanglePtr14 = &captionBounds;
                        rectanglePtr14.Height -= 2;
                        graphics.SmoothingMode = smoothingMode;
                        if (e.GlassEnabled)
                        {
                            flag4 = true;
                        }
                        goto TR_0013;
                    }
                }
            }
            return;
        TR_0007:
            if (quickToolbarBackPath != null)
            {
                quickToolbarBackPath.Dispose();
            }
            return;
        TR_0013:
            region = graphics.Clip;
            graphics.SetClip(quickToolbarBackPath, CombineMode.Intersect);
            Rectangle r = new Rectangle(rectangle2.X, rectangle2.Y, rectangle2.Width, (int) (captionBounds.Height * 0.2));
            Rectangle rectangle4 = new Rectangle(rectangle2.X, r.Bottom, rectangle2.Width, rectangle2.Height - r.Height);
            graphics.SmoothingMode = SmoothingMode.Default;
            if (!e.GlassEnabled)
            {
                DisplayHelp.FillRectangle(graphics, r, active.TopBackground);
                DisplayHelp.FillRectangle(graphics, rectangle4, active.BottomBackground);
            }
            else if (!active.GlassBorder.IsEmpty)
            {
                DisplayHelp.FillRectangle(graphics, rectangle2, Color.FromArgb(0x40, Color.White));
            }
            graphics.SmoothingMode = smoothingMode;
            Rectangle* rectanglePtr15 = &rectangle2;
            rectanglePtr15.Height -= 2;
            Rectangle* rectanglePtr16 = &rectangle2;
            rectanglePtr16.Width += 2;
            Rectangle* rectanglePtr17 = &rectangle2;
            rectanglePtr17.Y++;
            Rectangle* rectanglePtr18 = &rectangle2;
            rectanglePtr18.X++;
            graphics.SetClip(rectangle2);
            graphics.Clip = region;
            if (region != null)
            {
                region.Dispose();
            }
            if (!active.MiddleBorderColor.IsEmpty && (!e.GlassEnabled || !flag4))
            {
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                quickToolbarBackPath = this.GetQuickToolbarBackPath(captionBounds, flag);
                using (Pen pen2 = new Pen(active.MiddleBorderColor))
                {
                    graphics.DrawPath(pen2, quickToolbarBackPath);
                }
                quickToolbarBackPath.Dispose();
                quickToolbarBackPath = null;
                graphics.SmoothingMode = smoothingMode;
            }
            goto TR_0007;
        }

        public static void PaintShadowTextOnGlass(Graphics g, string text, Font font, Rectangle rect, ThemeTextFormat tf, Color textColor, Color shadowColor, bool copySourceBackground)
        {
            Point point = new Point();
            using (Matrix matrix = g.Transform)
            {
                Point[] pts = new Point[] { point };
                matrix.TransformPoints(pts);
                point = pts[0];
            }
            IntPtr hdc = g.GetHdc();
            try
            {
                IntPtr hDC = WinApi.CreateCompatibleDC(hdc);
                try
                {
                    WinApi.BITMAPINFO structure = new WinApi.BITMAPINFO {
                        biWidth = rect.Width,
                        biHeight = -rect.Height,
                        biPlanes = 1,
                        biBitCount = 0x20
                    };
                    structure.biSize = Marshal.SizeOf(structure);
                    IntPtr hObject = WinApi.CreateDIBSection(hdc, structure, 0, 0, IntPtr.Zero, 0);
                    WinApi.SelectObject(hDC, hObject);
                    IntPtr ptr4 = font.ToHfont();
                    WinApi.SelectObject(hDC, ptr4);
                    Themes.RECT pRect = new Themes.RECT(new Rectangle(0, 0, rect.Width, rect.Height));
                    VisualStyleRenderer renderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
                    Themes.DTTOPTS dttopts = new Themes.DTTOPTS {
                        crText = new Themes.COLORREF(shadowColor),
                        dwFlags = 0x2001
                    };
                    dttopts.dwSize = Marshal.SizeOf(dttopts);
                    if (copySourceBackground)
                    {
                        WinApi.BitBlt(hDC, 0, 0, rect.Width, rect.Height, hdc, rect.Left + point.X, rect.Top + point.Y, 0xcc0020);
                    }
                    pRect.Offset(1, 2);
                    Themes.DrawThemeTextEx(renderer.Handle, hDC, 0, 0, text, -1, (int) tf, ref pRect, ref dttopts);
                    pRect.Offset(-1, -1);
                    dttopts.crText = new Themes.COLORREF(textColor);
                    Themes.DrawThemeTextEx(renderer.Handle, hDC, 0, 0, text, -1, (int) tf, ref pRect, ref dttopts);
                    WinApi.BitBlt(hdc, rect.Left + point.X, rect.Top + point.Y, rect.Width, rect.Height, hDC, 0, 0, 0xcc0020);
                    WinApi.DeleteObject(ptr4);
                    WinApi.DeleteObject(hObject);
                }
                finally
                {
                    WinApi.DeleteDC(hDC);
                }
            }
            finally
            {
                g.ReleaseHdc(hdc);
            }
        }

        public static void PaintTextOnGlass(Graphics g, string text, Font font, Rectangle rect, ThemeTextFormat tf)
        {
            PaintTextOnGlass(g, text, font, rect, tf, SystemColors.ControlText, false, true, 0x10);
        }

        public static void PaintTextOnGlass(Graphics g, string text, Font font, Rectangle rect, ThemeTextFormat tf, Color textColor, bool copySourceBackground, bool renderGlow, int glowSize)
        {
            IntPtr hdc = g.GetHdc();
            try
            {
                IntPtr hDC = WinApi.CreateCompatibleDC(hdc);
                try
                {
                    WinApi.BITMAPINFO structure = new WinApi.BITMAPINFO {
                        biWidth = rect.Width,
                        biHeight = -rect.Height,
                        biPlanes = 1,
                        biBitCount = 0x20
                    };
                    structure.biSize = Marshal.SizeOf(structure);
                    IntPtr hObject = WinApi.CreateDIBSection(hdc, structure, 0, 0, IntPtr.Zero, 0);
                    WinApi.SelectObject(hDC, hObject);
                    IntPtr ptr4 = font.ToHfont();
                    WinApi.SelectObject(hDC, ptr4);
                    Themes.RECT pRect = new Themes.RECT(new Rectangle(0, 0, rect.Width, rect.Height));
                    VisualStyleRenderer renderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
                    Themes.DTTOPTS dttopts = new Themes.DTTOPTS {
                        iGlowSize = glowSize,
                        crText = new Themes.COLORREF(textColor),
                        dwFlags = (0x2000 | (renderGlow ? 0x800 : 0)) | 1
                    };
                    dttopts.dwSize = Marshal.SizeOf(dttopts);
                    if (copySourceBackground)
                    {
                        WinApi.BitBlt(hDC, 0, 0, rect.Width, rect.Height, hdc, rect.Left, rect.Top, 0xcc0020);
                    }
                    Themes.DrawThemeTextEx(renderer.Handle, hDC, 0, 0, text, -1, (int) tf, ref pRect, ref dttopts);
                    WinApi.BitBlt(hdc, rect.Left, rect.Top, rect.Width, rect.Height, hDC, 0, 0, 0xcc0020);
                    WinApi.DeleteObject(ptr4);
                    WinApi.DeleteObject(hObject);
                }
                finally
                {
                    WinApi.DeleteDC(hDC);
                }
            }
            finally
            {
                g.ReleaseHdc(hdc);
            }
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }

        private class RectangleWidthComparer : IComparer
        {
            int IComparer.Compare(object x, object y) => 
                (!(x is Rectangle) || !(y is Rectangle)) ? new CaseInsensitiveComparer().Compare(x, y) : (((Rectangle) x).Width - ((Rectangle) y).Width);
        }
    }
}

