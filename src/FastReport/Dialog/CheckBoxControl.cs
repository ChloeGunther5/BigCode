namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class CheckBoxControl : ButtonBaseControl
    {
        private System.Windows.Forms.CheckBox zQh2vYFPgZy = new System.Windows.Forms.CheckBox();
        private string jsO2vAPuBOd;
        private EventHandler vOT2vlsbRN1;

        public event EventHandler CheckedChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.vOT2vlsbRN1;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.vOT2vlsbRN1, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.vOT2vlsbRN1;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.vOT2vlsbRN1, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CheckBoxControl()
        {
            base.Control = this.zQh2vYFPgZy;
            this.CheckBox.AutoSize = true;
            base.BindableProperty = base.GetType().GetProperty("Checked");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.CheckBox.CheckedChanged += new EventHandler(this.YMf2vprxJsZ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.CheckBox.CheckedChanged -= new EventHandler(this.YMf2vprxJsZ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (!this.CheckBox.AutoSize)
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
            if (this.vOT2vlsbRN1 != null)
            {
                this.vOT2vlsbRN1(this, e);
            }
            base.InvokeEvent(this.CheckedChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            CheckBoxControl diffObject = writer.DiffObject as CheckBoxControl;
            base.Serialize(writer);
            if (this.Appearance != diffObject.Appearance)
            {
                writer.WriteValue("Appearance", this.Appearance);
            }
            if (this.CheckAlign != diffObject.CheckAlign)
            {
                writer.WriteValue("CheckAlign", this.CheckAlign);
            }
            if (this.Checked != diffObject.Checked)
            {
                writer.WriteBool("Checked", this.Checked);
            }
            if (this.CheckState != diffObject.CheckState)
            {
                writer.WriteValue("CheckState", this.CheckState);
            }
            if (this.ThreeState != diffObject.ThreeState)
            {
                writer.WriteBool("ThreeState", this.ThreeState);
            }
            if (this.CheckedChangedEvent != diffObject.CheckedChangedEvent)
            {
                writer.WriteStr("CheckedChangedEvent", this.CheckedChangedEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YMf2vprxJsZ(object  , EventArgs  )
        {
            this.OnCheckedChanged( );
        }

        [Browsable(false)]
        public System.Windows.Forms.CheckBox CheckBox =>
            this.zQh2vYFPgZy;

        [DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.Appearance Appearance
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckBox.Appearance;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckBox.Appearance = value;
        }

        [Category("Appearance"), DefaultValue(0x10)]
        public ContentAlignment CheckAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckBox.CheckAlign;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckBox.CheckAlign = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Checked
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckBox.Checked;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckBox.Checked = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public System.Windows.Forms.CheckState CheckState
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckBox.CheckState;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckBox.CheckState = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool ThreeState
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckBox.ThreeState;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckBox.ThreeState = value;
        }

        [Category("Events")]
        public string CheckedChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jsO2vAPuBOd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jsO2vAPuBOd = value;
        }
    }
}

