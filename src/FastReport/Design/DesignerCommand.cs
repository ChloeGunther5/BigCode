namespace FastReport.Design
{
    using d6s1DrHbJD27dn2iZDF;
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public class DesignerCommand
    {
        private FastReport.Design.Designer kyPIFLDDdpY;
        private object IDfIFTZyGA0;
        private EventHandler WxyIFsmMYgE;

        public event EventHandler CustomAction
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler wxyIFsmMYgE = this.WxyIFsmMYgE;
                while (true)
                {
                    EventHandler comparand = wxyIFsmMYgE;
                    EventHandler handler3 = comparand + value;
                    wxyIFsmMYgE = Interlocked.CompareExchange<EventHandler>(ref this.WxyIFsmMYgE, handler3, comparand);
                    if (ReferenceEquals(wxyIFsmMYgE, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler wxyIFsmMYgE = this.WxyIFsmMYgE;
                while (true)
                {
                    EventHandler comparand = wxyIFsmMYgE;
                    EventHandler handler3 = comparand - value;
                    wxyIFsmMYgE = Interlocked.CompareExchange<EventHandler>(ref this.WxyIFsmMYgE, handler3, comparand);
                    if (ReferenceEquals(wxyIFsmMYgE, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DesignerCommand(FastReport.Design.Designer designer)
        {
            this.kyPIFLDDdpY = designer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Report avoIFMTCwiT() => 
            this.Designer.ActiveReport;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void CkOIFnZEIld(string  )
        {
            this.Designer.SetModified(this.IDfIFTZyGA0,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool GetEnabled() => 
            true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectedObjectCollection iBIIF1EP8MK() => 
            this.Designer.SelectedObjects;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Invoke()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Invoke(object sender, EventArgs e)
        {
            if (this.WxyIFsmMYgE != null)
            {
                this.WxyIFsmMYgE(this.Designer, e);
            }
            else
            {
                this.IDfIFTZyGA0 = sender;
                this.Invoke();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal w33GJAHjonATNbX9poH XIEIFSiCiiU() => 
            this.Designer.hAp27oTompN();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectedReportComponents Yq0IFvZJLdX() => 
            this.Designer.SelectedReportComponents;

        internal FastReport.Design.Designer Designer =>
            this.kyPIFLDDdpY;

        internal DesignerRestrictions Restrictions =>
            this.Designer.Restrictions;

        public bool Enabled =>
            this.GetEnabled();
    }
}

