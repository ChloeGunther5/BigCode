namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class SuperTabItemBaseDisplay : IDisposable
    {
        private SuperTabItem _TabItem;
        private Bitmap _CloseButtonBitmap;
        private Bitmap _CloseButtonHotBitmap;
        private Bitmap _CloseButtonPressedBitmap;
        private Color _CloseMarkerColor;
        private SuperTabItemColorTable _DefaultTabColorTable;
        private SuperTabPanelColorTable _DefaultPanelColorTable;
        private bool _CurrentlyAnimating;
        private Image _AnimateImage;

        public SuperTabItemBaseDisplay(SuperTabItem tabItem)
        {
            this._TabItem = tabItem;
            this.SetDefaultColorTable();
        }

        private unsafe Rectangle AlignText(Rectangle r)
        {
            if (r.Height > this.TabItem.TextMarkupBody.Bounds.Height)
            {
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.Y += (r.Height - this.TabItem.TextMarkupBody.Bounds.Height) / 2;
            }
            if (r.Width > this.TabItem.TextMarkupBody.Bounds.Width)
            {
                switch (((this.TabItem.TextAlignment != null) ? this.TabItem.TextAlignment.Value : this.TabItem.TabStripItem.TextAlignment))
                {
                    case eItemAlignment.Far:
                    {
                        Rectangle* rectanglePtr3 = &r;
                        rectanglePtr3.X += r.Width - this.TabItem.TextMarkupBody.Bounds.Width;
                        break;
                    }
                    case eItemAlignment.Center:
                    {
                        Rectangle* rectanglePtr2 = &r;
                        rectanglePtr2.X += (r.Width - this.TabItem.TextMarkupBody.Bounds.Width) / 2;
                        break;
                    }
                    default:
                        break;
                }
            }
            return r;
        }

        private unsafe Rectangle AlignText(Rectangle r, out eTextFormat strFormat)
        {
            strFormat = eTextFormat.EndEllipsis | eTextFormat.SingleLine | eTextFormat.VerticalCenter;
            switch (((this.TabItem.TextAlignment != null) ? this.TabItem.TextAlignment.Value : this.TabItem.TabStripItem.TextAlignment))
            {
                case eItemAlignment.Far:
                    strFormat |= eTextFormat.Right;
                    if (this.TabItem.IsVertical)
                    {
                        Rectangle* rectanglePtr3 = &r;
                        rectanglePtr3.X -= 3;
                        Rectangle* rectanglePtr4 = &r;
                        rectanglePtr4.Width -= 3;
                    }
                    break;

                case eItemAlignment.Center:
                    strFormat |= eTextFormat.HorizontalCenter;
                    if (this.TabItem.IsVertical)
                    {
                        Rectangle* rectanglePtr1 = &r;
                        rectanglePtr1.X -= this.TabStripItem.TabHorizontalSpacing;
                        Rectangle* rectanglePtr2 = &r;
                        rectanglePtr2.Width += this.TabStripItem.TabHorizontalSpacing;
                    }
                    break;

                default:
                    break;
            }
            return r;
        }

        private void ApplyPanelColors(SuperTabPanelItemColorTable sct, SuperTabPanelItemColorTable tct)
        {
            if (!tct.Background.IsEmpty)
            {
                if (tct.Background.Colors != null)
                {
                    sct.Background.Colors = tct.Background.Colors;
                }
                if (tct.Background.Positions != null)
                {
                    sct.Background.Positions = tct.Background.Positions;
                }
                if (tct.Background.AdaptiveGradient != null)
                {
                    sct.Background.AdaptiveGradient = tct.Background.AdaptiveGradient;
                }
                sct.Background.GradientAngle = tct.Background.GradientAngle;
            }
            if (!tct.InnerBorder.IsEmpty)
            {
                sct.InnerBorder = tct.InnerBorder;
            }
            if (!tct.OuterBorder.IsEmpty)
            {
                sct.OuterBorder = tct.OuterBorder;
            }
        }

        internal virtual void ApplyPredefinedColor(SuperTabPanelItemColorTable pct)
        {
            if (this.TabItem.PredefinedColor != eTabItemColor.Default)
            {
                SuperTabPanelItemColorTable predefinedPanelColors = SuperTabStyleColorFactory.GetPredefinedPanelColors(this.TabItem.PredefinedColor, ColorFactory.Empty);
                pct.InnerBorder = predefinedPanelColors.InnerBorder;
                pct.OuterBorder = predefinedPanelColors.OuterBorder;
                pct.Background = predefinedPanelColors.Background;
            }
        }

        internal virtual void ApplyPredefinedColor(eTabState tabState, SuperTabItemStateColorTable sct)
        {
            if (this.TabItem.PredefinedColor != eTabItemColor.Default)
            {
                SuperTabItemColorTable predefinedTabColors = SuperTabStyleColorFactory.GetPredefinedTabColors(this.TabItem.PredefinedColor, ColorFactory.Empty);
                SuperTabItemStateColorTable normal = predefinedTabColors.Default.Normal;
                switch (tabState)
                {
                    case eTabState.Selected:
                        normal = predefinedTabColors.Default.Selected;
                        break;

                    case eTabState.MouseOver:
                        normal = predefinedTabColors.Default.MouseOver;
                        break;

                    case eTabState.SelectedMouseOver:
                        normal = predefinedTabColors.Default.SelectedMouseOver;
                        break;

                    default:
                        break;
                }
                sct.Text = normal.Text;
                sct.InnerBorder = normal.InnerBorder;
                sct.OuterBorder = normal.OuterBorder;
                sct.Background = normal.Background;
                sct.CloseMarker = normal.CloseMarker;
                sct.SelectionMarker = normal.SelectionMarker;
            }
        }

        private void ApplyTabColors(SuperTabItemStateColorTable sct, SuperTabItemStateColorTable tct)
        {
            if (!tct.Background.IsEmpty)
            {
                if (!tct.Background.IsEmpty)
                {
                    if (tct.Background.Colors != null)
                    {
                        sct.Background.Colors = tct.Background.Colors;
                    }
                    if (tct.Background.Positions != null)
                    {
                        sct.Background.Positions = tct.Background.Positions;
                    }
                    if (tct.Background.AdaptiveGradient != null)
                    {
                        sct.Background.AdaptiveGradient = tct.Background.AdaptiveGradient;
                    }
                }
                sct.Background.GradientAngle = tct.Background.GradientAngle;
            }
            if (tct.InnerBorder != Color.Empty)
            {
                sct.InnerBorder = tct.InnerBorder;
            }
            if (tct.OuterBorder != Color.Empty)
            {
                sct.OuterBorder = tct.OuterBorder;
            }
            if (tct.Text != Color.Empty)
            {
                sct.Text = tct.Text;
            }
            if (tct.CloseMarker != Color.Empty)
            {
                sct.CloseMarker = tct.CloseMarker;
            }
            if (tct.SelectionMarker != Color.Empty)
            {
                sct.SelectionMarker = tct.SelectionMarker;
            }
        }

        internal virtual Rectangle ContentRectangle() => 
            this._TabItem.DisplayRectangle;

        public virtual Bitmap CreateCloseButtonBitmap(Graphics g, SuperTabItemStateColorTable colors)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                using (Pen pen = new Pen(colors.CloseMarker))
                {
                    graphics.DrawLine(pen, new Point(4, 4), new Point(10, 9));
                    graphics.DrawLine(pen, new Point(10, 4), new Point(4, 9));
                }
            }
            return image;
        }

        public virtual Bitmap CreateCloseButtonHotBitmap(Graphics g)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                Rectangle r = new Rectangle(0, 0, 15, 15);
                using (GraphicsPath path = this.GetClosePath(r, 4))
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(r, Color.White, Color.Pink, 90f))
                    {
                        graphics.FillPath(brush, path);
                    }
                    r.Inflate(-1, -1);
                    using (GraphicsPath path2 = this.GetClosePath(r, 6))
                    {
                        using (LinearGradientBrush brush2 = new LinearGradientBrush(r, Color.Pink, Color.Crimson, 90f))
                        {
                            graphics.FillPath(brush2, path2);
                        }
                    }
                    using (Pen pen = new Pen(Color.White, 2f))
                    {
                        graphics.DrawLine(pen, new Point(4, 4), new Point(10, 10));
                        graphics.DrawLine(pen, new Point(10, 4), new Point(4, 10));
                    }
                    graphics.DrawPath(Pens.DarkRed, path);
                }
            }
            return image;
        }

        public virtual Bitmap CreateCloseButtonPressedBitmap(Graphics g)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                Rectangle r = new Rectangle(0, 0, 15, 15);
                using (GraphicsPath path = this.GetClosePath(r, 4))
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(r, Color.LightGray, Color.Red, 90f))
                    {
                        graphics.FillPath(brush, path);
                    }
                    r.Inflate(-1, -1);
                    using (GraphicsPath path2 = this.GetClosePath(r, 6))
                    {
                        using (LinearGradientBrush brush2 = new LinearGradientBrush(r, Color.Red, Color.Maroon, 90f))
                        {
                            graphics.FillPath(brush2, path2);
                        }
                    }
                    using (Pen pen = new Pen(Color.LightGray, 2f))
                    {
                        graphics.DrawLine(pen, new Point(4, 4), new Point(10, 10));
                        graphics.DrawLine(pen, new Point(10, 4), new Point(4, 10));
                    }
                    graphics.DrawPath(Pens.DarkRed, path);
                }
            }
            return image;
        }

        public void Dispose()
        {
            this.StopImageAnimation();
        }

        protected virtual void DrawCloseButton(Graphics g, SuperTabItemStateColorTable colors)
        {
            Rectangle closeButtonBounds = this.TabItem.CloseButtonBounds;
            if (!this.TabItem.CloseButtonMouseOver && !this.TabItem.CloseButtonPressed)
            {
                if (this.TabStripItem.TabCloseButtonNormal != null)
                {
                    g.DrawImageUnscaled(this.TabStripItem.TabCloseButtonNormal, closeButtonBounds);
                }
                else
                {
                    g.DrawImageUnscaled(this.GetCloseButtonBitmap(g, colors), closeButtonBounds);
                }
            }
            else if (this.TabItem.CloseButtonMouseOver && this.TabItem.CloseButtonPressed)
            {
                if (this.TabStripItem.TabCloseButtonPressed != null)
                {
                    g.DrawImageUnscaled(this.TabStripItem.TabCloseButtonPressed, closeButtonBounds);
                }
                else
                {
                    g.DrawImageUnscaled(this.GetCloseButtonPressedBitmap(g), closeButtonBounds);
                }
            }
            else if (this.TabStripItem.TabCloseButtonHot != null)
            {
                g.DrawImageUnscaled(this.TabStripItem.TabCloseButtonHot, closeButtonBounds);
            }
            else
            {
                g.DrawImageUnscaled(this.GetCloseButtonHotBitmap(g), closeButtonBounds);
            }
        }

        protected virtual void DrawTabBorder(Graphics g, GraphicsPath path, SuperTabItemStateColorTable ct)
        {
            if (!ct.InnerBorder.IsEmpty)
            {
                using (Pen pen = new Pen(ct.InnerBorder, 2f))
                {
                    Region clip = g.Clip;
                    g.SetClip(path);
                    g.DrawPath(pen, path);
                    g.DrawPath(pen, path);
                    g.DrawPath(pen, path);
                    g.DrawPath(pen, path);
                    g.Clip = clip;
                    if (clip != null)
                    {
                        clip.Dispose();
                    }
                }
            }
            if (!ct.OuterBorder.IsEmpty)
            {
                using (Pen pen2 = new Pen(ct.OuterBorder))
                {
                    g.DrawPath(pen2, path);
                }
            }
        }

        protected virtual void DrawTabContent(Graphics g, SuperTabItemStateColorTable colors)
        {
            if (!this.DrawTabSymbol(g))
            {
                this.DrawTabImage(g);
            }
            this.DrawTabText(g, colors);
            if (this.TabStripItem.CloseButtonOnTabsVisible && (this.TabItem.CloseButtonVisible && (this.TabStripItem.CloseButtonOnTabsAlwaysDisplayed || this.TabItem.IsMouseOver)))
            {
                this.DrawCloseButton(g, colors);
            }
        }

        protected virtual void DrawTabImage(Graphics g)
        {
            CompositeImage tabImage = this.TabItem.GetTabImage();
            if (tabImage != null)
            {
                if (this._CurrentlyAnimating && !this.TabItem.CanAnimateImage)
                {
                    this.StopImageAnimation();
                }
                if (this.TabItem.CanAnimateImage)
                {
                    if (!this._CurrentlyAnimating)
                    {
                        this.StartImageAnimation(tabImage.Image);
                    }
                    ImageAnimator.UpdateFrames();
                }
                Region clip = g.Clip;
                g.SetClip(this.TabItem.ContentRectangle, CombineMode.Intersect);
                Rectangle imageBounds = this.TabItem.ImageBounds;
                if (this.TabItem.IsVertical)
                {
                    imageBounds.Width = imageBounds.Height;
                    imageBounds.Height = imageBounds.Width;
                }
                Rectangle rect = this.SetTransform(g, imageBounds);
                tabImage.DrawImage(g, rect);
                this.ResetTransform(g);
                g.Clip = clip;
            }
        }

        protected virtual void DrawTabItemBackground(Graphics g, GraphicsPath path, SuperTabItemStateColorTable tabColors)
        {
            Rectangle r = Rectangle.Round(path.GetBounds());
            if ((r.Width > 0) && ((r.Height > 0) && (tabColors.Background.Colors != null)))
            {
                if (tabColors.Background.Colors.Length == 1)
                {
                    this.DrawTabItemSolidBackground(g, path, tabColors, r);
                }
                else
                {
                    this.DrawTabItemGradientBackground(g, path, tabColors, r);
                }
            }
        }

        internal void DrawTabItemGradientBackground(Graphics g, GraphicsPath path, SuperTabItemStateColorTable tabColors, Rectangle r)
        {
            int gradientAngle = tabColors.Background.GradientAngle;
            bool? adaptiveGradient = tabColors.Background.AdaptiveGradient;
            if (adaptiveGradient.GetValueOrDefault() || (adaptiveGradient == null))
            {
                switch (this._TabItem.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                        gradientAngle -= 90;
                        break;

                    case eTabStripAlignment.Right:
                        gradientAngle += 90;
                        break;

                    case eTabStripAlignment.Bottom:
                        gradientAngle += 180;
                        break;

                    default:
                        break;
                }
            }
            using (LinearGradientBrush brush = (LinearGradientBrush) tabColors.Background.GetBrush(r, gradientAngle))
            {
                if (brush != null)
                {
                    brush.WrapMode = WrapMode.TileFlipXY;
                    g.FillPath(brush, path);
                    SmoothingMode smoothingMode = g.SmoothingMode;
                    g.SmoothingMode = SmoothingMode.None;
                    int width = this._TabItem.IsSelected ? 3 : 1;
                    switch (this._TabItem.TabAlignment)
                    {
                        case eTabStripAlignment.Left:
                            g.FillRectangle(brush, r.Right, r.Top, width, r.Height);
                            break;

                        case eTabStripAlignment.Right:
                            g.FillRectangle(brush, (r.X - width) + 1, r.Top, width, r.Height);
                            break;

                        case eTabStripAlignment.Top:
                            g.FillRectangle(brush, r.X, r.Bottom, r.Width, width);
                            break;

                        case eTabStripAlignment.Bottom:
                            g.FillRectangle(brush, r.X, (r.Top - width) + 1, r.Width, width);
                            break;

                        default:
                            break;
                    }
                    g.SmoothingMode = smoothingMode;
                }
            }
        }

        internal void DrawTabItemSolidBackground(Graphics g, GraphicsPath path, SuperTabItemStateColorTable tabColors, Rectangle r)
        {
            using (Brush brush = tabColors.Background.GetBrush(r))
            {
                if (brush != null)
                {
                    g.FillPath(brush, path);
                    using (Pen pen = new Pen(tabColors.Background.Colors[0]))
                    {
                        int num = this._TabItem.IsSelected ? 3 : 1;
                        for (int i = 0; i < num; i++)
                        {
                            eTabStripAlignment tabAlignment = this._TabItem.TabAlignment;
                            switch (tabAlignment)
                            {
                                case eTabStripAlignment.Left:
                                    g.DrawLine(pen, r.Right + i, r.Top, r.Right + i, r.Bottom);
                                    break;

                                case eTabStripAlignment.Right:
                                    g.DrawLine(pen, r.X - i, r.Top, r.X - i, r.Bottom);
                                    break;

                                case eTabStripAlignment.Top:
                                    g.DrawLine(pen, r.X, r.Bottom + i, r.Right, r.Bottom + i);
                                    break;

                                case eTabStripAlignment.Bottom:
                                    g.DrawLine(pen, r.X, r.Top - i, r.Right, r.Top - i);
                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                }
            }
        }

        private unsafe bool DrawTabSymbol(Graphics g)
        {
            if (string.IsNullOrEmpty(this.TabItem.Symbol))
            {
                return false;
            }
            Font font = (this.TabItem.SymbolSize > 0f) ? Symbols.GetFontAwesome(this.TabItem.SymbolSize) : Symbols.FontAwesome;
            Color symbolColor = this.GetSymbolColor();
            Region clip = g.Clip;
            g.SetClip(this.TabItem.ContentRectangle, CombineMode.Intersect);
            Rectangle bounds = this.SetTransform(g, this.TabItem.ImageBounds);
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.Height += 10;
            if (this.TabItem.IsVertical && (((this.TabStripItem.TabAlignment == eTabStripAlignment.Right) && !this.TabStripItem.RotateVerticalText) || ((this.TabStripItem.TabAlignment == eTabStripAlignment.Left) && this.TabStripItem.RotateVerticalText)))
            {
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.X += this.TabStripItem.TabHorizontalSpacing;
            }
            TextDrawing.DrawStringLegacy(g, this.TabItem.Symbol, font, symbolColor, bounds, eTextFormat.HorizontalCenter);
            this.ResetTransform(g);
            g.Clip = clip;
            return true;
        }

        protected virtual void DrawTabText(Graphics g, SuperTabItemStateColorTable colors)
        {
            if (!this.TabStripItem.DisplaySelectedTextOnly || this.TabItem.IsSelected)
            {
                Rectangle textBounds = this.TabItem.TextBounds;
                if ((textBounds.Height > 0) && (textBounds.Width > 0))
                {
                    Font tabFont = this.TabItem.GetTabFont();
                    if (!this.TabItem.IsVertical)
                    {
                        if (this.TabItem.TextMarkupBody == null)
                        {
                            eTextFormat format;
                            textBounds = this.AlignText(textBounds, out format);
                            TextDrawing.DrawString(g, this.TabItem.Text, tabFont, colors.Text, textBounds, format);
                        }
                        else
                        {
                            textBounds = this.AlignText(textBounds);
                            MarkupDrawContext d = new MarkupDrawContext(g, tabFont, colors.Text, this.TabItem.IsRightToLeft);
                            this.TabItem.TextMarkupBody.Arrange(new Rectangle(textBounds.Location, this.TabItem.TextMarkupBody.Bounds.Size), d);
                            this.RenderMarkup(g, textBounds, d);
                        }
                    }
                    else
                    {
                        if (this.TabItem.TextMarkupBody == null)
                        {
                            eTextFormat format2;
                            textBounds = this.SetTransform(g, textBounds);
                            textBounds = this.AlignText(textBounds, out format2);
                            TextDrawing.DrawStringLegacy(g, this.TabItem.Text, tabFont, colors.Text, textBounds, format2);
                        }
                        else
                        {
                            Rectangle bounds = this.TabItem.TextMarkupBody.Bounds;
                            textBounds = this.SetTransform(g, textBounds);
                            textBounds = this.AlignText(textBounds);
                            this.TabItem.TextMarkupBody.Bounds = textBounds;
                            this.RenderMarkup(g, textBounds, new MarkupDrawContext(g, tabFont, colors.Text, this.TabItem.IsRightToLeft));
                            this.TabItem.TextMarkupBody.Bounds = bounds;
                        }
                        this.ResetTransform(g);
                    }
                    if (this.TabDisplay.ShowFocusRectangle && this.IsFocused())
                    {
                        ControlPaint.DrawFocusRectangle(g, this.GetFocusRectangle(this.GetContentRectangle()));
                    }
                }
            }
        }

        public Bitmap GetCloseButtonBitmap(Graphics g, SuperTabItemStateColorTable colors)
        {
            if ((this._CloseMarkerColor != colors.CloseMarker) || (this._CloseButtonBitmap == null))
            {
                if (this._CloseButtonBitmap != null)
                {
                    this._CloseButtonBitmap.Dispose();
                }
                this._CloseButtonBitmap = this.CreateCloseButtonBitmap(g, colors);
                this._CloseMarkerColor = colors.CloseMarker;
            }
            return this._CloseButtonBitmap;
        }

        public Bitmap GetCloseButtonHotBitmap(Graphics g)
        {
            this._CloseButtonHotBitmap ??= this.CreateCloseButtonHotBitmap(g);
            return this._CloseButtonHotBitmap;
        }

        public Bitmap GetCloseButtonPressedBitmap(Graphics g)
        {
            this._CloseButtonPressedBitmap ??= this.CreateCloseButtonPressedBitmap(g);
            return this._CloseButtonPressedBitmap;
        }

        private GraphicsPath GetClosePath(Rectangle r, int rad)
        {
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(r.Right - rad, r.Bottom - rad, rad, rad);
            path.AddArc(rect, 0f, 90f);
            rect.X = r.X;
            path.AddArc(rect, 90f, 90f);
            rect.Y = r.Y;
            path.AddArc(rect, 180f, 90f);
            rect.X = r.Right - rad;
            path.AddArc(rect, 270f, 90f);
            path.CloseAllFigures();
            return path;
        }

        internal Rectangle GetContentRectangle() => 
            this.TabStripItem.OnGetTabItemContentRectangle(this._TabItem);

        protected virtual Rectangle GetFocusRectangle(Rectangle rText)
        {
            rText.Inflate(-3, -3);
            return rText;
        }

        internal virtual SuperTabPanelItemColorTable GetPanelColorTable()
        {
            SuperTabPanelItemColorTable sct = (SuperTabPanelItemColorTable) this._DefaultPanelColorTable.Default.Clone();
            SuperTabControlPanel attachedControl = this.TabItem.AttachedControl as SuperTabControlPanel;
            if (attachedControl != null)
            {
                SuperTabPanelItemColorTable table2 = (SuperTabPanelItemColorTable) attachedControl.PanelColor.Default.Clone();
                switch (this.TabItem.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                        this.ApplyPanelColors(sct, this._DefaultPanelColorTable.Left);
                        this.ApplyPanelColors(table2, attachedControl.PanelColor.Left);
                        break;

                    case eTabStripAlignment.Right:
                        this.ApplyPanelColors(sct, this._DefaultPanelColorTable.Right);
                        this.ApplyPanelColors(table2, attachedControl.PanelColor.Right);
                        break;

                    case eTabStripAlignment.Bottom:
                        this.ApplyPanelColors(sct, this._DefaultPanelColorTable.Bottom);
                        this.ApplyPanelColors(table2, attachedControl.PanelColor.Bottom);
                        break;

                    default:
                        break;
                }
                this.ApplyPredefinedColor(sct);
                this.ApplyPanelColors(sct, table2);
            }
            return sct;
        }

        private SuperTabItemStateColorTable GetStateColorTable(eTabState tabState, SuperTabColorStates cs)
        {
            switch (tabState)
            {
                case eTabState.Selected:
                    return cs.Selected;

                case eTabState.MouseOver:
                    return cs.MouseOver;

                case eTabState.SelectedMouseOver:
                    return cs.SelectedMouseOver;

                case eTabState.Disabled:
                    return cs.Disabled;
            }
            return cs.Normal;
        }

        internal Color GetSymbolColor()
        {
            if (!this.TabItem.SymbolColor.IsEmpty)
            {
                return this.TabItem.SymbolColor;
            }
            eTabState tabState = this.GetTabState();
            SuperTabItemStateColorTable tabColorTableEx = this.TabItem.GetTabColorTableEx(tabState);
            return (!tabColorTableEx.Text.IsEmpty ? tabColorTableEx.Text : SystemColors.ControlDark);
        }

        internal virtual SuperTabItemStateColorTable GetTabColorTable()
        {
            eTabState tabState = this.GetTabState();
            return this.GetTabColorTable(tabState);
        }

        internal virtual SuperTabItemStateColorTable GetTabColorTable(eTabState tabState)
        {
            SuperTabItemStateColorTable tabColorTableEx = this.GetTabColorTableEx(tabState);
            if (tabColorTableEx.SelectionMarker.IsEmpty && ((tabState == eTabState.Selected) || (tabState == eTabState.SelectedMouseOver)))
            {
                using (SuperTabColorTable table2 = this.TabDisplay.GetColorTable())
                {
                    tabColorTableEx.SelectionMarker = table2.SelectionMarker;
                }
            }
            return tabColorTableEx;
        }

        internal SuperTabItemStateColorTable GetTabColorTableEx(eTabState tabState)
        {
            SuperTabItemStateColorTable sct = (SuperTabItemStateColorTable) this.GetStateColorTable(tabState, this._DefaultTabColorTable.Default).Clone();
            SuperTabItemStateColorTable table2 = (SuperTabItemStateColorTable) this.GetStateColorTable(tabState, this.TabItem.TabColor.Default).Clone();
            switch (this.TabItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    this.ApplyTabColors(sct, this.GetStateColorTable(tabState, this._DefaultTabColorTable.Left));
                    this.ApplyTabColors(table2, this.GetStateColorTable(tabState, this.TabItem.TabColor.Left));
                    break;

                case eTabStripAlignment.Right:
                    this.ApplyTabColors(sct, this.GetStateColorTable(tabState, this._DefaultTabColorTable.Right));
                    this.ApplyTabColors(table2, this.GetStateColorTable(tabState, this.TabItem.TabColor.Right));
                    break;

                case eTabStripAlignment.Bottom:
                    this.ApplyTabColors(sct, this.GetStateColorTable(tabState, this._DefaultTabColorTable.Bottom));
                    this.ApplyTabColors(table2, this.GetStateColorTable(tabState, this.TabItem.TabColor.Bottom));
                    break;

                default:
                    break;
            }
            this.ApplyPredefinedColor(tabState, sct);
            this.ApplyTabColors(sct, table2);
            return sct;
        }

        private eTabState GetTabState() => 
            this.TabItem.Enabled ? (!ReferenceEquals(this.TabItem, this.TabStripItem.HotTab) ? (this.TabItem.IsSelected ? eTabState.Selected : eTabState.Default) : (this.TabItem.IsSelected ? eTabState.SelectedMouseOver : eTabState.MouseOver)) : eTabState.Disabled;

        private bool IsFocused() => 
            this.TabItem.IsSelected && (!this.TabItem.DesignMode && this.TabItem.TabStrip.ContainsFocus);

        private void OnFrameChanged(object o, EventArgs e)
        {
            if (this._CurrentlyAnimating && (this.TabItem.Visible && (this.TabItem.Parent != null)))
            {
                this.TabItem.Refresh();
            }
            else
            {
                this._CurrentlyAnimating = false;
                ImageAnimator.StopAnimate((Image) o, new EventHandler(this.OnFrameChanged));
            }
        }

        public virtual void Paint(ItemPaintArgs p)
        {
            if (this.TabItem.Visible)
            {
                Graphics g = p.Graphics;
                if (!this.TabStripItem.OnPreRenderTabItem(this.TabItem, g))
                {
                    SuperTabItemStateColorTable tabColorTable = this.GetTabColorTable();
                    using (GraphicsPath path = this.TabItemPath())
                    {
                        this.DrawTabItemBackground(g, path, tabColorTable);
                        this.DrawTabContent(g, tabColorTable);
                        this.DrawTabBorder(g, path, tabColorTable);
                        this.TabStripItem.OnPostRenderTabItem(this.TabItem, g);
                    }
                }
            }
        }

        private void RenderMarkup(Graphics g, Rectangle r, MarkupDrawContext d)
        {
            Region clip = g.Clip;
            Rectangle rect = r;
            g.SetClip(rect, CombineMode.Replace);
            this.TabItem.TextMarkupBody.Render(d);
            g.Clip = clip;
        }

        private void ResetTransform(Graphics g)
        {
            if (this.TabItem.IsVertical)
            {
                g.ResetTransform();
            }
        }

        internal void SetDefaultColorTable()
        {
            this._DefaultTabColorTable = SuperTabStyleColorFactory.GetItemColorTable(this.TabItem.TabStyle, ColorFactory.Empty);
            this._DefaultPanelColorTable = SuperTabStyleColorFactory.GetPanelColorTable(this.TabItem.TabStyle, ColorFactory.Empty);
        }

        private Rectangle SetTransform(Graphics g, Rectangle r)
        {
            if (this.TabItem.IsVertical)
            {
                if (this.TabDisplay.Alignment == eTabStripAlignment.Left)
                {
                    if (this.TabStripItem.RotateVerticalText)
                    {
                        g.RotateTransform(90f);
                        r = new Rectangle(r.Top, -r.Right, r.Height, r.Width);
                    }
                    else
                    {
                        g.RotateTransform(-90f);
                        r = new Rectangle(-r.Bottom, r.X, r.Height, r.Width);
                    }
                }
                else if (this.TabStripItem.RotateVerticalText)
                {
                    g.RotateTransform(-90f);
                    r = new Rectangle(-r.Bottom, r.X, r.Height, r.Width);
                }
                else
                {
                    g.RotateTransform(90f);
                    r = new Rectangle(r.Top, -r.Right, r.Height, r.Width);
                }
            }
            return r;
        }

        internal void StartImageAnimation(Image image)
        {
            this._CurrentlyAnimating = true;
            this._AnimateImage = image;
            ImageAnimator.Animate(image, new EventHandler(this.OnFrameChanged));
        }

        internal void StopImageAnimation()
        {
            if (this._CurrentlyAnimating)
            {
                this._CurrentlyAnimating = false;
                ImageAnimator.StopAnimate(this._AnimateImage, new EventHandler(this.OnFrameChanged));
                FrameDimension dimension = new FrameDimension(this._AnimateImage.FrameDimensionsList[0]);
                this._AnimateImage.SelectActiveFrame(dimension, 0);
            }
        }

        internal virtual GraphicsPath TabItemPath() => 
            this.TabStripItem.OnGetTabItemPath(this._TabItem);

        internal SuperTabItemColorTable DefaultItemColorTable
        {
            get => 
                this._DefaultTabColorTable;
            set => 
                this._DefaultTabColorTable = value;
        }

        internal SuperTabItem TabItem =>
            this._TabItem;

        internal SuperTabStripItem TabStripItem =>
            this._TabItem.TabStripItem;

        internal SuperTabStripBaseDisplay TabDisplay =>
            this._TabItem.TabStripItem.TabDisplay;
    }
}

