namespace qkdOyJJYPpLZNacY7yi
{
    using FastReport.Map;
    using L07JT3Jzmnek5AaSG6a;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class m1h0tgJOUmjqg4WiGBw : Panel
    {
        private FastReport.Map.SizeRanges VHeITq9jHyU;
        private EventHandler lPPITKhb09j;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public m1h0tgJOUmjqg4WiGBw()
        {
            base.Size = new Size(0x11c, 240);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eLfITWDkqA5()
        {
            for (int i = 0; i < base.Controls.Count; i++)
            {
                base.Controls[i].Dispose();
            }
            base.Controls.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GwXITelyDkk()
        {
            this.eLfITWDkqA5();
            int num = 0;
            foreach (SizeRange range in this.SizeRanges.Ranges)
            {
                v4MFaUJhOiF4pmcPZYF cpzyf = new v4MFaUJhOiF4pmcPZYF(range);
                cpzyf.hX7ITdUL0BY(new EventHandler(this.niXIT3YoHfP));
                base.Controls.Add(cpzyf);
                cpzyf.Top = num;
                num += cpzyf.Height;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void heRITF4LAMt(EventHandler  )
        {
            EventHandler objA = this.lPPITKhb09j;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.lPPITKhb09j, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void niXIT3YoHfP(object  , EventArgs  )
        {
            this.VI8ITGTsUfj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void qqFITh9OBPs(EventHandler  )
        {
            EventHandler objA = this.lPPITKhb09j;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.lPPITKhb09j, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VI8ITGTsUfj()
        {
            if (this.lPPITKhb09j != null)
            {
                this.lPPITKhb09j(this, EventArgs.Empty);
            }
        }

        public FastReport.Map.SizeRanges SizeRanges
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VHeITq9jHyU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.VHeITq9jHyU = value;
                this.GwXITelyDkk();
            }
        }
    }
}

