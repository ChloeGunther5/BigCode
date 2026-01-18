namespace FastReport.Controls
{
    using OPY2nPJf5U9Ht5vxIXu;
    using sHZgydFFpcVFwmPoG43;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class ColorDropDown : ToolStripDropDown
    {
        private ToolStripControlHost YIFI7delfL0;
        private kDR2yCFaKftNAOhLExh uSVI769lRd7;
        private EventHandler kNvI7Bojyhn;

        public event EventHandler ColorSelected
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.kNvI7Bojyhn;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kNvI7Bojyhn, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.kNvI7Bojyhn;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kNvI7Bojyhn, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColorDropDown()
        {
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.uSVI769lRd7 = new kDR2yCFaKftNAOhLExh();
            this.uSVI769lRd7.pEAIAFmZBBY(new EventHandler(this.OG5I7f0c3DB));
            this.YIFI7delfL0 = new ToolStripControlHost(this.uSVI769lRd7);
            this.Items.Add(this.YIFI7delfL0);
            base.Opening += new CancelEventHandler(this.KWtI7QvM4yn);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KWtI7QvM4yn(object  , CancelEventArgs  )
        {
            this.uSVI769lRd7.fXkIAeI1qiv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OG5I7f0c3DB(object  , EventArgs  )
        {
            base.Close();
            if (this.kNvI7Bojyhn != null)
            {
                this.kNvI7Bojyhn(this, EventArgs.Empty);
            }
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uSVI769lRd7.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uSVI769lRd7.Color = value;
        }
    }
}

