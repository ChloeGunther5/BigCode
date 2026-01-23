namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class DataGridViewLabelXCell : DataGridViewButtonCell
    {
        private DataGridViewCellStyle _CellStyle;

        private Point CellAlignPoint(DataGridViewCellMouseEventArgs e)
        {
            Rectangle editingControlBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            editingControlBounds.Location = new Point(0, 0);
            Rectangle rectangle2 = this.GetAdjustedEditingControlBounds(editingControlBounds, this._CellStyle, e.RowIndex);
            return new Point(e.X - rectangle2.X, e.Y - rectangle2.Y);
        }

        private unsafe Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle, int rowIndex)
        {
            Rectangle* rectanglePtr1 = &editingControlBounds;
            rectanglePtr1.X++;
            Rectangle* rectanglePtr2 = &editingControlBounds;
            rectanglePtr2.Y++;
            editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 2);
            editingControlBounds.Height = Math.Max(0, editingControlBounds.Height - 2);
            Rectangle contentBounds = base.GetContentBounds(rowIndex);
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
            editingControlBounds.Width = Math.Max(1, contentBounds.Width);
            editingControlBounds.Height = Math.Max(1, contentBounds.Height);
            return editingControlBounds;
        }

        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewLabelXColumn owningColumn = (DataGridViewLabelXColumn) base.OwningColumn;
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

        private FreeDimension GetDFromConstraint(Size constraintSize) => 
            (constraintSize.Width != 0) ? FreeDimension.Height : ((constraintSize.Height != 0) ? FreeDimension.Width : FreeDimension.Both);

        protected override unsafe Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
        {
            Size empty = Size.Empty;
            if (base.DataGridView == null)
            {
                return new Size(-1, -1);
            }
            DataGridViewLabelXColumn owningColumn = base.OwningColumn as DataGridViewLabelXColumn;
            if (owningColumn != null)
            {
                LabelX labelX = owningColumn.LabelX;
                if (!owningColumn.LabelX.IsHandleCreated)
                {
                    if (owningColumn.LabelX.Parent == null)
                    {
                        Form form = owningColumn.DataGridView.FindForm();
                        if (form != null)
                        {
                            owningColumn.LabelX.Parent = form;
                        }
                    }
                    owningColumn.LabelX.Visible = true;
                    owningColumn.LabelX.Visible = false;
                }
                FreeDimension dFromConstraint = this.GetDFromConstraint(constraintSize);
                if (dFromConstraint != FreeDimension.Width)
                {
                    Size* sizePtr1 = &constraintSize;
                    sizePtr1.Width -= 2;
                }
                labelX.Font = cellStyle.Font;
                labelX.WordWrap = this.GetWordWrap(owningColumn, cellStyle);
                labelX.TextAlignment = this.GetTextAlignment(cellStyle.Alignment);
                labelX.MaximumSize = Size.Empty;
                labelX.Image = owningColumn.Image;
                string str = labelX.Text = " ";
                if (rowIndex < base.DataGridView.RowCount)
                {
                    str = this.GetValue(base.DataGridView.Rows[rowIndex].Cells[base.ColumnIndex].Value);
                }
                if (string.IsNullOrEmpty(str))
                {
                    str = " ";
                }
                labelX.Text = str;
                empty = labelX.GetPreferredSize(constraintSize);
                Rectangle rectangle = this.BorderWidths(new DataGridViewAdvancedBorderStyle());
                int num = (rectangle.Left + rectangle.Width) + cellStyle.Padding.Horizontal;
                int num2 = (rectangle.Top + rectangle.Height) + cellStyle.Padding.Vertical;
                switch (dFromConstraint)
                {
                    case FreeDimension.Height:
                        empty.Width = 0;
                        break;

                    case FreeDimension.Width:
                        empty.Height = 0;
                        break;

                    default:
                        break;
                }
                if (dFromConstraint != FreeDimension.Height)
                {
                    Size* sizePtr2 = &empty;
                    sizePtr2.Width += num + 4;
                }
                if (dFromConstraint != FreeDimension.Width)
                {
                    Size* sizePtr3 = &empty;
                    sizePtr3.Height += num2 + 2;
                }
            }
            return empty;
        }

        private StringAlignment GetTextAlignment(DataGridViewContentAlignment alignment)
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
            return StringAlignment.Near;
        TR_0001:
            return StringAlignment.Center;
        TR_0003:
            return StringAlignment.Far;
        }

        private string GetValue(object value) => 
            (value != Convert.DBNull) ? Convert.ToString(value) : "";

        private bool GetWordWrap(DataGridViewLabelXColumn oc, DataGridViewCellStyle cellStyle)
        {
            if (oc.WordWrap)
            {
                return true;
            }
            switch (cellStyle.WrapMode)
            {
                case DataGridViewTriState.True:
                    return true;

                case DataGridViewTriState.False:
                    return false;
            }
            return (base.DataGridView.DefaultCellStyle.WrapMode == DataGridViewTriState.True);
        }

        protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseDown(e);
            DataGridViewLabelXColumn owningColumn = base.OwningColumn as DataGridViewLabelXColumn;
            if (owningColumn != null)
            {
                Point point = this.CellAlignPoint(e);
                owningColumn.LabelX.LabelItem.InternalMouseDown(new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta));
                this.RefreshCell(e.ColumnIndex, e.RowIndex);
            }
        }

        protected override void OnMouseEnter(int rowIndex)
        {
            base.OnMouseEnter(rowIndex);
            ((DataGridViewLabelXColumn) base.OwningColumn).LabelX.LabelItem.InternalMouseEnter();
        }

        protected override void OnMouseLeave(int rowIndex)
        {
            base.OnMouseLeave(rowIndex);
            ((DataGridViewLabelXColumn) base.OwningColumn).LabelX.LabelItem.InternalMouseLeave();
        }

        protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseMove(e);
            DataGridViewLabelXColumn owningColumn = base.OwningColumn as DataGridViewLabelXColumn;
            if ((owningColumn != null) && (((ulong) e.RowIndex) < base.DataGridView.Rows.Count))
            {
                Point point = this.CellAlignPoint(e);
                owningColumn.LabelX.LabelItem.InternalMouseMove(new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta));
            }
        }

        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseUp(e);
            DataGridViewLabelXColumn owningColumn = base.OwningColumn as DataGridViewLabelXColumn;
            if (owningColumn != null)
            {
                Point point = this.CellAlignPoint(e);
                owningColumn.LabelX.LabelItem.InternalMouseUp(new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta));
                this.RefreshCell(e.ColumnIndex, e.RowIndex);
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
                        Bitmap cellBitmap = ((DataGridViewLabelXColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintLabelBackground(graphics2, cellStyle, backBounds);
                                this.PaintLabelContent(cellBounds, rowIndex, formattedValue, cellStyle, paintParts, graphics2);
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

        private void PaintLabelBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack)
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

        private unsafe void PaintLabelContent(Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Graphics g)
        {
            DataGridViewLabelXColumn owningColumn = (DataGridViewLabelXColumn) base.OwningColumn;
            LabelX labelX = owningColumn.LabelX;
            this._CellStyle = cellStyle;
            string str = this.GetValue(value);
            owningColumn.InCallBack = true;
            bool wordWrap = labelX.WordWrap;
            StringAlignment textAlignment = labelX.TextAlignment;
            GraphicsState gstate = g.Save();
            try
            {
                cellBounds.X = 0;
                cellBounds.Y = 0;
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 1;
                Rectangle* rectanglePtr2 = &cellBounds;
                rectanglePtr2.Height--;
                labelX.Font = cellStyle.Font;
                labelX.ForeColor = cellStyle.ForeColor;
                labelX.BackColor = this.Selected ? Color.Transparent : cellStyle.BackColor;
                labelX.WordWrap = this.GetWordWrap(owningColumn, cellStyle);
                labelX.TextAlignment = this.GetTextAlignment(cellStyle.Alignment);
                Rectangle rectangle = cellBounds;
                if (rowIndex >= base.DataGridView.RowCount)
                {
                    labelX.Text = " ";
                }
                else
                {
                    labelX.Text = str;
                    if (this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground))
                    {
                        owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                    }
                    rectangle = this.GetAdjustedEditingControlBounds(cellBounds, cellStyle, rowIndex);
                }
                labelX.CallBasePaintBackground = false;
                g.TranslateTransform((float) rectangle.X, (float) rectangle.Y);
                labelX.Bounds = rectangle;
                labelX.RecalcLayout();
                labelX.InternalPaint(new PaintEventArgs(g, Rectangle.Empty));
            }
            finally
            {
                labelX.WordWrap = wordWrap;
                labelX.TextAlignment = textAlignment;
                owningColumn.InCallBack = false;
                g.Restore(gstate);
            }
        }

        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts) => 
            (paintParts & parts) == parts;

        internal void RefreshCell(int columnIndex, int rowIndex)
        {
            base.DataGridView.InvalidateCell(columnIndex, rowIndex);
        }

        public override System.Type EditType =>
            null;

        public override System.Type FormattedValueType =>
            typeof(string);

        private enum FreeDimension
        {
            Both,
            Height,
            Width
        }
    }
}

