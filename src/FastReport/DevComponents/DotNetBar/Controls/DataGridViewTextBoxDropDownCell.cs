namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class DataGridViewTextBoxDropDownCell : DataGridViewTextBoxCell
    {
        private void ButtonClearClick(object sender, CancelEventArgs e)
        {
            ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).DoButtonClearClick(sender, e);
        }

        private void ButtonCustom2Click(object sender, EventArgs e)
        {
            ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).DoButtonCustom2Click(sender, e);
        }

        private void ButtonCustomClick(object sender, EventArgs e)
        {
            ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).DoButtonCustomClick(sender, e);
        }

        private void ButtonDropDownClick(object sender, CancelEventArgs e)
        {
            ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).DoButtonDropDownClick(sender, e);
        }

        public override void DetachEditingControl()
        {
            if ((base.DataGridView != null) && (base.DataGridView.EditingControl != null))
            {
                DataGridViewTextBoxDropDownEditingControl editingControl = base.DataGridView.EditingControl as DataGridViewTextBoxDropDownEditingControl;
                if (editingControl != null)
                {
                    editingControl.ButtonClearClick -= new CancelEventHandler(this.ButtonClearClick);
                    editingControl.ButtonCustomClick -= new EventHandler(this.ButtonCustomClick);
                    editingControl.ButtonCustom2Click -= new EventHandler(this.ButtonCustom2Click);
                    editingControl.ButtonDropDownClick -= new CancelEventHandler(this.ButtonDropDownClick);
                    editingControl.KeyDown -= new KeyEventHandler(this.KeyDown);
                }
            }
            base.DetachEditingControl();
        }

        private unsafe void DrawControl(TextBoxDropDown di, DataGridViewCellStyle cellStyle, Rectangle r, Bitmap bm, Graphics g)
        {
            if (di.ButtonGroup.Items.Count > 0)
            {
                using (Bitmap bitmap = new Bitmap(bm))
                {
                    di.Bounds = r;
                    di.DrawToBitmap(bitmap, r);
                    foreach (VisualItem item in di.ButtonGroup.Items)
                    {
                        if (item.Visible)
                        {
                            Rectangle renderBounds = item.RenderBounds;
                            Rectangle* rectanglePtr1 = &renderBounds;
                            rectanglePtr1.X += r.X;
                            Rectangle* rectanglePtr2 = &renderBounds;
                            rectanglePtr2.Y += r.Y;
                            g.DrawImage(bitmap, renderBounds, renderBounds, GraphicsUnit.Pixel);
                            if (renderBounds.Left < r.Right)
                            {
                                Rectangle* rectanglePtr3 = &r;
                                rectanglePtr3.Width -= (r.Right - renderBounds.Left) - 1;
                            }
                        }
                    }
                }
            }
            this.DrawText(di, cellStyle, r, g);
        }

        private void DrawText(TextBoxDropDown di, DataGridViewCellStyle cellStyle, Rectangle r, Graphics g)
        {
            r.Inflate(-2, 0);
            eTextFormat noPrefix = eTextFormat.NoPrefix;
            switch (di.TextAlign)
            {
                case HorizontalAlignment.Right:
                    noPrefix |= eTextFormat.Right;
                    break;

                case HorizontalAlignment.Center:
                    noPrefix |= eTextFormat.HorizontalCenter;
                    break;

                default:
                    break;
            }
            if (cellStyle.WrapMode == DataGridViewTriState.True)
            {
                noPrefix |= eTextFormat.WordBreak;
            }
            DataGridViewContentAlignment alignment = cellStyle.Alignment;
            if (alignment > DataGridViewContentAlignment.BottomLeft)
            {
                if ((alignment != DataGridViewContentAlignment.BottomCenter) && (alignment != DataGridViewContentAlignment.BottomRight))
                {
                    goto TR_0001;
                }
            }
            else
            {
                switch (alignment)
                {
                    case DataGridViewContentAlignment.TopLeft:
                    case DataGridViewContentAlignment.TopCenter:
                    case DataGridViewContentAlignment.TopRight:
                        goto TR_0000;

                    case (DataGridViewContentAlignment.TopCenter | DataGridViewContentAlignment.TopLeft):
                        break;

                    default:
                        if (alignment != DataGridViewContentAlignment.BottomLeft)
                        {
                            break;
                        }
                        goto TR_0002;
                }
                goto TR_0001;
            }
            goto TR_0002;
        TR_0000:
            TextDrawing.DrawString(g, di.Text, di.Font, di.ForeColor, r, noPrefix);
            return;
        TR_0001:
            noPrefix |= eTextFormat.VerticalCenter;
            goto TR_0000;
        TR_0002:
            noPrefix |= eTextFormat.Bottom;
            goto TR_0000;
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
            if (cellStyle.WrapMode != DataGridViewTriState.True)
            {
                if (cellBounds.Height < editingControlBounds.Height)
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
                editingControlBounds.Height = Math.Max(1, cellBounds.Height);
            }
            editingControlBounds.Width = Math.Max(1, editingControlBounds.Width);
            return editingControlBounds;
        }

        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewTextBoxDropDownColumn owningColumn = (DataGridViewTextBoxDropDownColumn) base.OwningColumn;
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
            DataGridViewTextBoxDropDownColumn owningColumn = (DataGridViewTextBoxDropDownColumn) base.OwningColumn;
            Size preferredSize = owningColumn.TextBoxDropDown.PreferredSize;
            cellBounds.Location = new Point(1, 1);
            Rectangle* rectanglePtr1 = &cellBounds;
            rectanglePtr1.Width -= owningColumn.DividerWidth;
            cellBounds.Height = preferredSize.Height - 1;
            return cellBounds;
        }

        private HorizontalAlignment GetTextAlignment(DataGridViewContentAlignment alignment)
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
            return HorizontalAlignment.Left;
        TR_0001:
            return HorizontalAlignment.Center;
        TR_0003:
            return HorizontalAlignment.Right;
        }

        private string GetValue(object value) => 
            (value != Convert.DBNull) ? Convert.ToString(value) : "";

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            this.DetachEditingControl();
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            DataGridViewTextBoxDropDownEditingControl editingControl = (DataGridViewTextBoxDropDownEditingControl) base.DataGridView.EditingControl;
            TextBoxDropDown textBoxDropDown = ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).TextBoxDropDown;
            editingControl.AutoCompleteCustomSource = textBoxDropDown.AutoCompleteCustomSource;
            editingControl.AutoCompleteMode = textBoxDropDown.AutoCompleteMode;
            editingControl.AutoCompleteSource = textBoxDropDown.AutoCompleteSource;
            editingControl.BackColor = textBoxDropDown.BackColor;
            editingControl.CharacterCasing = textBoxDropDown.CharacterCasing;
            editingControl.DropDownControl = textBoxDropDown.DropDownControl;
            editingControl.Enabled = textBoxDropDown.Enabled;
            editingControl.FocusHighlightColor = textBoxDropDown.FocusHighlightColor;
            editingControl.FocusHighlightEnabled = textBoxDropDown.FocusHighlightEnabled;
            editingControl.ForeColor = textBoxDropDown.ForeColor;
            editingControl.HideSelection = textBoxDropDown.HideSelection;
            editingControl.ImeMode = textBoxDropDown.ImeMode;
            editingControl.MaxLength = textBoxDropDown.MaxLength;
            editingControl.PasswordChar = textBoxDropDown.PasswordChar;
            editingControl.RightToLeft = textBoxDropDown.RightToLeft;
            editingControl.TextAlign = this.GetTextAlignment(dataGridViewCellStyle.Alignment);
            editingControl.UseSystemPasswordChar = textBoxDropDown.UseSystemPasswordChar;
            editingControl.WatermarkBehavior = textBoxDropDown.WatermarkBehavior;
            editingControl.WatermarkColor = textBoxDropDown.WatermarkColor;
            editingControl.WatermarkEnabled = textBoxDropDown.WatermarkEnabled;
            editingControl.WatermarkFont = textBoxDropDown.WatermarkFont;
            editingControl.WatermarkText = textBoxDropDown.WatermarkText;
            editingControl.TextBox.Multiline = dataGridViewCellStyle.WrapMode == DataGridViewTriState.True;
            editingControl.BackgroundStyle.ApplyStyle(textBoxDropDown.BackgroundStyle);
            editingControl.BackgroundStyle.Class = textBoxDropDown.BackgroundStyle.Class;
            textBoxDropDown.ButtonClear.CopyToItem(editingControl.ButtonClear);
            textBoxDropDown.ButtonCustom.CopyToItem(editingControl.ButtonCustom);
            textBoxDropDown.ButtonCustom2.CopyToItem(editingControl.ButtonCustom2);
            textBoxDropDown.ButtonDropDown.CopyToItem(editingControl.ButtonDropDown);
            editingControl.ButtonClearClick += new CancelEventHandler(this.ButtonClearClick);
            editingControl.ButtonCustomClick += new EventHandler(this.ButtonCustomClick);
            editingControl.ButtonCustom2Click += new EventHandler(this.ButtonCustom2Click);
            editingControl.ButtonDropDownClick += new CancelEventHandler(this.ButtonDropDownClick);
            editingControl.KeyDown += new KeyEventHandler(this.KeyDown);
            editingControl.Text = ((initialFormattedValue == null) || (initialFormattedValue == Convert.DBNull)) ? "" : Convert.ToString(initialFormattedValue);
        }

        private void KeyDown(object sender, KeyEventArgs e)
        {
            if ((base.DataGridView != null) && (base.DataGridView.EditingControl != null))
            {
                DataGridViewTextBoxDropDownEditingControl editingControl = base.DataGridView.EditingControl as DataGridViewTextBoxDropDownEditingControl;
                if (editingControl != null)
                {
                    PostMessage(editingControl.TextBox.Handle, 0x100, (int) e.KeyCode, 1);
                }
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
                        Bitmap cellBitmap = ((DataGridViewTextBoxDropDownColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintCellBackground(graphics2, cellStyle, backBounds);
                                this.PaintCellContent(graphics2, cellBounds, rowIndex, formattedValue, cellStyle, paintParts, cellBitmap);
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

        private unsafe void PaintCellContent(Graphics g, Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Bitmap bm)
        {
            DataGridViewTextBoxDropDownColumn owningColumn = (DataGridViewTextBoxDropDownColumn) base.OwningColumn;
            TextBoxDropDown textBoxDropDown = owningColumn.TextBoxDropDown;
            Point currentCellAddress = base.DataGridView.CurrentCellAddress;
            if ((((currentCellAddress.X != base.ColumnIndex) || (currentCellAddress.Y != rowIndex)) || ReferenceEquals(base.DataGridView.EditingControl, null)) && ((rowIndex < base.DataGridView.RowCount) && this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground)))
            {
                cellBounds.X = 0;
                cellBounds.Y = 0;
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 1;
                Rectangle* rectanglePtr2 = &cellBounds;
                rectanglePtr2.Height--;
                textBoxDropDown.Font = cellStyle.Font;
                textBoxDropDown.ForeColor = cellStyle.ForeColor;
                textBoxDropDown.BackColor = cellStyle.BackColor;
                textBoxDropDown.TextAlign = this.GetTextAlignment(cellStyle.Alignment);
                textBoxDropDown.Text = this.GetValue(value);
                owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(cellBounds, cellStyle);
                if (!owningColumn.DisplayControlForCurrentCellOnly)
                {
                    this.DrawControl(textBoxDropDown, cellStyle, adjustedEditingControlBounds, bm, g);
                }
                else
                {
                    this.DrawText(textBoxDropDown, cellStyle, adjustedEditingControlBounds, g);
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

        [DllImport("user32.dll", CharSet=CharSet.Auto)]
        private static extern IntPtr PostMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        public override System.Type EditType =>
            typeof(DataGridViewTextBoxDropDownEditingControl);
    }
}

