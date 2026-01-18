namespace k01rTqPaeODlWNc6eA0
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class RHPTV8P0PZBRdlxcxpO : ComboBox
    {
        private float NGS2vdRUAM8;
        private float[] sAp2v6qq5lE = new float[] { 0.25f, 0.5f, 1f, 1.5f, 2f, 3f, 4f, 6f };
        private EventHandler Iy52vBeiGWO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RHPTV8P0PZBRdlxcxpO()
        {
            string[] items = new string[] { "0.25", "0.5", "1", "1.5", "2", "3", "4", "6" };
            this.oNQ2v0laiop.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Hvh2vxo72iU(EventHandler  )
        {
            EventHandler objA = this.Iy52vBeiGWO;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Iy52vBeiGWO, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kQT2vfNOTRl(EventHandler  )
        {
            EventHandler objA = this.Iy52vBeiGWO;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Iy52vBeiGWO, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnKeyDown(KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Enter)
            {
                float lineWidth = this.LineWidth;
                this.SBr2vaStLyF();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSelectedIndexChanged(EventArgs  )
        {
            base.OnSelectedIndexChanged( );
            this.SBr2vaStLyF();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SBr2vaStLyF()
        {
            if (this.Iy52vBeiGWO != null)
            {
                this.Iy52vBeiGWO(this, EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ComboBox.ObjectCollection oNQ2v0laiop =>
            base.Items;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float LineWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                string text = this.Text;
                if (text.StartsWith("."))
                {
                    text = "0" + text;
                }
                float num = string.IsNullOrEmpty(text) ? 0f : Converter.StringToFloat(text);
                this.LineWidth = num;
                return num;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.NGS2vdRUAM8 = value;
                bool flag = false;
                int index = 0;
                while (true)
                {
                    if (index < this.sAp2v6qq5lE.Length)
                    {
                        if (Math.Abs((float) (value - this.sAp2v6qq5lE[index])) >= 0.0001)
                        {
                            index++;
                            continue;
                        }
                        this.Text = (string) this.oNQ2v0laiop[index];
                        flag = true;
                    }
                    if (!flag)
                    {
                        this.Text = Converter.DecreasePrecision(this.NGS2vdRUAM8, 3).ToString();
                    }
                    return;
                }
            }
        }
    }
}

