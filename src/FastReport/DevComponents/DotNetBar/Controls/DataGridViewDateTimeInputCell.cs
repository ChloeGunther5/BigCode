namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Globalization;
    using System.Media;
    using System.Windows.Forms;

    public class DataGridViewDateTimeInputCell : DataGridViewTextBoxCell
    {
        private void ButtonClearClick(object sender, CancelEventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoButtonClearClick(sender, e);
        }

        private void ButtonCustom2Click(object sender, EventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoButtonCustom2Click(sender, e);
        }

        private void ButtonCustomClick(object sender, EventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoButtonCustomClick(sender, e);
        }

        private void ButtonDropDownClick(object sender, CancelEventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoButtonDropDownClick(sender, e);
        }

        private void ButtonFreeTextClick(object sender, CancelEventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoButtonFreeTextClick(sender, e);
        }

        private void ConvertFreeTextEntry(object sender, FreeTextEntryConversionEventArgs e)
        {
            ((DataGridViewDateTimeInputColumn) base.OwningColumn).DoConvertFreeTextEntry(sender, e);
        }

        public override void DetachEditingControl()
        {
            if ((base.DataGridView != null) && (base.DataGridView.EditingControl != null))
            {
                DataGridViewDateTimeInputEditingControl editingControl = base.DataGridView.EditingControl as DataGridViewDateTimeInputEditingControl;
                if (editingControl != null)
                {
                    editingControl.ButtonClearClick -= new CancelEventHandler(this.ButtonClearClick);
                    editingControl.ButtonCustomClick -= new EventHandler(this.ButtonCustomClick);
                    editingControl.ButtonCustom2Click -= new EventHandler(this.ButtonCustom2Click);
                    editingControl.ButtonDropDownClick -= new CancelEventHandler(this.ButtonDropDownClick);
                    editingControl.ButtonFreeTextClick -= new CancelEventHandler(this.ButtonFreeTextClick);
                    editingControl.ConvertFreeTextEntry -= new FreeTextEntryConversionEventHandler(this.ConvertFreeTextEntry);
                    if (editingControl.EditCancelled)
                    {
                        editingControl.EditCancelled = false;
                        SystemSounds.Beep.Play();
                    }
                }
            }
            base.DetachEditingControl();
        }

        private void DrawControl(DateTimeInput di, Rectangle r, Graphics g)
        {
            GraphicsState gstate = g.Save();
            try
            {
                g.TranslateTransform((float) r.X, (float) r.Y);
                di.Width = r.Width;
                di.InternalPaint(new PaintEventArgs(g, Rectangle.Empty));
            }
            finally
            {
                g.Restore(gstate);
            }
        }

        private void DrawText(DateTimeInput di, Rectangle r, Graphics g)
        {
            r.Inflate(-2, 0);
            eTextFormat verticalCenter = eTextFormat.VerticalCenter;
            switch (di.InputHorizontalAlignment)
            {
                case eHorizontalAlignment.Center:
                    verticalCenter |= eTextFormat.HorizontalCenter;
                    break;

                case eHorizontalAlignment.Right:
                    verticalCenter |= eTextFormat.Right;
                    break;

                default:
                    break;
            }
            TextDrawing.DrawString(g, di.Text, di.Font, di.ForeColor, r, verticalCenter);
        }

        private unsafe Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle)
        {
            Rectangle* rectanglePtr1 = &editingControlBounds;
            rectanglePtr1.X++;
            Rectangle* rectanglePtr2 = &editingControlBounds;
            rectanglePtr2.Y++;
            editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 2);
            editingControlBounds.Height = Math.Max(0, editingControlBounds.Height - 2);
            Rectangle cellBounds = this.GetCellBounds(editingControlBounds);
            if ((cellStyle != null) && (cellBounds.Height < editingControlBounds.Height))
            {
                DataGridViewContentAlignment alignment = cellStyle.Alignment;
                if (alignment <= DataGridViewContentAlignment.MiddleRight)
                {
                    if ((alignment == DataGridViewContentAlignment.MiddleLeft) || ((alignment == DataGridViewContentAlignment.MiddleCenter) || (alignment == DataGridViewContentAlignment.MiddleRight)))
                    {
                        Rectangle* rectanglePtr3 = &editingControlBounds;
                        rectanglePtr3.Y += (editingControlBounds.Height - cellBounds.Height) / 2;
                    }
                }
                else if ((alignment == DataGridViewContentAlignment.BottomLeft) || ((alignment == DataGridViewContentAlignment.BottomCenter) || (alignment == DataGridViewContentAlignment.BottomRight)))
                {
                    Rectangle* rectanglePtr4 = &editingControlBounds;
                    rectanglePtr4.Y += editingControlBounds.Height - cellBounds.Height;
                }
            }
            editingControlBounds.Width = Math.Max(1, editingControlBounds.Width);
            editingControlBounds.Height = Math.Max(1, cellBounds.Height);
            return editingControlBounds;
        }

        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewDateTimeInputColumn owningColumn = (DataGridViewDateTimeInputColumn) base.OwningColumn;
            Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
            cellBounds.Offset(rectangle.X, rectangle.Y);
            Rectangle* rectanglePtr1 = &cellBounds;
            rectanglePtr1.Width -= rectangle.Right;
            Rectangle* rectanglePtr2 = &cellBounds;
            rectanglePtr2.Height -= rectangle.Bottom;
            if (this.Selected)
            {
                Rectangle* rectanglePtr3 = &cellBounds;
                rectanglePtr3.Width += owningColumn.DividerWidth;
            }
            return cellBounds;
        }

        private unsafe Rectangle GetCellBounds(Rectangle cellBounds)
        {
            DataGridViewDateTimeInputColumn owningColumn = (DataGridViewDateTimeInputColumn) base.OwningColumn;
            Size size = owningColumn.DateTimeInput.Size;
            cellBounds.Location = new Point(1, 1);
            cellBounds.Width = Math.Min(size.Width, cellBounds.Width);
            Rectangle* rectanglePtr1 = &cellBounds;
            rectanglePtr1.Width -= owningColumn.DividerWidth;
            cellBounds.Height = size.Height;
            return cellBounds;
        }

        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
        {
            DataGridViewDateTimeInputColumn owningColumn = base.OwningColumn as DataGridViewDateTimeInputColumn;
            if (owningColumn == null)
            {
                return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
            }
            DateTimeInput dateTimeInput = owningColumn.DateTimeInput;
            dateTimeInput.Value = this.GetValue(value);
            return dateTimeInput.Text;
        }

        private eHorizontalAlignment GetHorizontalAlignment(DataGridViewContentAlignment alignment)
        {
            DataGridViewContentAlignment alignment2 = alignment;
            if (alignment2 > DataGridViewContentAlignment.MiddleCenter)
            {
                if (alignment2 != DataGridViewContentAlignment.MiddleRight)
                {
                    if (alignment2 == DataGridViewContentAlignment.BottomCenter)
                    {
                        goto TR_0001;
                    }
                    else if (alignment2 != DataGridViewContentAlignment.BottomRight)
                    {
                        goto TR_0000;
                    }
                }
                goto TR_0003;
            }
            else
            {
                switch (alignment2)
                {
                    case DataGridViewContentAlignment.TopCenter:
                        break;

                    case (DataGridViewContentAlignment.TopCenter | DataGridViewContentAlignment.TopLeft):
                        goto TR_0000;

                    case DataGridViewContentAlignment.TopRight:
                        goto TR_0003;

                    default:
                        if (alignment2 == DataGridViewContentAlignment.MiddleCenter)
                        {
                            break;
                        }
                        goto TR_0000;
                }
                goto TR_0001;
            }
        TR_0000:
            return eHorizontalAlignment.Left;
        TR_0001:
            return eHorizontalAlignment.Center;
        TR_0003:
            return eHorizontalAlignment.Right;
        }

        private int GetImageWidth(InputButtonSettings ibs) => 
            !ibs.Visible ? 0 : ((ibs.Image != null) ? ibs.Image.Width : 0x10);

        protected override unsafe Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
        {
            if (base.DataGridView == null)
            {
                return new Size(-1, -1);
            }
            Size size = base.GetPreferredSize(graphics, cellStyle, rowIndex, constraintSize);
            DataGridViewDateTimeInputColumn owningColumn = base.OwningColumn as DataGridViewDateTimeInputColumn;
            if (owningColumn != null)
            {
                DateTimeInput dateTimeInput = owningColumn.DateTimeInput;
                Size* sizePtr1 = &size;
                sizePtr1.Width += 6;
                size.Height = dateTimeInput.Height;
                if (constraintSize.Width == 0)
                {
                    Size* sizePtr2 = &size;
                    sizePtr2.Width += this.GetImageWidth(dateTimeInput.ButtonClear);
                    Size* sizePtr3 = &size;
                    sizePtr3.Width += this.GetImageWidth(dateTimeInput.ButtonCustom);
                    Size* sizePtr4 = &size;
                    sizePtr4.Width += this.GetImageWidth(dateTimeInput.ButtonCustom2);
                    Size* sizePtr5 = &size;
                    sizePtr5.Width += this.GetImageWidth(dateTimeInput.ButtonDropDown);
                    Size* sizePtr6 = &size;
                    sizePtr6.Width += this.GetImageWidth(dateTimeInput.ButtonFreeText);
                    if (dateTimeInput.ShowUpDown)
                    {
                        Size* sizePtr7 = &size;
                        sizePtr7.Width += 0x10;
                    }
                    if (dateTimeInput.ShowCheckBox)
                    {
                        Size* sizePtr8 = &size;
                        sizePtr8.Width += 0x10;
                    }
                }
            }
            return size;
        }

        private DateTime GetValue(object value)
        {
            if ((value == Convert.DBNull) || ((value is string) && string.IsNullOrEmpty((string) value)))
            {
                return DateTime.MinValue;
            }
            if (!(value is DateTime) && ((value is string) && (DateTimeInput.CurrentCulture != null)))
            {
                DateTime result = new DateTime();
                if (DateTime.TryParse(value.ToString(), DateTimeInput.GetActiveCulture().DateTimeFormat, DateTimeStyles.None, out result))
                {
                    return result;
                }
            }
            return Convert.ToDateTime(value);
        }

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            this.DetachEditingControl();
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            DataGridViewDateTimeInputEditingControl editingControl = (DataGridViewDateTimeInputEditingControl) base.DataGridView.EditingControl;
            DataGridViewDateTimeInputColumn owningColumn = base.OwningColumn as DataGridViewDateTimeInputColumn;
            if (owningColumn != null)
            {
                DateTimeInput dateTimeInput = owningColumn.DateTimeInput;
                editingControl.AllowEmptyState = dateTimeInput.AllowEmptyState;
                editingControl.AutoAdvance = dateTimeInput.AutoAdvance;
                editingControl.AutoOverwrite = dateTimeInput.AutoOverwrite;
                editingControl.AutoSelectDate = dateTimeInput.AutoSelectDate;
                editingControl.CustomFormat = dateTimeInput.CustomFormat;
                editingControl.DefaultInputValues = dateTimeInput.DefaultInputValues;
                editingControl.Enabled = dateTimeInput.Enabled;
                editingControl.Format = dateTimeInput.Format;
                editingControl.InputHorizontalAlignment = this.GetHorizontalAlignment(dataGridViewCellStyle.Alignment);
                editingControl.IsInputReadOnly = dateTimeInput.IsInputReadOnly;
                editingControl.LockUpdateChecked = dateTimeInput.LockUpdateChecked;
                editingControl.MinDate = dateTimeInput.MinDate;
                editingControl.MaxDate = dateTimeInput.MaxDate;
                editingControl.SelectNextInputCharacters = dateTimeInput.SelectNextInputCharacters;
                editingControl.ShowCheckBox = dateTimeInput.ShowCheckBox;
                editingControl.ShowUpDown = dateTimeInput.ShowUpDown;
                editingControl.BackgroundStyle.ApplyStyle(dateTimeInput.BackgroundStyle);
                editingControl.BackgroundStyle.Class = dateTimeInput.BackgroundStyle.Class;
                dateTimeInput.ButtonClear.CopyToItem(editingControl.ButtonClear);
                dateTimeInput.ButtonDropDown.CopyToItem(editingControl.ButtonDropDown);
                dateTimeInput.ButtonFreeText.CopyToItem(editingControl.ButtonFreeText);
                dateTimeInput.ButtonCustom.CopyToItem(editingControl.ButtonCustom);
                dateTimeInput.ButtonCustom2.CopyToItem(editingControl.ButtonCustom2);
                dateTimeInput.MonthCalendar.InternalCopyToItem(editingControl.MonthCalendar);
                editingControl.ButtonClearClick += new CancelEventHandler(this.ButtonClearClick);
                editingControl.ButtonCustomClick += new EventHandler(this.ButtonCustomClick);
                editingControl.ButtonCustom2Click += new EventHandler(this.ButtonCustom2Click);
                editingControl.ButtonDropDownClick += new CancelEventHandler(this.ButtonDropDownClick);
                editingControl.ButtonFreeTextClick += new CancelEventHandler(this.ButtonFreeTextClick);
                editingControl.ConvertFreeTextEntry += new FreeTextEntryConversionEventHandler(this.ConvertFreeTextEntry);
                editingControl.ValueObject = base.Value;
                editingControl.EditCancelled = false;
            }
        }

        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            if (base.DataGridView != null)
            {
                if (this.PartsSet(paintParts, DataGridViewPaintParts.Border))
                {
                    this.PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
                }
                if (this.PartsSet(paintParts, DataGridViewPaintParts.Background))
                {
                    Rectangle backBounds = this.GetBackBounds(cellBounds, advancedBorderStyle);
                    if ((backBounds.Height > 0) && (backBounds.Width > 0))
                    {
                        Bitmap cellBitmap = ((DataGridViewDateTimeInputColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintCellBackground(graphics2, cellStyle, backBounds);
                                this.PaintCellContent(graphics2, cellBounds, rowIndex, formattedValue, cellStyle, paintParts);
                                graphics.DrawImageUnscaledAndClipped(cellBitmap, backBounds);
                            }
                            if (base.DataGridView.ShowCellErrors && ((paintParts & DataGridViewPaintParts.ErrorIcon) == DataGridViewPaintParts.ErrorIcon))
                            {
                                base.PaintErrorIcon(graphics, clipBounds, cellBounds, errorText);
                            }
                        }
                    }
                }
            }
        }

        private void PaintCellBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack)
        {
            Rectangle r = rBack;
            r.Location = new Point(0, 0);
            DataGridViewX dataGridView = base.DataGridView as DataGridViewX;
            if ((dataGridView != null) && (dataGridView.Enabled && this.Selected))
            {
                Office2007ButtonItemPainter.PaintBackground(g, dataGridView.ButtonStateColorTable, r, RoundRectangleShapeDescriptor.RectangleShape, false, false);
            }
            else
            {
                using (Brush brush = new SolidBrush(this.Selected ? cellStyle.SelectionBackColor : cellStyle.BackColor))
                {
                    g.FillRectangle(brush, r);
                }
            }
        }

        private unsafe void PaintCellContent(Graphics g, Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts)
        {
            DataGridViewDateTimeInputColumn owningColumn = (DataGridViewDateTimeInputColumn) base.OwningColumn;
            DateTimeInput dateTimeInput = owningColumn.DateTimeInput;
            Point currentCellAddress = base.DataGridView.CurrentCellAddress;
            if ((((currentCellAddress.X != base.ColumnIndex) || (currentCellAddress.Y != rowIndex)) || ReferenceEquals(base.DataGridView.EditingControl, null)) && ((rowIndex < base.DataGridView.RowCount) && this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground)))
            {
                cellBounds.X = 0;
                cellBounds.Y = 0;
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 1;
                Rectangle* rectanglePtr2 = &cellBounds;
                rectanglePtr2.Height--;
                dateTimeInput.Font = cellStyle.Font;
                dateTimeInput.ForeColor = cellStyle.ForeColor;
                dateTimeInput.BackColor = this.Selected ? Color.Transparent : cellStyle.BackColor;
                dateTimeInput.BackgroundStyle.TextColor = cellStyle.ForeColor;
                dateTimeInput.BackgroundStyle.BackColor = this.Selected ? Color.Transparent : cellStyle.BackColor;
                dateTimeInput.InputHorizontalAlignment = this.GetHorizontalAlignment(cellStyle.Alignment);
                dateTimeInput.Value = this.GetValue(value);
                owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(cellBounds, cellStyle);
                if (!owningColumn.DisplayControlForCurrentCellOnly)
                {
                    this.DrawControl(dateTimeInput, adjustedEditingControlBounds, g);
                }
                else
                {
                    this.DrawText(dateTimeInput, adjustedEditingControlBounds, g);
                }
            }
        }

        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts) => 
            (paintParts & parts) == parts;

        public override void PositionEditingControl(bool setLocation, bool setSize, Rectangle cellBounds, Rectangle cellClip, DataGridViewCellStyle cellStyle, bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded, bool isFirstDisplayedColumn, bool isFirstDisplayedRow)
        {
            Rectangle editingControlBounds = this.PositionEditingPanel(cellBounds, cellClip, cellStyle, singleVerticalBorderAdded, singleHorizontalBorderAdded, isFirstDisplayedColumn, isFirstDisplayedRow);
            editingControlBounds = this.GetAdjustedEditingControlBounds(editingControlBounds, cellStyle);
            base.DataGridView.EditingControl.Location = new Point(editingControlBounds.X, editingControlBounds.Y);
            base.DataGridView.EditingControl.Size = new Size(editingControlBounds.Width, editingControlBounds.Height);
        }

        public override System.Type EditType =>
            typeof(DataGridViewDateTimeInputEditingControl);

        public override System.Type FormattedValueType =>
            typeof(string);

        public override System.Type ValueType =>
            typeof(DateTime);
    }
}

