namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Windows.Forms;

    public class DataGridViewComboBoxExCell : DataGridViewTextBoxCell
    {
        private BindingContext _BindingContext = new BindingContext();

        private void Click(object sender, EventArgs e)
        {
            ((DataGridViewComboBoxExColumn) base.OwningColumn).DoComboBoxEx_Click(sender, e);
        }

        public override void DetachEditingControl()
        {
            if ((base.DataGridView != null) && (base.DataGridView.EditingControl != null))
            {
                DataGridViewComboBoxExEditingControl editingControl = base.DataGridView.EditingControl as DataGridViewComboBoxExEditingControl;
                if (editingControl != null)
                {
                    editingControl.Click -= new EventHandler(this.Click);
                    editingControl.DrawItem -= new DrawItemEventHandler(this.DrawItem);
                    editingControl.DropDownChange -= new ComboBoxEx.OnDropDownChangeEventHandler(this.DropDownChange);
                    editingControl.MeasureItem -= new MeasureItemEventHandler(this.MeasureItem);
                }
            }
            base.DetachEditingControl();
        }

        private unsafe void DrawControl(ComboBoxEx di, Rectangle r, Bitmap bm, Graphics g, DataGridViewComboBoxExColumn oc, string s)
        {
            Rectangle thumbRect = di.GetThumbRect(new Rectangle(0, 0, r.Width, r.Height));
            if (!thumbRect.IsEmpty)
            {
                if (this.MustRenderVisibleControl(di.DropDownStyle))
                {
                    di.Location = oc.DataGridView.Location;
                    if (di.Parent == null)
                    {
                        Form form = oc.DataGridView.FindForm();
                        if (form != null)
                        {
                            di.Parent = form;
                        }
                    }
                    di.SendToBack();
                    di.Visible = true;
                }
                using (Bitmap bitmap = new Bitmap(bm))
                {
                    di.Bounds = r;
                    di.DrawToBitmap(bitmap, r);
                    Rectangle* rectanglePtr1 = &thumbRect;
                    rectanglePtr1.X += r.X;
                    Rectangle* rectanglePtr2 = &thumbRect;
                    rectanglePtr2.Y += r.Y;
                    g.DrawImage(bitmap, thumbRect, thumbRect, GraphicsUnit.Pixel);
                    if (thumbRect.Left < r.Right)
                    {
                        Rectangle* rectanglePtr3 = &r;
                        rectanglePtr3.Width -= (r.Right - thumbRect.Left) - 3;
                    }
                }
                di.Visible = false;
            }
            this.DrawText(di, r, g, s);
        }

        private void DrawItem(object sender, DrawItemEventArgs e)
        {
            ((DataGridViewComboBoxExColumn) base.OwningColumn).DoComboBoxEx_DrawItem(sender, e);
        }

        private void DrawText(ComboBoxEx di, Rectangle r, Graphics g, string s)
        {
            r.Inflate(-2, 0);
            TextDrawing.DrawString(g, s, di.Font, di.ForeColor, r, eTextFormat.EndEllipsis | eTextFormat.NoPrefix | eTextFormat.VerticalCenter);
        }

        private void DropDownChange(object sender, bool expanded)
        {
            ((DataGridViewComboBoxExColumn) base.OwningColumn).DoComboBoxEx_DropDownChange(sender, new DropDownChangeEventArgs(base.RowIndex, base.ColumnIndex, expanded));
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
            editingControlBounds.Width = Math.Max(1, editingControlBounds.Width);
            editingControlBounds.Height = Math.Max(1, cellBounds.Height);
            return editingControlBounds;
        }

        private unsafe Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle)
        {
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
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
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
            Size size = owningColumn.ComboBoxEx.Size;
            cellBounds.Location = new Point(1, 1);
            Rectangle* rectanglePtr1 = &cellBounds;
            rectanglePtr1.Width -= owningColumn.DividerWidth;
            cellBounds.Height = Math.Min(size.Height, cellBounds.Height);
            return cellBounds;
        }

        private CurrencyManager GetCurrencyManager(DataGridViewComboBoxExColumn oc, ComboBoxEx di)
        {
            if ((oc.CurrencyManager == null) && ((base.DataGridView != null) && ((base.DataGridView.BindingContext != null) && ((di.DataSource != null) && (di.DataSource != Convert.DBNull)))))
            {
                oc.CurrencyManager = (CurrencyManager) base.DataGridView.BindingContext[di.DataSource];
            }
            return oc.CurrencyManager;
        }

        private object GetDataSourceDisplayValue(DataGridViewComboBoxExColumn oc, ComboBoxEx di, object key)
        {
            if ((key != null) && (!string.IsNullOrEmpty(di.ValueMember) && !string.IsNullOrEmpty(di.DisplayMember)))
            {
                CurrencyManager currencyManager = this.GetCurrencyManager(oc, di);
                if (currencyManager != null)
                {
                    string str = key.ToString();
                    for (int i = 0; i < currencyManager.List.Count; i++)
                    {
                        if (currencyManager.List[i] is DataRowView)
                        {
                            DataRowView view = (DataRowView) currencyManager.List[i];
                            if (str.Equals(view[di.ValueMember].ToString()))
                            {
                                return view[di.DisplayMember];
                            }
                        }
                        else if (currencyManager.List[i] is string)
                        {
                            if (str.Equals(currencyManager.List[i]))
                            {
                                return key;
                            }
                        }
                        else
                        {
                            object obj2 = currencyManager.List[i];
                            object obj3 = obj2.GetType().GetProperty(di.ValueMember).GetValue(obj2, null);
                            if (key.Equals(obj3))
                            {
                                return obj2.GetType().GetProperty(di.DisplayMember).GetValue(obj2, null);
                            }
                        }
                    }
                }
            }
            return ((key == Convert.DBNull) ? "" : key);
        }

        private object GetDataSourceValue(DataGridViewComboBoxExColumn oc, ComboBoxEx di, object key)
        {
            if ((key != null) && (!string.IsNullOrEmpty(di.ValueMember) && !string.IsNullOrEmpty(di.DisplayMember)))
            {
                CurrencyManager currencyManager = this.GetCurrencyManager(oc, di);
                if (currencyManager != null)
                {
                    string str = key.ToString();
                    for (int i = 0; i < currencyManager.List.Count; i++)
                    {
                        if (currencyManager.List[i] is DataRowView)
                        {
                            DataRowView view = (DataRowView) currencyManager.List[i];
                            if (str.Equals(view[di.DisplayMember].ToString()))
                            {
                                return view[di.ValueMember];
                            }
                        }
                        else if (currencyManager.List[i] is string)
                        {
                            if (str.Equals(currencyManager.List[i]))
                            {
                                return key;
                            }
                        }
                        else
                        {
                            object obj2 = currencyManager.List[i];
                            object obj3 = obj2.GetType().GetProperty(di.DisplayMember).GetValue(obj2, null);
                            if ((obj3 is string) && str.Equals(obj3))
                            {
                                return obj2.GetType().GetProperty(di.ValueMember).GetValue(obj2, null);
                            }
                        }
                    }
                }
            }
            return key;
        }

        private object GetDataSourceValueEx(DataGridViewComboBoxExColumn oc, ComboBoxEx di, object key)
        {
            if ((key != null) && (!string.IsNullOrEmpty(di.ValueMember) && !string.IsNullOrEmpty(di.DisplayMember)))
            {
                CurrencyManager currencyManager = this.GetCurrencyManager(oc, di);
                if (currencyManager != null)
                {
                    string str = key.ToString();
                    for (int i = 0; i < currencyManager.List.Count; i++)
                    {
                        if (currencyManager.List[i] is DataRowView)
                        {
                            DataRowView view = (DataRowView) currencyManager.List[i];
                            if (str.Equals(view[di.ValueMember].ToString()))
                            {
                                return view;
                            }
                        }
                        else if (currencyManager.List[i] is string)
                        {
                            if (str.Equals(currencyManager.List[i]))
                            {
                                return key;
                            }
                        }
                        else
                        {
                            object obj2 = currencyManager.List[i];
                            object obj3 = obj2.GetType().GetProperty(di.ValueMember).GetValue(obj2, null);
                            if (key.Equals(obj3))
                            {
                                return obj2;
                            }
                        }
                    }
                }
            }
            return ((key == Convert.DBNull) ? null : key);
        }

        protected override unsafe Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
        {
            if (base.DataGridView == null)
            {
                return new Size(-1, -1);
            }
            Size size = base.GetPreferredSize(graphics, cellStyle, rowIndex, constraintSize);
            DataGridViewComboBoxExColumn owningColumn = base.OwningColumn as DataGridViewComboBoxExColumn;
            if (owningColumn != null)
            {
                ComboBoxEx comboBoxEx = owningColumn.ComboBoxEx;
                size.Height = comboBoxEx.Height;
                if (constraintSize.Width == 0)
                {
                    Size* sizePtr1 = &size;
                    sizePtr1.Width += comboBoxEx.GetThumbRect(base.DataGridView.GetCellDisplayRectangle(base.ColumnIndex, rowIndex, true)).Width;
                }
            }
            return size;
        }

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            this.DetachEditingControl();
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            DataGridViewComboBoxExEditingControl editingControl = (DataGridViewComboBoxExEditingControl) base.DataGridView.EditingControl;
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
            ComboBoxEx comboBoxEx = owningColumn.ComboBoxEx;
            editingControl.DropDownStyle = comboBoxEx.DropDownStyle;
            editingControl.AutoCompleteCustomSource = comboBoxEx.AutoCompleteCustomSource;
            editingControl.AutoCompleteMode = comboBoxEx.AutoCompleteMode;
            editingControl.AutoCompleteSource = comboBoxEx.AutoCompleteSource;
            editingControl.DrawMode = comboBoxEx.DrawMode;
            editingControl.DropDownHeight = comboBoxEx.DropDownHeight;
            editingControl.Enabled = comboBoxEx.Enabled;
            editingControl.FlatStyle = comboBoxEx.FlatStyle;
            editingControl.FocusCuesEnabled = comboBoxEx.FocusCuesEnabled;
            editingControl.FormatString = comboBoxEx.FormatString;
            editingControl.FormattingEnabled = comboBoxEx.FormattingEnabled;
            editingControl.Images = comboBoxEx.Images;
            editingControl.ImeMode = comboBoxEx.ImeMode;
            editingControl.IntegralHeight = comboBoxEx.IntegralHeight;
            editingControl.IsStandalone = comboBoxEx.IsStandalone;
            editingControl.ItemHeight = comboBoxEx.ItemHeight;
            editingControl.MaxDropDownItems = comboBoxEx.MaxDropDownItems;
            editingControl.MaxLength = comboBoxEx.MaxLength;
            editingControl.RenderBorder = comboBoxEx.RenderBorder;
            editingControl.RightToLeft = comboBoxEx.RightToLeft;
            editingControl.Style = comboBoxEx.Style;
            editingControl.WatermarkBehavior = comboBoxEx.WatermarkBehavior;
            editingControl.WatermarkColor = comboBoxEx.WatermarkColor;
            editingControl.WatermarkEnabled = comboBoxEx.WatermarkEnabled;
            editingControl.WatermarkFont = comboBoxEx.WatermarkFont;
            editingControl.WatermarkText = comboBoxEx.WatermarkText;
            editingControl.DataSource = comboBoxEx.DataSource;
            if (!(editingControl.DataSource is List<string>))
            {
                editingControl.ValueMember = comboBoxEx.ValueMember;
            }
            editingControl.DisplayMember = comboBoxEx.DisplayMember;
            if (editingControl.DataSource == null)
            {
                object[] destination = new object[comboBoxEx.Items.Count];
                comboBoxEx.Items.CopyTo(destination, 0);
                editingControl.Items.Clear();
                editingControl.Items.AddRange(destination);
                editingControl.Text = Convert.ToString(initialFormattedValue);
            }
            else
            {
                object obj3 = this.GetDataSourceValueEx(owningColumn, comboBoxEx, this.GetValue(rowIndex));
                if (obj3 != null)
                {
                    editingControl.SelectedItem = obj3;
                }
                else
                {
                    editingControl.SelectedIndex = -1;
                    editingControl.SelectedIndex = -1;
                }
            }
            editingControl.Click += new EventHandler(this.Click);
            editingControl.DrawItem += new DrawItemEventHandler(this.DrawItem);
            editingControl.DropDownChange += new ComboBoxEx.OnDropDownChangeEventHandler(this.DropDownChange);
            editingControl.MeasureItem += new MeasureItemEventHandler(this.MeasureItem);
        }

        private void MeasureItem(object sender, MeasureItemEventArgs e)
        {
            ((DataGridViewComboBoxExColumn) base.OwningColumn).DoComboBoxEx_MeasureItem(sender, e);
        }

        private bool MustRenderVisibleControl(ComboBoxStyle style)
        {
            if (style == ComboBoxStyle.DropDownList)
            {
                return true;
            }
            OperatingSystem oSVersion = Environment.OSVersion;
            return ((oSVersion.Platform == PlatformID.Win32Windows) || ((oSVersion.Platform == PlatformID.Win32NT) && (oSVersion.Version.Major < 6)));
        }

        protected override void OnMouseEnter(int rowIndex)
        {
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
            ComboBoxEx comboBoxEx = owningColumn.ComboBoxEx;
            if ((base.DataGridView != null) && (((ulong) base.RowIndex) < base.DataGridView.Rows.Count))
            {
                base.ToolTipText = (comboBoxEx.DataSource == null) ? Convert.ToString(base.Value) : Convert.ToString(this.GetDataSourceDisplayValue(owningColumn, comboBoxEx, base.Value));
            }
            base.OnMouseEnter(rowIndex);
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
                        Bitmap cellBitmap = ((DataGridViewComboBoxExColumn) base.OwningColumn).GetCellBitmap(cellBounds);
                        if (cellBitmap != null)
                        {
                            using (Graphics graphics2 = Graphics.FromImage(cellBitmap))
                            {
                                this.PaintCellBackground(graphics2, cellStyle, backBounds);
                                this.PaintCellContent(graphics2, cellBounds, rowIndex, value, cellStyle, paintParts, cellBitmap);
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
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
            ComboBoxEx comboBoxEx = owningColumn.ComboBoxEx;
            Point currentCellAddress = base.DataGridView.CurrentCellAddress;
            if ((((currentCellAddress.X != base.ColumnIndex) || (currentCellAddress.Y != rowIndex)) || ReferenceEquals(base.DataGridView.EditingControl, null)) && ((rowIndex < base.DataGridView.RowCount) && this.PartsSet(paintParts, DataGridViewPaintParts.ContentForeground)))
            {
                cellBounds.X = 0;
                cellBounds.Y = 0;
                Rectangle* rectanglePtr1 = &cellBounds;
                rectanglePtr1.Width -= owningColumn.DividerWidth + 1;
                Rectangle* rectanglePtr2 = &cellBounds;
                rectanglePtr2.Height--;
                if (comboBoxEx.DataSource == null)
                {
                    comboBoxEx.DisplayMember = "Text";
                    comboBoxEx.ValueMember = null;
                }
                else
                {
                    value = this.GetDataSourceDisplayValue(owningColumn, comboBoxEx, value);
                    comboBoxEx.BindingContext = this._BindingContext;
                }
                comboBoxEx.Font = cellStyle.Font;
                comboBoxEx.ForeColor = cellStyle.ForeColor;
                comboBoxEx.BackColor = cellStyle.BackColor;
                string s = ((value == Convert.DBNull) || string.IsNullOrEmpty(Convert.ToString(value))) ? null : Convert.ToString(value);
                owningColumn.OnBeforeCellPaint(rowIndex, base.ColumnIndex);
                Rectangle adjustedEditingControlBounds = this.GetAdjustedEditingControlBounds(cellBounds, cellStyle);
                if (!owningColumn.DisplayControlForCurrentCellOnly)
                {
                    this.DrawControl(comboBoxEx, adjustedEditingControlBounds, bm, g, owningColumn, s);
                }
                else
                {
                    this.DrawText(comboBoxEx, adjustedEditingControlBounds, g, s);
                }
            }
        }

        public override object ParseFormattedValue(object formattedValue, DataGridViewCellStyle cellStyle, TypeConverter formattedValueTypeConverter, TypeConverter valueTypeConverter)
        {
            DataGridViewComboBoxExColumn owningColumn = (DataGridViewComboBoxExColumn) base.OwningColumn;
            ComboBoxEx comboBoxEx = owningColumn.ComboBoxEx;
            return ((comboBoxEx.DataSource == null) ? base.ParseFormattedValue(formattedValue, cellStyle, formattedValueTypeConverter, valueTypeConverter) : this.GetDataSourceValue(owningColumn, comboBoxEx, formattedValue));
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
            typeof(DataGridViewComboBoxExEditingControl);
    }
}

