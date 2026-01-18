namespace L07JT3Jzmnek5AaSG6a
{
    using FastReport.Map;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class v4MFaUJhOiF4pmcPZYF : Panel
    {
        private TextBox cvaITyJBh0F;
        private TextBox tKYITuo3ht3;
        private TextBox nqJITrA59a3;
        private SizeRange rxoITcrQEXr;
        private EventHandler GpaITJqP8RK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public v4MFaUJhOiF4pmcPZYF(SizeRange  )
        {
            this.rxoITcrQEXr =  ;
            this.cvaITyJBh0F = new TextBox();
            this.cvaITyJBh0F.Parent = this;
            this.cvaITyJBh0F.Bounds = new Rectangle(0, 0, 60, 20);
            this.cvaITyJBh0F.Text = this.sO8ITmIJEmk( .StartValue);
            this.cvaITyJBh0F.Leave += new EventHandler(this.I47ITxAx9VK);
            this.tKYITuo3ht3 = new TextBox();
            this.tKYITuo3ht3.Parent = this;
            this.tKYITuo3ht3.Bounds = new Rectangle(0x40, 0, 60, 20);
            this.tKYITuo3ht3.Text = this.sO8ITmIJEmk( .EndValue);
            this.tKYITuo3ht3.Leave += new EventHandler(this.qC0ITfZ2EPH);
            this.nqJITrA59a3 = new TextBox();
            this.nqJITrA59a3.Parent = this;
            this.nqJITrA59a3.Bounds = new Rectangle(0x80, 0, 0x9b, 20);
            this.nqJITrA59a3.Text = this.FlZITP8KUrU( .Size);
            this.nqJITrA59a3.Leave += new EventHandler(this.i12ITQaBww6);
            base.Size = new Size(0x11c, 0x18);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EmiIT6GBBmj(EventHandler  )
        {
            EventHandler objA = this.GpaITJqP8RK;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.GpaITJqP8RK, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string FlZITP8KUrU(float  ) => 
            float.IsNaN( ) ? Res.Get("Forms,MapEditor,Common,Auto") :  .ToString(CultureInfo.InvariantCulture.NumberFormat);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hX7ITdUL0BY(EventHandler  )
        {
            EventHandler objA = this.GpaITJqP8RK;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.GpaITJqP8RK, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i12ITQaBww6(object  , EventArgs  )
        {
            this.rxoITcrQEXr.Size = this.OHjITHBjnBs(this.nqJITrA59a3.Text);
            this.nqJITrA59a3.Text = this.FlZITP8KUrU(this.rxoITcrQEXr.Size);
            this.TlrITadipYe();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I47ITxAx9VK(object  , EventArgs  )
        {
            this.rxoITcrQEXr.StartValue = this.IN0IT0uWaDs(this.cvaITyJBh0F.Text);
            this.cvaITyJBh0F.Text = this.sO8ITmIJEmk(this.rxoITcrQEXr.StartValue);
            this.TlrITadipYe();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private double IN0IT0uWaDs(string  )
        {
            try
            {
                return double.Parse( .Replace(',', '.'), CultureInfo.InvariantCulture.NumberFormat);
            }
            catch
            {
                return double.NaN;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float OHjITHBjnBs(string  )
        {
            try
            {
                return float.Parse( .Replace(',', '.'), CultureInfo.InvariantCulture.NumberFormat);
            }
            catch
            {
                return float.NaN;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qC0ITfZ2EPH(object  , EventArgs  )
        {
            this.rxoITcrQEXr.EndValue = this.IN0IT0uWaDs(this.tKYITuo3ht3.Text);
            this.tKYITuo3ht3.Text = this.sO8ITmIJEmk(this.rxoITcrQEXr.EndValue);
            this.TlrITadipYe();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string sO8ITmIJEmk(double  ) => 
            double.IsNaN( ) ? Res.Get("Forms,MapEditor,Common,Auto") :  .ToString(CultureInfo.InvariantCulture.NumberFormat);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TlrITadipYe()
        {
            if (this.GpaITJqP8RK != null)
            {
                this.GpaITJqP8RK(this, EventArgs.Empty);
            }
        }
    }
}

