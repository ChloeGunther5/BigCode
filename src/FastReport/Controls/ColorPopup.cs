namespace FastReport.Controls
{
    using sHZgydFFpcVFwmPoG43;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class ColorPopup : PopupWindow
    {
        private kDR2yCFaKftNAOhLExh sqhhzUW8L0;
        private EventHandler kh4FZsIAXM;

        public event EventHandler ColorSelected
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.kh4FZsIAXM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kh4FZsIAXM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.kh4FZsIAXM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kh4FZsIAXM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColorPopup(Form ownerForm) : base(ownerForm)
        {
            this.sqhhzUW8L0 = new kDR2yCFaKftNAOhLExh();
            base.Controls.Add(this.sqhhzUW8L0);
            this.Font = ownerForm.Font;
            base.ClientSize = this.sqhhzUW8L0.Size;
            this.BackColor = SystemColors.Window;
            this.sqhhzUW8L0.pEAIAFmZBBY(new EventHandler(this.H6UhJjtfAi));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H6UhJjtfAi(object  , EventArgs  )
        {
            base.Close();
            if (this.kh4FZsIAXM != null)
            {
                this.kh4FZsIAXM(this, EventArgs.Empty);
            }
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sqhhzUW8L0.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sqhhzUW8L0.Color = value;
        }
    }
}

