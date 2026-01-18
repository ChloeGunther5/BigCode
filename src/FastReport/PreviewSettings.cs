namespace FastReport
{
    using FastReport.Preview;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class PreviewSettings
    {
        private PreviewButtons y5c2WMdhkgO = PreviewButtons.All;
        private int Rg92WiQvYDO = 50;
        private bool KTx2WSvmEb8;
        private bool v3x2W7JoAg5;
        private System.Drawing.Icon hq82W4XrGpu;
        private string ILh2W1XCINL = "";
        private bool aVq2WOxVea9;
        private bool WXO2WvOdAuv = true;
        private EventHandler UOt2WNOUbun;

        public event EventHandler PreviewOpened
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.UOt2WNOUbun;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.UOt2WNOUbun, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.UOt2WNOUbun;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.UOt2WNOUbun, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void VBg2WXoofpk(PreviewControl  )
        {
            if (this.UOt2WNOUbun != null)
            {
                this.UOt2WNOUbun( , EventArgs.Empty);
            }
        }

        [DefaultValue(0xfff)]
        public PreviewButtons Buttons
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.y5c2WMdhkgO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.y5c2WMdhkgO = value;
        }

        [DefaultValue(50)]
        public int PagesInCache
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rg92WiQvYDO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Rg92WiQvYDO = value;
        }

        [DefaultValue(false)]
        public bool ShowInTaskbar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KTx2WSvmEb8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KTx2WSvmEb8 = value;
        }

        [DefaultValue(false)]
        public bool TopMost
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v3x2W7JoAg5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.v3x2W7JoAg5 = value;
        }

        public System.Drawing.Icon Icon
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.hq82W4XrGpu ??= ResourceLoader.GetIcon("icon16.ico");
                return this.hq82W4XrGpu;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hq82W4XrGpu = value;
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ILh2W1XCINL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ILh2W1XCINL = value;
        }

        [DefaultValue(false)]
        public bool FastScrolling
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aVq2WOxVea9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aVq2WOxVea9 = value;
        }

        [DefaultValue(true)]
        public bool AllowPrintToFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WXO2WvOdAuv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WXO2WvOdAuv = value;
        }
    }
}

