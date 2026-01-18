namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class RadioButtonControl : ButtonBaseControl
    {
        private System.Windows.Forms.RadioButton CU32avStI73 = new System.Windows.Forms.RadioButton();
        private string xSe2aNunxjD;
        private EventHandler kgA2aLL5L3g;

        public event EventHandler CheckedChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.kgA2aLL5L3g;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kgA2aLL5L3g, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.kgA2aLL5L3g;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kgA2aLL5L3g, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RadioButtonControl()
        {
            base.Control = this.CU32avStI73;
            this.RadioButton.AutoSize = true;
            this.RadioButton.TabStop = true;
            base.BindableProperty = base.GetType().GetProperty("Checked");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.RadioButton.CheckedChanged += new EventHandler(this.pco2aOxNqnS);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.RadioButton.CheckedChanged -= new EventHandler(this.pco2aOxNqnS);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (!this.RadioButton.AutoSize)
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop - 2f, SizingPoint.None) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            this.Checked;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnCheckedChanged(EventArgs e)
        {
            base.OnFilterChanged();
            if (this.kgA2aLL5L3g != null)
            {
                this.kgA2aLL5L3g(this, e);
            }
            base.InvokeEvent(this.CheckedChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pco2aOxNqnS(object  , EventArgs  )
        {
            this.OnCheckedChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            RadioButtonControl diffObject = writer.DiffObject as RadioButtonControl;
            base.Serialize(writer);
            if (this.CheckAlign != diffObject.CheckAlign)
            {
                writer.WriteValue("CheckAlign", this.CheckAlign);
            }
            if (this.Checked != diffObject.Checked)
            {
                writer.WriteBool("Checked", this.Checked);
            }
            if (this.CheckedChangedEvent != diffObject.CheckedChangedEvent)
            {
                writer.WriteStr("CheckedChangedEvent", this.CheckedChangedEvent);
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.RadioButton RadioButton =>
            this.CU32avStI73;

        [DefaultValue(0x10), Category("Appearance")]
        public ContentAlignment CheckAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RadioButton.CheckAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RadioButton.CheckAlign = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Checked
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RadioButton.Checked;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RadioButton.Checked = value;
        }

        [Category("Events")]
        public string CheckedChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xSe2aNunxjD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xSe2aNunxjD = value;
        }
    }
}

