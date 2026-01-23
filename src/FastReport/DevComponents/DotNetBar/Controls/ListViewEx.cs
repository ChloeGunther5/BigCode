namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(true), ToolboxBitmap(typeof(ListViewEx), "Controls.ListViewEx.ico")]
    public class ListViewEx : ListView, INonClientControl
    {
        private NonClientPaintHandler m_NCPainter;
        private ElementStyle m_BorderStyle = new ElementStyle();
        private Font _ColumnHeaderFont;
        private HeaderHandler m_HeaderHandler;
        private Office2007ListViewColorTable m_ListViewColorTable;
        private Office2007CheckBoxColorTable m_CheckBoxColorTable;
        private Size m_CheckSignSize = new Size(13, 13);
        private Color _DisabledForeColor = Color.Empty;
        private bool _FocusCuesEnabled = true;
        private Point m_MouseDown = Point.Empty;
        private bool m_FirstMouseEnter = true;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;
        private ColorScheme m_ColorScheme;
        private Color _DisabledBackColor = Color.Empty;
        private bool _IsItemInitialized;
        private bool _IsSubItemInitialized;
        private FieldInfo _ItemStateField;
        private FieldInfo _SubItemStateField;

        public ListViewEx()
        {
            this.m_BorderStyle.Class = ElementStyleClassKeys.ListViewBorderKey;
            this.m_BorderStyle.StyleChanged += new EventHandler(this.BorderStyle_StyleChanged);
            this.m_NCPainter = new NonClientPaintHandler(this, eScrollBarSkin.Optimized);
            this.OwnerDraw = true;
            this.DoubleBuffered = true;
            this.BorderStyle = System.Windows.Forms.BorderStyle.None;
            StyleManager.Register(this);
        }

        private void BorderStyle_StyleChanged(object sender, EventArgs e)
        {
            if (BarFunctions.IsHandleValid(this))
            {
                NativeFunctions.RECT lprcUpdate = new NativeFunctions.RECT(0, 0, base.Width, base.Height);
                NativeFunctions.RedrawWindow(base.Handle, ref lprcUpdate, IntPtr.Zero, 0x401);
            }
        }

        protected override void Dispose(bool disposing)
        {
            StyleManager.Unregister(this);
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.Dispose();
            }
            if (this.m_BorderStyle != null)
            {
                this.m_BorderStyle.StyleChanged -= new EventHandler(this.BorderStyle_StyleChanged);
            }
            base.Dispose(disposing);
        }

        private unsafe void DrawColumnHeaderInternal(DrawListViewColumnHeaderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle bounds = e.Bounds;
            Office2007ListViewColorTable colorTable = this.GetColorTable();
            Color start = colorTable.ColumnBackground.Start;
            Color end = colorTable.ColumnBackground.End;
            if (((e.State & ListViewItemStates.Selected) == ListViewItemStates.Selected) && !end.IsEmpty)
            {
                start = end;
                end = start;
            }
            DisplayHelp.FillRectangle(g, bounds, start, end, colorTable.ColumnBackground.GradientAngle);
            using (Pen pen = new Pen(colorTable.Border))
            {
                g.DrawLine(pen, bounds.X, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }
            using (Pen pen2 = new Pen(colorTable.ColumnSeparator))
            {
                g.DrawLine(pen2, (int) (bounds.Right - 1), (int) (bounds.Y + 3), (int) (bounds.Right - 1), (int) (bounds.Bottom - 4));
            }
            TextFormatFlags flags = TextFormatFlags.WordEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            switch (e.Header.TextAlign)
            {
                case HorizontalAlignment.Right:
                    flags |= TextFormatFlags.Right;
                    break;

                case HorizontalAlignment.Center:
                    flags |= TextFormatFlags.HorizontalCenter;
                    break;

                default:
                    break;
            }
            if ((e.Header.ImageList != null) && ((e.Header.ImageIndex >= 0) || ((e.Header.ImageKey != null) && (e.Header.ImageKey.Length > 0))))
            {
                Image image = null;
                image = (e.Header.ImageIndex < 0) ? e.Header.ImageList.Images[e.Header.ImageKey] : e.Header.ImageList.Images[e.Header.ImageIndex];
                if (image != null)
                {
                    Rectangle rect = new Rectangle(bounds.X + 2, bounds.Y + ((bounds.Height - image.Height) / 2), image.Width, image.Height);
                    if (this.RightToLeft == RightToLeft.Yes)
                    {
                        rect.X = (bounds.Right - rect.Width) - 2;
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.Width -= rect.Width + 2;
                    }
                    else
                    {
                        Rectangle* rectanglePtr2 = &bounds;
                        rectanglePtr2.Width -= rect.Width;
                        Rectangle* rectanglePtr3 = &bounds;
                        rectanglePtr3.X += rect.Width;
                    }
                    g.DrawImage(image, rect);
                }
            }
            Color foreColor = e.ForeColor;
            if (!colorTable.ColumnForeColor.IsEmpty)
            {
                foreColor = colorTable.ColumnForeColor;
            }
            this.DrawHeaderText(g, e.Font, foreColor, flags, e.Header.Text, bounds);
        }

        private void DrawFocusRectangle(Graphics g, Rectangle r, ListViewItem item)
        {
            if (this._FocusCuesEnabled)
            {
                ControlPaint.DrawFocusRectangle(g, r, item.ForeColor, item.BackColor);
            }
        }

        private void DrawHeaderText(Graphics g, Font font, Color c, TextFormatFlags flags, string text, Rectangle r)
        {
            int width = TextRenderer.MeasureText(" ", font).Width;
            r.Inflate(-(width / 2), 0);
            TextRenderer.DrawText(g, text, font, r, c, flags);
        }

        private unsafe void DrawItemBackground(Graphics g, Rectangle r, ListViewItem item, ListViewItemStates state)
        {
            if (base.Enabled)
            {
                if ((state == 0) && (item.Selected && ((base.View == View.Details) && (base.FullRowSelect && this.Focused))))
                {
                    Rectangle* rectanglePtr1 = &r;
                    rectanglePtr1.X++;
                }
                if (!item.BackColor.IsEmpty)
                {
                    using (SolidBrush brush = new SolidBrush(item.BackColor))
                    {
                        g.FillRectangle(brush, r);
                    }
                }
                bool flag = this.IsInState(state, ListViewItemStates.Selected) || ((state == 0) && item.Selected);
                if (!flag)
                {
                    if (this.IsInState(state, ListViewItemStates.Hot) && base.HotTracking)
                    {
                        Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
                        Office2007ButtonItemPainter.PaintBackground(g, renderer.ColorTable.ButtonItemColors[0].MouseOver, r, RoundRectangleShapeDescriptor.RectangleShape);
                    }
                }
                else
                {
                    Office2007ListViewColorTable colorTable = this.GetColorTable();
                    Rectangle* rectanglePtr2 = &r;
                    rectanglePtr2.Height--;
                    Rectangle* rectanglePtr3 = &r;
                    rectanglePtr3.Width--;
                    using (Pen pen = new Pen(colorTable.SelectionBorder))
                    {
                        g.DrawRectangle(pen, r);
                    }
                    Rectangle* rectanglePtr4 = &r;
                    rectanglePtr4.Height++;
                    Rectangle* rectanglePtr5 = &r;
                    rectanglePtr5.Width++;
                    Rectangle rectangle = new Rectangle(r.X, r.Y + 1, r.Width, r.Height - 2);
                    DisplayHelp.FillRectangle(g, rectangle, colorTable.SelectionBackground);
                }
                if (!this.IsInState(state, ListViewItemStates.Focused) || ((this.IsInState(state, ListViewItemStates.Hot) || (base.View == View.LargeIcon)) && !flag))
                {
                    if (flag && ((base.View == View.Details) && (base.FullRowSelect && this.Focused)))
                    {
                        Rectangle rectangle3 = r;
                        Rectangle* rectanglePtr8 = &rectangle3;
                        rectanglePtr8.Y++;
                        Rectangle* rectanglePtr9 = &rectangle3;
                        rectanglePtr9.Height -= 2;
                        Region clip = g.Clip;
                        Rectangle rect = rectangle3;
                        Rectangle* rectanglePtr10 = &rect;
                        rectanglePtr10.Width--;
                        g.SetClip(rect);
                        this.DrawFocusRectangle(g, rectangle3, item);
                        g.Clip = clip;
                    }
                }
                else
                {
                    Rectangle bounds = item.Bounds;
                    if (((base.View == View.Details) && !base.FullRowSelect) || (base.View == View.List))
                    {
                        bounds = item.GetBounds(ItemBoundsPortion.Label);
                    }
                    else if ((base.View == View.Details) && base.FullRowSelect)
                    {
                        bounds = r;
                    }
                    else if (base.View == View.SmallIcon)
                    {
                        bounds = r;
                    }
                    if (flag)
                    {
                        Rectangle* rectanglePtr6 = &bounds;
                        rectanglePtr6.Y++;
                        Rectangle* rectanglePtr7 = &bounds;
                        rectanglePtr7.Height -= 2;
                    }
                    this.DrawFocusRectangle(g, bounds, item);
                }
            }
        }

        private unsafe void DrawListViewItem(Graphics g, ListViewItem item, ColumnHeader header, Font font, Color color, ListViewItemStates state)
        {
            bool flag = this.HasImage(item);
            if (flag && ((header == null) || (header.Width > 4)))
            {
                int num;
                Rectangle rectangle = item.GetBounds(ItemBoundsPortion.Icon);
                if (item.ImageIndex < 0)
                {
                    num = item.ImageList.Images.IndexOfKey(item.ImageKey);
                }
                if ((base.View != View.Details) && ((base.View != View.List) && (base.StateImageList != null)))
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.X += base.StateImageList.ImageSize.Width + 3;
                }
                else if ((base.View == View.SmallIcon) && (base.CheckBoxes && (base.Groups.Count == 0)))
                {
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.X += base.SmallImageList.ImageSize.Width;
                }
                else if ((base.View == View.LargeIcon) && ((item.ImageList.ImageSize.Width < rectangle.Width) || (item.ImageList.ImageSize.Height < rectangle.Height)))
                {
                    if (item.ImageList.ImageSize.Width < rectangle.Width)
                    {
                        Rectangle* rectanglePtr3 = &rectangle;
                        rectanglePtr3.X += (rectangle.Width - item.ImageList.ImageSize.Width) / 2;
                    }
                    if (item.ImageList.ImageSize.Height < rectangle.Height)
                    {
                        Rectangle* rectanglePtr4 = &rectangle;
                        rectanglePtr4.Y += (rectangle.Height - item.ImageList.ImageSize.Height) / 2;
                    }
                }
                Region clip = null;
                if ((header != null) && (header.Width < rectangle.Width))
                {
                    Rectangle rect = rectangle;
                    rect.Width = header.Width;
                    clip = g.Clip;
                    g.SetClip(rect);
                }
                if (rectangle.Width > 2)
                {
                    g.DrawImage(item.ImageList.Images[num], rectangle.Location);
                }
                if (clip != null)
                {
                    g.Clip = clip;
                }
            }
            Rectangle bounds = item.GetBounds(ItemBoundsPortion.Label);
            if (bounds.Width > 2)
            {
                eTextFormat format = eTextFormat.NoPrefix | eTextFormat.SingleLine;
                format = ((base.View != View.Tile) || (item.SubItems.Count <= 1)) ? (format | eTextFormat.VerticalCenter) : format;
                if (base.View == View.LargeIcon)
                {
                    format = eTextFormat.EndEllipsis | eTextFormat.NoClipping | eTextFormat.WordBreak | eTextFormat.HorizontalCenter;
                }
                else if ((base.View != View.Details) || (header == null))
                {
                    if ((base.View == View.List) || (base.View == View.SmallIcon))
                    {
                        Rectangle* rectanglePtr6 = &bounds;
                        rectanglePtr6.X += 2;
                    }
                }
                else
                {
                    format |= eTextFormat.EndEllipsis;
                    if (header.TextAlign == HorizontalAlignment.Center)
                    {
                        format |= eTextFormat.HorizontalCenter;
                    }
                    else if (header.TextAlign == HorizontalAlignment.Right)
                    {
                        format |= eTextFormat.Right;
                    }
                    Rectangle* rectanglePtr5 = &bounds;
                    rectanglePtr5.X += 2;
                }
                if (!BarFunctions.IsVista)
                {
                    bounds.Inflate(0, 1);
                }
                TextDrawing.DrawString(g, item.Text, font, color, bounds, format);
                if ((base.View == View.Tile) && (item.SubItems.Count > 1))
                {
                    Size size = TextDrawing.MeasureString(g, item.Text, font);
                    Rectangle* rectanglePtr7 = &bounds;
                    rectanglePtr7.Y += size.Height;
                    Rectangle* rectanglePtr8 = &bounds;
                    rectanglePtr8.Height -= size.Height;
                    Color foreColor = item.SubItems[1].ForeColor;
                    color = (foreColor.IsEmpty || !(foreColor != color)) ? SystemColors.ControlDarkDark : foreColor;
                    TextDrawing.DrawString(g, item.SubItems[1].Text, font, color, bounds, format);
                }
            }
            if ((((base.View == View.Details) || (base.StateImageList != null)) && (base.StateImageList != null)) && ((item.StateImageIndex >= 0) && (item.StateImageIndex < base.StateImageList.Images.Count)))
            {
                Rectangle rectangle4 = item.GetBounds(ItemBoundsPortion.Icon);
                if ((base.View == View.Details) || (base.View == View.List))
                {
                    Rectangle* rectanglePtr9 = &rectangle4;
                    rectanglePtr9.X -= 0x13;
                }
                else if ((base.View == View.LargeIcon) && (rectangle4.Width > base.StateImageList.ImageSize.Width))
                {
                    Rectangle* rectanglePtr10 = &rectangle4;
                    rectanglePtr10.X += (rectangle4.Width - base.StateImageList.ImageSize.Width) / 2;
                    Rectangle* rectanglePtr11 = &rectangle4;
                    rectanglePtr11.Y++;
                }
                else if ((base.View == View.Tile) && (rectangle4.Height > base.StateImageList.ImageSize.Height))
                {
                    Rectangle* rectanglePtr12 = &rectangle4;
                    rectanglePtr12.Y += (rectangle4.Height - base.StateImageList.ImageSize.Height) / 2;
                    Rectangle* rectanglePtr13 = &rectangle4;
                    rectanglePtr13.X++;
                }
                base.StateImageList.Draw(g, rectangle4.Location, item.StateImageIndex);
            }
            if ((base.CheckBoxes && ((base.View == View.Details) || ((base.View == View.List) || ((base.View == View.SmallIcon) || (base.View == View.LargeIcon))))) && (base.StateImageList == null))
            {
                Rectangle rectangle5 = item.GetBounds(ItemBoundsPortion.Icon);
                if (base.View == View.LargeIcon)
                {
                    Rectangle* rectanglePtr14 = &rectangle5;
                    rectanglePtr14.X += 9;
                }
                else if (base.View == View.List)
                {
                    Rectangle* rectanglePtr15 = &rectangle5;
                    rectanglePtr15.X -= 0x12;
                }
                else if ((base.View == View.SmallIcon) && (flag && (base.Groups.Count > 0)))
                {
                    Rectangle* rectanglePtr16 = &rectangle5;
                    rectanglePtr16.X -= 20;
                }
                else if (base.View == View.SmallIcon)
                {
                    Rectangle* rectanglePtr17 = &rectangle5;
                    rectanglePtr17.X -= 3;
                }
                else
                {
                    Rectangle* rectanglePtr18 = &rectangle5;
                    rectanglePtr18.X -= 0x15;
                }
                Office2007CheckBoxItemPainter painter = PainterFactory.CreateCheckBoxItemPainter(null);
                Office2007CheckBoxColorTable checkBoxColorTable = this.GetCheckBoxColorTable();
                Office2007CheckBoxStateColorTable ct = checkBoxColorTable.Default;
                if (((state & ListViewItemStates.Grayed) != 0) || !base.Enabled)
                {
                    ct = checkBoxColorTable.Disabled;
                }
                painter.PaintCheckBox(g, new Rectangle(rectangle5.X + 4, rectangle5.Y + ((rectangle5.Height - this.m_CheckSignSize.Height) / 2), this.m_CheckSignSize.Width, this.m_CheckSignSize.Height), ct, item.Checked ? CheckState.Checked : CheckState.Unchecked);
            }
        }

        void INonClientControl.AdjustBorderRectangle(ref Rectangle r)
        {
        }

        void INonClientControl.AdjustClientRectangle(ref Rectangle r)
        {
        }

        void INonClientControl.BaseWndProc(ref Message m)
        {
            base.WndProc(ref m);
        }

        ItemPaintArgs INonClientControl.GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(this as IOwner, this, g, this.GetColorScheme()) { 
                Renderer = this.GetRenderer(),
                DesignerSelection = false,
                GlassEnabled = !base.DesignMode && WinApi.IsGlassEnabled
            };

        void INonClientControl.PaintBackground(PaintEventArgs e)
        {
        }

        Point INonClientControl.PointToScreen(Point client) => 
            base.PointToScreen(client);

        void INonClientControl.RenderNonClient(Graphics g)
        {
        }

        private void FixStateForHideSelection(DrawListViewItemEventArgs e)
        {
            if (!base.HideSelection)
            {
                if (!this._IsItemInitialized)
                {
                    this._ItemStateField = e.GetType().GetField("state", BindingFlags.NonPublic | BindingFlags.Instance);
                    this._IsItemInitialized = true;
                }
                if (this._ItemStateField != null)
                {
                    this.UpdateStateBit(e, this._ItemStateField, e.Item.Selected, e.State);
                }
            }
        }

        private void FixStateForHideSelection(DrawListViewSubItemEventArgs e)
        {
            if (!base.HideSelection)
            {
                if (!this._IsSubItemInitialized)
                {
                    this._SubItemStateField = e.GetType().GetField("itemState", BindingFlags.NonPublic | BindingFlags.Instance);
                    this._IsSubItemInitialized = true;
                }
                if (this._SubItemStateField != null)
                {
                    this.UpdateStateBit(e, this._SubItemStateField, e.Item.Selected, e.ItemState);
                }
            }
        }

        private ElementStyle GetBorderStyle()
        {
            this.m_BorderStyle.SetColorScheme(this.GetColorScheme());
            bool dispose = false;
            return ElementStyleDisplay.GetElementStyle(this.m_BorderStyle, out dispose);
        }

        private Office2007CheckBoxColorTable GetCheckBoxColorTable()
        {
            if (this.m_CheckBoxColorTable == null)
            {
                Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
                if (renderer != null)
                {
                    this.m_CheckBoxColorTable = renderer.ColorTable.CheckBoxItem;
                }
            }
            return this.m_CheckBoxColorTable;
        }

        protected virtual ColorScheme GetColorScheme()
        {
            BaseRenderer renderer = this.GetRenderer();
            if (renderer is Office2007Renderer)
            {
                return ((Office2007Renderer) renderer).ColorTable.LegacyColors;
            }
            this.m_ColorScheme ??= new ColorScheme(eDotNetBarStyle.Office2007);
            return this.m_ColorScheme;
        }

        private Office2007ListViewColorTable GetColorTable()
        {
            if (this.m_ListViewColorTable == null)
            {
                Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
                if (renderer != null)
                {
                    this.m_ListViewColorTable = renderer.ColorTable.ListViewEx;
                }
            }
            return this.m_ListViewColorTable;
        }

        private IList GetOrderedColumnList()
        {
            IList columns = base.Columns;
            if (base.AllowColumnReorder)
            {
                ArrayList list2 = new ArrayList(base.Columns);
                foreach (ColumnHeader header in columns)
                {
                    if (header.DisplayIndex >= 0)
                    {
                        list2[header.DisplayIndex] = header;
                    }
                }
                columns = list2;
            }
            return columns;
        }

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if ((this.m_RenderMode == eRenderMode.Custom) && (this.m_Renderer != null))
            {
                return this.m_Renderer;
            }
            this.m_DefaultRenderer ??= new Office2007Renderer();
            return this.m_DefaultRenderer;
        }

        private bool HasImage(ListViewItem item) => 
            (item.ImageList != null) && ((item.ImageIndex >= 0) || (item.ImageKey.Length > 0));

        private bool IsInState(ListViewItemStates currentState, ListViewItemStates testState) => 
            (currentState & testState) == testState;

        protected virtual void OnColumnHeaderFontChanged(Font oldValue, Font newValue)
        {
            if (base.IsHandleCreated)
            {
                base.Invalidate(true);
            }
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            base.OnDrawColumnHeader(e);
        }

        protected override void OnDrawItem(DrawListViewItemEventArgs e)
        {
            if (((e.State == 0) && ((base.View != View.List) && ((base.View != View.Tile) && ((base.View != View.SmallIcon) && (base.View != View.LargeIcon))))) || (base.View == View.Details))
            {
                base.OnDrawItem(e);
            }
            else
            {
                this.FixStateForHideSelection(e);
                Graphics g = e.Graphics;
                Rectangle bounds = e.Bounds;
                if (base.View == View.List)
                {
                    bounds = e.Item.GetBounds(ItemBoundsPortion.Label);
                }
                else if (base.View == View.SmallIcon)
                {
                    bounds = e.Item.GetBounds(ItemBoundsPortion.Label);
                }
                this.DrawItemBackground(g, bounds, e.Item, e.State);
                Color foreColor = e.Item.ForeColor;
                if (this.IsInState(e.State, ListViewItemStates.Selected) && base.Enabled)
                {
                    Office2007ListViewColorTable colorTable = this.GetColorTable();
                    if (!colorTable.SelectionForeColor.IsEmpty)
                    {
                        foreColor = colorTable.SelectionForeColor;
                    }
                }
                this.DrawListViewItem(g, e.Item, null, e.Item.Font, foreColor, e.State);
                base.OnDrawItem(e);
            }
        }

        protected override unsafe void OnDrawSubItem(DrawListViewSubItemEventArgs e)
        {
            this.FixStateForHideSelection(e);
            Graphics g = e.Graphics;
            if ((base.FullRowSelect && (this.IsInState(e.ItemState, ListViewItemStates.Selected) && (e.Header != null))) && ((e.Header.DisplayIndex == 0) || ((e.Bounds.X <= 0) && ((e.Header.DisplayIndex > 0) && base.Scrollable))))
            {
                Rectangle bounds = e.Item.Bounds;
                if ((this.HasImage(e.Item) || (e.Header.DisplayIndex != e.Header.Index)) && (e.Header.DisplayIndex == 0))
                {
                    Rectangle rectangle2 = e.Item.GetBounds(ItemBoundsPortion.Icon);
                    int num = Math.Min(e.Header.Width, (rectangle2.Right - bounds.X) + 1);
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Width -= num;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.X += num;
                }
                this.DrawItemBackground(g, bounds, e.Item, e.ItemState);
            }
            if (e.ColumnIndex != 0)
            {
                if (base.FullRowSelect && (this.IsInState(e.ItemState, ListViewItemStates.Selected) && (e.Header.DisplayIndex != e.Header.Index)))
                {
                    this.DrawItemBackground(g, e.Bounds, e.Item, e.ItemState);
                }
                if (e.Header.Width > 0)
                {
                    this.PaintSubItem(g, e.SubItem, e.Bounds, e.ItemState, base.Columns[e.ColumnIndex], e.Item.BackColor, e.ColumnIndex);
                }
            }
            else
            {
                if (!base.FullRowSelect || !this.IsInState(e.ItemState, ListViewItemStates.Selected))
                {
                    this.DrawItemBackground(g, e.Item.GetBounds(ItemBoundsPortion.Label), e.Item, e.ItemState);
                }
                Color foreColor = e.Item.ForeColor;
                Office2007ListViewColorTable colorTable = this.GetColorTable();
                if (this.IsInState(e.ItemState, ListViewItemStates.Selected) && !colorTable.SelectionForeColor.IsEmpty)
                {
                    foreColor = colorTable.SelectionForeColor;
                }
                if (!base.Enabled)
                {
                    foreColor = this._DisabledForeColor.IsEmpty ? SystemColors.ControlDark : this._DisabledForeColor;
                }
                this.DrawListViewItem(g, e.Item, e.Header, e.Item.Font, foreColor, e.ItemState);
            }
            base.OnDrawSubItem(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.m_HeaderHandler = new HeaderHandler(this);
            base.OnHandleCreated(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (this.m_HeaderHandler != null)
            {
                this.m_HeaderHandler.ReleaseHandle();
                this.m_HeaderHandler = null;
            }
            base.OnHandleDestroyed(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            if (base.HideSelection && (!base.VirtualMode && (base.SelectedItems.Count > 0)))
            {
                foreach (ListViewItem item in base.SelectedItems)
                {
                    Rectangle bounds = item.Bounds;
                    if (base.View == View.Details)
                    {
                        bounds.X = 0;
                        bounds.Width = base.Width;
                    }
                    else if (base.View == View.LargeIcon)
                    {
                        bounds.Inflate(0x20, 0x20);
                    }
                    base.Invalidate(bounds);
                }
            }
            base.OnLostFocus(e);
        }

        protected override unsafe void OnMouseDown(MouseEventArgs e)
        {
            this.m_MouseDown = new Point(e.X, e.Y);
            if ((base.View == View.LargeIcon) && base.CheckBoxes)
            {
                ListViewHitTestInfo info = base.HitTest(this.m_MouseDown);
                if (info.Item == null)
                {
                    info = base.HitTest(new Point(e.X + 9, e.Y));
                }
                if (info.Item != null)
                {
                    Rectangle bounds = info.Item.GetBounds(ItemBoundsPortion.Icon);
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.X += 9;
                    bounds = new Rectangle(bounds.X + 4, bounds.Y + ((bounds.Height - this.m_CheckSignSize.Height) / 2), this.m_CheckSignSize.Width - 4, this.m_CheckSignSize.Height);
                    if (bounds.Contains(this.m_MouseDown))
                    {
                        info.Item.Checked = !info.Item.Checked;
                    }
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            if (this.m_FirstMouseEnter)
            {
                this.Refresh();
                this.m_FirstMouseEnter = false;
            }
            base.OnMouseEnter(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if ((base.View == View.Details) && (base.FullRowSelect && (!base.IsDisposed && !base.CheckBoxes)))
            {
                ListViewItem itemAt = base.GetItemAt(5, e.Y);
                ListViewItem objB = base.GetItemAt(5, this.m_MouseDown.Y);
                if ((itemAt != null) && (ReferenceEquals(itemAt, objB) && itemAt.Selected))
                {
                    itemAt.Focused = true;
                }
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if ((Environment.OSVersion.Version.Major < 6) && base.Visible)
            {
                WinApi.PostMessage(base.Handle, 0x120, IntPtr.Zero, IntPtr.Zero);
            }
            base.OnVisibleChanged(e);
        }

        private void PaintHeaderBackground(Graphics g, Rectangle r)
        {
            Office2007ListViewColorTable colorTable = this.GetColorTable();
            DisplayHelp.FillRectangle(g, r, colorTable.ColumnBackground);
            using (Pen pen = new Pen(colorTable.Border))
            {
                g.DrawLine(pen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
            }
        }

        private void PaintSubItem(Graphics g, ListViewItem.ListViewSubItem subitem, Rectangle r, ListViewItemStates state, ColumnHeader header, Color itemBackColor, int columnIndex)
        {
            if (!this.IsInState(state, ListViewItemStates.Selected) && base.Enabled)
            {
                Rectangle rect = r;
                if (!subitem.BackColor.IsEmpty)
                {
                    using (SolidBrush brush = new SolidBrush(subitem.BackColor))
                    {
                        g.FillRectangle(brush, rect);
                    }
                }
                else if (!itemBackColor.IsEmpty)
                {
                    using (SolidBrush brush2 = new SolidBrush(itemBackColor))
                    {
                        g.FillRectangle(brush2, rect);
                    }
                }
            }
            eTextFormat format = eTextFormat.EndEllipsis | eTextFormat.NoPrefix | eTextFormat.NoClipping | eTextFormat.SingleLine | eTextFormat.VerticalCenter;
            if (header != null)
            {
                if (header.TextAlign == HorizontalAlignment.Center)
                {
                    format |= eTextFormat.HorizontalCenter;
                }
                else if (header.TextAlign == HorizontalAlignment.Right)
                {
                    format |= eTextFormat.Right;
                }
            }
            Color foreColor = subitem.ForeColor;
            if (this.IsInState(state, ListViewItemStates.Selected) && (base.Enabled && ((columnIndex == 0) || base.FullRowSelect)))
            {
                Office2007ListViewColorTable colorTable = this.GetColorTable();
                if (!colorTable.SelectionForeColor.IsEmpty)
                {
                    foreColor = colorTable.SelectionForeColor;
                }
            }
            if (!base.Enabled)
            {
                foreColor = this._DisabledForeColor.IsEmpty ? SystemColors.ControlDark : this._DisabledForeColor;
            }
            TextDrawing.DrawString(g, subitem.Text, subitem.Font, foreColor, Rectangle.Inflate(r, -2, BarFunctions.IsVista ? 0 : 1), format);
        }

        public void ResetCachedColorTableReference()
        {
            this.m_ListViewColorTable = null;
            this.m_CheckBoxColorTable = null;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledForeColor()
        {
            this.DisabledForeColor = Color.Empty;
        }

        public void ResetHeaderHandler()
        {
            if (base.IsHandleCreated)
            {
                if (this.m_HeaderHandler != null)
                {
                    this.m_HeaderHandler.ReleaseHandle();
                    this.m_HeaderHandler = null;
                }
                this.m_HeaderHandler = new HeaderHandler(this);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledForeColor() => 
            !this._DisabledForeColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            base.Invalidate(true);
            this.ResetCachedColorTableReference();
        }

        private unsafe Rectangle UpdateBounds(Rectangle originalBounds, bool drawText, ListViewItem item)
        {
            Rectangle rectangle = originalBounds;
            if (base.View == View.Details)
            {
                if (base.FullRowSelect || (item.SubItems.Count <= 0))
                {
                    Rectangle* rectanglePtr3 = &rectangle;
                    rectanglePtr3.X += 4;
                    Rectangle* rectanglePtr4 = &rectangle;
                    rectanglePtr4.Width -= 4;
                }
                else
                {
                    ListViewItem.ListViewSubItem item2 = item.SubItems[0];
                    Size size = TextRenderer.MeasureText(item2.Text, item2.Font);
                    rectangle = new Rectangle(originalBounds.X, originalBounds.Y, size.Width, size.Height);
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.X += 4;
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.Width++;
                }
                if (drawText)
                {
                    Rectangle* rectanglePtr5 = &rectangle;
                    rectanglePtr5.X--;
                }
            }
            return rectangle;
        }

        private void UpdateStateBit(object o, FieldInfo f, bool itemSelected, ListViewItemStates currentState)
        {
            bool flag = (currentState & ListViewItemStates.Selected) != 0;
            if (itemSelected != flag)
            {
                ListViewItemStates states = currentState;
                states = !itemSelected ? (states & ~ListViewItemStates.Selected) : (states | ListViewItemStates.Selected);
                try
                {
                    f.SetValue(o, states);
                }
                catch
                {
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (this.m_NCPainter == null)
            {
                base.WndProc(ref m);
            }
            else if (this.m_NCPainter.WndProc(ref m))
            {
                base.WndProc(ref m);
            }
        }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates column header font.")]
        public Font ColumnHeaderFont
        {
            get => 
                this._ColumnHeaderFont;
            set
            {
                if (!ReferenceEquals(value, this._ColumnHeaderFont))
                {
                    Font oldValue = this._ColumnHeaderFont;
                    this._ColumnHeaderFont = value;
                    this.OnColumnHeaderFontChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates item foreground color when control or item is disabled.")]
        public Color DisabledForeColor
        {
            get => 
                this._DisabledForeColor;
            set => 
                this._DisabledForeColor = value;
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether control displays focus cues when focused.")]
        public virtual bool FocusCuesEnabled
        {
            get => 
                this._FocusCuesEnabled;
            set
            {
                this._FocusCuesEnabled = value;
                if (this.Focused)
                {
                    base.Invalidate();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool OwnerDraw
        {
            get => 
                base.OwnerDraw;
            set => 
                base.OwnerDraw = value;
        }

        [DefaultValue(1), Browsable(false)]
        public eRenderMode RenderMode
        {
            get => 
                this.m_RenderMode;
            set
            {
                if (this.m_RenderMode != value)
                {
                    this.m_RenderMode = value;
                    this.m_ListViewColorTable = null;
                    base.Invalidate(true);
                }
            }
        }

        [DefaultValue((string) null), Browsable(false)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set
            {
                this.m_Renderer = value;
                this.m_ListViewColorTable = null;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            get => 
                base.BorderStyle;
            set
            {
            }
        }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Specifies the control border style. Default value has Class property set so the system style for the control is used."), Category("Style")]
        public ElementStyle Border =>
            this.m_BorderStyle;

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                createParams.ExStyle &= ~(createParams.ExStyle & 0x200);
                return createParams;
            }
        }

        ElementStyle INonClientControl.BorderStyle =>
            this.GetBorderStyle();

        IntPtr INonClientControl.Handle =>
            base.Handle;

        int INonClientControl.Width =>
            base.Width;

        int INonClientControl.Height =>
            base.Height;

        bool INonClientControl.IsHandleCreated =>
            base.IsHandleCreated;

        Color INonClientControl.BackColor =>
            this.BackColor;

        [Browsable(false), Category("Appearance"), Description("Specifies back color when Enabled=false")]
        public Color DisabledBackColor
        {
            get => 
                this._DisabledBackColor;
            set
            {
                this._DisabledBackColor = value;
                if (!base.Enabled)
                {
                    base.Invalidate();
                }
            }
        }

        bool INonClientControl.Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        private class HeaderHandler : NativeWindow
        {
            private ListViewEx m_Parent;
            private bool m_MouseDown;
            private Point m_MouseDownPoint = Point.Empty;

            public HeaderHandler(ListViewEx parent)
            {
                this.m_Parent = parent;
                IntPtr handle = new IntPtr(WinApi.SendMessage(parent.Handle, 0x101f, IntPtr.Zero, IntPtr.Zero));
                if (handle != IntPtr.Zero)
                {
                    base.AssignHandle(handle);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg != 15)
                {
                    if (m.Msg == 0x201)
                    {
                        if (this.m_Parent.HeaderStyle == ColumnHeaderStyle.Clickable)
                        {
                            this.m_MouseDown = true;
                            this.m_MouseDownPoint = new Point(WinApi.LOWORD(m.LParam), WinApi.HIWORD(m.LParam));
                            WinApi.RedrawWindow(m.HWnd, IntPtr.Zero, IntPtr.Zero, WinApi.RedrawWindowFlags.RDW_INVALIDATE);
                        }
                    }
                    else if (m.Msg == 0x202)
                    {
                        this.m_MouseDown = false;
                        this.m_MouseDownPoint = Point.Empty;
                    }
                    else if ((m.Msg == 0x200) && this.m_MouseDown)
                    {
                        this.m_MouseDownPoint = new Point(WinApi.LOWORD(m.LParam), WinApi.HIWORD(m.LParam));
                    }
                    base.WndProc(ref m);
                }
                else
                {
                    WinApi.PAINTSTRUCT ps = new WinApi.PAINTSTRUCT();
                    IntPtr hdc = WinApi.BeginPaint(m.HWnd, ref ps);
                    try
                    {
                        using (Graphics graphics = Graphics.FromHdc(hdc))
                        {
                            WinApi.RECT r = new WinApi.RECT();
                            WinApi.GetWindowRect(m.HWnd, ref r);
                            Rectangle rect = new Rectangle(0, 0, r.Width, r.Height);
                            using (BufferedBitmap bitmap = new BufferedBitmap(hdc, rect))
                            {
                                this.m_Parent.PaintHeaderBackground(bitmap.Graphics, rect);
                                int x = 0;
                                foreach (ColumnHeader header in this.m_Parent.GetOrderedColumnList())
                                {
                                    Rectangle bounds = new Rectangle(x, 0, header.Width, r.Height);
                                    ListViewItemStates showKeyboardCues = ListViewItemStates.ShowKeyboardCues;
                                    if (this.m_MouseDown && bounds.Contains(this.m_MouseDownPoint))
                                    {
                                        Rectangle rectangle3 = bounds;
                                        rectangle3.Inflate(-6, 0);
                                        if (rectangle3.Contains(this.m_MouseDownPoint))
                                        {
                                            showKeyboardCues |= ListViewItemStates.Selected;
                                        }
                                    }
                                    Font columnHeaderFont = this.m_Parent.ColumnHeaderFont;
                                    Font font = columnHeaderFont;
                                    if (columnHeaderFont == null)
                                    {
                                        Font local1 = columnHeaderFont;
                                        font = this.m_Parent.Font;
                                    }
                                    this.m_Parent.DrawColumnHeaderInternal(new DrawListViewColumnHeaderEventArgs(bitmap.Graphics, bounds, header.DisplayIndex, header, showKeyboardCues, SystemColors.ControlText, Color.Empty, font));
                                    x += header.Width;
                                }
                                bitmap.Render(graphics);
                            }
                        }
                    }
                    finally
                    {
                        WinApi.EndPaint(m.HWnd, ref ps);
                    }
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NMCUSTOMDRAW
        {
            public ListViewEx.NMHDR nmcd;
            public int dwDrawStage;
            public IntPtr hdc;
            public WinApi.RECT rc;
            public IntPtr dwItemSpec;
            public int uItemState;
            public IntPtr lItemlParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NMHDR
        {
            public IntPtr hwndFrom;
            public IntPtr idFrom;
            public int code;
        }
    }
}

