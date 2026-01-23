namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class Office2007ButtonItemPainter : Office2003ButtonItemPainter, IOffice2007Painter
    {
        private int m_CornerSize = 2;
        private Office2007ColorTable m_ColorTable;
        private static RoundRectangleShapeDescriptor _DefaultOffice2007Shape = new RoundRectangleShapeDescriptor(2);
        private static RoundRectangleShapeDescriptor _DefaultOffice2007LeftShape = new RoundRectangleShapeDescriptor(2, 0, 2, 0);
        private static RoundRectangleShapeDescriptor _DefaultOffice2007RightShape = new RoundRectangleShapeDescriptor(0, 2, 0, 2);
        private static RoundRectangleShapeDescriptor _DefaultOffice2007TopShape = new RoundRectangleShapeDescriptor(2, 2, 0, 0);
        private static RoundRectangleShapeDescriptor _DefaultOffice2007BottomShape = new RoundRectangleShapeDescriptor(0, 0, 2, 2);
        private static RoundRectangleShapeDescriptor _DefaultMetroShape = new RoundRectangleShapeDescriptor(0);
        protected static readonly System.Type ButtonColorTableType = typeof(Office2007ButtonItemColorTable);

        private eButtonContainer GetButtonContainerQualifier(ItemPaintArgs pa, ButtonItem button)
        {
            eButtonContainer none = eButtonContainer.None;
            switch (pa.ContainerControl)
            {
                case (RibbonBar _):
                    none = eButtonContainer.RibbonBar;
                    break;

                case (RibbonStrip _):
                    none = eButtonContainer.RibbonStrip;
                    break;

                case (MetroTabStrip _):
                    none = eButtonContainer.MetroTabStrip;
                    break;

                case (Bar _):
                {
                    Bar containerControl = pa.ContainerControl as Bar;
                    if (containerControl.MenuBar)
                    {
                        none = eButtonContainer.MenuBar;
                    }
                    else if (containerControl.LayoutType == eLayoutType.Toolbar)
                    {
                        none = ((containerControl.BarType == eBarType.StatusBar) || ((containerControl.GrabHandleStyle == eGrabHandleStyle.ResizeHandle) || ((containerControl.Dock == DockStyle.Bottom) || (containerControl.DockSide == eDockSide.Bottom)))) ? eButtonContainer.StatusBar : eButtonContainer.Toolbar;
                    }
                    break;
                }
                default:
                    if (pa.IsOnMenu || pa.IsOnPopupBar)
                    {
                        none = eButtonContainer.Popup;
                    }
                    else if ((pa.ContainerControl is SuperTabStrip) && (((SuperTabStrip) pa.ContainerControl).ApplicationButton != null))
                    {
                        none = eButtonContainer.Backstage;
                    }
                    else if (pa.ContainerControl is NavigationBar)
                    {
                        none = eButtonContainer.NavigationPane;
                    }
                    break;
            }
            return none;
        }

        private static IShapeDescriptor GetButtonShape(ButtonItem button) => 
            (button.Shape == null) ? _DefaultOffice2007Shape : button.Shape;

        protected virtual IShapeDescriptor GetButtonShape(ButtonItem button, ItemPaintArgs pa)
        {
            IShapeDescriptor buttonShape = GetButtonShape(button);
            if (pa.ContainerControl is ButtonX)
            {
                buttonShape = ((ButtonX) pa.ContainerControl).GetButtonShape();
            }
            else if (pa.ContainerControl is NavigationBar)
            {
                buttonShape = ((NavigationBar) pa.ContainerControl).ButtonShape;
            }
            return buttonShape;
        }

        public virtual Office2007ButtonItemColorTable GetColorTable(ButtonItem button, eButtonContainer buttonCont)
        {
            Office2007ColorTable colorTable = this.ColorTable;
            Office2007ButtonItemColorTable fallBackButtonItemColorTable = null;
            if (buttonCont == eButtonContainer.StatusBar)
            {
                object obj2 = null;
                if (colorTable.ContextualTables.TryGetValue(Office2007ColorTable.GetContextualKey(ButtonColorTableType, "StatusBar"), out obj2))
                {
                    return (Office2007ButtonItemColorTable) obj2;
                }
            }
            if ((buttonCont == eButtonContainer.RibbonBar) && (colorTable.RibbonButtonItemColors.Count > 0))
            {
                if (button.CustomColorName != "")
                {
                    fallBackButtonItemColorTable = colorTable.RibbonButtonItemColors[button.CustomColorName];
                }
                fallBackButtonItemColorTable ??= colorTable.RibbonButtonItemColors[button.GetColorTableName()];
                if (fallBackButtonItemColorTable != null)
                {
                    return fallBackButtonItemColorTable;
                }
            }
            else if (((buttonCont == eButtonContainer.MenuBar) || (buttonCont == eButtonContainer.StatusBar)) && (colorTable.MenuButtonItemColors.Count > 0))
            {
                if (button.CustomColorName != "")
                {
                    fallBackButtonItemColorTable = colorTable.MenuButtonItemColors[button.CustomColorName];
                }
                fallBackButtonItemColorTable ??= colorTable.MenuButtonItemColors[button.GetColorTableName()];
                if (fallBackButtonItemColorTable != null)
                {
                    return fallBackButtonItemColorTable;
                }
            }
            else if ((buttonCont == eButtonContainer.Backstage) && (colorTable.BackstageButtonItemColors.Count > 0))
            {
                if (button.CustomColorName != "")
                {
                    fallBackButtonItemColorTable = colorTable.BackstageButtonItemColors[button.CustomColorName];
                }
                fallBackButtonItemColorTable ??= colorTable.BackstageButtonItemColors[button.GetColorTableName()];
                if (fallBackButtonItemColorTable != null)
                {
                    return fallBackButtonItemColorTable;
                }
            }
            else if ((buttonCont == eButtonContainer.NavigationPane) && (colorTable.NavigationPaneButtonItemColors.Count > 0))
            {
                if (button.CustomColorName != "")
                {
                    fallBackButtonItemColorTable = colorTable.NavigationPaneButtonItemColors[button.CustomColorName];
                }
                fallBackButtonItemColorTable ??= colorTable.NavigationPaneButtonItemColors[button.GetColorTableName()];
                if (fallBackButtonItemColorTable != null)
                {
                    return fallBackButtonItemColorTable;
                }
            }
            if (button.CustomColorName != "")
            {
                fallBackButtonItemColorTable = colorTable.ButtonItemColors[button.CustomColorName];
            }
            try
            {
                fallBackButtonItemColorTable ??= colorTable.ButtonItemColors[button.GetColorTableName()];
                if (fallBackButtonItemColorTable == null)
                {
                    return colorTable.ButtonItemColors[0];
                }
            }
            catch
            {
                fallBackButtonItemColorTable = Office2007ColorTable.GetFallBackButtonItemColorTable();
            }
            return fallBackButtonItemColorTable;
        }

        private Brush GetOverlayInactiveBrush() => 
            new SolidBrush(Color.FromArgb(0x4c, Color.White));

        protected override Color GetTextColor(ButtonItem button, ItemPaintArgs pa)
        {
            bool flag = IsItemEnabled(button, pa);
            if ((flag && button.IsMouseOver) && !button.HotForeColor.IsEmpty)
            {
                return button.HotForeColor;
            }
            if (flag && !button.ForeColor.IsEmpty)
            {
                return button.ForeColor;
            }
            if (flag && (button.ForeColorColorSchemePart != eColorSchemePart.None))
            {
                return (Color) pa.Colors.GetType().GetProperty(button.ForeColorColorSchemePart.ToString()).GetValue(pa.Colors, null);
            }
            eButtonContainer buttonContainerQualifier = this.GetButtonContainerQualifier(pa, button);
            if (!flag || this.IsOffice2003Rendering(button, pa))
            {
                return ((!flag || ((buttonContainerQualifier != eButtonContainer.MenuBar) || (button.IsMouseDown || (button.IsMouseOver || (button.Expanded || button.Checked))))) ? base.GetTextColor(button, pa) : this.GetColorTable(button, buttonContainerQualifier).Default.Text);
            }
            if ((buttonContainerQualifier == eButtonContainer.RibbonStrip) && (!button.IsMouseOver && (!button.IsMouseDown && !button.Expanded)))
            {
                Office2007RibbonTabItemColorTable table2 = Office2007RibbonTabItemPainter.GetColorTable(this.m_ColorTable);
                return ((!pa.GlassEnabled || table2.Default.GlassText.IsEmpty) ? table2.Default.Text : table2.Default.GlassText);
            }
            Office2007ButtonItemColorTable colorTable = this.GetColorTable(button, buttonContainerQualifier);
            return this.GetTextColor(button, pa, colorTable);
        }

        protected virtual Color GetTextColor(ButtonItem button, ItemPaintArgs pa, Office2007ButtonItemColorTable buttonColorTable) => 
            this.GetTextColor(button, pa, buttonColorTable, false);

        protected virtual Color GetTextColor(ButtonItem button, ItemPaintArgs pa, Office2007ButtonItemColorTable buttonColorTable, bool isExpandPart)
        {
            Color empty = Color.Empty;
            bool isMouseOver = button.IsMouseOver;
            if (isMouseOver)
            {
                if (isExpandPart)
                {
                    if (!button.IsMouseOverExpand)
                    {
                        isMouseOver = false;
                    }
                }
                else if (button.IsMouseOverExpand && (button.SplitButton && !button.AutoExpandOnClick))
                {
                    isMouseOver = false;
                }
                else if (button.IsMouseOverExpand && (!isExpandPart && !button.AutoExpandOnClick))
                {
                    isMouseOver = false;
                }
            }
            if (isMouseOver)
            {
                if (!button.HotForeColor.IsEmpty)
                {
                    empty = button.HotForeColor;
                }
            }
            else if (!button.ForeColor.IsEmpty)
            {
                empty = button.ForeColor;
            }
            if (empty.IsEmpty && (buttonColorTable != null))
            {
                if (button.GetEnabled(pa.ContainerControl))
                {
                    empty = !button.IsMouseDown ? ((!isMouseOver || (StyleManager.IsMetro(button.EffectiveStyle) && button.Expanded)) ? ((!button.Expanded || (!button.AutoExpandOnClick || button.SplitButton)) ? ((!button.Checked || this.IsOnMenu(button, pa)) ? buttonColorTable.Default.Text : buttonColorTable.Checked.Text) : buttonColorTable.Expanded.Text) : buttonColorTable.MouseOver.Text) : buttonColorTable.Pressed.Text;
                }
                else if (buttonColorTable.Disabled != null)
                {
                    empty = buttonColorTable.Disabled.Text;
                }
            }
            return (!empty.IsEmpty ? empty : base.GetTextColor(button, pa));
        }

        private bool IsOffice2003Rendering(ButtonItem button, ItemPaintArgs pa) => 
            false;

        public static void PaintBackground(Graphics g, Office2007ButtonItemStateColorTable stateColors, Rectangle r, IShapeDescriptor shape)
        {
            PaintBackground(g, stateColors, r, shape, false);
        }

        public static void PaintBackground(Graphics g, Office2007ButtonItemStateColorTable stateColors, Rectangle r, IShapeDescriptor shape, bool isDefault)
        {
            PaintBackground(g, stateColors, r, shape, isDefault, true);
        }

        public static unsafe void PaintBackground(Graphics g, Office2007ButtonItemStateColorTable stateColors, Rectangle r, IShapeDescriptor shape, bool isDefault, bool paintBorder)
        {
            float num = 0.35f;
            float num2 = 0.65f;
            if (shape.CanDrawShape(r) && (stateColors != null))
            {
                Rectangle bounds = r;
                Rectangle rect = new Rectangle(bounds.X, bounds.Y, bounds.Width, (int) (bounds.Height * num));
                if (!stateColors.OuterBorder.IsEmpty && paintBorder)
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Width--;
                }
                GraphicsPath path = shape.GetShape(bounds);
                if (stateColors.Background != null)
                {
                    if (path != null)
                    {
                        if (stateColors.Background.End.IsEmpty)
                        {
                            using (SolidBrush brush = new SolidBrush(stateColors.Background.Start))
                            {
                                g.FillPath(brush, path);
                            }
                        }
                        else
                        {
                            using (LinearGradientBrush brush2 = new LinearGradientBrush(bounds, stateColors.Background.Start, stateColors.Background.End, (float) stateColors.Background.GradientAngle))
                            {
                                g.FillPath(brush2, path);
                            }
                        }
                        path.Dispose();
                    }
                }
                else
                {
                    if ((path != null) && ((stateColors.TopBackground != null) && (stateColors.BottomBackground != null)))
                    {
                        if (!stateColors.TopBackground.End.IsEmpty || !stateColors.BottomBackground.End.IsEmpty)
                        {
                            using (LinearGradientBrush brush5 = new LinearGradientBrush(bounds, stateColors.TopBackground.Start, stateColors.BottomBackground.End, (float) stateColors.TopBackground.GradientAngle))
                            {
                                ColorBlend blend = new ColorBlend(4);
                                blend.Colors = new Color[] { stateColors.TopBackground.Start, stateColors.TopBackground.End, stateColors.BottomBackground.Start, stateColors.BottomBackground.End };
                                float[] numArray = new float[4];
                                numArray[1] = num;
                                numArray[2] = num;
                                numArray[3] = 1f;
                                blend.Positions = numArray;
                                brush5.InterpolationColors = blend;
                                g.FillPath(brush5, path);
                            }
                        }
                        else if (stateColors.TopBackground.Start == stateColors.BottomBackground.Start)
                        {
                            using (SolidBrush brush3 = new SolidBrush(stateColors.TopBackground.Start))
                            {
                                g.FillPath(brush3, path);
                            }
                        }
                        else
                        {
                            using (LinearGradientBrush brush4 = new LinearGradientBrush(bounds, stateColors.TopBackground.Start, stateColors.BottomBackground.Start, (float) stateColors.TopBackground.GradientAngle))
                            {
                                g.FillPath(brush4, path);
                            }
                        }
                        path.Dispose();
                    }
                    if ((stateColors.TopBackgroundHighlight != null) && !stateColors.TopBackgroundHighlight.IsEmpty)
                    {
                        Rectangle rectangle3 = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
                        GraphicsPath path2 = new GraphicsPath();
                        path2.AddEllipse(rectangle3);
                        PathGradientBrush brush = new PathGradientBrush(path2) {
                            CenterColor = stateColors.TopBackgroundHighlight.Start
                        };
                        brush.SurroundColors = new Color[] { stateColors.TopBackgroundHighlight.End };
                        brush.CenterPoint = new PointF((float) (rectangle3.X + (rectangle3.Width / 2)), (float) bounds.Bottom);
                        Blend blend2 = new Blend();
                        float[] numArray2 = new float[3];
                        numArray2[1] = 0.5f;
                        numArray2[2] = 1f;
                        blend2.Factors = numArray2;
                        float[] numArray3 = new float[3];
                        numArray3[1] = 0.4f;
                        numArray3[2] = 1f;
                        blend2.Positions = numArray3;
                        brush.Blend = blend2;
                        g.FillRectangle(brush, rect);
                        brush.Dispose();
                        path2.Dispose();
                    }
                    int num3 = (int) (bounds.Height * num2);
                    rect = new Rectangle(bounds.X, bounds.Y + rect.Height, bounds.Width, bounds.Height - rect.Height);
                    if ((stateColors.BottomBackgroundHighlight != null) && !stateColors.BottomBackgroundHighlight.IsEmpty)
                    {
                        Rectangle rectangle4 = new Rectangle(bounds.X, (bounds.Y + num3) - 2, bounds.Width, bounds.Height + 4);
                        GraphicsPath path3 = new GraphicsPath();
                        path3.AddEllipse(rectangle4);
                        PathGradientBrush brush = new PathGradientBrush(path3) {
                            CenterColor = stateColors.BottomBackgroundHighlight.Start
                        };
                        brush.SurroundColors = new Color[] { stateColors.BottomBackgroundHighlight.End };
                        brush.CenterPoint = new PointF((float) (rectangle4.X + (rectangle4.Width / 2)), (float) bounds.Bottom);
                        Blend blend3 = new Blend();
                        float[] numArray4 = new float[3];
                        numArray4[1] = 0.5f;
                        numArray4[2] = 0.6f;
                        blend3.Factors = numArray4;
                        float[] numArray5 = new float[3];
                        numArray5[1] = 0.4f;
                        numArray5[2] = 1f;
                        blend3.Positions = numArray5;
                        brush.Blend = blend3;
                        g.FillRectangle(brush, rect);
                        brush.Dispose();
                        path3.Dispose();
                    }
                }
                if (paintBorder)
                {
                    SmoothingMode smoothingMode = g.SmoothingMode;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    if (!stateColors.OuterBorder.IsEmpty && (stateColors.OuterBorderWidth > 0))
                    {
                        Rectangle rectangle5 = r;
                        Rectangle* rectanglePtr2 = &rectangle5;
                        rectanglePtr2.Width--;
                        Rectangle* rectanglePtr3 = &rectangle5;
                        rectanglePtr3.Height--;
                        if (!(shape is EllipticalShapeDescriptor) || !stateColors.OuterBorder.End.IsEmpty)
                        {
                            GraphicsPath path4 = shape.GetShape(rectangle5);
                            if (path4 != null)
                            {
                                DisplayHelp.DrawGradientPath(g, path4, r, stateColors.OuterBorder, stateColors.OuterBorderWidth);
                                path4.Dispose();
                            }
                        }
                        else
                        {
                            Rectangle* rectanglePtr4 = &rectangle5;
                            rectanglePtr4.Width -= stateColors.OuterBorderWidth / 2;
                            Rectangle* rectanglePtr5 = &rectangle5;
                            rectanglePtr5.Height -= stateColors.OuterBorderWidth / 2;
                            using (Pen pen = new Pen(stateColors.OuterBorder.Start, (float) stateColors.OuterBorderWidth))
                            {
                                g.DrawEllipse(pen, rectangle5);
                            }
                        }
                        if (isDefault)
                        {
                            Color color = Color.FromArgb(0x80, stateColors.OuterBorder.Start);
                            r.Inflate(-1, -1);
                            DisplayHelp.DrawRectangle(g, color, r);
                            r.Inflate(-1, -1);
                            DisplayHelp.DrawRectangle(g, color, r);
                        }
                    }
                    if (!isDefault && !stateColors.InnerBorder.IsEmpty)
                    {
                        Rectangle rectangle6 = r;
                        rectangle6.Inflate(-1, -1);
                        Rectangle* rectanglePtr6 = &rectangle6;
                        rectanglePtr6.Width--;
                        Rectangle* rectanglePtr7 = &rectangle6;
                        rectanglePtr7.Height--;
                        using (GraphicsPath path5 = shape.GetInnerShape(rectangle6, 1))
                        {
                            DisplayHelp.DrawGradientPath(g, path5, rectangle6, stateColors.InnerBorder, 1);
                        }
                    }
                    g.SmoothingMode = smoothingMode;
                }
            }
        }

        public override void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintButtonBackground(button, pa, image);
            }
            else
            {
                if ((button is ApplicationButton) && (this.m_ColorTable.RibbonControl.StartButtonDefault != null))
                {
                    Image startButtonDefault = this.m_ColorTable.RibbonControl.StartButtonDefault;
                    if (button.IsMouseDown || button.Expanded)
                    {
                        startButtonDefault = this.m_ColorTable.RibbonControl.StartButtonPressed;
                    }
                    else if (button.IsMouseOver)
                    {
                        startButtonDefault = this.m_ColorTable.RibbonControl.StartButtonMouseOver;
                    }
                    if (startButtonDefault != null)
                    {
                        if (Office2007ColorTable.CloneImagesOnAccess)
                        {
                            startButtonDefault = startButtonDefault.Clone() as Image;
                        }
                        pa.Graphics.DrawImageUnscaled(startButtonDefault, new Point(button.LeftInternal + ((button.WidthInternal - startButtonDefault.Width) / 2), button.TopInternal + ((button.HeightInternal - startButtonDefault.Height) / 2)));
                        if (Office2007ColorTable.CloneImagesOnAccess)
                        {
                            startButtonDefault.Dispose();
                        }
                    }
                }
                this.PaintState(button, pa, image, button.DisplayRectangle, button.IsMouseDown);
            }
        }

        public override void PaintButtonCheck(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintButtonCheck(button, pa, image, r);
            }
            else if (this.IsOnMenu(button, pa))
            {
                base.PaintButtonCheck(button, pa, image, r);
            }
        }

        protected override void PaintButtonCheckBackground(ButtonItem button, ItemPaintArgs pa, Rectangle r)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintButtonCheckBackground(button, pa, r);
            }
            else
            {
                Graphics g = pa.Graphics;
                bool flag = this.IsOnMenu(button, pa);
                int cornerSize = this.m_CornerSize;
                if (pa.ContainerControl is ButtonX)
                {
                    cornerSize = ((ButtonX) pa.ContainerControl).CornerSize;
                }
                if (!button.IsMouseOver || flag)
                {
                    Rectangle rectangle = r;
                    rectangle.Inflate(-1, -1);
                    DisplayHelp.FillRectangle(g, rectangle, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackgroundGradientAngle);
                    DisplayHelp.DrawRoundedRectangle(g, pa.Colors.ItemCheckedBorder, r, cornerSize);
                }
            }
        }

        public override void PaintButtonMouseOver(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintButtonMouseOver(button, pa, image, r);
            }
        }

        public override unsafe void PaintExpandButton(ButtonItem button, ItemPaintArgs pa)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintExpandButton(button, pa);
            }
            else
            {
                Graphics graphics = pa.Graphics;
                bool flag = this.IsOnMenu(button, pa);
                Rectangle displayRectangle = button.DisplayRectangle;
                bool isMouseOver = button.IsMouseOver;
                bool flag3 = IsItemEnabled(button, pa);
                Color empty = Color.Empty;
                eButtonContainer buttonContainerQualifier = this.GetButtonContainerQualifier(pa, button);
                Office2007ButtonItemColorTable colorTable = this.GetColorTable(button, buttonContainerQualifier);
                if (buttonContainerQualifier == eButtonContainer.RibbonStrip)
                {
                    empty = this.GetTextColor(button, pa);
                }
                if (empty.IsEmpty)
                {
                    empty = this.GetTextColor(button, pa, colorTable, true);
                }
                using (SolidBrush brush = new SolidBrush(empty))
                {
                    if (((button.SubItems.Count > 0) || (button.PopupType == ePopupType.Container)) && button.ShowSubItems)
                    {
                        if (flag)
                        {
                            Point[] points = new Point[3];
                            if (pa.RightToLeft)
                            {
                                points[0].X = displayRectangle.Left + 8;
                                points[0].Y = displayRectangle.Top + ((displayRectangle.Height - 8) / 2);
                                points[1].X = points[0].X;
                                points[1].Y = points[0].Y + 8;
                                points[2].X = points[0].X - 4;
                                points[2].Y = points[0].Y + 4;
                            }
                            else
                            {
                                points[0].X = (displayRectangle.Left + displayRectangle.Width) - 12;
                                points[0].Y = displayRectangle.Top + ((displayRectangle.Height - 8) / 2);
                                points[1].X = points[0].X;
                                points[1].Y = points[0].Y + 8;
                                points[2].X = points[0].X + 4;
                                points[2].Y = points[0].Y + 4;
                            }
                            graphics.SmoothingMode = SmoothingMode.None;
                            graphics.FillPolygon(brush, points);
                            graphics.SmoothingMode = graphics.SmoothingMode;
                        }
                        else if (!button.SubItemsRect.IsEmpty)
                        {
                            Point[] points = new Point[3];
                            Rectangle subItemsRect = button.SubItemsRect;
                            if (pa.IsOnRibbonBar && ((button.ImagePosition == eImagePosition.Top) && (!button.SplitButton && (button.Text.Length > 0))))
                            {
                                Rectangle* rectanglePtr1 = &subItemsRect;
                                rectanglePtr1.Y -= 3;
                            }
                            if (button.PopupSide == ePopupSide.Default)
                            {
                                if (pa.IsOnMenu)
                                {
                                    if (pa.RightToLeft)
                                    {
                                        points[0].X = ((displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2)) + 3;
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                                        points[1].X = points[0].X;
                                        points[1].Y = points[0].Y + 6;
                                        points[2].X = points[0].X - 3;
                                        points[2].Y = points[0].Y + 3;
                                    }
                                    else
                                    {
                                        points[0].X = (displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2);
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                                        points[1].X = points[0].X;
                                        points[1].Y = points[0].Y + 6;
                                        points[2].X = points[0].X + 3;
                                        points[2].Y = points[0].Y + 3;
                                    }
                                }
                                else if (button.Orientation == eOrientation.Horizontal)
                                {
                                    points[0].X = (displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2);
                                    points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 1;
                                    points[1].X = points[0].X + 5;
                                    points[1].Y = points[0].Y;
                                    points[2].X = points[0].X + 2;
                                    points[2].Y = points[0].Y + 3;
                                }
                                else
                                {
                                    points[0].X = ((displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 3) / 2)) + 1;
                                    points[0].Y = (displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 5) / 2);
                                    points[1].X = points[0].X;
                                    points[1].Y = points[0].Y + 6;
                                    points[2].X = points[0].X - 3;
                                    points[2].Y = points[0].Y + 3;
                                }
                            }
                            else
                            {
                                switch (button.PopupSide)
                                {
                                    case ePopupSide.Left:
                                        points[0].X = ((displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2)) + 3;
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                                        points[1].X = points[0].X;
                                        points[1].Y = points[0].Y + 6;
                                        points[2].X = points[0].X - 3;
                                        points[2].Y = points[0].Y + 3;
                                        break;

                                    case ePopupSide.Right:
                                        points[0].X = (displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2);
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                                        points[1].X = points[0].X;
                                        points[1].Y = points[0].Y + 6;
                                        points[2].X = points[0].X + 3;
                                        points[2].Y = points[0].Y + 3;
                                        break;

                                    case ePopupSide.Top:
                                        points[0].X = (displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2);
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 4;
                                        points[1].X = points[0].X + 6;
                                        points[1].Y = points[0].Y;
                                        points[2].X = points[0].X + 3;
                                        points[2].Y = points[0].Y - 4;
                                        break;

                                    case ePopupSide.Bottom:
                                        points[0].X = ((displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2)) + 1;
                                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 1;
                                        points[1].X = points[0].X + 5;
                                        points[1].Y = points[0].Y;
                                        points[2].X = points[0].X + 2;
                                        points[2].Y = points[0].Y + 3;
                                        break;

                                    default:
                                        break;
                                }
                            }
                            if (button.SplitButton && (!button.TextDrawRect.IsEmpty && (button.ImagePosition == eImagePosition.Top)))
                            {
                                Point* pointPtr1 = points;
                                pointPtr1.Y -= 3;
                                Point* pointPtr2 = &(points[1]);
                                pointPtr2.Y -= 3;
                                Point* pointPtr3 = &(points[2]);
                                pointPtr3.Y -= 3;
                            }
                            if (flag3)
                            {
                                graphics.SmoothingMode = SmoothingMode.None;
                                graphics.FillPolygon(brush, points);
                                graphics.SmoothingMode = graphics.SmoothingMode;
                            }
                            else
                            {
                                SmoothingMode smoothingMode = graphics.SmoothingMode;
                                graphics.SmoothingMode = SmoothingMode.None;
                                using (SolidBrush brush2 = new SolidBrush(pa.Colors.ItemDisabledText))
                                {
                                    graphics.FillPolygon(brush2, points);
                                }
                                graphics.SmoothingMode = smoothingMode;
                            }
                        }
                        Rectangle totalSubItemsRect = this.GetTotalSubItemsRect(button);
                        if ((flag3 && (!totalSubItemsRect.IsEmpty && (isMouseOver || (button.Expanded && !pa.IsOnMenu)))) && !button.AutoExpandOnClick)
                        {
                            totalSubItemsRect.Offset(displayRectangle.Location);
                            Point[] pointArray3 = new Point[4];
                            if (!(pa.ContainerControl is RibbonBar) || ((button.ImagePosition != eImagePosition.Top) && (button.ImagePosition != eImagePosition.Bottom)))
                            {
                                Rectangle* rectanglePtr2 = &totalSubItemsRect;
                                rectanglePtr2.Y++;
                                Rectangle* rectanglePtr3 = &totalSubItemsRect;
                                rectanglePtr3.Height -= 3;
                                if (pa.RightToLeft)
                                {
                                    totalSubItemsRect.X = totalSubItemsRect.Right - 1;
                                }
                                pointArray3[0] = new Point(totalSubItemsRect.X, totalSubItemsRect.Y);
                                pointArray3[1] = new Point(totalSubItemsRect.X, totalSubItemsRect.Bottom);
                                pointArray3[2] = new Point(totalSubItemsRect.X + 1, totalSubItemsRect.Y);
                                pointArray3[3] = new Point(totalSubItemsRect.X + 1, totalSubItemsRect.Bottom);
                            }
                            else
                            {
                                pointArray3[0] = new Point(totalSubItemsRect.X + 1, totalSubItemsRect.Y);
                                pointArray3[1] = new Point(totalSubItemsRect.Right - 2, totalSubItemsRect.Y);
                                pointArray3[2] = new Point(totalSubItemsRect.X + 1, totalSubItemsRect.Y + 1);
                                pointArray3[3] = new Point(totalSubItemsRect.Right - 2, totalSubItemsRect.Y + 1);
                                if (button.SplitButton)
                                {
                                    Point* pointPtr4 = pointArray3;
                                    pointPtr4.Y--;
                                    Point* pointPtr5 = &(pointArray3[1]);
                                    pointPtr5.Y--;
                                    Point* pointPtr6 = &(pointArray3[2]);
                                    pointPtr6.Y--;
                                    Point* pointPtr7 = &(pointArray3[3]);
                                    pointPtr7.Y--;
                                }
                            }
                            eDotNetBarStyle effectiveStyle = button.EffectiveStyle;
                            if (((effectiveStyle != eDotNetBarStyle.Office2010) && ((effectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(effectiveStyle))) || button.Checked)
                            {
                                using (Pen pen = new Pen(colorTable.MouseOver.SplitBorder.Start))
                                {
                                    graphics.DrawLine(pen, pointArray3[0], pointArray3[1]);
                                }
                                using (Pen pen2 = new Pen(colorTable.MouseOver.SplitBorderLight.Start))
                                {
                                    graphics.DrawLine(pen2, pointArray3[2], pointArray3[3]);
                                }
                            }
                        }
                    }
                }
            }
        }

        protected override unsafe void PaintMenuItemSide(ButtonItem button, ItemPaintArgs pa, Rectangle sideRect)
        {
            if (this.IsOffice2003Rendering(button, pa))
            {
                base.PaintMenuItemSide(button, pa, sideRect);
            }
            else
            {
                Graphics g = pa.Graphics;
                Office2007MenuColorTable menu = this.m_ColorTable.Menu;
                Region region = g.Clip.Clone();
                g.SetClip(sideRect);
                sideRect.Inflate(0, 1);
                if ((button.MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && !button.RecentlyUsed)
                {
                    DisplayHelp.FillRectangle(g, sideRect, menu.SideUnused);
                }
                else
                {
                    DisplayHelp.FillRectangle(g, sideRect, menu.Side);
                }
                if (pa.RightToLeft)
                {
                    Point start = new Point(sideRect.X, sideRect.Y);
                    DisplayHelp.DrawGradientLine(g, start, new Point(start.X, start.Y + sideRect.Height), menu.SideBorder, 1);
                    Point* pointPtr1 = &start;
                    pointPtr1.X++;
                    DisplayHelp.DrawGradientLine(g, start, new Point(start.X, start.Y + sideRect.Height), menu.SideBorderLight, 1);
                }
                else
                {
                    Point start = new Point(sideRect.Right - 2, sideRect.Y);
                    DisplayHelp.DrawGradientLine(g, start, new Point(start.X, start.Y + sideRect.Height), menu.SideBorder, 1);
                    Point* pointPtr2 = &start;
                    pointPtr2.X++;
                    DisplayHelp.DrawGradientLine(g, start, new Point(start.X, start.Y + sideRect.Height), menu.SideBorderLight, 1);
                }
                if (region != null)
                {
                    g.Clip = region;
                }
                else
                {
                    g.ResetClip();
                }
            }
        }

        protected virtual void PaintState(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r, bool isMouseDown)
        {
            if (!r.IsEmpty)
            {
                bool isOnMenu = pa.IsOnMenu;
                Office2007ColorTable colorTable = this.ColorTable;
                Graphics g = pa.Graphics;
                IShapeDescriptor buttonShape = this.GetButtonShape(button, pa);
                eButtonContainer buttonContainerQualifier = this.GetButtonContainerQualifier(pa, button);
                Office2007ButtonItemColorTable table = this.GetColorTable(button, buttonContainerQualifier);
                using (Region region = g.Clip)
                {
                    g.SetClip(r, CombineMode.Intersect);
                    Office2007ButtonItemStateColorTable stateColors = table.Default;
                    if (this.IsOnMenu(button, pa))
                    {
                        Rectangle sideRect = new Rectangle(button.DisplayRectangle.Left, button.DisplayRectangle.Top, button.ImageDrawRect.Right, button.DisplayRectangle.Height);
                        if (pa.RightToLeft)
                        {
                            sideRect = new Rectangle(button.DisplayRectangle.Right - button.ImageDrawRect.Width, button.DisplayRectangle.Top, button.ImageDrawRect.Width, button.DisplayRectangle.Height);
                        }
                        this.PaintMenuItemSide(button, pa, sideRect);
                    }
                    if (!IsItemEnabled(button, pa))
                    {
                        if (!isOnMenu)
                        {
                            this.PaintStateBackground(button, g, table.Disabled, r, buttonShape, pa.IsDefaultButton, true);
                        }
                        g.Clip = region;
                    }
                    else
                    {
                        bool flag2 = false;
                        bool flag3 = false;
                        if (button.DesignMode)
                        {
                            if (button.Checked && !this.IsOnMenu(button, pa))
                            {
                                stateColors = table.Checked;
                            }
                            else if (button.Expanded && (button.HotTrackingStyle != eHotTrackingStyle.Image))
                            {
                                stateColors = table.Expanded;
                                flag3 = true;
                            }
                        }
                        else
                        {
                            if (button.IsMouseOver && ((button.HotTrackingStyle != eHotTrackingStyle.Image) && (button.HotTrackingStyle != eHotTrackingStyle.None)))
                            {
                                stateColors = table.MouseOver;
                                flag2 = true;
                            }
                            if (isMouseDown && ((button.HotTrackingStyle != eHotTrackingStyle.Image) && (button.HotTrackingStyle != eHotTrackingStyle.None)))
                            {
                                if (table.Pressed != null)
                                {
                                    stateColors = table.Pressed;
                                }
                            }
                            else if (button.Checked && (!button.IsMouseOver && !this.IsOnMenu(button, pa)))
                            {
                                stateColors = table.Checked;
                            }
                            else if (button.Expanded && ((button.HotTrackingStyle != eHotTrackingStyle.Image) && (flag2 || !pa.IsOnMenu)))
                            {
                                stateColors = table.Expanded;
                                flag3 = true;
                            }
                        }
                        Rectangle totalSubItemsRect = this.GetTotalSubItemsRect(button);
                        bool flag4 = ((flag2 || flag3) && (!button.AutoExpandOnClick && !totalSubItemsRect.IsEmpty)) && !this.IsOnMenu(button, pa);
                        eDotNetBarStyle effectiveStyle = button.EffectiveStyle;
                        totalSubItemsRect.Offset(button.DisplayRectangle.Location);
                        if (!flag4 || (button.Checked || ((effectiveStyle != eDotNetBarStyle.Office2010) && ((effectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(effectiveStyle)))))
                        {
                            this.PaintStateBackground(button, g, stateColors, r, buttonShape, pa.IsDefaultButton, !pa.IsOnNavigationBar);
                        }
                        else
                        {
                            Rectangle[] rectangleArray = DisplayHelp.ExcludeRectangle(r, totalSubItemsRect);
                            if ((rectangleArray.Length > 0) && (button.IsMouseOverExpand || button.Expanded))
                            {
                                rectangleArray = DisplayHelp.ExcludeRectangle(r, rectangleArray[0]);
                            }
                            if (rectangleArray.Length <= 0)
                            {
                                this.PaintStateBackground(button, g, stateColors, r, buttonShape, pa.IsDefaultButton, !pa.IsOnNavigationBar);
                            }
                            else
                            {
                                this.PaintStateBackground(button, g, table.MouseOverSplitInactive, r, buttonShape, pa.IsDefaultButton, !pa.IsOnNavigationBar);
                                if ((rectangleArray[0].X == r.X) && (rectangleArray[0].Right < r.Right))
                                {
                                    buttonShape = StyleManager.IsMetro(effectiveStyle) ? _DefaultMetroShape : _DefaultOffice2007LeftShape;
                                }
                                else if ((rectangleArray[0].X > r.X) && (rectangleArray[0].Right == r.Right))
                                {
                                    buttonShape = StyleManager.IsMetro(effectiveStyle) ? _DefaultMetroShape : _DefaultOffice2007RightShape;
                                }
                                else if ((rectangleArray[0].Y == r.Y) && (rectangleArray[0].Bottom < r.Bottom))
                                {
                                    buttonShape = StyleManager.IsMetro(effectiveStyle) ? _DefaultMetroShape : _DefaultOffice2007TopShape;
                                }
                                else if ((rectangleArray[0].Y > r.Y) && (rectangleArray[0].Bottom == r.Bottom))
                                {
                                    buttonShape = StyleManager.IsMetro(effectiveStyle) ? _DefaultMetroShape : _DefaultOffice2007BottomShape;
                                }
                                this.PaintStateBackground(button, g, stateColors, rectangleArray[0], buttonShape, pa.IsDefaultButton, !pa.IsOnNavigationBar);
                            }
                        }
                        if (flag4 && ((effectiveStyle != eDotNetBarStyle.Office2010) && ((effectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(effectiveStyle))))
                        {
                            using (Brush brush = this.GetOverlayInactiveBrush())
                            {
                                Rectangle displayRectangle = button.DisplayRectangle;
                                displayRectangle.Inflate(-1, -1);
                                if (!button.IsMouseOverExpand && !flag3)
                                {
                                    totalSubItemsRect.Inflate(-1, -1);
                                    g.SetClip(totalSubItemsRect, CombineMode.Intersect);
                                    GraphicsPath shape = buttonShape.GetShape(displayRectangle);
                                    if (shape != null)
                                    {
                                        g.FillPath(brush, shape);
                                        shape.Dispose();
                                    }
                                }
                                else if (!flag2 || button.IsMouseOverExpand)
                                {
                                    g.SetClip(totalSubItemsRect, CombineMode.Exclude);
                                    GraphicsPath shape = buttonShape.GetShape(displayRectangle);
                                    if (shape != null)
                                    {
                                        g.FillPath(brush, shape);
                                        shape.Dispose();
                                    }
                                }
                            }
                        }
                        g.Clip = region;
                    }
                }
            }
        }

        protected virtual void PaintStateBackground(ButtonItem button, Graphics g, Office2007ButtonItemStateColorTable stateColors, Rectangle r, IShapeDescriptor shape, bool isDefault, bool paintBorder)
        {
            PaintBackground(g, stateColors, r, shape, isDefault, paintBorder);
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

