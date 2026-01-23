namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class DualButton : BaseItem
    {
        private Size _ButtonSize = new Size(0x26, 0x18);
        private GraphicsPath _TopPartPath;
        private GraphicsPath _BottomPartPath;
        private string _Text2 = string.Empty;
        private eDualButtonPart _MouseOverPart;
        private eDualButtonPart _LeftMouseButtonDown;
        private ICommand _Command2;
        private object _Command2Parameter;
        private eDualButtonPart _IsSelected;
        private System.Drawing.Font _Font;

        public DualButton()
        {
            this.RecreatePaths(this._ButtonSize);
        }

        public override BaseItem Copy()
        {
            DualButton objCopy = new DualButton();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem objCopy)
        {
            DualButton button = (DualButton) objCopy;
            button.ButtonSize = this._ButtonSize;
            button.Text2 = this._Text2;
            base.CopyToItem(objCopy);
        }

        protected override void Dispose(bool disposing)
        {
            if (this._TopPartPath != null)
            {
                this._TopPartPath.Dispose();
                this._TopPartPath = null;
            }
            if (this._BottomPartPath != null)
            {
                this._BottomPartPath.Dispose();
                this._BottomPartPath = null;
            }
            base.Dispose(disposing);
        }

        private void DrawBackground(Graphics g, GraphicsPath path, LinearGradientColorTable border, LinearGradientColorTable back, LinearGradientColorTable back2)
        {
            if ((back != null) && !back.IsEmpty)
            {
                if ((back2 == null) || back2.IsEmpty)
                {
                    DisplayHelp.FillPath(g, path, back);
                }
                else
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(path.GetBounds(), back.Start, back2.End, 90f))
                    {
                        ColorBlend blend = new ColorBlend(4);
                        blend.Colors = new Color[] { back.Start, back.End, back2.Start, back2.End };
                        blend.Positions = new float[] { 0f, 0.5f, 0.5f, 1f };
                        brush.InterpolationColors = blend;
                        g.FillPath(brush, path);
                    }
                }
            }
            if ((border != null) && !border.IsEmpty)
            {
                using (Brush brush2 = DisplayHelp.CreateBrush(Rectangle.Round(path.GetBounds()), border))
                {
                    using (Pen pen = new Pen(brush2, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        protected virtual void ExecuteCommand2()
        {
            if (this._Command2 != null)
            {
                CommandManager.ExecuteCommand(new ExtraCommandSource(this._Command2, this._Command2Parameter));
            }
        }

        internal void ExecuteCommand2Internal()
        {
            this.ExecuteCommand2();
        }

        private Office2007ButtonItemStateColorTable GetOffice2007StateColorTable(ItemPaintArgs p, eDualButtonPart part)
        {
            if (!BarFunctions.IsOffice2007Style(this.EffectiveStyle) || !(p.Renderer is Office2007Renderer))
            {
                return null;
            }
            Office2007ButtonItemColorTable table2 = ((Office2007Renderer) p.Renderer).ColorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground)];
            return (this.Enabled ? ((this._LeftMouseButtonDown != part) ? ((this._MouseOverPart != part) ? ((this.IsSelected != part) ? table2.Default : table2.Checked) : table2.MouseOver) : table2.Pressed) : table2.Disabled);
        }

        public eDualButtonPart HitTest(Point clientPoint) => 
            this.HitTest(clientPoint.X, clientPoint.Y);

        public eDualButtonPart HitTest(int x, int y)
        {
            Point point = new Point(x - base.m_Rect.X, y - base.m_Rect.Y);
            return (!this._TopPartPath.IsVisible(point) ? (!this._BottomPartPath.IsVisible(point) ? eDualButtonPart.None : eDualButtonPart.Down) : eDualButtonPart.Up);
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if (objArg.Button == MouseButtons.Left)
            {
                this.LeftMouseButtonDown = this.HitTest(objArg.X, objArg.Y);
            }
            base.InternalMouseDown(objArg);
        }

        public override void InternalMouseLeave()
        {
            this.MouseOverPart = eDualButtonPart.None;
            this.LeftMouseButtonDown = eDualButtonPart.None;
            base.InternalMouseLeave();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            this.MouseOverPart = this.HitTest(objArg.X, objArg.Y);
            if ((this._LeftMouseButtonDown != eDualButtonPart.None) && (this._MouseOverPart != this._LeftMouseButtonDown))
            {
                this.LeftMouseButtonDown = eDualButtonPart.None;
            }
            base.InternalMouseMove(objArg);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if (objArg.Button == MouseButtons.Left)
            {
                if ((this.LeftMouseButtonDown != eDualButtonPart.None) && (this.MouseOverPart == this.LeftMouseButtonDown))
                {
                    if (this.LeftMouseButtonDown == eDualButtonPart.Up)
                    {
                        this.ExecuteCommand();
                    }
                    else
                    {
                        this.ExecuteCommand2();
                    }
                }
                this.LeftMouseButtonDown = eDualButtonPart.None;
            }
            base.InternalMouseUp(objArg);
        }

        protected virtual void OnButtonSizeChanged(Size oldValue, Size newValue)
        {
            this.RecreatePaths(newValue);
        }

        protected virtual void OnCommand2Changed()
        {
        }

        protected virtual void OnFontChanged(System.Drawing.Font oldValue, System.Drawing.Font newValue)
        {
        }

        protected virtual void OnIsSelectedChanged(eDualButtonPart oldValue, eDualButtonPart newValue)
        {
        }

        protected virtual void OnLeftMouseButtonDownChanged(eDualButtonPart oldValue, eDualButtonPart newValue)
        {
            this.Refresh();
        }

        protected virtual void OnMouseOverPartChanged(eDualButtonPart oldValue, eDualButtonPart newValue)
        {
            this.Refresh();
        }

        protected virtual void OnText2Changed(string oldValue, string newValue)
        {
            this.Refresh();
        }

        public override void Paint(ItemPaintArgs p)
        {
            Graphics g = p.Graphics;
            Matrix transform = g.Transform;
            g.TranslateTransform((float) base.m_Rect.X, (float) base.m_Rect.Y, MatrixOrder.Append);
            LinearGradientColorTable border = null;
            LinearGradientColorTable back = null;
            LinearGradientColorTable bottomBackground = null;
            Color empty = Color.Empty;
            if (this._TopPartPath != null)
            {
                Office2007ButtonItemStateColorTable table4 = this.GetOffice2007StateColorTable(p, eDualButtonPart.Up);
                if (table4 != null)
                {
                    if (table4.Background != null)
                    {
                        back = table4.Background;
                    }
                    else
                    {
                        back = table4.TopBackground;
                        bottomBackground = table4.BottomBackground;
                    }
                    border = table4.OuterBorder;
                    empty = table4.Text;
                }
                this.DrawBackground(g, this._TopPartPath, border, back, bottomBackground);
                Rectangle bounds = Rectangle.Round(this._TopPartPath.GetBounds());
                bounds.Offset(0, -1);
                bounds.Width /= 2;
                System.Drawing.Font font = this._Font;
                if (this._Font == null)
                {
                    System.Drawing.Font local1 = this._Font;
                    font = p.Font;
                }
                TextDrawing.DrawString(g, this.Text, font, empty, bounds, eTextFormat.HorizontalCenter);
            }
            if (this._BottomPartPath != null)
            {
                Office2007ButtonItemStateColorTable table5 = this.GetOffice2007StateColorTable(p, eDualButtonPart.Down);
                bottomBackground = null;
                if (table5 != null)
                {
                    if (table5.Background != null)
                    {
                        back = table5.Background;
                    }
                    else
                    {
                        back = table5.TopBackground;
                        bottomBackground = table5.BottomBackground;
                    }
                    border = table5.OuterBorder;
                    empty = table5.Text;
                }
                this.DrawBackground(g, this._BottomPartPath, border, back, bottomBackground);
                Rectangle bounds = Rectangle.Round(this._BottomPartPath.GetBounds());
                bounds.Offset(bounds.Width / 2, 1);
                bounds.Width /= 2;
                System.Drawing.Font font = this._Font;
                if (this._Font == null)
                {
                    System.Drawing.Font local2 = this._Font;
                    font = p.Font;
                }
                TextDrawing.DrawString(g, this.Text2, font, empty, bounds, eTextFormat.Bottom | eTextFormat.HorizontalCenter);
            }
            g.Transform = transform;
        }

        public override void RecalcSize()
        {
            base.m_Rect.Size = this._ButtonSize;
            base.RecalcSize();
        }

        private void RecreatePaths(Size buttonSize)
        {
            if (this._TopPartPath != null)
            {
                this._TopPartPath.Dispose();
            }
            if (this._BottomPartPath != null)
            {
                this._BottomPartPath.Dispose();
            }
            this._TopPartPath = new GraphicsPath();
            PointF[] points = new PointF[] { new PointF(0f, (float) (buttonSize.Height - 3)), new PointF(0f, 0f), new PointF((float) (buttonSize.Width - 2), 0f) };
            this._TopPartPath.AddLines(points);
            this._TopPartPath.CloseAllFigures();
            this._BottomPartPath = new GraphicsPath();
            PointF[] tfArray2 = new PointF[] { new PointF(2f, (float) (buttonSize.Height - 1)), new PointF((float) (buttonSize.Width - 1), (float) (buttonSize.Height - 1)), new PointF((float) (buttonSize.Width - 1), 2f) };
            this._BottomPartPath.AddLines(tfArray2);
            this._BottomPartPath.CloseAllFigures();
        }

        public Size ButtonSize
        {
            get => 
                this._ButtonSize;
            set
            {
                if (value.IsEmpty)
                {
                    throw new ArgumentException("Empty size is not valid size");
                }
                if ((value.Width < 1) || (value.Width < 1))
                {
                    throw new ArgumentException("Width or Height cannot be less than 1");
                }
                if (value != this._ButtonSize)
                {
                    Size oldValue = this._ButtonSize;
                    this._ButtonSize = value;
                    this.OnButtonSizeChanged(oldValue, value);
                }
            }
        }

        [Localizable(true), DefaultValue(""), Category("Appearance"), Description("Indicates second button part text.")]
        public string Text2
        {
            get => 
                this._Text2;
            set
            {
                value ??= string.Empty;
                if (value != this._Text2)
                {
                    string oldValue = this._Text2;
                    this._Text2 = value;
                    this.OnText2Changed(oldValue, value);
                }
            }
        }

        public eDualButtonPart MouseOverPart
        {
            get => 
                this._MouseOverPart;
            private set
            {
                if (value != this._MouseOverPart)
                {
                    eDualButtonPart oldValue = this._MouseOverPart;
                    this._MouseOverPart = value;
                    this.OnMouseOverPartChanged(oldValue, value);
                }
            }
        }

        public eDualButtonPart LeftMouseButtonDown
        {
            get => 
                this._LeftMouseButtonDown;
            private set
            {
                if (value != this._LeftMouseButtonDown)
                {
                    eDualButtonPart oldValue = this._LeftMouseButtonDown;
                    this._LeftMouseButtonDown = value;
                    this.OnLeftMouseButtonDownChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Description("Indicates the command assigned to the item."), Category("Commands")]
        public virtual ICommand Command2
        {
            get => 
                this._Command2;
            set
            {
                bool flag = false;
                if (!ReferenceEquals(this._Command2, value))
                {
                    flag = true;
                }
                if (this._Command2 != null)
                {
                    CommandManager.UnRegisterCommandSource(this, this._Command2);
                }
                this._Command2 = value;
                if (value != null)
                {
                    CommandManager.RegisterCommand(this, value);
                }
                if (flag)
                {
                    this.OnCommand2Changed();
                }
            }
        }

        [Category("Commands"), Browsable(true), DefaultValue((string) null), TypeConverter(typeof(StringConverter)), Localizable(true), Description("Indicates user defined data value that can be passed to the command when it is executed.")]
        public virtual object Command2Parameter
        {
            get => 
                this._Command2Parameter;
            set => 
                this._Command2Parameter = value;
        }

        [DefaultValue(0), Description("Indicates selected part of button."), Category("Behavior")]
        public eDualButtonPart IsSelected
        {
            get => 
                this._IsSelected;
            set
            {
                if (value != this._IsSelected)
                {
                    eDualButtonPart oldValue = this._IsSelected;
                    this._IsSelected = value;
                    this.OnIsSelectedChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Description("Gets or sets the text font."), Category("Appearance")]
        public System.Drawing.Font Font
        {
            get => 
                this._Font;
            set
            {
                if (!ReferenceEquals(value, this._Font))
                {
                    System.Drawing.Font oldValue = this._Font;
                    this._Font = value;
                    this.OnFontChanged(oldValue, value);
                }
            }
        }

        public class ExtraCommandSource : ICommandSource
        {
            private ICommand _Command;
            private object _CommandParameter;

            public ExtraCommandSource(ICommand command, object commandParam)
            {
                this._Command = command;
                this._CommandParameter = commandParam;
            }

            public ICommand Command
            {
                get => 
                    this._Command;
                set => 
                    this._Command = value;
            }

            public object CommandParameter
            {
                get => 
                    this._CommandParameter;
                set => 
                    this._CommandParameter = value;
            }
        }
    }
}

