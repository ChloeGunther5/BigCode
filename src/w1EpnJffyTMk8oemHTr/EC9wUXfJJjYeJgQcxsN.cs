namespace w1EpnJffyTMk8oemHTr
{
    using FastReport.Utils;
    using PPBPa4PtXDhJRYX2xO7;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class EC9wUXfJJjYeJgQcxsN : PvGildPC2f9L75CKWRx
    {
        private float PYDItxfjtIF;
        private bool B9kItfqDT2G;
        private EventHandler MkcItQedFqc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EC9wUXfJJjYeJgQcxsN()
        {
            this.Size = new Size(40, 0x19);
            string[] items = new string[] { "5", "6", "7", "8", "9", "10", "11", "12", "14" };
            items[9] = "16";
            items[10] = "18";
            items[11] = "20";
            items[12] = "22";
            items[13] = "24";
            items[14] = "26";
            items[15] = "28";
            items[0x10] = "36";
            items[0x11] = "48";
            items[0x12] = "72";
            this.vSWItmjy2bb.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void abWItPcmP75(EventHandler  )
        {
            EventHandler mkcItQedFqc = this.MkcItQedFqc;
            while (true)
            {
                EventHandler comparand = mkcItQedFqc;
                EventHandler handler3 = comparand -  ;
                mkcItQedFqc = Interlocked.CompareExchange<EventHandler>(ref this.MkcItQedFqc, handler3, comparand);
                if (ReferenceEquals(mkcItQedFqc, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void evVItDobH1Z()
        {
            if (!this.B9kItfqDT2G && (this.MkcItQedFqc != null))
            {
                this.MkcItQedFqc(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnKeyDown(KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Enter)
            {
                this.evVItDobH1Z();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSelectedIndexChanged(EventArgs  )
        {
            this.evVItDobH1Z();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void uxuIt0K2aJo(EventHandler  )
        {
            EventHandler mkcItQedFqc = this.MkcItQedFqc;
            while (true)
            {
                EventHandler comparand = mkcItQedFqc;
                EventHandler handler3 = comparand +  ;
                mkcItQedFqc = Interlocked.CompareExchange<EventHandler>(ref this.MkcItQedFqc, handler3, comparand);
                if (ReferenceEquals(mkcItQedFqc, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Y4NItFLUouU()
        {
            this.B9kItfqDT2G = true;
            this.Text = Converter.DecreasePrecision(this.PYDItxfjtIF, 2).ToString();
            this.B9kItfqDT2G = false;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public float FontSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.PYDItxfjtIF = Converter.StringToFloat(this.Text, true);
                this.Y4NItFLUouU();
                return this.PYDItxfjtIF;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.PYDItxfjtIF = value;
                this.Y4NItFLUouU();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ComboBox.ObjectCollection vSWItmjy2bb =>
            base.Items;
    }
}

