namespace sT8SXwaetHwk64gAXUy
{
    using FastReport.Controls;
    using jK4kqOayGYFT01pJARp;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using X1r4pCa74JV5KtselWH;

    internal class kHT3NTavs05fg1IdI4M : IMessageFilter
    {
        private MiigmwaGDPqNvClUgpJ mgCIZxU8gIk;
        private Form sU3IZf3k1vD;
        private fQAHkyaTIxnYJW2Rusd vghIZQmRnRC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public kHT3NTavs05fg1IdI4M(fQAHkyaTIxnYJW2Rusd  )
        {
            this.vghIZQmRnRC =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EIKIZ05cZZp(MiigmwaGDPqNvClUgpJ  )
        {
            MiigmwaGDPqNvClUgpJ objA = this.mgCIZxU8gIk;
            while (true)
            {
                MiigmwaGDPqNvClUgpJ comparand = objA;
                MiigmwaGDPqNvClUgpJ pj3 = comparand +  ;
                objA = Interlocked.CompareExchange<MiigmwaGDPqNvClUgpJ>(ref this.mgCIZxU8gIk, pj3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void f6SIZPWocig(MiigmwaGDPqNvClUgpJ  )
        {
            MiigmwaGDPqNvClUgpJ objA = this.mgCIZxU8gIk;
            while (true)
            {
                MiigmwaGDPqNvClUgpJ comparand = objA;
                MiigmwaGDPqNvClUgpJ pj3 = comparand -  ;
                objA = Interlocked.CompareExchange<MiigmwaGDPqNvClUgpJ>(ref this.mgCIZxU8gIk, pj3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void iluIZa5RrNj(Form  )
        {
            this.sU3IZf3k1vD =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LFVIZq8SdOf()
        {
            Point position = Cursor.Position;
            if (!this.sU3IZf3k1vD.Bounds.Contains(position))
            {
                this.OnCancelPopup(new PopupCancelEventArgs(this.sU3IZf3k1vD, position));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Form lrMIZKjOpgc() => 
            this.sU3IZf3k1vD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void OnCancelPopup(PopupCancelEventArgs  )
        {
            if (this.mgCIZxU8gIk != null)
            {
                this.mgCIZxU8gIk(this,  );
            }
            if (! .Cancel)
            {
                this.vghIZQmRnRC.DG8IZtk7EBM();
                this.sU3IZf3k1vD = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool PreFilterMessage(ref Message  )
        {
            if (this.sU3IZf3k1vD != null)
            {
                int msg =  .Msg;
                if (msg > 0xa7)
                {
                    if ((msg != 0x201) && ((msg != 0x204) && (msg != 0x207)))
                    {
                        goto TR_0000;
                    }
                }
                else if ((msg != 0xa1) && ((msg != 0xa4) && (msg != 0xa7)))
                {
                    goto TR_0000;
                }
                this.LFVIZq8SdOf();
            }
        TR_0000:
            return false;
        }
    }
}

