namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class DataGridViewCheckBoxXCell : DataGridViewCell
    {
        private bool _MouseEntered;
        private string _Text;

        private unsafe Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle)
        {
            Rectangle* rectanglePtr1 = &editingControlBounds;
            rectanglePtr1.X++;
            Rectangle* rectanglePtr2 = &editingControlBounds;
            rectanglePtr2.Y++;
            editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 2);
            editingControlBounds.Height = Math.Max(0, editingControlBounds.Height - 2);
            Rectangle contentBounds = this.GetContentBounds(editingControlBounds);
            if (cellStyle != null)
            {
                DataGridViewContentAlignment alignment = cellStyle.Alignment;
                if (alignment > DataGridViewContentAlignment.MiddleCenter)
                {
                    if (alignment <= DataGridViewContentAlignment.BottomLeft)
                    {
                        if (alignment == DataGridViewContentAlignment.MiddleRight)
                        {
                            editingControlBounds.X = editingControlBounds.Right - contentBounds.Width;
                            Rectangle* rectanglePtr7 = &editingControlBounds;
                            rectanglePtr7.Y += (editingControlBounds.Height - contentBounds.Height) / 2;
                        }
                        else if (alignment == DataGridViewContentAlignment.BottomLeft)
                        {
                            Rectangle* rectanglePtr8 = &editingControlBounds;
                            rectanglePtr8.Y += editingControlBounds.Height - contentBounds.Height;
                        }
                    }
                    else if (alignment == DataGridViewContentAlignment.BottomCenter)
                    {
                        Rectangle* rectanglePtr9 = &editingControlBounds;
                        rectanglePtr9.X += (editingControlBounds.Width - contentBounds.Width) / 2;
                        Rectangle* rectanglePtr10 = &editingControlBounds;
                        rectanglePtr10.Y += editingControlBounds.Height - contentBounds.Height;
                    }
                    else if (alignment == DataGridViewContentAlignment.BottomRight)
                    {
                        editingControlBounds.X = editingControlBounds.Right - contentBounds.Width;
                        Rectangle* rectanglePtr11 = &editingControlBounds;
                        rectanglePtr11.Y += editingControlBounds.Height - contentBounds.Height;
                    }
                }
                else
                {
                    switch (alignment)
                    {
                        case DataGridViewContentAlignment.TopCenter:
                        {
                            Rectangle* rectanglePtr3 = &editingControlBounds;
                            rectanglePtr3.X += (editingControlBounds.Width - contentBounds.Width) / 2;
                            break;
                        }
                        case (DataGridViewContentAlignment.TopCenter | DataGridViewContentAlignment.TopLeft):
                            break;

                        case DataGridViewContentAlignment.TopRight:
                            editingControlBounds.X = editingControlBounds.Right - contentBounds.Width;
                            break;

                        default:
                            if (alignment == DataGridViewContentAlignment.MiddleLeft)
                            {
                                Rectangle* rectanglePtr4 = &editingControlBounds;
                                rectanglePtr4.Y += (editingControlBounds.Height - contentBounds.Height) / 2;
                            }
                            else if (alignment == DataGridViewContentAlignment.MiddleCenter)
                            {
                                Rectangle* rectanglePtr5 = &editingControlBounds;
                                rectanglePtr5.X += (editingControlBounds.Width - contentBounds.Width) / 2;
                                Rectangle* rectanglePtr6 = &editingControlBounds;
                                rectanglePtr6.Y += (editingControlBounds.Height - contentBounds.Height) / 2;
                            }
                            break;
                    }
                }
            }
            if (editingControlBounds.Y < 1)
            {
                editingControlBounds.Y = 1;
            }
            editingControlBounds.Width = Math.Max(1, editingControlBounds.Width);
            editingControlBounds.Height = Math.Max(1, contentBounds.Height);
            return editingControlBounds;
        }

        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewCheckBoxXColumn owningColumn = (DataGridViewCheckBoxXColumn) base.OwningColumn;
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

        private bool GetCheckValue(DataGridViewCheckBoxXColumn oc, object value)
        {
            if ((value == null) || (value == DBNull.Value))
            {
                return false;
            }
            System.Type type = value.GetType();
            if (type == typeof(bool))
            {
                return (bool) value;
            }
            if (!(type == typeof(string)))
            {
                return (Convert.ToInt32(value) == 1);
            }
            string str = (string) value;
            return ((!(oc.CheckValueChecked is string) || !str.Equals(oc.CheckValueChecked)) ? ((oc.CheckValueUnchecked is string) && (str.Equals(oc.CheckValueUnchecked) && false)) : true);
        }

        private unsafe Rectangle GetContentBounds(Rectangle cellBounds)
        {
            DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
            if (owningColumn != null)
            {
                if (owningColumn.CheckBoxX.Parent == null)
                {
                    Form form = owningColumn.DataGridView.FindForm();
                    if (form != null)
                    {
                        owningColumn.CheckBoxX.Parent = form;
                    }
                }
                owningColumn.CheckBoxX.CheckBoxItem.RecalcSize();
                cellBounds.Width = Math.Min(owningColumn.CheckBoxX.CheckBoxItem.WidthInternal, cellBounds.Width);
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 3;
                cellBounds.Height = owningColumn.CheckBoxX.CheckBoxItem.HeightInternal;
            }
            return cellBounds;
        }

        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context) => 
            base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);

        protected override unsafe Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
        {
            if (base.DataGridView == null)
            {
                return new Size(-1, -1);
            }
            Size empty = Size.Empty;
            if (constraintSize.Width == 0)
            {
                DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
                if (owningColumn != null)
                {
                    this.GetFormattedValue(this.GetValue(rowIndex), rowIndex, ref cellStyle, null, null, 0);
                    if (rowIndex < base.DataGridView.RowCount)
                    {
                        owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                    }
                    CheckBoxX checkBoxX = owningColumn.CheckBoxX;
                    SizeF ef = graphics.MeasureString(checkBoxX.Text, cellStyle.Font);
                    empty.Width = ((int) ef.Width) + 4;
                    empty.Height = checkBoxX.Height;
                    Size* sizePtr1 = &empty;
                    sizePtr1.Width += checkBoxX.CheckBoxItem.CheckSignSize.Width;
                }
            }
            return empty;
        }

        protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (this._MouseEntered)
            {
                DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
                if ((owningColumn != null) && (!owningColumn.ReadOnly && (base.DataGridView != null)))
                {
                    owningColumn.DownRowIndex = e.RowIndex;
                    Rectangle editingControlBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                    editingControlBounds.X = 0;
                    editingControlBounds.Y = 0;
                    Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(editingControlBounds, base.DataGridView.Columns[e.ColumnIndex].DefaultCellStyle);
                    Point pt = new Point(e.X - adjustedEditingControlBounds.X, e.Y - adjustedEditingControlBounds.Y);
                    if (owningColumn.CheckBoxX.CheckBoxItem.DisplayRectangle.Contains(pt))
                    {
                        owningColumn.CheckBoxX.CheckValue = this.GetValue(e.RowIndex);
                        owningColumn.CheckBoxX.CheckBoxItem.InternalMouseDown(new MouseEventArgs(e.Button, e.Clicks, pt.X, pt.Y, e.Delta));
                        this.RefreshCell(e.ColumnIndex, e.RowIndex);
                    }
                }
            }
        }

        protected override void OnMouseEnter(int rowIndex)
        {
            base.OnMouseEnter(rowIndex);
            DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
            if ((owningColumn != null) && (base.DataGridView != null))
            {
                this._MouseEntered = false;
                owningColumn.ActiveRowIndex = rowIndex;
                base.ToolTipText = this._Text;
                this.RefreshCell(base.ColumnIndex, rowIndex);
            }
        }

        protected override void OnMouseLeave(int rowIndex)
        {
            base.OnMouseLeave(rowIndex);
            DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
            if ((owningColumn != null) && (base.DataGridView != null))
            {
                owningColumn.ActiveRowIndex = -1;
                if (this._MouseEntered)
                {
                    this._MouseEntered = false;
                    owningColumn.CheckBoxX.CheckBoxItem.InternalMouseLeave();
                }
                this.RefreshCell(base.ColumnIndex, rowIndex);
            }
        }

        protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseMove(e);
            DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
            if (((owningColumn != null) && (base.DataGridView != null)) && (!this.ReadOnly && (!owningColumn.ReadOnly && !base.DataGridView.ReadOnly)))
            {
                Rectangle editingControlBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                editingControlBounds.X = 0;
                editingControlBounds.Y = 0;
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(editingControlBounds, base.DataGridView.Columns[e.ColumnIndex].DefaultCellStyle);
                Point pt = new Point(e.X - adjustedEditingControlBounds.X, e.Y - adjustedEditingControlBounds.Y);
                if (owningColumn.CheckBoxX.CheckBoxItem.DisplayRectangle.Contains(pt))
                {
                    if (!this._MouseEntered)
                    {
                        this._MouseEntered = true;
                        owningColumn.CheckBoxX.CheckBoxItem.InternalMouseEnter();
                    }
                }
                else if (this._MouseEntered)
                {
                    this._MouseEntered = false;
                    owningColumn.CheckBoxX.CheckBoxItem.InternalMouseLeave();
                }
                owningColumn.CheckBoxX.CheckBoxItem.InternalMouseMove(new MouseEventArgs(e.Button, e.Clicks, pt.X, pt.Y, e.Delta));
                this.RefreshCell(e.ColumnIndex, e.RowIndex);
            }
        }

        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseUp(e);
            DataGridViewCheckBoxXColumn owningColumn = base.OwningColumn as DataGridViewCheckBoxXColumn;
            if ((owningColumn != null) && (!owningColumn.ReadOnly && (base.DataGridView != null)))
            {
                Rectangle editingControlBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                editingControlBounds.X = 0;
                editingControlBounds.Y = 0;
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(editingControlBounds, base.DataGridView.Columns[e.ColumnIndex].DefaultCellStyle);
                Point point = new Point(e.X - adjustedEditingControlBounds.X, e.Y - adjustedEditingControlBounds.Y);
                owningColumn.CheckBoxX.CheckBoxItem.InternalMouseUp(new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta));
                if (e.RowIndex == owningColumn.DownRowIndex)
                {
                    if (adjustedEditingControlBounds.Contains(e.Location))
                    {
                        base.Value = owningColumn.CheckBoxX.CheckValue;
                    }
                    this.RefreshCell(e.ColumnIndex, e.RowIndex);
                }
                owningColumn.DownRowIndex = -1;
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
                        Bitmap cellBitmap = ((DataGridViewCheckBoxXColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintButtonBackground(graphics2, cellStyle, backBounds);
                                this.PaintButtonContent(cellBounds, rowIndex, value, cellStyle, paintParts, graphics2);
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

        private void PaintButtonBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack)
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

        private unsafe void PaintButtonContent(Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Graphics g)
        {
            DataGridViewCheckBoxXColumn owningColumn = (DataGridViewCheckBoxXColumn) base.OwningColumn;
            CheckBoxX checkBoxX = owningColumn.CheckBoxX;
            string text = checkBoxX.Text;
            bool flag = checkBoxX.Checked;
            object checkValue = checkBoxX.CheckValue;
            CheckState checkState = checkBoxX.CheckState;
            bool isMouseOver = checkBoxX.CheckBoxItem.IsMouseOver;
            bool isMouseDown = checkBoxX.CheckBoxItem.IsMouseDown;
            GraphicsState gstate = g.Save();
            try
            {
                owningColumn.InCellCallBack = true;
                cellBounds.X = 0;
                cellBounds.Y = 0;
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 1;
                Rectangle* rectanglePtr2 = &cellBounds;
                rectanglePtr2.Height--;
                checkBoxX.CheckValue = owningColumn.ThreeState ? value : this.GetCheckValue(owningColumn, value);
                checkBoxX.Font = cellStyle.Font;
                checkBoxX.ForeColor = cellStyle.ForeColor;
                checkBoxX.BackColor = this.Selected ? Color.Transparent : cellStyle.BackColor;
                if (rowIndex != owningColumn.ActiveRowIndex)
                {
                    checkBoxX.CheckBoxItem.IsMouseOver = false;
                    checkBoxX.CheckBoxItem.IsMouseDown = false;
                }
                if (rowIndex >= base.DataGridView.RowCount)
                {
                    checkBoxX.Text = "";
                }
                else
                {
                    checkBoxX.Text = text;
                    if (this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground))
                    {
                        owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                    }
                }
                this._Text = checkBoxX.Text;
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(cellBounds, cellStyle);
                checkBoxX.CallBasePaintBackground = false;
                g.TranslateTransform((float) adjustedEditingControlBounds.X, (float) adjustedEditingControlBounds.Y);
                checkBoxX.Bounds = adjustedEditingControlBounds;
                checkBoxX.RecalcLayout();
                checkBoxX.InternalPaint(new PaintEventArgs(g, Rectangle.Empty));
            }
            finally
            {
                checkBoxX.Text = text;
                if (checkBoxX.ThreeState)
                {
                    checkBoxX.CheckValue = checkValue;
                }
                checkBoxX.Checked = flag;
                checkBoxX.CheckState = checkState;
                checkBoxX.CheckBoxItem.IsMouseOver = isMouseOver;
                checkBoxX.CheckBoxItem.IsMouseDown = isMouseDown;
                g.Restore(gstate);
                owningColumn.InCellCallBack = false;
            }
        }

        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts) => 
            (paintParts & parts) == parts;

        private void RefreshCell(int columnIndex, int rowIndex)
        {
            if (base.DataGridView != null)
            {
                base.DataGridView.InvalidateCell(columnIndex, rowIndex);
            }
        }

        public override System.Type EditType =>
            null;

        public override System.Type FormattedValueType =>
            typeof(string);
    }
}

