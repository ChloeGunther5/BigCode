namespace FastReport
{
    using FastReport.Data;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using OtXNUS6Bm2E8Gonbpyf;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Threading;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class ReportSettings
    {
        private Language Gmo23zKmS6j;
        private FastReport.DefaultPaperSize RrV2WZCTJJn;
        private nqkyEh6e4R7g0DgGR3R qwF2W25L5v5;
        private bool f1U2WIPGbcX = true;
        private bool kVK2WgCw4av;
        private bool lR32WVUj1cJ = true;
        private EventHandler awZ2WoPRW2e;
        private EventHandler sdu2WpIAEXY;
        private EventHandler zNR2WYedSpn;
        private ProgressEventHandler amJ2WAbWBwZ;
        private DatabaseLoginEventHandler hu02WlhMGGg;
        private AfterDatabaseLoginEventHandler AR52Wku6uQ6;
        private FilterPropertiesEventHandler kbV2W8efq1f;
        private GetPropertyKindEventHandler Frs2W5Z7VjD;
        private GetTypeInstanceEventHandler xdP2WnFcF7S;

        public event AfterDatabaseLoginEventHandler AfterDatabaseLogin
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                AfterDatabaseLoginEventHandler objA = this.AR52Wku6uQ6;
                while (true)
                {
                    AfterDatabaseLoginEventHandler comparand = objA;
                    AfterDatabaseLoginEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<AfterDatabaseLoginEventHandler>(ref this.AR52Wku6uQ6, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                AfterDatabaseLoginEventHandler objA = this.AR52Wku6uQ6;
                while (true)
                {
                    AfterDatabaseLoginEventHandler comparand = objA;
                    AfterDatabaseLoginEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<AfterDatabaseLoginEventHandler>(ref this.AR52Wku6uQ6, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event DatabaseLoginEventHandler DatabaseLogin
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                DatabaseLoginEventHandler objA = this.hu02WlhMGGg;
                while (true)
                {
                    DatabaseLoginEventHandler comparand = objA;
                    DatabaseLoginEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<DatabaseLoginEventHandler>(ref this.hu02WlhMGGg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                DatabaseLoginEventHandler objA = this.hu02WlhMGGg;
                while (true)
                {
                    DatabaseLoginEventHandler comparand = objA;
                    DatabaseLoginEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<DatabaseLoginEventHandler>(ref this.hu02WlhMGGg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event FilterPropertiesEventHandler FilterBusinessObjectProperties
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                FilterPropertiesEventHandler objA = this.kbV2W8efq1f;
                while (true)
                {
                    FilterPropertiesEventHandler comparand = objA;
                    FilterPropertiesEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<FilterPropertiesEventHandler>(ref this.kbV2W8efq1f, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                FilterPropertiesEventHandler objA = this.kbV2W8efq1f;
                while (true)
                {
                    FilterPropertiesEventHandler comparand = objA;
                    FilterPropertiesEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<FilterPropertiesEventHandler>(ref this.kbV2W8efq1f, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler FinishProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.sdu2WpIAEXY;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.sdu2WpIAEXY, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.sdu2WpIAEXY;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.sdu2WpIAEXY, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event GetPropertyKindEventHandler GetBusinessObjectPropertyKind
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                GetPropertyKindEventHandler objA = this.Frs2W5Z7VjD;
                while (true)
                {
                    GetPropertyKindEventHandler comparand = objA;
                    GetPropertyKindEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<GetPropertyKindEventHandler>(ref this.Frs2W5Z7VjD, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                GetPropertyKindEventHandler objA = this.Frs2W5Z7VjD;
                while (true)
                {
                    GetPropertyKindEventHandler comparand = objA;
                    GetPropertyKindEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<GetPropertyKindEventHandler>(ref this.Frs2W5Z7VjD, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event GetTypeInstanceEventHandler GetBusinessObjectTypeInstance
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                GetTypeInstanceEventHandler objA = this.xdP2WnFcF7S;
                while (true)
                {
                    GetTypeInstanceEventHandler comparand = objA;
                    GetTypeInstanceEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<GetTypeInstanceEventHandler>(ref this.xdP2WnFcF7S, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                GetTypeInstanceEventHandler objA = this.xdP2WnFcF7S;
                while (true)
                {
                    GetTypeInstanceEventHandler comparand = objA;
                    GetTypeInstanceEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<GetTypeInstanceEventHandler>(ref this.xdP2WnFcF7S, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ProgressEventHandler Progress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                ProgressEventHandler objA = this.amJ2WAbWBwZ;
                while (true)
                {
                    ProgressEventHandler comparand = objA;
                    ProgressEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<ProgressEventHandler>(ref this.amJ2WAbWBwZ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                ProgressEventHandler objA = this.amJ2WAbWBwZ;
                while (true)
                {
                    ProgressEventHandler comparand = objA;
                    ProgressEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<ProgressEventHandler>(ref this.amJ2WAbWBwZ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ReportPrinted
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.zNR2WYedSpn;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.zNR2WYedSpn, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.zNR2WYedSpn;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.zNR2WYedSpn, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler StartProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.awZ2WoPRW2e;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.awZ2WoPRW2e, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.awZ2WoPRW2e;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.awZ2WoPRW2e, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void B8T23BDWWte(object  )
        {
            if (this.zNR2WYedSpn != null)
            {
                this.zNR2WYedSpn( , EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void cNx23ugU3PT(DataConnectionBase  , AfterDatabaseLoginEventArgs  )
        {
            if (this.AR52Wku6uQ6 != null)
            {
                this.AR52Wku6uQ6( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Di123fOTEjW(Report  )
        {
            this.qwF2W25L5v5 = null;
             .CHNgM9nyvCB(false);
            if (this.ShowProgress)
            {
                if (this.awZ2WoPRW2e != null)
                {
                    this.awZ2WoPRW2e( , EventArgs.Empty);
                }
                else
                {
                    this.qwF2W25L5v5 = new nqkyEh6e4R7g0DgGR3R( );
                    this.qwF2W25L5v5.hO32X93rpLv(Res.Get("Messages,PreparingData"));
                    this.qwF2W25L5v5.Show();
                    this.qwF2W25L5v5.Refresh();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void H7f23rYliBp(object  , FilterPropertiesEventArgs  )
        {
            if (this.kbV2W8efq1f != null)
            {
                this.kbV2W8efq1f( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void lwx23QJClUv(Report  )
        {
            if (this.ShowProgress)
            {
                if (this.sdu2WpIAEXY != null)
                {
                    this.sdu2WpIAEXY( , EventArgs.Empty);
                }
                else if (this.qwF2W25L5v5 != null)
                {
                    this.qwF2W25L5v5.Close();
                    this.qwF2W25L5v5.Dispose();
                    this.qwF2W25L5v5 = null;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MoS236G2jHZ(Report  , string  , int  , int  )
        {
            if (this.ShowProgress)
            {
                if (this.amJ2WAbWBwZ != null)
                {
                    this.amJ2WAbWBwZ( , new ProgressEventArgs( ,  ,  ));
                }
                else if (this.qwF2W25L5v5 != null)
                {
                    this.qwF2W25L5v5.hO32X93rpLv( );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ohy23Jagw3S(object  , GetTypeInstanceEventArgs  )
        {
            if (this.xdP2WnFcF7S != null)
            {
                this.xdP2WnFcF7S( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void r8523ctEZk5(object  , GetPropertyKindEventArgs  )
        {
            if (this.Frs2W5Z7VjD != null)
            {
                this.Frs2W5Z7VjD( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void s4q23deTZ5J(Report  , string  )
        {
            this.MoS236G2jHZ( ,  , 0, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vSY23yZUgRO(DataConnectionBase  , DatabaseLoginEventArgs  )
        {
            if ((Config.DesignerSettings.ApplicationConnection != null) && ( .GetType() == Config.DesignerSettings.kCxmxPX7B9()))
            {
                 .ConnectionString = Config.DesignerSettings.ApplicationConnection.ConnectionString;
            }
            if (this.hu02WlhMGGg != null)
            {
                this.hu02WlhMGGg( ,  );
            }
        }

        [DefaultValue(0)]
        public Language DefaultLanguage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Gmo23zKmS6j;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Gmo23zKmS6j = value;
        }

        [DefaultValue(0)]
        public FastReport.DefaultPaperSize DefaultPaperSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RrV2WZCTJJn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RrV2WZCTJJn = value;
        }

        [DefaultValue(true)]
        public bool ShowProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.f1U2WIPGbcX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.f1U2WIPGbcX = value;
        }

        [DefaultValue(false)]
        public bool ShowPerformance
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kVK2WgCw4av;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kVK2WgCw4av = value;
        }

        [DefaultValue(true)]
        public bool UsePropValuesToDiscoverBO
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lR32WVUj1cJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lR32WVUj1cJ = value;
        }
    }
}

