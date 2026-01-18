namespace FastReport.Dialog
{
    using FastReport.Data;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public abstract class ListBoxBaseControl : DataFilterBaseControl
    {
        private string LSaVkWFgmY;
        private string sTeV8sYTvE;
        private string eTfV58jOHf;
        private EventHandler XIbVnYq8Ba;
        private MeasureItemEventHandler iy5VXDNbbL;
        private DrawItemEventHandler hRPVMoQ0dg;

        public event DrawItemEventHandler DrawItem
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                DrawItemEventHandler objA = this.hRPVMoQ0dg;
                while (true)
                {
                    DrawItemEventHandler comparand = objA;
                    DrawItemEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<DrawItemEventHandler>(ref this.hRPVMoQ0dg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                DrawItemEventHandler objA = this.hRPVMoQ0dg;
                while (true)
                {
                    DrawItemEventHandler comparand = objA;
                    DrawItemEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<DrawItemEventHandler>(ref this.hRPVMoQ0dg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MeasureItemEventHandler MeasureItem
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                MeasureItemEventHandler objA = this.iy5VXDNbbL;
                while (true)
                {
                    MeasureItemEventHandler comparand = objA;
                    MeasureItemEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MeasureItemEventHandler>(ref this.iy5VXDNbbL, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MeasureItemEventHandler objA = this.iy5VXDNbbL;
                while (true)
                {
                    MeasureItemEventHandler comparand = objA;
                    MeasureItemEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MeasureItemEventHandler>(ref this.iy5VXDNbbL, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler SelectedIndexChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.XIbVnYq8Ba;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XIbVnYq8Ba, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.XIbVnYq8Ba;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XIbVnYq8Ba, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ListBoxBaseControl()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.q6GVAF5FVa().SelectedIndexChanged += new EventHandler(this.NgFVoVuUqZ);
            this.q6GVAF5FVa().MeasureItem += new MeasureItemEventHandler(this.L7TVpEcbRX);
            this.q6GVAF5FVa().DrawItem += new DrawItemEventHandler(this.MXaVYutVmS);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.q6GVAF5FVa().SelectedIndexChanged -= new EventHandler(this.NgFVoVuUqZ);
            this.q6GVAF5FVa().MeasureItem -= new MeasureItemEventHandler(this.L7TVpEcbRX);
            this.q6GVAF5FVa().DrawItem -= new DrawItemEventHandler(this.MXaVYutVmS);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void FillData(DataSourceBase dataSource, Column column)
        {
            this.Items.Clear();
            this.Items.AddRange(base.GetListOfData(dataSource, column));
            if (this.Items.Count > 0)
            {
                this.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L7TVpEcbRX(object  , MeasureItemEventArgs  )
        {
            this.OnMeasureItem( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MXaVYutVmS(object  , DrawItemEventArgs  )
        {
            this.OnDrawItem( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NgFVoVuUqZ(object  , EventArgs  )
        {
            this.OnSelectedIndexChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnDrawItem(DrawItemEventArgs e)
        {
            if (this.hRPVMoQ0dg != null)
            {
                this.hRPVMoQ0dg(this, e);
            }
            base.InvokeEvent(this.DrawItemEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMeasureItem(MeasureItemEventArgs e)
        {
            if (this.iy5VXDNbbL != null)
            {
                this.iy5VXDNbbL(this, e);
            }
            base.InvokeEvent(this.MeasureItemEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnSelectedIndexChanged(EventArgs e)
        {
            if (this.XIbVnYq8Ba != null)
            {
                this.XIbVnYq8Ba(this, e);
            }
            base.InvokeEvent(this.SelectedIndexChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ListBox q6GVAF5FVa() => 
            base.Control as ListBox;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ListBoxBaseControl diffObject = writer.DiffObject as ListBoxBaseControl;
            base.Serialize(writer);
            if (this.ColumnWidth != diffObject.ColumnWidth)
            {
                writer.WriteInt("ColumnWidth", this.ColumnWidth);
            }
            if (this.DrawMode != diffObject.DrawMode)
            {
                writer.WriteValue("DrawMode", this.DrawMode);
            }
            if (this.ItemHeight != diffObject.ItemHeight)
            {
                writer.WriteInt("ItemHeight", this.ItemHeight);
            }
            if (this.MultiColumn != diffObject.MultiColumn)
            {
                writer.WriteBool("MultiColumn", this.MultiColumn);
            }
            if (this.SelectionMode != diffObject.SelectionMode)
            {
                writer.WriteValue("SelectionMode", this.SelectionMode);
            }
            if (this.Sorted != diffObject.Sorted)
            {
                writer.WriteBool("Sorted", this.Sorted);
            }
            if (this.UseTabStops != diffObject.UseTabStops)
            {
                writer.WriteBool("UseTabStops", this.UseTabStops);
            }
            if (this.ItemsText != diffObject.ItemsText)
            {
                writer.WriteStr("ItemsText", this.ItemsText);
            }
            if (this.SelectedIndexChangedEvent != diffObject.SelectedIndexChangedEvent)
            {
                writer.WriteStr("SelectedIndexChangedEvent", this.SelectedIndexChangedEvent);
            }
            if (this.MeasureItemEvent != diffObject.MeasureItemEvent)
            {
                writer.WriteStr("MeasureItemEvent", this.MeasureItemEvent);
            }
            if (this.DrawItemEvent != diffObject.DrawItemEvent)
            {
                writer.WriteStr("DrawItemEvent", this.DrawItemEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [DefaultValue(0), Category("Behavior")]
        public int ColumnWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().ColumnWidth;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().ColumnWidth = value;
        }

        [DefaultValue(0), Category("Behavior")]
        public virtual System.Windows.Forms.DrawMode DrawMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().DrawMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().DrawMode = value;
        }

        [Category("Behavior")]
        public virtual int ItemHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().ItemHeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().ItemHeight = value;
        }

        [Category("Data"), Editor(typeof(ItemsEditor), typeof(UITypeEditor))]
        public ListBox.ObjectCollection Items =>
            this.q6GVAF5FVa().Items;

        [DefaultValue(false), Category("Behavior")]
        public bool MultiColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().MultiColumn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().MultiColumn = value;
        }

        [DefaultValue(1), Category("Behavior")]
        public System.Windows.Forms.SelectionMode SelectionMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().SelectionMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().SelectionMode = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool Sorted
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().Sorted;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().Sorted = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool UseTabStops
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().UseTabStops;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().UseTabStops = value;
        }

        [Browsable(false)]
        public string ItemsText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Converter.IListToString(this.Items);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Converter.StringToIList(value, this.Items);
        }

        [Browsable(false)]
        public int SelectedIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().SelectedIndex;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().SelectedIndex = value;
        }

        [Browsable(false)]
        public ListBox.SelectedIndexCollection SelectedIndices =>
            this.q6GVAF5FVa().SelectedIndices;

        [Browsable(false)]
        public object SelectedItem
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q6GVAF5FVa().SelectedItem;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q6GVAF5FVa().SelectedItem = value;
        }

        [Browsable(false)]
        public ListBox.SelectedObjectCollection SelectedItems =>
            this.q6GVAF5FVa().SelectedItems;

        [Category("Events")]
        public string SelectedIndexChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LSaVkWFgmY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LSaVkWFgmY = value;
        }

        [Category("Events")]
        public string MeasureItemEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sTeV8sYTvE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sTeV8sYTvE = value;
        }

        [Category("Events")]
        public string DrawItemEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eTfV58jOHf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eTfV58jOHf = value;
        }

        [Browsable(false)]
        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Text = value;
        }
    }
}

