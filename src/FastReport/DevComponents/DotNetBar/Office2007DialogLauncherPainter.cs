namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Presentation;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal class Office2007DialogLauncherPainter : DialogLauncherPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private Office2007DialogLauncherStateColorTable GetColorTable(RibbonBarRendererEventArgs e) => 
            !e.Pressed ? (!e.MouseOver ? this.m_ColorTable.DialogLauncher.Default : this.m_ColorTable.DialogLauncher.MouseOver) : this.m_ColorTable.DialogLauncher.Pressed;

        public override void PaintDialogLauncher(RibbonBarRendererEventArgs e)
        {
            System.Drawing.Rectangle bounds = e.Bounds;
            Graphics g = e.Graphics;
            bool flag = e.RibbonBar.RightToLeft == RightToLeft.Yes;
            Office2007DialogLauncherStateColorTable colorTable = this.GetColorTable(e);
            if (!colorTable.TopBackground.IsEmpty && !colorTable.BottomBackground.IsEmpty)
            {
                FastReport.DevComponents.DotNetBar.Presentation.Rectangle rectangle2 = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle(new ShapeBorder(colorTable.OuterBorder), new ShapeFill(colorTable.TopBackground)) {
                    Padding = new PaddingInfo(1, 1, 1, 1)
                };
                FastReport.DevComponents.DotNetBar.Presentation.Rectangle rectangle3 = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle(new ShapeFill(colorTable.BottomBackground)) {
                    Size = { Height = bounds.Height / 2 }
                };
                rectangle2.Children.Add(rectangle3);
                rectangle3 = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle(new ShapeBorder(colorTable.InnerBorder));
                rectangle2.Children.Add(rectangle3);
                rectangle2.Paint(new ShapePaintInfo(g, bounds));
            }
            Size size = new Size(8, 8);
            if (flag)
            {
                bounds = new System.Drawing.Rectangle(bounds.X + ((bounds.Width - size.Width) / 2), bounds.Y + ((bounds.Height - size.Height) / 2), size.Width, size.Height);
            }
            else
            {
                bounds = new System.Drawing.Rectangle(bounds.X + ((bounds.Width - size.Width) / 2), bounds.Y + ((bounds.Height - size.Height) / 2), size.Width, size.Height);
            }
            g.SmoothingMode = SmoothingMode.Default;
            ShapeBorder border = new ShapeBorder(colorTable.DialogLauncherShade, 1);
            ShapeFill fill = new ShapeFill(colorTable.DialogLauncherShade);
            Shape shape = new Shape();
            FastReport.DevComponents.DotNetBar.Presentation.Line line = new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(), new Location(6, 0), border);
            shape.Children.Add(line);
            line = new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(), new Location(0, 6), border);
            shape.Children.Add(line);
            FastReport.DevComponents.DotNetBar.Presentation.Rectangle rectangle4 = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle {
                Fill = fill,
                Location = { 
                    X = 5,
                    Y = 5
                },
                Size = { 
                    Width = 3,
                    Height = 3
                }
            };
            shape.Children.Add(rectangle4);
            line = new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(7, 4), new Location(7, 7), border);
            shape.Children.Add(line);
            line = new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(4, 7), new Location(7, 7), border);
            shape.Children.Add(line);
            line = new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(4, 4), new Location(5, 5), border);
            shape.Children.Add(line);
            bounds.Offset(1, 1);
            ShapePaintInfo p = new ShapePaintInfo(g, bounds);
            shape.Paint(p);
            border.Color1 = colorTable.DialogLauncher;
            fill.Color1 = colorTable.DialogLauncher;
            bounds.Offset(-1, -1);
            p.Bounds = bounds;
            shape.Paint(p);
            g.SmoothingMode = g.SmoothingMode;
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

