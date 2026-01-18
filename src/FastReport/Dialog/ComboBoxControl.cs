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

    public class ComboBoxControl : DataFilterBaseControl
    {
        private System.Windows.Forms.ComboBox fvIIZy6CU9B = new System.Windows.Forms.ComboBox();
        private string Cx6IZu2O3RC;
        private string WZaIZrKmkF0;
        private string mpcIZcp0Jq4;
        private EventHandler cp9IZJk3uBM;
        private MeasureItemEventHandler BLvIZz0TH71;
        private DrawItemEventHandler LcbI2ZWrAKd;

        public event DrawItemEventHandler DrawItem
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                DrawItemEventHandler objA = this.LcbI2ZWrAKd;
                while (true)
                {
                    DrawItemEventHandler comparand = objA;
                    DrawItemEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<DrawItemEventHandler>(ref this.LcbI2ZWrAKd, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                DrawItemEventHandler objA = this.LcbI2ZWrAKd;
                while (true)
                {
                    DrawItemEventHandler comparand = objA;
                    DrawItemEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<DrawItemEventHandler>(ref this.LcbI2ZWrAKd, handler3, comparand);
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
                MeasureItemEventHandler objA = this.BLvIZz0TH71;
                while (true)
                {
                    MeasureItemEventHandler comparand = objA;
                    MeasureItemEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MeasureItemEventHandler>(ref this.BLvIZz0TH71, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MeasureItemEventHandler objA = this.BLvIZz0TH71;
                while (true)
                {
                    MeasureItemEventHandler comparand = objA;
                    MeasureItemEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MeasureItemEventHandler>(ref this.BLvIZz0TH71, handler3, comparand);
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
                EventHandler objA = this.cp9IZJk3uBM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.cp9IZJk3uBM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.cp9IZJk3uBM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.cp9IZJk3uBM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ComboBoxControl()
        {
            base.Control = this.fvIIZy6CU9B;
            base.BindableProperty = base.GetType().GetProperty("Text");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.ComboBox.SelectedIndexChanged += new EventHandler(this.UaiIZdKv9ch);
            this.ComboBox.MeasureItem += new MeasureItemEventHandler(this.ebjIZ6we4ym);
            this.ComboBox.DrawItem += new DrawItemEventHandler(this.etOIZB9sDdZ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.ComboBox.SelectedIndexChanged -= new EventHandler(this.UaiIZdKv9ch);
            this.ComboBox.MeasureItem -= new MeasureItemEventHandler(this.ebjIZ6we4ym);
            this.ComboBox.DrawItem -= new DrawItemEventHandler(this.etOIZB9sDdZ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ebjIZ6we4ym(object  , MeasureItemEventArgs  )
        {
            this.OnMeasureItem( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void etOIZB9sDdZ(object  , DrawItemEventArgs  )
        {
            this.OnDrawItem( );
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
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (this.ComboBox.DrawMode != System.Windows.Forms.DrawMode.Normal)
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            (this.DropDownStyle == ComboBoxStyle.DropDown) ? this.Text : ((string) this.SelectedItem);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnDrawItem(DrawItemEventArgs e)
        {
            if (this.LcbI2ZWrAKd != null)
            {
                this.LcbI2ZWrAKd(this, e);
            }
            base.InvokeEvent(this.DrawItemEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            if (this.DropDownStyle == ComboBoxStyle.DropDown)
            {
                base.OnFilterChanged();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMeasureItem(MeasureItemEventArgs e)
        {
            if (this.BLvIZz0TH71 != null)
            {
                this.BLvIZz0TH71(this, e);
            }
            base.InvokeEvent(this.MeasureItemEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnFilterChanged();
            if (this.cp9IZJk3uBM != null)
            {
                this.cp9IZJk3uBM(this, e);
            }
            base.InvokeEvent(this.SelectedIndexChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ComboBoxControl diffObject = writer.DiffObject as ComboBoxControl;
            base.Serialize(writer);
            if (this.DrawMode != diffObject.DrawMode)
            {
                writer.WriteValue("DrawMode", this.DrawMode);
            }
            if (this.DropDownStyle != diffObject.DropDownStyle)
            {
                writer.WriteValue("DropDownStyle", this.DropDownStyle);
            }
            if (this.DropDownWidth != diffObject.DropDownWidth)
            {
                writer.WriteInt("DropDownWidth", this.DropDownWidth);
            }
            if (this.DropDownHeight != diffObject.DropDownHeight)
            {
                writer.WriteInt("DropDownHeight", this.DropDownHeight);
            }
            if (this.ItemHeight != diffObject.ItemHeight)
            {
                writer.WriteInt("ItemHeight", this.ItemHeight);
            }
            if (this.MaxDropDownItems != diffObject.MaxDropDownItems)
            {
                writer.WriteInt("MaxDropDownItems", this.MaxDropDownItems);
            }
            if (this.Sorted != diffObject.Sorted)
            {
                writer.WriteBool("Sorted", this.Sorted);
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UaiIZdKv9ch(object  , EventArgs  )
        {
            this.OnSelectedIndexChanged( );
        }

        [Browsable(false)]
        public System.Windows.Forms.ComboBox ComboBox =>
            this.fvIIZy6CU9B;

        [DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.DrawMode DrawMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.DrawMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.DrawMode = value;
        }

        [Category("Appearance"), DefaultValue(1)]
        public ComboBoxStyle DropDownStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.DropDownStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.DropDownStyle = value;
        }

        [Category("Appearance")]
        public int DropDownWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.DropDownWidth;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.DropDownWidth = value;
        }

        [Category("Appearance")]
        public int DropDownHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.DropDownHeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.DropDownHeight = value;
        }

        [Category("Appearance")]
        public int ItemHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.ItemHeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.ItemHeight = value;
        }

        [Category("Data"), Editor(typeof(ItemsEditor), typeof(UITypeEditor))]
        public System.Windows.Forms.ComboBox.ObjectCollection Items =>
            this.ComboBox.Items;

        [DefaultValue(8), Category("Appearance")]
        public int MaxDropDownItems
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.MaxDropDownItems;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.MaxDropDownItems = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool Sorted
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.Sorted;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.Sorted = value;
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
                this.ComboBox.SelectedIndex;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.SelectedIndex = value;
        }

        [Browsable(false)]
        public object SelectedItem
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ComboBox.SelectedItem;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ComboBox.SelectedItem = value;
        }

        [Category("Events")]
        public string SelectedIndexChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Cx6IZu2O3RC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Cx6IZu2O3RC = value;
        }

        [Category("Events")]
        public string MeasureItemEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WZaIZrKmkF0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WZaIZrKmkF0 = value;
        }

        [Category("Events")]
        public string DrawItemEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mpcIZcp0Jq4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mpcIZcp0Jq4 = value;
        }
    }
}

