namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class DateTimePickerControl : DataFilterBaseControl
    {
        private System.Windows.Forms.DateTimePicker af3Ite1kWr0 = new System.Windows.Forms.DateTimePicker();
        private string wRfItbXOCuq;
        private EventHandler XLuItwvE29S;

        public event EventHandler ValueChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.XLuItwvE29S;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XLuItwvE29S, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.XLuItwvE29S;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XLuItwvE29S, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DateTimePickerControl()
        {
            base.Control = this.af3Ite1kWr0;
            base.BindableProperty = base.GetType().GetProperty("Value");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ae0ItWnDafb(object  , EventArgs  )
        {
            this.OnValueChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.DateTimePicker.ValueChanged += new EventHandler(this.ae0ItWnDafb);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.DateTimePicker.ValueChanged -= new EventHandler(this.ae0ItWnDafb);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            ((this.Format == DateTimePickerFormat.Long) || (this.Format == DateTimePickerFormat.Short)) ? new DateTime(this.Value.Year, this.Value.Month, this.Value.Day) : this.Value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnValueChanged(EventArgs e)
        {
            base.OnFilterChanged();
            if (this.XLuItwvE29S != null)
            {
                this.XLuItwvE29S(this, e);
            }
            base.InvokeEvent(this.ValueChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DateTimePickerControl diffObject = writer.DiffObject as DateTimePickerControl;
            base.Serialize(writer);
            if (this.Checked != diffObject.Checked)
            {
                writer.WriteBool("Checked", this.Checked);
            }
            if (this.CustomFormat != diffObject.CustomFormat)
            {
                writer.WriteStr("CustomFormat", this.CustomFormat);
            }
            if (this.DropDownAlign != diffObject.DropDownAlign)
            {
                writer.WriteValue("DropDownAlign", this.DropDownAlign);
            }
            if (this.Format != diffObject.Format)
            {
                writer.WriteValue("Format", this.Format);
            }
            if (this.MaxDate != diffObject.MaxDate)
            {
                writer.WriteValue("MaxDate", this.MaxDate);
            }
            if (this.MinDate != diffObject.MinDate)
            {
                writer.WriteValue("MinDate", this.MinDate);
            }
            if (this.ShowCheckBox != diffObject.ShowCheckBox)
            {
                writer.WriteBool("ShowCheckBox", this.ShowCheckBox);
            }
            if (this.ShowUpDown != diffObject.ShowUpDown)
            {
                writer.WriteBool("ShowUpDown", this.ShowUpDown);
            }
            if (this.Value != diffObject.Value)
            {
                writer.WriteValue("Value", this.Value);
            }
            if (this.ValueChangedEvent != diffObject.ValueChangedEvent)
            {
                writer.WriteStr("ValueChangedEvent", this.ValueChangedEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [Browsable(false)]
        public System.Windows.Forms.DateTimePicker DateTimePicker =>
            this.af3Ite1kWr0;

        [DefaultValue(false), Category("Behavior")]
        public bool Checked
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.Checked;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.Checked = value;
        }

        [Category("Data")]
        public string CustomFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.CustomFormat;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.CustomFormat = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public LeftRightAlignment DropDownAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.DropDownAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.DropDownAlign = value;
        }

        [DefaultValue(1), Category("Data")]
        public DateTimePickerFormat Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.Format;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.Format = value;
        }

        [Category("Data")]
        public DateTime MaxDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.MaxDate;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.MaxDate = value;
        }

        [Category("Data")]
        public DateTime MinDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.MinDate;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.MinDate = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool ShowCheckBox
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.ShowCheckBox;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.ShowCheckBox = value;
        }

        [DefaultValue(false), Category("Appearance")]
        public bool ShowUpDown
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.ShowUpDown;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.ShowUpDown = value;
        }

        [Category("Data")]
        public DateTime Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DateTimePicker.Value;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DateTimePicker.Value = value;
        }

        [Category("Events")]
        public string ValueChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wRfItbXOCuq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wRfItbXOCuq = value;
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

