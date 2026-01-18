namespace FastReport.Dialog
{
    using FastReport.Data;
    using FastReport.Utils;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class NumericUpDownControl : DataFilterBaseControl
    {
        private System.Windows.Forms.NumericUpDown J6NI7unOiVE = new System.Windows.Forms.NumericUpDown();
        private string PrbI7rbKejb;
        private EventHandler VHRI7cg5mOP;

        public event EventHandler ValueChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.VHRI7cg5mOP;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.VHRI7cg5mOP, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.VHRI7cg5mOP;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.VHRI7cg5mOP, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public NumericUpDownControl()
        {
            base.Control = this.J6NI7unOiVE;
            base.BindableProperty = base.GetType().GetProperty("Value");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aIpI7ySpvfn(object  , EventArgs  )
        {
            this.OnValueChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.NumericUpDown.ValueChanged += new EventHandler(this.aIpI7ySpvfn);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.NumericUpDown.ValueChanged -= new EventHandler(this.aIpI7ySpvfn);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue()
        {
            object obj2 = this.Value;
            Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(base.Report.Dictionary, base.DataColumn);
            if (column != null)
            {
                obj2 = Convert.ChangeType((decimal) obj2, column.DataType);
            }
            return obj2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            base.OnFilterChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnValueChanged(EventArgs e)
        {
            if (this.VHRI7cg5mOP != null)
            {
                this.VHRI7cg5mOP(this, e);
            }
            base.InvokeEvent(this.ValueChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            NumericUpDownControl diffObject = writer.DiffObject as NumericUpDownControl;
            base.Serialize(writer);
            if (this.DecimalPlaces != diffObject.DecimalPlaces)
            {
                writer.WriteInt("DecimalPlaces", this.DecimalPlaces);
            }
            if (this.Hexadecimal != diffObject.Hexadecimal)
            {
                writer.WriteBool("Hexadecimal", this.Hexadecimal);
            }
            if (this.Increment != diffObject.Increment)
            {
                writer.WriteFloat("Increment", this.Increment);
            }
            if (this.Maximum != diffObject.Maximum)
            {
                writer.WriteValue("Maximum", this.Maximum);
            }
            if (this.Minimum != diffObject.Minimum)
            {
                writer.WriteValue("Minimum", this.Minimum);
            }
            if (this.ThousandsSeparator != diffObject.ThousandsSeparator)
            {
                writer.WriteBool("ThousandsSeparator", this.ThousandsSeparator);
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
        public System.Windows.Forms.NumericUpDown NumericUpDown =>
            this.J6NI7unOiVE;

        [Category("Data"), DefaultValue(0)]
        public int DecimalPlaces
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.DecimalPlaces;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.DecimalPlaces = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Hexadecimal
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.Hexadecimal;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.Hexadecimal = value;
        }

        [DefaultValue((float) 1f), Category("Data")]
        public float Increment
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.NumericUpDown.Increment;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.Increment = (decimal) value;
        }

        [Category("Data"), DefaultValue(typeof(decimal), "100")]
        public decimal Maximum
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.Maximum;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.Maximum = value;
        }

        [Category("Data"), DefaultValue(typeof(decimal), "0")]
        public decimal Minimum
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.Minimum;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.Minimum = value;
        }

        [Category("Data"), DefaultValue(false)]
        public bool ThousandsSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.ThousandsSeparator;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.ThousandsSeparator = value;
        }

        [Category("Data")]
        public decimal Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NumericUpDown.Value;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NumericUpDown.Value = value;
        }

        [Category("Events")]
        public string ValueChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PrbI7rbKejb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PrbI7rbKejb = value;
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

