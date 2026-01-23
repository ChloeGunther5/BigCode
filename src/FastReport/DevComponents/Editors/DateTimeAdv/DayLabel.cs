namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;

    public class DayLabel : PopupItem
    {
        private ElementStyle _BackgroundStyle = new ElementStyle();
        private Rectangle _ImageRenderBounds = Rectangle.Empty;
        private DayPaintEventHandler PaintLabel;
        private DateTime _Date = DateTime.MinValue;
        private bool _IsDayLabel;
        private bool _IsWeekOfYear;
        private bool _IsTrailing;
        private bool _IsMouseOver;
        private bool _IsMouseDown;
        private bool _IsSelected;
        private bool _TrackMouse = true;
        private bool _Selectable = true;
        private Color _TextColor = Color.Empty;
        private bool _IsBold;
        private eLabelPartAlignment _TextAlign = eLabelPartAlignment.MiddleCenter;
        private eLabelPartAlignment _ImageAlign = eLabelPartAlignment.MiddleRight;
        private System.Drawing.Image _Image;
        private bool _FlatOffice2007Style;
        private bool _IsToday;
        private bool _ExpandOnMouseDown;

        public event DayPaintEventHandler PaintLabel
        {
            add
            {
                DayPaintEventHandler paintLabel = this.PaintLabel;
                while (true)
                {
                    DayPaintEventHandler comparand = paintLabel;
                    DayPaintEventHandler handler3 = comparand + value;
                    paintLabel = Interlocked.CompareExchange<DayPaintEventHandler>(ref this.PaintLabel, handler3, comparand);
                    if (ReferenceEquals(paintLabel, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DayPaintEventHandler paintLabel = this.PaintLabel;
                while (true)
                {
                    DayPaintEventHandler comparand = paintLabel;
                    DayPaintEventHandler handler3 = comparand - value;
                    paintLabel = Interlocked.CompareExchange<DayPaintEventHandler>(ref this.PaintLabel, handler3, comparand);
                    if (ReferenceEquals(paintLabel, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DayLabel()
        {
            this._BackgroundStyle.StyleChanged += new EventHandler(this.BackgroundStyleChanged);
            base.MouseUpNotification = true;
        }

        private void BackgroundStyleChanged(object sender, EventArgs e)
        {
            base.OnAppearanceChanged();
        }

        public override BaseItem Copy()
        {
            DayLabel objCopy = new DayLabel();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem c)
        {
            DayLabel copy = c as DayLabel;
            base.CopyToItem(copy);
        }

        protected override void Dispose(bool disposing)
        {
            if (BarUtilities.DisposeItemImages && !this.DesignMode)
            {
                BarUtilities.DisposeImage(ref this._Image);
            }
            this._BackgroundStyle.StyleChanged -= new EventHandler(this.BackgroundStyleChanged);
            this._BackgroundStyle.Dispose();
            base.Dispose(disposing);
        }

        private Rectangle GetAlignedRect(Rectangle bounds, Size innerSize, eLabelPartAlignment partAlign)
        {
            Rectangle rectangle = new Rectangle(bounds.Right - innerSize.Width, bounds.Y, innerSize.Width, innerSize.Height);
            if (partAlign == eLabelPartAlignment.BottomCenter)
            {
                rectangle.Location = new Point(bounds.X + ((bounds.Width - innerSize.Width) / 2), bounds.Bottom - innerSize.Height);
            }
            else if (partAlign == eLabelPartAlignment.BottomLeft)
            {
                rectangle.Location = new Point(bounds.X, bounds.Bottom - innerSize.Height);
            }
            else if (partAlign == eLabelPartAlignment.BottomRight)
            {
                rectangle.Location = new Point(bounds.Right - innerSize.Width, bounds.Bottom - innerSize.Height);
            }
            else if (partAlign == eLabelPartAlignment.MiddleCenter)
            {
                rectangle.Location = new Point(bounds.X + ((bounds.Width - innerSize.Width) / 2), bounds.Y + ((bounds.Height - innerSize.Height) / 2));
            }
            else if (partAlign == eLabelPartAlignment.MiddleLeft)
            {
                rectangle.Location = new Point(bounds.X, bounds.Y + ((bounds.Height - innerSize.Height) / 2));
            }
            else if (partAlign == eLabelPartAlignment.MiddleRight)
            {
                rectangle.Location = new Point(bounds.Right - innerSize.Width, bounds.Y + ((bounds.Height - innerSize.Height) / 2));
            }
            else if (partAlign == eLabelPartAlignment.TopCenter)
            {
                rectangle.Location = new Point(bounds.X + ((bounds.Width - innerSize.Width) / 2), bounds.Y);
            }
            else if (partAlign == eLabelPartAlignment.TopLeft)
            {
                rectangle.Location = new Point(bounds.X, bounds.Y);
            }
            return rectangle;
        }

        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTable(ItemPaintArgs p)
        {
            if (BarFunctions.IsOffice2007Style(this.EffectiveStyle) && (!this.FlatOffice2007Style && (p.Renderer is Office2007Renderer)))
            {
                Office2007ButtonItemColorTable table2 = ((Office2007Renderer) p.Renderer).ColorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), eButtonColor.Orange)];
                if (!this.Enabled)
                {
                    return table2.Disabled;
                }
                if (this.IsMouseDown && this._TrackMouse)
                {
                    return table2.Pressed;
                }
                if (this.IsMouseOver && this._TrackMouse)
                {
                    return table2.MouseOver;
                }
                if (this.IsSelected)
                {
                    return table2.Checked;
                }
            }
            return null;
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if (objArg.Button == MouseButtons.Left)
            {
                this.IsMouseDown = true;
            }
            if (this.IsMouseDown && ((this.SubItems.Count > 0) && (this.ShowSubItems && (this._ImageRenderBounds.Contains(objArg.X, objArg.Y) || this._ExpandOnMouseDown))))
            {
                this.Expanded = !this.Expanded;
            }
            base.InternalMouseDown(objArg);
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseDown(this, objArg);
            }
        }

        public override void InternalMouseEnter()
        {
            this.IsMouseOver = true;
            base.InternalMouseEnter();
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseEnter(this, new EventArgs());
            }
        }

        public override void InternalMouseHover()
        {
            base.InternalMouseHover();
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseHover(this, new EventArgs());
            }
        }

        public override void InternalMouseLeave()
        {
            this.IsMouseOver = false;
            base.InternalMouseLeave();
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseLeave(this, new EventArgs());
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            base.InternalMouseMove(objArg);
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseMove(this, objArg);
            }
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if (objArg.Button == MouseButtons.Left)
            {
                this.IsMouseDown = false;
            }
            base.InternalMouseUp(objArg);
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.OnLabelMouseUp(this, objArg);
            }
        }

        internal static bool IsWeekend(DateTime d) => 
            (d.DayOfWeek == DayOfWeek.Saturday) || (d.DayOfWeek == DayOfWeek.Sunday);

        protected override void OnClick()
        {
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            if (parent != null)
            {
                parent.DayLabelClick(this);
            }
            base.OnClick();
        }

        protected virtual void OnPaintLabel(DayPaintEventArgs e)
        {
            if (this.PaintLabel != null)
            {
                this.PaintLabel(this, e);
            }
        }

        public override void Paint(ItemPaintArgs p)
        {
            DayPaintEventArgs e = new DayPaintEventArgs(p, this);
            this.OnPaintLabel(e);
            if (e.RenderParts != eDayPaintParts.None)
            {
                SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
                if (parent != null)
                {
                    parent.OnPaintLabel(this, e);
                }
                if (e.RenderParts != eDayPaintParts.None)
                {
                    if (this.Enabled && ((e.RenderParts & eDayPaintParts.Background) == eDayPaintParts.Background))
                    {
                        this.PaintBackground(p);
                    }
                    if ((e.RenderParts & eDayPaintParts.Text) == eDayPaintParts.Text)
                    {
                        this.PaintText(p, null, Color.Empty, this._TextAlign);
                    }
                    if ((e.RenderParts & eDayPaintParts.Image) == eDayPaintParts.Image)
                    {
                        this.PaintImage(p, this._Image, this._ImageAlign);
                    }
                }
            }
        }

        internal void PaintBackground(ItemPaintArgs p)
        {
            Graphics g = p.Graphics;
            Rectangle displayRectangle = this.DisplayRectangle;
            Color empty = Color.Empty;
            Color color2 = Color.Empty;
            Color color = Color.Empty;
            if (this._BackgroundStyle.Custom && ((!this.IsMouseOver && !this.IsMouseDown) || !this._TrackMouse))
            {
                this._BackgroundStyle.SetColorScheme(p.Colors);
                bool dispose = false;
                ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(this._BackgroundStyle, out dispose);
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(elementStyle, g, displayRectangle));
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
            bool flag2 = false;
            SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
            MonthCalendarColors colors = null;
            if (parent != null)
            {
                colors = parent.GetColors();
            }
            if (this.IsMouseDown && this._TrackMouse)
            {
                empty = p.Colors.ItemPressedBackground;
                color2 = p.Colors.ItemPressedBackground2;
                color = p.Colors.ItemPressedBorder;
            }
            else if (this.IsMouseOver && this._TrackMouse)
            {
                empty = p.Colors.ItemHotBackground;
                color2 = p.Colors.ItemHotBackground2;
                color = p.Colors.ItemHotBorder;
            }
            else if (this.IsSelected)
            {
                empty = p.Colors.ItemCheckedBackground;
                if ((colors != null) && colors.Selection.IsCustomized)
                {
                    if (!colors.Selection.BackColor.IsEmpty)
                    {
                        empty = colors.Selection.BackColor;
                        if (!colors.Selection.BackColor2.IsEmpty)
                        {
                            color2 = colors.Selection.BackColor2;
                        }
                    }
                    if (!colors.Selection.BorderColor.IsEmpty)
                    {
                        color = colors.Selection.BorderColor;
                    }
                    flag2 = true;
                }
            }
            else if (this._IsToday)
            {
                color = p.Colors.ItemCheckedBorder;
                if ((colors != null) && colors.Today.IsCustomized)
                {
                    if (!colors.Today.BorderColor.IsEmpty)
                    {
                        color = colors.Today.BorderColor;
                    }
                    if (!colors.Today.BackColor.IsEmpty)
                    {
                        empty = colors.Today.BackColor;
                        if (!colors.Today.BackColor2.IsEmpty)
                        {
                            color2 = colors.Today.BackColor2;
                        }
                    }
                    flag2 = true;
                }
            }
            else if (this.IsWeekOfYear)
            {
                empty = Color.LightGray;
                if ((colors != null) && colors.WeekOfYear.IsCustomized)
                {
                    if (!colors.WeekOfYear.BorderColor.IsEmpty)
                    {
                        color = colors.WeekOfYear.BorderColor;
                    }
                    if (!colors.WeekOfYear.BackColor.IsEmpty)
                    {
                        empty = colors.WeekOfYear.BackColor;
                        if (!colors.WeekOfYear.BackColor2.IsEmpty)
                        {
                            color2 = colors.WeekOfYear.BackColor2;
                        }
                    }
                    flag2 = true;
                }
            }
            else if (this.IsTrailing)
            {
                if ((colors != null) && colors.TrailingDay.IsCustomized)
                {
                    if (!colors.TrailingDay.BackColor.IsEmpty)
                    {
                        empty = colors.TrailingDay.BackColor;
                        if (!colors.TrailingDay.BackColor2.IsEmpty)
                        {
                            color2 = colors.TrailingDay.BackColor2;
                        }
                    }
                    if (!colors.TrailingDay.BorderColor.IsEmpty)
                    {
                        color = colors.TrailingDay.BorderColor;
                    }
                    flag2 = true;
                }
                if (IsWeekend(this.Date) && ((colors != null) && colors.TrailingWeekend.IsCustomized))
                {
                    if (!colors.TrailingWeekend.BackColor.IsEmpty)
                    {
                        empty = colors.TrailingWeekend.BackColor;
                        if (!colors.TrailingWeekend.BackColor2.IsEmpty)
                        {
                            color2 = colors.TrailingWeekend.BackColor2;
                        }
                    }
                    if (!colors.TrailingWeekend.BorderColor.IsEmpty)
                    {
                        color = colors.TrailingWeekend.BorderColor;
                    }
                    flag2 = true;
                }
            }
            else if (this.IsDayLabel)
            {
                if ((colors != null) && colors.DayLabel.IsCustomized)
                {
                    if (!colors.DayLabel.BackColor.IsEmpty)
                    {
                        empty = colors.DayLabel.BackColor;
                        if (!colors.DayLabel.BackColor2.IsEmpty)
                        {
                            color2 = colors.DayLabel.BackColor2;
                        }
                    }
                    if (!colors.DayLabel.BorderColor.IsEmpty)
                    {
                        color = colors.DayLabel.BorderColor;
                    }
                    flag2 = true;
                }
            }
            else if (this.Date != DateTime.MinValue)
            {
                if ((colors != null) && colors.Day.IsCustomized)
                {
                    if (!colors.Day.BackColor.IsEmpty)
                    {
                        empty = colors.Day.BackColor;
                        if (!colors.Day.BackColor2.IsEmpty)
                        {
                            color2 = colors.Day.BackColor2;
                        }
                    }
                    if (!colors.Day.BorderColor.IsEmpty)
                    {
                        color = colors.Day.BorderColor;
                    }
                    flag2 = true;
                }
                if (IsWeekend(this.Date) && ((colors != null) && colors.Weekend.IsCustomized))
                {
                    if (!colors.Weekend.BackColor.IsEmpty)
                    {
                        empty = colors.Weekend.BackColor;
                        if (!colors.Weekend.BackColor2.IsEmpty)
                        {
                            color2 = colors.Weekend.BackColor2;
                        }
                    }
                    if (!colors.Weekend.BorderColor.IsEmpty)
                    {
                        color = colors.Weekend.BorderColor;
                    }
                    flag2 = true;
                }
            }
            if (BarFunctions.IsOffice2007Style(this.EffectiveStyle) && (!this.FlatOffice2007Style && !flag2))
            {
                Office2007ButtonItemStateColorTable stateColors = this.GetOffice2007StateColorTable(p);
                if (stateColors != null)
                {
                    Office2007ButtonItemPainter.PaintBackground(g, stateColors, displayRectangle, RoundRectangleShapeDescriptor.RectangleShape);
                    empty = Color.Empty;
                    color2 = Color.Empty;
                    color = Color.Empty;
                }
            }
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            if (!empty.IsEmpty)
            {
                DisplayHelp.FillRectangle(g, displayRectangle, empty, color2);
            }
            if (!color.IsEmpty)
            {
                DisplayHelp.DrawRectangle(g, color, displayRectangle);
            }
            if (this.IsDayLabel)
            {
                color = p.Colors.BarDockedBorder;
                if ((colors != null) && !colors.DaysDividerBorderColors.IsEmpty)
                {
                    color = colors.DaysDividerBorderColors;
                }
                if (!color.IsEmpty)
                {
                    DisplayHelp.DrawLine(g, displayRectangle.X, displayRectangle.Bottom - 1, displayRectangle.Right, displayRectangle.Bottom - 1, color, 1);
                }
            }
            g.SmoothingMode = smoothingMode;
        }

        internal void PaintImage(ItemPaintArgs p, System.Drawing.Image image, eLabelPartAlignment imageAlign)
        {
            if (image != null)
            {
                Rectangle rect = this.GetAlignedRect(this.DisplayRectangle, image.Size, imageAlign);
                CompositeImage image2 = new CompositeImage(image, false);
                image2.DrawImage(p.Graphics, rect);
                image2.Dispose();
                this._ImageRenderBounds = rect;
            }
        }

        internal void PaintText(ItemPaintArgs p, Font textFont, Color textColor, eLabelPartAlignment textAlign)
        {
            Graphics g = p.Graphics;
            string text = this.Text;
            if (this._Date != DateTime.MinValue)
            {
                text = this._Date.Day.ToString();
            }
            bool isBold = this._IsBold;
            if (textColor.IsEmpty)
            {
                if (!this._TextColor.IsEmpty)
                {
                    textColor = this._TextColor;
                }
                else if (!this.Enabled)
                {
                    textColor = p.Colors.ItemDisabledText;
                }
                else
                {
                    textColor = this._IsTrailing ? p.Colors.ItemDisabledText : p.Colors.ItemText;
                    SingleMonthCalendar parent = this.Parent as SingleMonthCalendar;
                    MonthCalendarColors colors = null;
                    if (parent != null)
                    {
                        colors = parent.GetColors();
                    }
                    if (colors != null)
                    {
                        if (!(this._Date != DateTime.MinValue))
                        {
                            if (this.IsWeekOfYear)
                            {
                                if (colors.WeekOfYear.IsCustomized)
                                {
                                    if (!colors.WeekOfYear.TextColor.IsEmpty)
                                    {
                                        textColor = colors.WeekOfYear.TextColor;
                                    }
                                    if (colors.WeekOfYear.IsBold)
                                    {
                                        isBold = colors.WeekOfYear.IsBold;
                                    }
                                }
                            }
                            else if (this.IsDayLabel)
                            {
                                if (!colors.DayLabel.TextColor.IsEmpty)
                                {
                                    textColor = colors.DayLabel.TextColor;
                                }
                                if (colors.DayLabel.IsBold)
                                {
                                    isBold = colors.DayLabel.IsBold;
                                }
                            }
                        }
                        else if (this._IsSelected && colors.Selection.IsCustomized)
                        {
                            if (!colors.Selection.TextColor.IsEmpty)
                            {
                                textColor = colors.Selection.TextColor;
                            }
                            if (colors.Selection.IsBold)
                            {
                                isBold = colors.Selection.IsBold;
                            }
                        }
                        else
                        {
                            if (this._IsTrailing)
                            {
                                if (!colors.TrailingDay.TextColor.IsEmpty)
                                {
                                    textColor = colors.TrailingDay.TextColor;
                                }
                                if (colors.TrailingDay.IsBold)
                                {
                                    isBold = colors.TrailingDay.IsBold;
                                }
                            }
                            else if (colors.Day.IsCustomized)
                            {
                                if (!colors.Day.TextColor.IsEmpty)
                                {
                                    textColor = colors.Day.TextColor;
                                }
                                if (colors.Day.IsBold)
                                {
                                    isBold = colors.Day.IsBold;
                                }
                            }
                            if (IsWeekend(this._Date))
                            {
                                if (this._IsTrailing)
                                {
                                    if (!colors.TrailingWeekend.TextColor.IsEmpty)
                                    {
                                        textColor = colors.TrailingWeekend.TextColor;
                                    }
                                    if (colors.TrailingWeekend.IsBold)
                                    {
                                        isBold = colors.TrailingWeekend.IsBold;
                                    }
                                }
                                else
                                {
                                    if (!colors.Weekend.TextColor.IsEmpty)
                                    {
                                        textColor = colors.Weekend.TextColor;
                                    }
                                    if (colors.Weekend.IsBold)
                                    {
                                        isBold = colors.Weekend.IsBold;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (this._IsMouseOver && (this.TrackMouse && StyleManager.IsMetro(this.EffectiveStyle)))
            {
                textColor = p.Colors.ItemHotText;
            }
            bool flag2 = false;
            if (textFont == null)
            {
                if (!isBold)
                {
                    textFont = p.Font;
                }
                else
                {
                    textFont = new Font(p.Font, FontStyle.Bold);
                    flag2 = true;
                }
            }
            if (this._Date != DateTime.MinValue)
            {
                Size innerSize = TextDrawing.MeasureString(g, "32", textFont);
                Rectangle bounds = this.GetAlignedRect(this.DisplayRectangle, innerSize, textAlign);
                TextDrawing.DrawString(g, text, textFont, textColor, bounds, eTextFormat.VerticalCenter | eTextFormat.Right);
            }
            else
            {
                eTextFormat format = eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter;
                if (textAlign == eLabelPartAlignment.BottomCenter)
                {
                    format = eTextFormat.Bottom | eTextFormat.HorizontalCenter;
                }
                else if (textAlign == eLabelPartAlignment.BottomLeft)
                {
                    format = eTextFormat.Bottom;
                }
                else if (textAlign == eLabelPartAlignment.BottomRight)
                {
                    format = eTextFormat.Bottom | eTextFormat.Right;
                }
                else if (textAlign == eLabelPartAlignment.MiddleLeft)
                {
                    format = eTextFormat.VerticalCenter;
                }
                else if (textAlign == eLabelPartAlignment.MiddleRight)
                {
                    format = eTextFormat.VerticalCenter | eTextFormat.Right;
                }
                else if (textAlign == eLabelPartAlignment.TopCenter)
                {
                    format = eTextFormat.VerticalCenter;
                }
                else if (textAlign == eLabelPartAlignment.TopLeft)
                {
                    format = eTextFormat.Default;
                }
                else if (textAlign == eLabelPartAlignment.TopRight)
                {
                    format = eTextFormat.Right;
                }
                TextDrawing.DrawString(g, text, textFont, textColor, this.Bounds, format);
            }
            if (flag2)
            {
                textFont.Dispose();
            }
        }

        public override void RecalcSize()
        {
            this.Bounds = new Rectangle(this.Bounds.Location, SingleMonthCalendar._DefaultDaySize);
            base.RecalcSize();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this.TextColor.IsEmpty;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Date
        {
            get => 
                this._Date;
            set
            {
                if (this._Date != value)
                {
                    this._Date = value;
                }
            }
        }

        [DefaultValue(false), Browsable(false)]
        public bool IsDayLabel
        {
            get => 
                this._IsDayLabel;
            set
            {
                if (this._IsDayLabel != value)
                {
                    this._IsDayLabel = value;
                    this.Refresh();
                }
            }
        }

        [Browsable(false), DefaultValue(false)]
        public bool IsWeekOfYear
        {
            get => 
                this._IsWeekOfYear;
            set
            {
                if (this._IsWeekOfYear != value)
                {
                    this._IsWeekOfYear = value;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(false), Browsable(false)]
        public bool IsTrailing
        {
            get => 
                this._IsTrailing;
            set
            {
                if (this._IsTrailing != value)
                {
                    this._IsTrailing = value;
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsMouseOver
        {
            get => 
                this._IsMouseOver;
            set
            {
                this._IsMouseOver = value;
                this.Refresh();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsMouseDown
        {
            get => 
                this._IsMouseDown;
            set
            {
                this._IsMouseDown = value;
                this.Refresh();
            }
        }

        [DevCoBrowsable(true), Browsable(true), Category("Style"), Description("Gets or sets container background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle =>
            this._BackgroundStyle;

        [DefaultValue(false), Browsable(false)]
        public bool IsSelected
        {
            get => 
                this._IsSelected;
            set
            {
                if (this._IsSelected != value)
                {
                    this._IsSelected = value;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether label provides visual indicator when mouse is over the label or pressed while over the label.")]
        public bool TrackMouse
        {
            get => 
                this._TrackMouse;
            set
            {
                if (this._TrackMouse != value)
                {
                    this._TrackMouse = value;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether label is selectable.")]
        public bool Selectable
        {
            get => 
                this._Selectable;
            set
            {
                if (this._Selectable != value)
                {
                    this._Selectable = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates label text color."), Category("Colors")]
        public Color TextColor
        {
            get => 
                this._TextColor;
            set
            {
                this._TextColor = value;
                this.Refresh();
            }
        }

        [DefaultValue(false), Description("Indicates whether text is drawn using Bold font.")]
        public bool IsBold
        {
            get => 
                this._IsBold;
            set
            {
                if (this._IsBold != value)
                {
                    this._IsBold = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates text alignment."), DefaultValue(4)]
        public eLabelPartAlignment TextAlign
        {
            get => 
                this._TextAlign;
            set
            {
                if (this._TextAlign != value)
                {
                    this._TextAlign = value;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(5), Description("Indicates image alignment.")]
        public eLabelPartAlignment ImageAlign
        {
            get => 
                this._ImageAlign;
            set
            {
                if (this._ImageAlign != value)
                {
                    this._ImageAlign = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates image displayed on the label."), DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(this._Image, value))
                {
                    this._Image = value;
                    this._ImageRenderBounds = Rectangle.Empty;
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(false), Browsable(false)]
        public bool FlatOffice2007Style
        {
            get => 
                this._FlatOffice2007Style;
            set
            {
                this._FlatOffice2007Style = value;
                this.Refresh();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsToday
        {
            get => 
                this._IsToday;
            set
            {
                if (this._IsToday != value)
                {
                    this._IsToday = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates whether popup is displayed when mouse is pressed anywhere over the item."), DefaultValue(false)]
        public bool ExpandOnMouseDown
        {
            get => 
                this._ExpandOnMouseDown;
            set
            {
                if (this._ExpandOnMouseDown != value)
                {
                    this._ExpandOnMouseDown = value;
                }
            }
        }
    }
}

