namespace QXmWgeFp0JGphHnfeiP
{
    using FastReport.Controls;
    using lWK9KuxX6UKv7c60LPh;
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class PRTVLMF9jX1efuFNKDb : PopupWindow
    {
        private mR6XbJxrKImbvfsknCI KcCI8LaGRLt;
        private EventHandler J90I8TjYAFv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PRTVLMF9jX1efuFNKDb(Form  ) : base( )
        {
            this.KcCI8LaGRLt = new mR6XbJxrKImbvfsknCI();
            this.KcCI8LaGRLt.pKKOOlt47O(false);
            this.KcCI8LaGRLt.lqpOsLoT6b(new EventHandler(this.t2EI873E39T));
            base.Controls.Add(this.KcCI8LaGRLt);
            this.Font =  .Font;
            base.ClientSize = this.KcCI8LaGRLt.Size;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rrgI8vEpN1G(EventHandler  )
        {
            EventHandler objA = this.J90I8TjYAFv;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.J90I8TjYAFv, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t2EI873E39T(object  , EventArgs  )
        {
            if (this.J90I8TjYAFv != null)
            {
                this.J90I8TjYAFv(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void tPkI8OlywS6(EventHandler  )
        {
            EventHandler objA = this.J90I8TjYAFv;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.J90I8TjYAFv, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KcCI8LaGRLt.Angle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KcCI8LaGRLt.Angle = value;
        }
    }
}

