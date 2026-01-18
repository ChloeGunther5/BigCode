namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class MonthCalendarControl : DataFilterBaseControl
    {
        private System.Windows.Forms.MonthCalendar f3HIqQAyn9C = new System.Windows.Forms.MonthCalendar();
        private string kuAIqdEGvyC;
        private DateRangeEventHandler NugIq6H7B77;

        public event DateRangeEventHandler DateChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                DateRangeEventHandler objA = this.NugIq6H7B77;
                while (true)
                {
                    DateRangeEventHandler comparand = objA;
                    DateRangeEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<DateRangeEventHandler>(ref this.NugIq6H7B77, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                DateRangeEventHandler objA = this.NugIq6H7B77;
                while (true)
                {
                    DateRangeEventHandler comparand = objA;
                    DateRangeEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<DateRangeEventHandler>(ref this.NugIq6H7B77, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MonthCalendarControl()
        {
            base.Control = this.f3HIqQAyn9C;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.MonthCalendar.DateChanged += new DateRangeEventHandler(this.pT8IqfwKWnw);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.MonthCalendar.DateChanged -= new DateRangeEventHandler(this.pT8IqfwKWnw);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop - 2f, SizingPoint.None) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue() => 
            new DateTime[] { this.SelectionStart, this.SelectionEnd };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnDateChanged(DateRangeEventArgs e)
        {
            base.OnFilterChanged();
            if (this.NugIq6H7B77 != null)
            {
                this.NugIq6H7B77(this, e);
            }
            base.InvokeEvent(this.DateChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pT8IqfwKWnw(object  , DateRangeEventArgs  )
        {
            this.OnDateChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MonthCalendarControl diffObject = writer.DiffObject as MonthCalendarControl;
            base.Serialize(writer);
            if (this.CalendarDimensions != diffObject.CalendarDimensions)
            {
                writer.WriteValue("CalendarDimensions", this.CalendarDimensions);
            }
            if (this.FirstDayOfWeek != diffObject.FirstDayOfWeek)
            {
                writer.WriteValue("FirstDayOfWeek", this.FirstDayOfWeek);
            }
            if (this.MaxDate != diffObject.MaxDate)
            {
                writer.WriteValue("MaxDate", this.MaxDate);
            }
            if (this.MaxSelectionCount != diffObject.MaxSelectionCount)
            {
                writer.WriteInt("MaxSelectionCount", this.MaxSelectionCount);
            }
            if (this.MinDate != diffObject.MinDate)
            {
                writer.WriteValue("MinDate", this.MinDate);
            }
            if (this.ShowToday != diffObject.ShowToday)
            {
                writer.WriteBool("ShowToday", this.ShowToday);
            }
            if (this.ShowTodayCircle != diffObject.ShowTodayCircle)
            {
                writer.WriteBool("ShowTodayCircle", this.ShowTodayCircle);
            }
            if (this.ShowWeekNumbers != diffObject.ShowWeekNumbers)
            {
                writer.WriteBool("ShowWeekNumbers", this.ShowWeekNumbers);
            }
            if (this.TodayDate != diffObject.TodayDate)
            {
                writer.WriteValue("TodayDate", this.TodayDate);
            }
            if (this.DateChangedEvent != diffObject.DateChangedEvent)
            {
                writer.WriteStr("DateChangedEvent", this.DateChangedEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool ShouldSerializeCalendarDimensions() => 
            (this.CalendarDimensions.Width != 1) || (this.CalendarDimensions.Height != 1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [Browsable(false)]
        public System.Windows.Forms.MonthCalendar MonthCalendar =>
            this.f3HIqQAyn9C;

        [Category("Layout")]
        public Size CalendarDimensions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.CalendarDimensions;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.CalendarDimensions = value;
        }

        [Category("Data"), DefaultValue(7)]
        public Day FirstDayOfWeek
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.FirstDayOfWeek;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.FirstDayOfWeek = value;
        }

        [Category("Data")]
        public DateTime MaxDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.MaxDate;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.MaxDate = value;
        }

        [DefaultValue(7), Category("Data")]
        public int MaxSelectionCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.MaxSelectionCount;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.MaxSelectionCount = value;
        }

        [Category("Data")]
        public DateTime MinDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.MinDate;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.MinDate = value;
        }

        [DefaultValue(true), Category("Appearance")]
        public bool ShowToday
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.ShowToday;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.ShowToday = value;
        }

        [Category("Appearance"), DefaultValue(true)]
        public bool ShowTodayCircle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.ShowTodayCircle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.ShowTodayCircle = value;
        }

        [DefaultValue(false), Category("Appearance")]
        public bool ShowWeekNumbers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.ShowWeekNumbers;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.ShowWeekNumbers = value;
        }

        [Category("Data")]
        public DateTime TodayDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.TodayDate;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.TodayDate = value;
        }

        [Browsable(false)]
        public DateTime[] AnnuallyBoldedDates
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.AnnuallyBoldedDates;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.AnnuallyBoldedDates = value;
        }

        [Browsable(false)]
        public DateTime[] BoldedDates
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.BoldedDates;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.BoldedDates = value;
        }

        [Browsable(false)]
        public DateTime[] MonthlyBoldedDates
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.MonthlyBoldedDates;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.MonthlyBoldedDates = value;
        }

        [Browsable(false)]
        public DateTime SelectionEnd
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.SelectionEnd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.SelectionEnd = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.SelectionRange SelectionRange
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.SelectionRange;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.SelectionRange = value;
        }

        [Browsable(false)]
        public DateTime SelectionStart
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MonthCalendar.SelectionStart;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MonthCalendar.SelectionStart = value;
        }

        public string DateChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kuAIqdEGvyC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kuAIqdEGvyC = value;
        }
    }
}

