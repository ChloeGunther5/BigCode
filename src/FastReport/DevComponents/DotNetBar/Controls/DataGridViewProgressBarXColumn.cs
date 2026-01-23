namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "Controls.ProgressBarX.ico")]
    public class DataGridViewProgressBarXColumn : DataGridViewButtonColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private FastReport.DevComponents.DotNetBar.Controls.ProgressBarX _ProgressBarX;
        private Bitmap _CellBitmap;
        private bool _InCellCallBack;

        [Description("Occurs right before a ProgressBarX Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint
        {
            add
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand + value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand - value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a ProgressBarX Cell is Clicked.")]
        public event EventHandler<EventArgs> Click
        {
            add
            {
                EventHandler<EventArgs> click = this.Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = click;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    click = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> click = this.Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = click;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    click = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DataGridViewProgressBarXColumn()
        {
            this.CellTemplate = new DataGridViewProgressBarXCell();
            this._ProgressBarX = new FastReport.DevComponents.DotNetBar.Controls.ProgressBarX();
            this._ProgressBarX.Visible = false;
            this.HookEvents(true);
        }

        public override object Clone()
        {
            DataGridViewProgressBarXColumn column = base.Clone() as DataGridViewProgressBarXColumn;
            if (column != null)
            {
                this._ProgressBarX.ProgressBarItem.InternalCopyToItem(column.ProgressBarX.ProgressBarItem);
            }
            return column;
        }

        protected override void Dispose(bool disposing)
        {
            this.HookEvents(false);
            if (disposing)
            {
                this._ProgressBarX.Dispose();
            }
            if (this._CellBitmap != null)
            {
                this._CellBitmap.Dispose();
                this._CellBitmap = null;
            }
            base.Dispose(disposing);
        }

        internal Bitmap GetCellBitmap(Rectangle cellBounds)
        {
            if ((this._CellBitmap == null) || ((this._CellBitmap.Width != cellBounds.Width) || (this._CellBitmap.Height < cellBounds.Height)))
            {
                if (this._CellBitmap != null)
                {
                    this._CellBitmap.Dispose();
                }
                this._CellBitmap = new Bitmap(cellBounds.Width, cellBounds.Height);
            }
            return this._CellBitmap;
        }

        private void HookEvents(bool hook)
        {
            if (hook)
            {
                this._ProgressBarX.ProgressBarItem.Click += new EventHandler(this.ProgressBarItem_Click);
            }
            else
            {
                this._ProgressBarX.ProgressBarItem.Click -= new EventHandler(this.ProgressBarItem_Click);
            }
        }

        internal void OnBeforeCellPaint(int rowIndex, int columnIndex)
        {
            if (this.BeforeCellPaint != null)
            {
                this.BeforeCellPaint(this, new BeforeCellPaintEventArgs(rowIndex, columnIndex));
            }
        }

        private void ProgressBarItem_Click(object sender, EventArgs e)
        {
            if (this.Click != null)
            {
                this.Click(sender, e);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor()
        {
            this._ProgressBarX.ChunkColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetChunkColor2()
        {
            this._ProgressBarX.ChunkColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor() => 
            !this._ProgressBarX.ChunkColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeChunkColor2() => 
            !this._ProgressBarX.ChunkColor2.IsEmpty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.Windows.Forms.FlatStyle FlatStyle
        {
            get => 
                base.FlatStyle;
            set => 
                base.FlatStyle = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool UseColumnTextForButtonValue
        {
            get => 
                base.UseColumnTextForButtonValue;
            set => 
                base.UseColumnTextForButtonValue = value;
        }

        internal bool InCallBack
        {
            get => 
                this._InCellCallBack;
            set => 
                this._InCellCallBack = value;
        }

        internal FastReport.DevComponents.DotNetBar.Controls.ProgressBarX ProgressBarX =>
            this._ProgressBarX;

        [Category("Appearance"), Description("Gets or sets the color of the progress chunk."), DevCoBrowsable(true), Browsable(true)]
        public Color ChunkColor
        {
            get => 
                this._ProgressBarX.ChunkColor;
            set => 
                this._ProgressBarX.ChunkColor = value;
        }

        [DevCoBrowsable(true), Description("Gets or sets the target gradient color of the progress chunk."), Category("Appearance"), Browsable(true)]
        public Color ChunkColor2
        {
            get => 
                this._ProgressBarX.ChunkColor2;
            set => 
                this._ProgressBarX.ChunkColor2 = value;
        }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(0), Category("Appearance"), Description("Gets or sets the gradient angle of the progress chunk.")]
        public int ChunkGradientAngle
        {
            get => 
                this._ProgressBarX.ChunkGradientAngle;
            set => 
                this._ProgressBarX.ChunkGradientAngle = value;
        }

        [Category("Appearance"), DefaultValue(0), Description("Indicates predefined color of item when Office 2007 style is used."), Browsable(true), DevCoBrowsable(false)]
        public eProgressBarItemColor ColorTable
        {
            get => 
                this._ProgressBarX.ColorTable;
            set => 
                this._ProgressBarX.ColorTable = value;
        }

        [Category("Behavior"), Description("Indicates the maximum value of the range of the control."), Browsable(true), DefaultValue(100)]
        public int Maximum
        {
            get => 
                this._ProgressBarX.Maximum;
            set => 
                this._ProgressBarX.Maximum = value;
        }

        [Category("Behavior"), Description("Indicates the minimum value of the range of the control."), DefaultValue(0), DevCoBrowsable(true), Browsable(true)]
        public int Minimum
        {
            get => 
                this._ProgressBarX.Minimum;
            set => 
                this._ProgressBarX.Minimum = value;
        }

        [DefaultValue(4), Browsable(true), Description("Specifies the visual style of the control."), Category("Appearance")]
        public virtual eDotNetBarStyle Style
        {
            get => 
                this._ProgressBarX.Style;
            set => 
                this._ProgressBarX.Style = value;
        }

        [Category("Appearance"), Description("Indicates the default Text to display on the Progress Bar."), DefaultValue(""), Browsable(true)]
        public string Text
        {
            get => 
                this._InCellCallBack ? this._ProgressBarX.Text : base.Text;
            set
            {
                if (this._InCellCallBack)
                {
                    this._ProgressBarX.Text = value;
                }
                else
                {
                    base.Text = value;
                }
            }
        }

        [Category("Behavior"), Browsable(true), DefaultValue(false), Description("Gets or sets whether the text inside the progress bar is displayed.")]
        public bool TextVisible
        {
            get => 
                this._ProgressBarX.TextVisible;
            set => 
                this._ProgressBarX.TextVisible = value;
        }

        [DevCoBrowsable(true), Category("Behavior"), Description("Indicates the current position of the progress bar."), DefaultValue(0), Browsable(true)]
        public int Value
        {
            get => 
                this._ProgressBarX.Value;
            set => 
                this._ProgressBarX.Value = value;
        }

        [Browsable(false)]
        public bool OwnerPaintCell =>
            true;
    }
}

