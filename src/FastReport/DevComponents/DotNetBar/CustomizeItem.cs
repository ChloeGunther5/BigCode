namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class CustomizeItem : PopupItem
    {
        private const int FIXED_SIZE = 14;
        private bool m_MouseOver;
        private string m_CustomizeStr = "";
        private string m_ResetStr = "";
        private string m_ThisToolTip;
        private bool m_Localized;
        private bool m_CustomizeItemVisible = true;
        private bool m_AutoSizeMenuImages = true;
        private Size m_MenuImageSize = Size.Empty;

        public CustomizeItem()
        {
            this.GlobalItem = false;
            this.m_MouseOver = false;
            base.m_SystemItem = true;
            this.CanCustomize = false;
            this.LoadResources();
            this.AutoCollapseOnClick = false;
            this.m_MenuImageSize = new Size(0x10, 0x10);
        }

        private void AddCustomizeItems()
        {
            this.SubItems.Clear();
            BaseItem parent = this.Parent;
            while ((parent != null) && (parent.SystemItem && (!parent.SystemItem || !(parent is GenericItemContainer))))
            {
                parent = parent.Parent;
            }
            if (parent != null)
            {
                BaseItem item;
                foreach (BaseItem item3 in parent.SubItems)
                {
                    if (!item3.SystemItem && item3.CanCustomize)
                    {
                        item = item3.Copy();
                        item.GlobalItem = false;
                        item.ClearClick();
                        item.BeginGroup = false;
                        item.Enabled = true;
                        item.SubItems.Clear();
                        item.Tooltip = "";
                        item.SetIsOnCustomizeMenu(true);
                        if (item3 is ButtonItem)
                        {
                            ((ButtonItem) item).HotTrackingStyle = eHotTrackingStyle.Default;
                            if (this.m_AutoSizeMenuImages && (!this.m_MenuImageSize.IsEmpty && (((ButtonItem) item).ImageSize != this.m_MenuImageSize)))
                            {
                                ((ButtonItem) item).ImageFixedSize = this.m_MenuImageSize;
                                ((ButtonItem) item).UseSmallImage = true;
                            }
                        }
                        item.Click += new EventHandler(this.ShowHideClick);
                        item.Tag = item3;
                        this.SubItems.Add(item);
                    }
                }
                if ((parent is GenericItemContainer) && (((GenericItemContainer) parent).MoreItems != null))
                {
                    foreach (BaseItem item5 in ((GenericItemContainer) parent).MoreItems.SubItems)
                    {
                        if (!item5.SystemItem)
                        {
                            item = item5.Copy();
                            item.GlobalItem = false;
                            item.ClearClick();
                            item.BeginGroup = false;
                            item.Enabled = true;
                            item.SubItems.Clear();
                            item.Tooltip = "";
                            item.SetIsOnCustomizeMenu(true);
                            item.Click += new EventHandler(this.ShowHideClick);
                            item.Tag = item5;
                            this.SubItems.Add(item);
                        }
                    }
                }
                item = null;
                ButtonItem item6 = null;
                IOwner owner = base.GetOwner() as IOwner;
                if ((owner != null) && owner.ShowResetButton)
                {
                    item6 = new ButtonItem {
                        GlobalItem = false,
                        BeginGroup = true,
                        Text = this.m_ResetStr
                    };
                    item6.SetIsOnCustomizeMenu(true);
                    item6.SetSystemItem(true);
                    item6.Orientation = eOrientation.Horizontal;
                    item6.Click += new EventHandler(this.ResetClick);
                    this.SubItems.Add(item6);
                }
                if (this.m_CustomizeItemVisible)
                {
                    item6 = new ButtonItem {
                        GlobalItem = false
                    };
                    if ((owner == null) || ((owner != null) && !owner.ShowResetButton))
                    {
                        item6.BeginGroup = true;
                    }
                    item6.Text = this.m_CustomizeStr;
                    item6.SetIsOnCustomizeMenu(true);
                    item6.SetSystemItem(true);
                    item6.Click += new EventHandler(this.CustomizeClick);
                    this.SubItems.Add(item6);
                }
                base.m_NeedRecalcSize = false;
            }
        }

        private void AddRemoveClick(object sender)
        {
            ((ButtonItem) sender).Expanded = !((ButtonItem) sender).Expanded;
        }

        protected virtual void ClearCustomizeItem()
        {
            this.SubItems.Clear();
        }

        public override BaseItem Copy()
        {
            CustomizeItem objCopy = new CustomizeItem();
            this.CopyToItem(objCopy);
            objCopy.CustomizeItemVisible = this.m_CustomizeItemVisible;
            return objCopy;
        }

        private void CustomizeClick(object sender, EventArgs e)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (owner != null)
            {
                CollapseAll(this);
                owner.Customize();
            }
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            if (itemXmlElement.HasAttribute("customizeitemvisible"))
            {
                this.m_CustomizeItemVisible = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("customizeitemvisible"));
            }
        }

        protected virtual Font GetFont()
        {
            Control containerControl = this.ContainerControl as Control;
            return ((containerControl == null) ? SystemFonts.DefaultFont : containerControl.Font);
        }

        private eTextFormat GetStringFormat() => 
            (eTextFormat.Default | eTextFormat.SingleLine) | eTextFormat.VerticalCenter;

        protected virtual string GetTooltipText() => 
            this.m_ThisToolTip;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            if ((objArg.Button == MouseButtons.Left) && !this.DesignMode)
            {
                this.MouseDownAction();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            this.m_MouseOver = true;
            this.Refresh();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseHover()
        {
            base.InternalMouseHover();
            this.MouseHoverCustomize();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this.m_MouseOver = false;
            this.Refresh();
        }

        protected virtual void LoadResources()
        {
            if (!this.m_Localized)
            {
                if (base.GetOwner() != null)
                {
                    this.m_Localized = true;
                }
                using (LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize))
                {
                    this.m_ThisToolTip = manager.GetLocalizedString(LocalizationKeys.CustomizeItemTooltip);
                    this.Text = manager.GetLocalizedString(LocalizationKeys.CustomizeItemAddRemove);
                    this.m_CustomizeStr = manager.GetLocalizedString(LocalizationKeys.CustomizeItemCustomize);
                    this.m_ResetStr = manager.GetLocalizedString(LocalizationKeys.CustomizeItemReset);
                }
            }
        }

        protected virtual void MouseDownAction()
        {
            this.Expanded = !base.m_Expanded;
        }

        protected virtual void MouseHoverCustomize()
        {
            if (!this.Expanded && IsOnPopup(this))
            {
                this.Expanded = true;
            }
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            base.OnContainerChanged(objOldContainer);
            this.LoadResources();
        }

        protected internal override void OnExpandChange()
        {
            if (this.Expanded)
            {
                this.SetupCustomizeItem();
            }
            base.OnExpandChange();
            if (!this.Expanded)
            {
                this.ClearCustomizeItem();
            }
        }

        protected override void OnTooltip(bool bShow)
        {
            this.LoadResources();
            base.OnTooltip(bShow);
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if (effectiveStyle == eDotNetBarStyle.Office2000)
                {
                    this.PaintOffice(pa);
                }
                else if (base.IsThemed && !base.IsOnMenu)
                {
                    this.PaintThemed(pa);
                }
                else
                {
                    if ((effectiveStyle == eDotNetBarStyle.Office2003) || ((effectiveStyle == eDotNetBarStyle.VS2005) || BarFunctions.IsOffice2007Style(effectiveStyle)))
                    {
                        this.PaintOffice2003(pa);
                        return;
                    }
                    this.PaintDotNet(pa);
                }
                if (!IsOnPopup(this))
                {
                    Point[] points = new Point[3];
                    if (base.m_Orientation == eOrientation.Vertical)
                    {
                        points[0].X = base.m_Rect.Left + 7;
                        points[0].Y = base.m_Rect.Top + 4;
                        points[1].X = points[0].X - 3;
                        points[1].Y = points[0].Y + 3;
                        points[2].X = points[0].X;
                        points[2].Y = points[0].Y + 6;
                        pa.Graphics.FillPolygon(SystemBrushes.ControlText, points);
                    }
                    else
                    {
                        points[0].X = (base.m_Rect.Left + (base.m_Rect.Width / 2)) - 1;
                        points[0].Y = base.m_Rect.Bottom - 4;
                        points[1].X = points[0].X - 2;
                        points[1].Y = points[0].Y - 3;
                        points[2].X = points[1].X + 5;
                        points[2].Y = points[1].Y;
                        pa.Graphics.FillPolygon(SystemBrushes.ControlText, points);
                    }
                    if (this.DesignMode && this.Focused)
                    {
                        Rectangle rect = base.m_Rect;
                        DesignTime.DrawDesignTimeSelection(pa.Graphics, rect, pa.Colors.ItemDesignTimeBorder);
                    }
                }
            }
        }

        private unsafe void PaintDotNet(ItemPaintArgs pa)
        {
            Rectangle rect = base.m_Rect;
            Graphics g = pa.Graphics;
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            if ((effectiveStyle == eDotNetBarStyle.Office2010) || ((effectiveStyle == eDotNetBarStyle.Office2007) || (effectiveStyle == eDotNetBarStyle.Windows7)))
            {
                Office2007ButtonItemStateColorTable stateColors = null;
                if (pa.Renderer is Office2007Renderer)
                {
                    Office2007ButtonItemColorTable table2 = ((Office2007Renderer) pa.Renderer).ColorTable.ButtonItemColors[0];
                    stateColors = !this.Expanded ? (!this.m_MouseOver ? table2.Default : table2.MouseOver) : table2.Expanded;
                }
                if (stateColors != null)
                {
                    Office2007ButtonItemPainter.PaintBackground(g, stateColors, rect, RoundRectangleShapeDescriptor.RoundCorner2, false, true);
                }
            }
            else
            {
                if (!this.Expanded)
                {
                    if (this.m_MouseOver)
                    {
                        rect = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Width - 2, base.m_Rect.Height);
                        DisplayHelp.FillRectangle(g, rect, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, pa.Colors.ItemHotBackgroundGradientAngle);
                        DisplayHelp.DrawRectangle(g, pa.Colors.ItemHotBorder, rect);
                    }
                }
                else
                {
                    rect = new Rectangle(base.m_Rect.Left + 2, base.m_Rect.Top + 2, base.m_Rect.Width - 2, base.m_Rect.Height - 2);
                    g.FillRectangle(SystemBrushes.ControlDark, rect);
                    rect.Offset(-2, -2);
                    Rectangle* rectanglePtr1 = &rect;
                    rectanglePtr1.Height += 2;
                    DisplayHelp.FillRectangle(g, rect, pa.Colors.ItemExpandedBackground, pa.Colors.ItemExpandedBackground2, pa.Colors.ItemExpandedBackgroundGradientAngle);
                    DisplayHelp.DrawRectangle(g, pa.Colors.MenuBorder, rect);
                }
                if (!IsOnPopup(this))
                {
                    return;
                }
                if (this.Expanded)
                {
                    DisplayHelp.FillRectangle(g, base.m_Rect, pa.Colors.ItemExpandedBackground, pa.Colors.ItemExpandedBackground2, pa.Colors.ItemExpandedBackgroundGradientAngle);
                    DisplayHelp.DrawRectangle(g, pa.Colors.MenuBorder, base.m_Rect);
                }
            }
            Font font = null;
            font = this.GetFont();
            Rectangle bounds = base.m_Rect;
            bounds.Inflate(-1, -1);
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Width -= 6;
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.X += 4;
            TextDrawing.DrawString(g, base.m_Text, font, SystemColors.ControlText, bounds, this.GetStringFormat());
            Point[] points = new Point[3];
            points[0].X = base.m_Rect.Right - 6;
            points[0].Y = (base.m_Rect.Top + (base.m_Rect.Height / 2)) + 3;
            points[1].X = points[0].X - 2;
            points[1].Y = points[0].Y - 3;
            points[2].X = points[1].X + 5;
            points[2].Y = points[1].Y;
            g.FillPolygon(SystemBrushes.ControlText, points);
        }

        private unsafe void PaintOffice(ItemPaintArgs pa)
        {
            Graphics graphics = pa.Graphics;
            if (this.Expanded)
            {
                ControlPaint.DrawBorder3D(graphics, base.m_Rect, Border3DStyle.SunkenOuter);
            }
            else if (this.m_MouseOver)
            {
                ControlPaint.DrawBorder3D(graphics, base.m_Rect, Border3DStyle.RaisedInner);
            }
            if (IsOnPopup(this))
            {
                Font font = null;
                eTextFormat stringFormat = this.GetStringFormat();
                font = this.GetFont();
                Rectangle rect = base.m_Rect;
                rect.Inflate(-1, -1);
                Rectangle* rectanglePtr1 = &rect;
                rectanglePtr1.Width -= 6;
                if (this.Expanded)
                {
                    rect.Offset(1, 1);
                    Rectangle* rectanglePtr2 = &rect;
                    rectanglePtr2.Width--;
                    Rectangle* rectanglePtr3 = &rect;
                    rectanglePtr3.Height--;
                }
                TextDrawing.DrawString(graphics, base.m_Text, font, SystemColors.ControlText, rect, stringFormat);
                Point[] points = new Point[3];
                points[0].X = base.m_Rect.Right - 8;
                points[0].Y = (base.m_Rect.Top + (base.m_Rect.Height / 2)) + 3;
                points[1].X = points[0].X - 2;
                points[1].Y = points[0].Y - 3;
                points[2].X = points[1].X + 5;
                points[2].Y = points[1].Y;
                graphics.FillPolygon(SystemBrushes.ControlText, points);
            }
        }

        private unsafe void PaintOffice2003(ItemPaintArgs pa)
        {
            if (IsOnPopup(this))
            {
                this.PaintDotNet(pa);
            }
            else
            {
                Graphics g = pa.Graphics;
                Rectangle rect = base.m_Rect;
                GraphicsPath path = new GraphicsPath();
                if (this.Orientation == eOrientation.Vertical)
                {
                    Rectangle* rectanglePtr1 = &rect;
                    rectanglePtr1.Y += 2;
                    Rectangle* rectanglePtr2 = &rect;
                    rectanglePtr2.Height--;
                    Rectangle* rectanglePtr3 = &rect;
                    rectanglePtr3.X -= 2;
                    Rectangle* rectanglePtr4 = &rect;
                    rectanglePtr4.Width += 2;
                    if (pa.RightToLeft)
                    {
                        path.AddLine(rect.Right, rect.Y, rect.Right - 2, rect.Y + 2);
                        path.AddLine(rect.X + 2, rect.Y + 2, rect.X, rect.Y);
                        path.AddLine(rect.X, rect.Bottom - 2, rect.X + 2, rect.Bottom);
                        path.AddLine(rect.Right - 2, rect.Bottom, rect.Right, rect.Bottom - 2);
                    }
                    else
                    {
                        path.AddLine(rect.X, rect.Y, rect.X + 2, rect.Y + 2);
                        path.AddLine(rect.Right - 2, rect.Y + 2, rect.Right, rect.Y);
                        path.AddLine(rect.Right, rect.Bottom - 2, rect.Right - 2, rect.Bottom);
                        path.AddLine(rect.X + 2, rect.Bottom, rect.X, rect.Bottom - 2);
                    }
                    path.CloseAllFigures();
                }
                else
                {
                    Rectangle* rectanglePtr5 = &rect;
                    rectanglePtr5.X += 2;
                    Rectangle* rectanglePtr6 = &rect;
                    rectanglePtr6.Width--;
                    Rectangle* rectanglePtr7 = &rect;
                    rectanglePtr7.Y -= 2;
                    Rectangle* rectanglePtr8 = &rect;
                    rectanglePtr8.Height += 3;
                    if (!pa.RightToLeft)
                    {
                        path.AddLine(rect.X, rect.Y, rect.X + 2, rect.Y + 2);
                        path.AddLine(rect.X + 2, rect.Bottom - 2, rect.X, rect.Bottom);
                        path.AddLine(rect.Right - 2, rect.Bottom, rect.Right, rect.Bottom - 2);
                        path.AddLine(rect.Right, rect.Y + 2, rect.Right - 2, rect.Y);
                    }
                    else
                    {
                        Rectangle* rectanglePtr9 = &rect;
                        rectanglePtr9.X -= 2;
                        path.AddLine(rect.Right, rect.Y, rect.Right - 2, rect.Y + 2);
                        path.AddLine(rect.Right - 2, rect.Bottom - 2, rect.Right, rect.Bottom);
                        path.AddLine(rect.X + 2, rect.Bottom, rect.X, rect.Bottom - 2);
                        path.AddLine(rect.X, rect.Y + 2, rect.X + 2, rect.Y);
                    }
                    path.CloseAllFigures();
                }
                SmoothingMode smoothingMode = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (this.Expanded)
                {
                    DisplayHelp.FillPath(g, path, pa.Colors.ItemPressedBackground, pa.Colors.ItemPressedBackground2, pa.Colors.ItemPressedBackgroundGradientAngle);
                }
                else if (this.m_MouseOver)
                {
                    DisplayHelp.FillPath(g, path, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, pa.Colors.ItemHotBackgroundGradientAngle);
                }
                else
                {
                    DisplayHelp.FillPath(g, path, pa.Colors.CustomizeBackground, pa.Colors.CustomizeBackground2, pa.Colors.CustomizeBackgroundGradientAngle);
                }
                g.SmoothingMode = smoothingMode;
                if (this.Orientation == eOrientation.Vertical)
                {
                    Point[] points = new Point[3];
                    points[0].X = ((rect.Left + ((base.m_Rect.Width - 4) / 2)) + 2) + 1;
                    points[0].Y = (rect.Bottom - 3) + 1;
                    points[1].X = points[0].X - 2;
                    points[1].Y = points[0].Y - 3;
                    points[2].X = points[1].X + 5;
                    points[2].Y = points[1].Y;
                    using (SolidBrush brush = new SolidBrush(SystemColors.Window))
                    {
                        g.FillPolygon(brush, points);
                    }
                    using (Pen pen = new Pen(pa.Colors.CustomizeText, 1f))
                    {
                        g.DrawLine(pen, (int) (rect.Left + ((base.m_Rect.Width - 4) / 2)), (int) (rect.Bottom - 9), (int) ((rect.Left + ((base.m_Rect.Width - 4) / 2)) + 4), (int) (rect.Bottom - 9));
                    }
                    points = new Point[3];
                    points[0].X = (rect.Left + ((base.m_Rect.Width - 4) / 2)) + 2;
                    points[0].Y = rect.Bottom - 3;
                    points[1].X = points[0].X - 2;
                    points[1].Y = points[0].Y - 3;
                    points[2].X = points[1].X + 5;
                    points[2].Y = points[1].Y;
                    using (SolidBrush brush2 = new SolidBrush(pa.Colors.CustomizeText))
                    {
                        g.FillPolygon(brush2, points);
                    }
                }
                else
                {
                    Point[] points = new Point[3];
                    points[0].X = ((rect.Left + ((base.m_Rect.Width - 4) / 2)) + 2) + 1;
                    points[0].Y = (rect.Bottom - 5) + 1;
                    points[1].X = points[0].X - 2;
                    points[1].Y = points[0].Y - 3;
                    points[2].X = points[1].X + 5;
                    points[2].Y = points[1].Y;
                    using (SolidBrush brush3 = new SolidBrush(SystemColors.Window))
                    {
                        g.FillPolygon(brush3, points);
                    }
                    using (Pen pen2 = new Pen(pa.Colors.CustomizeText, 1f))
                    {
                        g.DrawLine(pen2, (int) (rect.Left + ((base.m_Rect.Width - 4) / 2)), (int) (rect.Bottom - 11), (int) ((rect.Left + ((base.m_Rect.Width - 4) / 2)) + 4), (int) (rect.Bottom - 11));
                    }
                    points = new Point[3];
                    points[0].X = (rect.Left + ((base.m_Rect.Width - 4) / 2)) + 2;
                    points[0].Y = rect.Bottom - 5;
                    points[1].X = points[0].X - 2;
                    points[1].Y = points[0].Y - 3;
                    points[2].X = points[1].X + 5;
                    points[2].Y = points[1].Y;
                    using (SolidBrush brush4 = new SolidBrush(pa.Colors.CustomizeText))
                    {
                        g.FillPolygon(brush4, points);
                    }
                }
            }
        }

        private unsafe void PaintThemed(ItemPaintArgs pa)
        {
            ThemeToolbar themeToolbar = pa.ThemeToolbar;
            ThemeToolbarParts button = ThemeToolbarParts.Button;
            ThemeToolbarStates normal = ThemeToolbarStates.Normal;
            if (base.m_Expanded)
            {
                normal = ThemeToolbarStates.Pressed;
            }
            else if (this.m_MouseOver)
            {
                normal = ThemeToolbarStates.Hot;
            }
            themeToolbar.DrawBackground(pa.Graphics, button, normal, base.m_Rect);
            themeToolbar = null;
            if (IsOnPopup(this))
            {
                Font font = null;
                font = this.GetFont();
                Rectangle rect = base.m_Rect;
                rect.Inflate(-1, -1);
                Rectangle* rectanglePtr1 = &rect;
                rectanglePtr1.Width -= 6;
                TextDrawing.DrawString(pa.Graphics, base.m_Text, font, SystemColors.ControlText, rect, this.GetStringFormat());
                Point[] points = new Point[3];
                points[0].X = base.m_Rect.Right - 8;
                points[0].Y = (base.m_Rect.Top + (base.m_Rect.Height / 2)) + 3;
                points[1].X = points[0].X - 2;
                points[1].Y = points[0].Y - 3;
                points[2].X = points[1].X + 5;
                points[2].Y = points[1].Y;
                pa.Graphics.FillPolygon(SystemBrushes.ControlText, points);
            }
        }

        public override unsafe void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                if (!IsOnPopup(this))
                {
                    if (base.m_Orientation == eOrientation.Vertical)
                    {
                        base.m_Rect.Height = 14;
                        base.m_Rect.Width = 0x16;
                    }
                    else
                    {
                        base.m_Rect.Width = 14;
                        base.m_Rect.Height = 0x16;
                    }
                    base.m_BeginGroup = false;
                    this.SetCustomTooltip(this.GetTooltipText());
                }
                else
                {
                    this.SetCustomTooltip("");
                    base.m_BeginGroup = true;
                    Control containerControl = this.ContainerControl as Control;
                    if (!IsHandleValid(containerControl))
                    {
                        return;
                    }
                    Graphics g = Graphics.FromHwnd(containerControl.Handle);
                    Size empty = Size.Empty;
                    if (base.m_Parent == null)
                    {
                        empty = this.ImageSize;
                    }
                    else
                    {
                        ImageItem parent = base.m_Parent as ImageItem;
                        if (parent != null)
                        {
                            empty = new Size(parent.SubItemsImageSize.Width, parent.SubItemsImageSize.Height);
                        }
                        else
                        {
                            empty = this.ImageSize;
                        }
                    }
                    Font font = null;
                    font = this.GetFont();
                    Size size2 = Size.Empty;
                    eTextFormat stringFormat = this.GetStringFormat();
                    if (base.m_Text != "")
                    {
                        size2 = TextDrawing.MeasureString(g, base.m_Text, font, 0x200, stringFormat);
                        Size* sizePtr1 = &size2;
                        sizePtr1.Width += 2;
                    }
                    base.m_Rect.Height = (size2.Height <= empty.Height) ? (empty.Height + 4) : (size2.Height + 4);
                    base.m_Rect.Width = size2.Width + 10;
                }
                base.RecalcSize();
            }
        }

        public override void Refresh()
        {
            if (!this.SuspendLayout)
            {
                if (((this.EffectiveStyle != eDotNetBarStyle.Office2003) && ((this.EffectiveStyle != eDotNetBarStyle.VS2005) && !BarFunctions.IsOffice2007Style(this.EffectiveStyle))) || IsOnPopup(this))
                {
                    base.Refresh();
                }
                else if ((base.m_Visible || base.IsOnCustomizeMenu) && base.m_Displayed)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if ((containerControl != null) && (IsHandleValid(containerControl) && !(containerControl is ItemsListBox)))
                    {
                        if (base.m_NeedRecalcSize)
                        {
                            this.RecalcSize();
                            if (base.m_Parent != null)
                            {
                                base.m_Parent.SubItemSizeChanged(this);
                            }
                        }
                        Rectangle rect = base.m_Rect;
                        rect.Inflate(2, 2);
                        containerControl.Invalidate(rect, true);
                    }
                }
            }
        }

        private void ResetClick(object sender, EventArgs e)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (owner != null)
            {
                BaseItem parent = this;
                if (IsOnPopup(this) && (this.Parent != null))
                {
                    parent = this.Parent;
                }
                CollapseAll(this);
                owner.InvokeResetDefinition(parent, new EventArgs());
            }
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            if (!this.m_CustomizeItemVisible)
            {
                itemXmlElement.SetAttribute("customizeitemvisible", XmlConvert.ToString(this.m_CustomizeItemVisible));
            }
        }

        protected virtual void SetCustomTooltip(string text)
        {
            this.Tooltip = text;
        }

        protected virtual void SetupCustomizeItem()
        {
            if (IsOnPopup(this))
            {
                this.AddCustomizeItems();
                this.PopupType = ePopupType.Menu;
            }
            else
            {
                this.SubItems.Clear();
                CustomizeItem item = new CustomizeItem {
                    CustomizeItemVisible = this.CustomizeItemVisible,
                    IsRightToLeft = this.IsRightToLeft
                };
                this.SubItems.Add(item);
                this.PopupType = ePopupType.ToolBar;
            }
        }

        private void ShowHideClick(object sender, EventArgs e)
        {
            BaseItem tag = ((BaseItem) sender).Tag as BaseItem;
            bool globalItem = tag.GlobalItem;
            tag.GlobalItem = false;
            tag.SetVisibleDirect(!tag.Visible);
            if ((tag is TextBoxItem) || ((tag is ComboBoxItem) || ((tag is ControlContainerItem) || (tag.ContainerControl is NavigationBar))))
            {
                tag.OnVisibleChanged(tag.Visible);
            }
            tag.UserCustomized = true;
            tag.GlobalItem = globalItem;
            ((BaseItem) sender).Visible = !((BaseItem) sender).Visible;
            if (tag.ContainerControl is Bar)
            {
                ((Bar) tag.ContainerControl).RecalcLayout();
            }
            else if (tag.ContainerControl is MenuPanel)
            {
                ((MenuPanel) tag.ContainerControl).RecalcSize();
            }
            else if (tag.ContainerControl is BarBaseControl)
            {
                ((BarBaseControl) tag.ContainerControl).RecalcLayout();
            }
            ((BaseItem) sender).Refresh();
            IOwner owner = base.GetOwner() as IOwner;
            if (owner != null)
            {
                owner.InvokeUserCustomize(tag, new EventArgs());
                owner.InvokeEndUserCustomize(tag, new EndUserCustomizeEventArgs(eEndUserCustomizeAction.ItemVisibilityChanged));
            }
        }

        [Browsable(false)]
        public bool IsMouseOver =>
            this.m_MouseOver;

        [Browsable(true), DefaultValue(true), Category("Behavior"), DevCoBrowsable(true), Description("Determines whether the item is visible or hidden.")]
        public override bool Visible
        {
            get
            {
                Bar containerControl = this.ContainerControl as Bar;
                return ((containerControl == null) ? base.Visible : (((containerControl.BarState == eBarState.Docked) || (containerControl.BarState == eBarState.Popup)) ? base.Visible : false));
            }
            set => 
                base.Visible = value;
        }

        [DefaultValue(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates whether Customize menu item is visible."), Browsable(true)]
        public virtual bool CustomizeItemVisible
        {
            get => 
                this.m_CustomizeItemVisible;
            set => 
                this.m_CustomizeItemVisible = value;
        }

        [DevCoBrowsable(false), Browsable(false), Category("Behavior"), DefaultValue(false), Description("Indicates whether the item will auto-collapse (fold) when clicked.")]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [DevCoBrowsable(false), Description("Indicates whether item can be customized by user."), Browsable(false), DefaultValue(false), Category("Behavior")]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [Description("Indicates whether certain global properties are propagated to all items with the same name when changed."), Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Behavior")]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }
    }
}

