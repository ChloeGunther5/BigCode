namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class OfficeMobile2014SuperTabStrip : SuperTabStripBaseDisplay
    {
        private const int HTabSpacing = 4;
        private const int HTabOverLap = 0x19;
        private const int VTabSpacing = 4;
        private const int VTabOverLap = 14;

        public OfficeMobile2014SuperTabStrip(SuperTabStripItem tabStripItem) : base(tabStripItem)
        {
        }

        internal override void AddDefaultPadding(ref Size size)
        {
            base.AddDefaultPadding(ref size);
            if (!base.TabStripItem.IsVertical || !base.TabStripItem.HorizontalText)
            {
                size.Height += 7;
            }
        }

        protected override void DrawStripBorder(ItemPaintArgs p, SuperTabColorTable ct)
        {
            Graphics g = p.Graphics;
            Rectangle t = (base.TabStripItem.SelectedTab != null) ? base.TabStripItem.SelectedTab.DisplayRectangle : Rectangle.Empty;
            Rectangle stripeRect = this.GetStripeRect();
            eTabState tabState = this.GetTabState();
            SuperTabItemStateColorTable tabColorTable = base.TabStripItem.SelectedTab.GetTabColorTable(tabState);
            using (Brush brush = new SolidBrush(tabColorTable.Background.Colors[tabColorTable.Background.Colors.Length - 1]))
            {
                g.SmoothingMode = SmoothingMode.None;
                g.FillRectangle(brush, stripeRect);
                g.SmoothingMode = g.SmoothingMode;
            }
            if (!ct.InnerBorder.IsEmpty)
            {
                this.RenderInnerBorder(g, ct, stripeRect, t);
            }
            if (!ct.OuterBorder.IsEmpty)
            {
                this.RenderOuterBorder(g, ct, stripeRect, t);
            }
        }

        private unsafe Rectangle GetStripeRect()
        {
            Rectangle bounds = base.TabStripItem.Bounds;
            switch (base.TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    bounds.X = (bounds.Right - 7) - 1;
                    break;

                case eTabStripAlignment.Top:
                    bounds.Y = (bounds.Bottom - 7) - 1;
                    break;

                case eTabStripAlignment.Bottom:
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Y--;
                    bounds.Height = 8;
                    break;
                }
                default:
                {
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.X--;
                    bounds.Width = 8;
                    break;
                }
            }
            return bounds;
        }

        private eTabState GetTabState()
        {
            SuperTabItem selectedTab = base.TabStripItem.SelectedTab;
            return (selectedTab.Enabled ? (selectedTab.IsSelected ? eTabState.Selected : eTabState.Default) : eTabState.Disabled);
        }

        protected override unsafe void NextBlockPosition(LayoutManagerPositionEventArgs e)
        {
            int index = base.Tabs.IndexOf((BaseItem) e.Block);
            if (((index >= 0) && ((index + 1) < base.Tabs.Count)) && ((base.Tabs[index] is SuperTabItem) && (base.Tabs[index + 1] is SuperTabItem)))
            {
                e.NextPosition = e.CurrentPosition;
                if (base.TabStripItem.IsVertical)
                {
                    Point* pointPtr1 = &e.NextPosition;
                    pointPtr1.Y += e.Block.Bounds.Height - 14;
                }
                else
                {
                    Point* pointPtr2 = &e.NextPosition;
                    pointPtr2.X += e.Block.Bounds.Width - 0x19;
                }
                e.Cancel = true;
            }
        }

        internal override unsafe Rectangle NextBlockPosition(BaseItem item, BaseItem vItem)
        {
            Rectangle rectangle = base.NextBlockPosition(item, vItem);
            if ((item is SuperTabItem) && (vItem is SuperTabItem))
            {
                if (base.TabStripItem.IsVertical)
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Y -= 14;
                }
                else
                {
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.X -= 0x19;
                }
            }
            return rectangle;
        }

        private void RenderInnerBorder(Graphics g, SuperTabColorTable ct, Rectangle r, Rectangle t)
        {
            using (Pen pen = new Pen(ct.InnerBorder))
            {
                switch (base.TabStripItem.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                        if (t.Y > 0)
                        {
                            g.DrawLine(pen, r.X + 1, r.Y, r.X + 1, t.Y + 3);
                        }
                        if (t.Bottom < r.Bottom)
                        {
                            g.DrawLine(pen, (int) (r.X + 1), (int) (t.Bottom + 3), (int) (r.X + 1), (int) (r.Bottom - 3));
                        }
                        g.DrawLine(pen, r.X, r.Y + 1, r.X + 7, r.Y + 1);
                        g.DrawLine(pen, r.X, r.Bottom - 2, r.X + 7, r.Bottom - 2);
                        break;

                    case eTabStripAlignment.Right:
                        if (t.Y > 0)
                        {
                            g.DrawLine(pen, r.Right - 1, r.Y, r.Right - 1, t.Y + 3);
                        }
                        if (t.Bottom < r.Bottom)
                        {
                            g.DrawLine(pen, (int) (r.Right - 1), (int) (t.Bottom + 2), (int) (r.Right - 1), (int) (r.Bottom - 1));
                        }
                        g.DrawLine(pen, r.X, r.Y + 1, r.Right, r.Y + 1);
                        g.DrawLine(pen, r.X, r.Bottom - 2, r.Right, r.Bottom - 2);
                        break;

                    case eTabStripAlignment.Top:
                        if (t.X > r.X)
                        {
                            g.DrawLine(pen, r.X, r.Y + 1, t.X + 4, r.Y + 1);
                        }
                        if (t.Right < r.Right)
                        {
                            g.DrawLine(pen, (int) (t.Right - 4), (int) (r.Y + 1), (int) (r.Right - 1), (int) (r.Y + 1));
                        }
                        g.DrawLine(pen, (int) (r.X + 1), (int) (r.Y + 1), (int) (r.X + 1), (int) (r.Y + 7));
                        g.DrawLine(pen, (int) (r.Right - 2), (int) (r.Y + 1), (int) (r.Right - 2), (int) (r.Y + 7));
                        break;

                    case eTabStripAlignment.Bottom:
                        if (t.X > r.X)
                        {
                            g.DrawLine(pen, r.X, r.Bottom - 1, t.X + 3, r.Bottom - 1);
                        }
                        if (t.Right < r.Right)
                        {
                            g.DrawLine(pen, (int) (t.Right - 3), (int) (r.Bottom - 1), (int) (r.Right - 1), (int) (r.Bottom - 1));
                        }
                        g.DrawLine(pen, (int) (r.X + 1), (int) (r.Bottom - 2), (int) (r.X + 1), (int) (r.Bottom - 7));
                        g.DrawLine(pen, (int) (r.Right - 2), (int) (r.Bottom - 2), (int) (r.Right - 2), (int) (r.Bottom - 7));
                        break;

                    default:
                        break;
                }
            }
        }

        private void RenderOuterBorder(Graphics g, SuperTabColorTable ct, Rectangle r, Rectangle t)
        {
            using (Pen pen = new Pen(ct.OuterBorder))
            {
                switch (base.TabStripItem.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                        if (t.Y > 0)
                        {
                            g.DrawLine(pen, r.X, r.Y, r.X, t.Y + 3);
                        }
                        if (t.Bottom < r.Bottom)
                        {
                            g.DrawLine(pen, r.X, t.Bottom + 2, r.X, r.Bottom - 3);
                        }
                        g.DrawLine(pen, r.X, r.Y, r.X + 7, r.Y);
                        g.DrawLine(pen, r.X, r.Bottom - 1, r.X + 7, r.Bottom - 1);
                        break;

                    case eTabStripAlignment.Right:
                        if (t.Y > 0)
                        {
                            g.DrawLine(pen, r.Right, r.Y, r.Right, t.Y);
                        }
                        if (t.Bottom < r.Bottom)
                        {
                            g.DrawLine(pen, r.Right, t.Bottom + 3, r.Right, r.Bottom - 1);
                        }
                        g.DrawLine(pen, r.X, r.Y, r.Right, r.Y);
                        g.DrawLine(pen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
                        break;

                    case eTabStripAlignment.Top:
                        if (t.X > r.X)
                        {
                            g.DrawLine(pen, r.X, r.Y, t.X + 4, r.Y);
                        }
                        if (t.Right < r.Right)
                        {
                            g.DrawLine(pen, t.Right - 4, r.Y, r.Right - 2, r.Y);
                        }
                        g.DrawLine(pen, r.X, r.Y, r.X, r.Y + 7);
                        g.DrawLine(pen, r.Right - 1, r.Y, r.Right - 1, r.Y + 7);
                        break;

                    case eTabStripAlignment.Bottom:
                        if (t.X > r.X)
                        {
                            g.DrawLine(pen, r.X, r.Bottom, t.X, r.Bottom);
                        }
                        if (t.Right < r.Right)
                        {
                            g.DrawLine(pen, t.Right, r.Bottom, r.Right - 2, r.Bottom);
                        }
                        g.DrawLine(pen, r.X, r.Bottom, r.X, r.Bottom - 7);
                        g.DrawLine(pen, r.Right - 1, r.Bottom, r.Right - 1, r.Bottom - 7);
                        break;

                    default:
                        break;
                }
            }
        }

        internal override Size MinTabSize =>
            (!base.TabStripItem.IsVertical || base.TabStripItem.HorizontalText) ? new Size(0x34, 20) : new Size(0x24, 20);

        internal override Size TabLayoutOffset =>
            new Size(5, 3);

        internal override int TabOverlap =>
            base.TabStripItem.IsVertical ? 14 : 0x19;

        internal override int TabSpacing
        {
            get
            {
                switch (base.TabStripItem.TabAlignment)
                {
                    case eTabStripAlignment.Right:
                        return (!base.TabStripItem.HorizontalText ? 4 : 4);

                    case eTabStripAlignment.Top:
                    case eTabStripAlignment.Bottom:
                        return 4;
                }
                return 4;
            }
        }
    }
}

