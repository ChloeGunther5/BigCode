namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Windows.Forms;

    internal class Office2007SystemCaptionItemPainter : SystemCaptionItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private void DrawHighlight(Graphics g, LinearGradientColorTable c, Rectangle r, PointF centerPoint)
        {
            Rectangle rect = new Rectangle(r.X, r.Y, r.Width, r.Height * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(rect);
            PathGradientBrush brush = new PathGradientBrush(path) {
                CenterColor = c.Start
            };
            brush.SurroundColors = new Color[] { c.End };
            brush.CenterPoint = centerPoint;
            Blend blend = new Blend();
            float[] numArray = new float[3];
            numArray[1] = 0.5f;
            numArray[2] = 1f;
            blend.Factors = numArray;
            float[] numArray2 = new float[3];
            numArray2[1] = 0.4f;
            numArray2[2] = 1f;
            blend.Positions = numArray2;
            brush.Blend = blend;
            g.FillRectangle(brush, r);
            brush.Dispose();
            path.Dispose();
        }

        protected virtual Rectangle GetSignRect(Rectangle r, Size s) => 
            (r.Height >= 10) ? new Rectangle(r.X + ((r.Width - s.Width) / 2), (r.Bottom - (r.Height / 4)) - s.Height, s.Width, s.Height) : Rectangle.Empty;

        protected virtual unsafe void PaintBackground(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct)
        {
            int roundCornerSize = 2;
            Rectangle bounds = r;
            if ((ct.OuterBorder != null) && !ct.OuterBorder.IsEmpty)
            {
                r.Inflate(-1, -1);
            }
            Rectangle rectangle2 = new Rectangle(r.X, r.Y, r.Width, r.Height / 2);
            if ((ct.TopBackground != null) && !ct.TopBackground.IsEmpty)
            {
                Rectangle* rectanglePtr1 = &rectangle2;
                rectanglePtr1.Height++;
                if (ct.BottomBackground == null)
                {
                    rectangle2 = r;
                }
                DisplayHelp.FillRectangle(g, rectangle2, ct.TopBackground);
                Rectangle* rectanglePtr2 = &rectangle2;
                rectanglePtr2.Height--;
            }
            if ((ct.BottomBackground != null) && !ct.BottomBackground.IsEmpty)
            {
                Rectangle* rectanglePtr3 = &rectangle2;
                rectanglePtr3.Y += rectangle2.Height;
                rectangle2.Height = r.Height - rectangle2.Height;
                DisplayHelp.FillRectangle(g, rectangle2, ct.BottomBackground);
            }
            if ((ct.TopHighlight != null) && !ct.TopHighlight.IsEmpty)
            {
                Rectangle rectangle3 = r;
                rectangle3.Height /= 2;
                this.DrawHighlight(g, ct.TopHighlight, rectangle3, new PointF((float) (rectangle3.X + (rectangle3.Width / 2)), (float) rectangle3.Bottom));
            }
            if ((ct.BottomHighlight != null) && !ct.BottomHighlight.IsEmpty)
            {
                Rectangle rectangle4 = r;
                rectangle4.Height /= 2;
                Rectangle* rectanglePtr4 = &rectangle4;
                rectanglePtr4.Y += r.Height - rectangle4.Height;
                this.DrawHighlight(g, ct.BottomHighlight, rectangle4, new PointF((float) (rectangle4.X + (rectangle4.Width / 2)), (float) rectangle4.Bottom));
            }
            if ((ct.OuterBorder != null) && !ct.OuterBorder.IsEmpty)
            {
                DisplayHelp.DrawRoundGradientRectangle(g, bounds, ct.OuterBorder, 1, roundCornerSize);
                bounds.Inflate(-1, -1);
            }
            if ((ct.InnerBorder != null) && !ct.InnerBorder.IsEmpty)
            {
                DisplayHelp.DrawRoundGradientRectangle(g, bounds, ct.InnerBorder, 1, roundCornerSize);
            }
        }

        protected virtual unsafe void PaintClose(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(11, 9);
            Rectangle signRect = this.GetSignRect(r, s);
            Rectangle rectangle2 = signRect;
            rectangle2.Inflate(-1, 0);
            Rectangle* rectanglePtr1 = &rectangle2;
            rectanglePtr1.Height--;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddLine(rectangle2.X, rectangle2.Y, rectangle2.X + 2, rectangle2.Y);
                path.AddLine(rectangle2.X + 2, rectangle2.Y, rectangle2.X + 4, rectangle2.Y + 2);
                path.AddLine(rectangle2.X + 4, rectangle2.Y + 2, rectangle2.X + 6, rectangle2.Y);
                path.AddLine(rectangle2.X + 6, rectangle2.Y, rectangle2.X + 8, rectangle2.Y);
                path.AddLine(rectangle2.X + 8, rectangle2.Y, rectangle2.X + 5, rectangle2.Y + 3);
                path.AddLine((int) (rectangle2.X + 5), (int) (rectangle2.Y + 4), (int) (rectangle2.X + 8), (int) (rectangle2.Y + 7));
                path.AddLine((int) (rectangle2.X + 8), (int) (rectangle2.Y + 7), (int) (rectangle2.X + 6), (int) (rectangle2.Y + 7));
                path.AddLine((int) (rectangle2.X + 6), (int) (rectangle2.Y + 7), (int) (rectangle2.X + 4), (int) (rectangle2.Y + 5));
                path.AddLine((int) (rectangle2.X + 4), (int) (rectangle2.Y + 5), (int) (rectangle2.X + 2), (int) (rectangle2.Y + 7));
                path.AddLine(rectangle2.X + 2, rectangle2.Y + 7, rectangle2.X, rectangle2.Y + 7);
                path.AddLine(rectangle2.X, rectangle2.Y + 7, rectangle2.X + 3, rectangle2.Y + 4);
                path.AddLine(rectangle2.X + 3, rectangle2.Y + 3, rectangle2.X, rectangle2.Y);
                if (isEnabled)
                {
                    DisplayHelp.FillPath(g, path, ct.Foreground);
                    DisplayHelp.DrawGradientPathBorder(g, path, ct.Foreground, 1);
                }
                else
                {
                    LinearGradientColorTable table = new LinearGradientColorTable(ct.Foreground.Start.IsEmpty ? ct.Foreground.Start : Color.FromArgb(0x80, ct.Foreground.Start), ct.Foreground.End.IsEmpty ? ct.Foreground.End : Color.FromArgb(0x80, ct.Foreground.End), ct.Foreground.GradientAngle);
                    DisplayHelp.FillPath(g, path, table);
                    DisplayHelp.DrawGradientPathBorder(g, path, table, 1);
                }
            }
            if (!ct.DarkShade.IsEmpty)
            {
                using (Pen pen = new Pen(isEnabled ? ct.DarkShade : Color.FromArgb(0x80, ct.DarkShade), 1f))
                {
                    g.DrawLine(pen, rectangle2.X, rectangle2.Y, rectangle2.X + 2, rectangle2.Y);
                    g.DrawLine(pen, rectangle2.X + 2, rectangle2.Y, rectangle2.X + 4, rectangle2.Y + 2);
                    g.DrawLine(pen, rectangle2.X + 4, rectangle2.Y + 2, rectangle2.X + 6, rectangle2.Y);
                    g.DrawLine(pen, rectangle2.X + 6, rectangle2.Y, rectangle2.X + 8, rectangle2.Y);
                }
            }
            if (!ct.LightShade.IsEmpty)
            {
                using (Pen pen2 = new Pen(isEnabled ? ct.LightShade : Color.FromArgb(0x80, ct.LightShade), 1f))
                {
                    g.DrawLine(pen2, signRect.X, signRect.Y + 8, signRect.X + 3, signRect.Y + 8);
                    g.DrawLine(pen2, (int) (signRect.X + 3), (int) (signRect.Y + 8), (int) (signRect.X + 5), (int) (signRect.Y + 6));
                    g.DrawLine(pen2, (int) (signRect.X + 5), (int) (signRect.Y + 6), (int) (signRect.X + 7), (int) (signRect.Y + 8));
                    g.DrawLine(pen2, (int) (signRect.X + 7), (int) (signRect.Y + 8), (int) (signRect.X + 10), (int) (signRect.Y + 8));
                }
            }
            g.SmoothingMode = smoothingMode;
        }

        public override unsafe void PaintFormButtons(SystemCaptionItemRendererEventArgs e)
        {
            if (!e.GlassEnabled)
            {
                Graphics g = e.Graphics;
                SystemCaptionItem systemCaptionItem = e.SystemCaptionItem;
                Office2007SystemButtonColorTable systemButton = this.m_ColorTable.SystemButton;
                Rectangle displayRectangle = systemCaptionItem.DisplayRectangle;
                Region clip = g.Clip;
                Rectangle rect = displayRectangle;
                Rectangle* rectanglePtr1 = &rect;
                rectanglePtr1.Height++;
                g.SetClip(rect);
                Size buttonSize = systemCaptionItem.GetButtonSize();
                if (buttonSize.Height > displayRectangle.Height)
                {
                    buttonSize = new Size(displayRectangle.Height, displayRectangle.Height);
                }
                bool enabled = systemCaptionItem.GetEnabled();
                Rectangle r = new Rectangle(displayRectangle.X, displayRectangle.Y + ((displayRectangle.Height - buttonSize.Height) / 2), buttonSize.Width, buttonSize.Height);
                if ((StyleManager.IsMetro(systemCaptionItem.EffectiveStyle) && (systemCaptionItem.ContainerControl is MetroForm)) && (((Form) systemCaptionItem.ContainerControl).FormBorderStyle == FormBorderStyle.FixedDialog))
                {
                    r.Inflate(0, -2);
                }
                Office2007SystemButtonStateColorTable ct = systemButton.Default;
                if (systemCaptionItem.HelpVisible && (!systemCaptionItem.IsRightToLeft || (systemCaptionItem.CloseVisible && systemCaptionItem.IsRightToLeft)))
                {
                    Office2007SystemButtonColorTable table3 = systemButton;
                    if (systemCaptionItem.CloseEnabled && (enabled && (systemCaptionItem.IsRightToLeft && (this.m_ColorTable.SystemButtonClose != null))))
                    {
                        systemButton = this.m_ColorTable.SystemButtonClose;
                    }
                    if ((systemCaptionItem.CloseEnabled && (enabled && systemCaptionItem.IsRightToLeft)) || !systemCaptionItem.IsRightToLeft)
                    {
                        if (((systemCaptionItem.MouseDownButton == SystemButton.Help) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseDownButton == SystemButton.Close) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.Pressed;
                        }
                        else if (((systemCaptionItem.MouseOverButton == SystemButton.Help) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseOverButton == SystemButton.Close) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.MouseOver;
                        }
                    }
                    this.PaintBackground(g, r, ct);
                    if (systemCaptionItem.IsRightToLeft)
                    {
                        this.PaintClose(g, r, ct, systemCaptionItem.CloseEnabled && enabled);
                    }
                    else
                    {
                        this.PaintHelp(g, r, ct, enabled);
                    }
                    r.Offset(r.Width + 1, 0);
                    systemButton = table3;
                }
                if ((systemCaptionItem.MinimizeVisible && systemCaptionItem.HelpVisible) || (systemCaptionItem.MinimizeVisible && (!systemCaptionItem.HelpVisible && (!systemCaptionItem.IsRightToLeft || (systemCaptionItem.CloseVisible && systemCaptionItem.IsRightToLeft)))))
                {
                    ct = systemButton.Default;
                    if ((systemCaptionItem.CloseEnabled && (enabled && systemCaptionItem.IsRightToLeft)) || !systemCaptionItem.IsRightToLeft)
                    {
                        if (((systemCaptionItem.MouseDownButton == SystemButton.Minimize) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseDownButton == SystemButton.Close) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.Pressed;
                        }
                        else if (((systemCaptionItem.MouseOverButton == SystemButton.Minimize) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseOverButton == SystemButton.Close) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.MouseOver;
                        }
                    }
                    this.PaintBackground(g, r, ct);
                    if (systemCaptionItem.IsRightToLeft)
                    {
                        this.PaintClose(g, r, ct, systemCaptionItem.CloseEnabled && enabled);
                    }
                    else
                    {
                        this.PaintMinimize(g, r, ct, enabled);
                    }
                    r.Offset(r.Width + 1, 0);
                }
                if (systemCaptionItem.RestoreMaximizeVisible)
                {
                    if (systemCaptionItem.RestoreEnabled && enabled)
                    {
                        ct = systemButton.Default;
                        if (systemCaptionItem.MouseDownButton == SystemButton.Restore)
                        {
                            ct = systemButton.Pressed;
                        }
                        else if (systemCaptionItem.MouseOverButton == SystemButton.Restore)
                        {
                            ct = systemButton.MouseOver;
                        }
                        this.PaintBackground(g, r, ct);
                        this.PaintRestore(g, r, ct, enabled);
                    }
                    else
                    {
                        ct = systemButton.Default;
                        if (systemCaptionItem.MouseDownButton == SystemButton.Maximize)
                        {
                            ct = systemButton.Pressed;
                        }
                        else if (systemCaptionItem.MouseOverButton == SystemButton.Maximize)
                        {
                            ct = systemButton.MouseOver;
                        }
                        this.PaintBackground(g, r, ct);
                        this.PaintMaximize(g, r, ct, enabled);
                    }
                    r.Offset(r.Width + 1, 0);
                }
                if (((systemCaptionItem.CloseVisible && !systemCaptionItem.IsRightToLeft) || (!systemCaptionItem.HelpVisible && (systemCaptionItem.MinimizeVisible && systemCaptionItem.IsRightToLeft))) || (systemCaptionItem.HelpVisible && systemCaptionItem.IsRightToLeft))
                {
                    Office2007SystemButtonColorTable table4 = systemButton;
                    if (systemCaptionItem.CloseEnabled && (enabled && (!systemCaptionItem.IsRightToLeft && (this.m_ColorTable.SystemButtonClose != null))))
                    {
                        systemButton = this.m_ColorTable.SystemButtonClose;
                    }
                    ct = systemButton.Default;
                    if ((systemCaptionItem.CloseEnabled && (enabled && !systemCaptionItem.IsRightToLeft)) || systemCaptionItem.IsRightToLeft)
                    {
                        if (((systemCaptionItem.MouseDownButton == SystemButton.Close) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseDownButton == SystemButton.Minimize) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.Pressed;
                        }
                        else if (((systemCaptionItem.MouseOverButton == SystemButton.Close) && !systemCaptionItem.IsRightToLeft) || ((systemCaptionItem.MouseOverButton == SystemButton.Minimize) && systemCaptionItem.IsRightToLeft))
                        {
                            ct = systemButton.MouseOver;
                        }
                    }
                    this.PaintBackground(g, r, ct);
                    if (!systemCaptionItem.IsRightToLeft)
                    {
                        this.PaintClose(g, r, ct, systemCaptionItem.CloseEnabled && enabled);
                    }
                    else if (systemCaptionItem.HelpVisible)
                    {
                        this.PaintHelp(g, r, ct, enabled);
                    }
                    else
                    {
                        this.PaintMinimize(g, r, ct, enabled);
                    }
                    systemButton = table4;
                }
                g.Clip = clip;
                if (clip != null)
                {
                    clip.Dispose();
                }
            }
        }

        protected virtual unsafe void PaintHelp(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.Default;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (Font font = new Font(SystemFonts.DefaultFont, FontStyle.Bold))
            {
                Size s = TextDrawing.MeasureString(g, "?", font);
                Size* sizePtr1 = &s;
                sizePtr1.Width += 4;
                Size* sizePtr2 = &s;
                sizePtr2.Height -= 2;
                Rectangle signRect = this.GetSignRect(r, s);
                signRect.Offset(1, 1);
                using (SolidBrush brush = new SolidBrush(isEnabled ? ct.LightShade : Color.FromArgb(0x80, ct.LightShade)))
                {
                    g.DrawString("?", font, brush, signRect);
                }
                signRect.Offset(-1, -1);
                using (SolidBrush brush2 = new SolidBrush(isEnabled ? ct.Foreground.Start : Color.FromArgb(0x80, ct.Foreground.Start)))
                {
                    g.DrawString("?", font, brush2, signRect);
                }
            }
            g.SmoothingMode = smoothingMode;
            g.TextRenderingHint = textRenderingHint;
        }

        protected virtual unsafe void PaintMaximize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(9, 8);
            Rectangle signRect = this.GetSignRect(r, s);
            Color color = isEnabled ? ct.DarkShade : Color.FromArgb(0x80, ct.DarkShade);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Y, signRect.Right - 1, signRect.Y, color, 1);
            Rectangle* rectanglePtr1 = &signRect;
            rectanglePtr1.Y++;
            Rectangle* rectanglePtr2 = &signRect;
            rectanglePtr2.Height--;
            color = isEnabled ? ct.Foreground.Start : Color.FromArgb(0x80, ct.Foreground.Start);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Y, signRect.Right - 1, signRect.Y, color, 1);
            Rectangle* rectanglePtr3 = &signRect;
            rectanglePtr3.Y++;
            Rectangle* rectanglePtr4 = &signRect;
            rectanglePtr4.Height--;
            Rectangle bounds = signRect;
            Rectangle* rectanglePtr5 = &bounds;
            rectanglePtr5.Height--;
            if (isEnabled)
            {
                DisplayHelp.DrawGradientRectangle(g, bounds, ct.Foreground, 1);
            }
            else
            {
                DisplayHelp.DrawGradientRectangle(g, bounds, Color.FromArgb(0x80, ct.Foreground.Start), Color.FromArgb(0x80, ct.Foreground.End), ct.Foreground.GradientAngle, 1);
            }
            color = isEnabled ? ct.LightShade : Color.FromArgb(0x80, ct.LightShade);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Bottom - 1, signRect.Right - 1, signRect.Bottom - 1, color, 1);
            g.SmoothingMode = smoothingMode;
        }

        protected virtual void PaintMinimize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(7, 3);
            Rectangle signRect = this.GetSignRect(r, s);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Y, signRect.Right, signRect.Y, ct.DarkShade, 1);
            signRect.Offset(0, 1);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Y, signRect.Right, signRect.Y, ct.Foreground.Start, 1);
            signRect.Offset(0, 1);
            DisplayHelp.DrawLine(g, signRect.X, signRect.Y, signRect.Right, signRect.Y, ct.LightShade, 1);
            g.SmoothingMode = smoothingMode;
        }

        protected virtual void PaintRestore(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(9, 8);
            Rectangle signRect = this.GetSignRect(r, s);
            Rectangle rect = new Rectangle(signRect.X, signRect.Y + 1, 7, 7);
            Region clip = g.Clip;
            for (int i = 0; i < 2; i++)
            {
                DisplayHelp.DrawGradientRectangle(g, new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height - 1), ct.Foreground, 1);
                DisplayHelp.DrawLine(g, rect.X, rect.Y, rect.Right - 1, rect.Y, ct.DarkShade, 1);
                DisplayHelp.DrawLine(g, rect.X + 1, rect.Y + 2, rect.Right - 2, rect.Y + 2, ct.LightShade, 1);
                DisplayHelp.DrawLine(g, rect.X + 1, rect.Y + 2, rect.Right - 2, rect.Y + 2, ct.LightShade, 1);
                g.SetClip(rect, CombineMode.Exclude);
                rect.Offset(2, -1);
            }
            if (clip != null)
            {
                g.Clip = clip;
            }
            else
            {
                g.ResetClip();
            }
            g.SmoothingMode = smoothingMode;
        }

        public override void PaintSystemIcon(SystemCaptionItemRendererEventArgs e, bool isEnabled)
        {
            Graphics graphics = e.Graphics;
            SystemCaptionItem systemCaptionItem = e.SystemCaptionItem;
            Rectangle displayRectangle = systemCaptionItem.DisplayRectangle;
            displayRectangle.Offset((displayRectangle.Width - 0x10) / 2, (displayRectangle.Height - 0x10) / 2);
            if (systemCaptionItem.Icon != null)
            {
                if ((Environment.Version.Build > 0xe79) || ((Environment.Version.Revision != 0x120) || ((Environment.Version.Major != 1) || (Environment.Version.Minor != 0))))
                {
                    graphics.DrawIcon(systemCaptionItem.Icon, displayRectangle);
                }
                else
                {
                    IntPtr hdc = graphics.GetHdc();
                    try
                    {
                        NativeFunctions.DrawIconEx(hdc, displayRectangle.X, displayRectangle.Y, systemCaptionItem.Icon.Handle, displayRectangle.Width, displayRectangle.Height, 0, IntPtr.Zero, 3);
                    }
                    finally
                    {
                        graphics.ReleaseHdc(hdc);
                    }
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

