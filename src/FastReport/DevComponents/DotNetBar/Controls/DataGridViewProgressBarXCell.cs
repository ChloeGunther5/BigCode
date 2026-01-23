namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class DataGridViewProgressBarXCell : DataGridViewButtonCell
    {
        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewProgressBarXColumn owningColumn = (DataGridViewProgressBarXColumn) base.OwningColumn;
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

        private unsafe Rectangle GetContentBounds(Rectangle cellBounds, bool localize)
        {
            DataGridViewProgressBarXColumn owningColumn = (DataGridViewProgressBarXColumn) base.OwningColumn;
            Rectangle* rectanglePtr1 = &cellBounds;
            rectanglePtr1.Width -= owningColumn.DividerWidth + 3;
            Rectangle* rectanglePtr2 = &cellBounds;
            rectanglePtr2.Height -= 3;
            if (localize)
            {
                cellBounds.Location = new Point(0, 0);
            }
            Rectangle* rectanglePtr3 = &cellBounds;
            rectanglePtr3.X++;
            Rectangle* rectanglePtr4 = &cellBounds;
            rectanglePtr4.Y++;
            return cellBounds;
        }

        private int GetValue(object value, int minimum) => 
            ((value == Convert.DBNull) || ((value is string) && string.IsNullOrEmpty((string) value))) ? minimum : Convert.ToInt32(value);

        protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseDown(e);
            ProgressBarX progressBarX = ((DataGridViewProgressBarXColumn) base.OwningColumn).ProgressBarX;
            Rectangle cellBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            Rectangle contentBounds = this.GetContentBounds(cellBounds, false);
            Point location = e.Location;
            location.Offset(contentBounds.Location);
            if (contentBounds.Contains(location))
            {
                progressBarX.Bounds = contentBounds;
                progressBarX.ProgressBarItem.InternalMouseDown(new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
                base.DataGridView.Invalidate(contentBounds);
            }
        }

        protected override void OnMouseEnter(int rowIndex)
        {
            base.OnMouseEnter(rowIndex);
            ((DataGridViewProgressBarXColumn) base.OwningColumn).ProgressBarX.ProgressBarItem.InternalMouseEnter();
        }

        protected override void OnMouseLeave(int rowIndex)
        {
            base.OnMouseLeave(rowIndex);
            ((DataGridViewProgressBarXColumn) base.OwningColumn).ProgressBarX.ProgressBarItem.InternalMouseLeave();
        }

        protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseMove(e);
            ((DataGridViewProgressBarXColumn) base.OwningColumn).ProgressBarX.ProgressBarItem.InternalMouseMove(new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
        }

        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseUp(e);
            ProgressBarX progressBarX = ((DataGridViewProgressBarXColumn) base.OwningColumn).ProgressBarX;
            Rectangle cellBounds = base.DataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            Rectangle contentBounds = this.GetContentBounds(cellBounds, false);
            progressBarX.Bounds = contentBounds;
            progressBarX.ProgressBarItem.InternalMouseUp(new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
            base.DataGridView.Invalidate(contentBounds);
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
                        Bitmap cellBitmap = ((DataGridViewProgressBarXColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintButtonBackground(graphics2, cellStyle, backBounds);
                                this.PaintButtonContent(cellBounds, rowIndex, formattedValue, cellStyle, paintParts, cellBitmap);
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

        private void PaintButtonContent(Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Bitmap bm)
        {
            DataGridViewProgressBarXColumn owningColumn = (DataGridViewProgressBarXColumn) base.OwningColumn;
            ProgressBarX progressBarX = owningColumn.ProgressBarX;
            Rectangle contentBounds = this.GetContentBounds(cellBounds, true);
            if ((contentBounds.Width > 0) && (contentBounds.Height > 0))
            {
                string text = owningColumn.Text;
                owningColumn.InCallBack = true;
                try
                {
                    progressBarX.Font = cellStyle.Font;
                    progressBarX.ForeColor = cellStyle.ForeColor;
                    progressBarX.BackColor = cellStyle.BackColor;
                    progressBarX.Value = this.GetValue(value, progressBarX.Minimum);
                    if (rowIndex >= base.DataGridView.RowCount)
                    {
                        progressBarX.Text = "";
                    }
                    else
                    {
                        progressBarX.Text = text;
                        if (this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground))
                        {
                            owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                        }
                    }
                    progressBarX.Bounds = contentBounds;
                    progressBarX.RecalcLayout();
                    progressBarX.DrawToBitmap(bm, contentBounds);
                }
                finally
                {
                    owningColumn.InCallBack = false;
                }
            }
        }

        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts) => 
            (paintParts & parts) == parts;

        public override System.Type EditType =>
            null;

        public override System.Type FormattedValueType =>
            typeof(string);
    }
}

