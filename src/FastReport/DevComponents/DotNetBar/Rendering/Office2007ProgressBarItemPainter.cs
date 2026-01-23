namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2007ProgressBarItemPainter : ProgressBarItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override unsafe void Paint(ProgressBarItemRenderEventArgs e)
        {
            Rectangle displayRectangle = e.ProgressBarItem.DisplayRectangle;
            if ((displayRectangle.Width > 0) && (displayRectangle.Height > 0))
            {
                ProgressBarItem progressBarItem = e.ProgressBarItem;
                Office2007ProgressBarColorTable progressBarItemPaused = this.m_ColorTable.ProgressBarItem;
                if (progressBarItem.ColorTable == eProgressBarItemColor.Paused)
                {
                    progressBarItemPaused = this.m_ColorTable.ProgressBarItemPaused;
                }
                else if (progressBarItem.ColorTable == eProgressBarItemColor.Error)
                {
                    progressBarItemPaused = this.m_ColorTable.ProgressBarItemError;
                }
                Graphics g = e.Graphics;
                SmoothingMode smoothingMode = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.Default;
                if (StyleManager.IsMetro(progressBarItem.EffectiveStyle))
                {
                    DisplayHelp.DrawRectangle(g, progressBarItemPaused.OuterBorder, displayRectangle);
                }
                else
                {
                    DisplayHelp.DrawRoundedRectangle(g, progressBarItemPaused.OuterBorder, displayRectangle, 2);
                }
                displayRectangle.Inflate(-1, -1);
                Brush brush = DisplayHelp.CreateBrush(displayRectangle, progressBarItemPaused.BackgroundColors);
                if (brush != null)
                {
                    g.FillRectangle(brush, displayRectangle);
                    brush.Dispose();
                }
                g.SmoothingMode = smoothingMode;
                if (!progressBarItemPaused.InnerBorder.IsEmpty)
                {
                    DisplayHelp.DrawRoundedRectangle(g, progressBarItemPaused.InnerBorder, displayRectangle, 2);
                }
                displayRectangle.Inflate(-1, -1);
                Region clip = g.Clip;
                try
                {
                    g.SetClip(displayRectangle, CombineMode.Intersect);
                    Rectangle bounds = displayRectangle;
                    if (progressBarItem.ProgressType != eProgressItemType.Marquee)
                    {
                        if (progressBarItem.Orientation == eOrientation.Horizontal)
                        {
                            bounds.Width = (int) (bounds.Width * (((float) (progressBarItem.Value - progressBarItem.Minimum)) / ((float) (progressBarItem.Maximum - progressBarItem.Minimum))));
                        }
                        else if (progressBarItem.Orientation == eOrientation.Vertical)
                        {
                            int num = (int) (bounds.Height * (((float) (progressBarItem.Value - progressBarItem.Minimum)) / ((float) (progressBarItem.Maximum - progressBarItem.Minimum))));
                            bounds.Y = bounds.Bottom - num;
                            bounds.Height = num;
                        }
                    }
                    else if (progressBarItem.Orientation == eOrientation.Horizontal)
                    {
                        bounds.Width = (int) (bounds.Width * 0.3);
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.X += ((displayRectangle.Width * progressBarItem.MarqueeValue) / 100) - (bounds.Width / 2);
                    }
                    else if (progressBarItem.Orientation == eOrientation.Vertical)
                    {
                        bounds.Height = (int) (bounds.Height * 0.3);
                        Rectangle* rectanglePtr2 = &bounds;
                        rectanglePtr2.Y += ((displayRectangle.Height * progressBarItem.MarqueeValue) / 100) - (bounds.Height / 2);
                    }
                    if ((bounds.Width > 0) && (bounds.Height > 0))
                    {
                        brush = DisplayHelp.CreateBrush(bounds, progressBarItemPaused.Chunk);
                        if (brush != null)
                        {
                            g.SmoothingMode = SmoothingMode.None;
                            g.FillRectangle(brush, bounds);
                            brush.Dispose();
                            g.SmoothingMode = smoothingMode;
                        }
                        GradientColorTable chunkOverlay = progressBarItemPaused.ChunkOverlay;
                        chunkOverlay.LinearGradientAngle = (progressBarItem.Orientation != eOrientation.Horizontal) ? 0 : 90;
                        brush = DisplayHelp.CreateBrush(bounds, chunkOverlay);
                        if (brush != null)
                        {
                            g.FillRectangle(brush, bounds);
                            if (progressBarItem.ProgressType == eProgressItemType.Marquee)
                            {
                                if ((progressBarItem.Orientation == eOrientation.Horizontal) && (bounds.Right > (displayRectangle.Right + 4)))
                                {
                                    bounds = new Rectangle(displayRectangle.X, displayRectangle.Y, (bounds.Right - displayRectangle.Right) - 4, displayRectangle.Height);
                                }
                                else if ((progressBarItem.Orientation == eOrientation.Vertical) && (bounds.Bottom > (displayRectangle.Bottom + 4)))
                                {
                                    bounds = new Rectangle(displayRectangle.X, displayRectangle.Y, displayRectangle.Height, (bounds.Bottom - displayRectangle.Bottom) - 4);
                                }
                                g.FillRectangle(brush, bounds);
                            }
                            brush.Dispose();
                        }
                        if ((progressBarItem.Orientation == eOrientation.Horizontal) && ((bounds.Right + 4) <= displayRectangle.Right))
                        {
                            bounds.X = bounds.Right;
                            bounds.Width = 4;
                            brush = DisplayHelp.CreateBrush(bounds, progressBarItemPaused.ChunkShadow);
                            if (brush != null)
                            {
                                g.FillRectangle(brush, bounds);
                                brush.Dispose();
                            }
                        }
                        else if ((progressBarItem.Orientation == eOrientation.Vertical) && ((bounds.Y - 3) >= displayRectangle.Y))
                        {
                            bounds.Y -= 3;
                            bounds.Height = 3;
                            brush = DisplayHelp.CreateBrush(bounds, progressBarItemPaused.ChunkShadow.Colors, progressBarItemPaused.ChunkShadow.LinearGradientAngle - 90, progressBarItemPaused.ChunkShadow.GradientType);
                            if (brush != null)
                            {
                                g.FillRectangle(brush, bounds);
                                brush.Dispose();
                            }
                        }
                    }
                }
                finally
                {
                    g.Clip = clip;
                }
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

