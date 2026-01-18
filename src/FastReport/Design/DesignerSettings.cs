namespace FastReport.Design
{
    using AV0UXsdWFMK4ihG2nCV;
    using FastReport;
    using FastReport.Data;
    using FastReport.Design.ImportPlugins.ListAndLabel;
    using FastReport.Design.ImportPlugins.RDL;
    using FastReport.Preview;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using o9XOIddt9ohkZgpgWoh;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using zbdOy6HPjx2ovuB9XIx;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class DesignerSettings
    {
        private System.Drawing.Icon Y4am6MILNU = ResourceLoader.GetIcon("icon16.ico");
        private Font KaEmB5vQQq = FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI();
        private bool F07myNlxdD;
        private string wsbmufEMGA = "";
        private DesignerRestrictions RkdmrgcqCP = new DesignerRestrictions();
        private List<L6b0jHH6NHGfbBMTVaZ> LdTmcEKUUb = new List<L6b0jHH6NHGfbBMTVaZ>();
        private DbConnection URmmJKQfyG;
        private Type XqQmzbZeX1;
        private System.Windows.Forms.ToolStripRenderer RH50ZJcMX3;
        private EventHandler D0F02NS3XM;
        private EventHandler aTM0ItUclD;
        private ReportLoadedEventHandler Yhp0gn7RAw;
        private EventHandler eKM0VEj7iK;
        private ObjectInsertedEventHandler IlR0o9iYJ3;
        private OpenSaveDialogEventHandler PHa0pEn7bQ;
        private OpenSaveDialogEventHandler a7x0YGJBen;
        private OpenSaveReportEventHandler tWn0Ap8G4h;
        private OpenSaveReportEventHandler pcZ0lRMN5n;
        private EventHandler KEO0kwDRCs;
        private FilterConnectionTablesEventHandler pr708eIFQH;
        private CustomQueryBuilderEventHandler zOY05BPcu7;

        public event OpenSaveDialogEventHandler CustomOpenDialog
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                OpenSaveDialogEventHandler objA = this.PHa0pEn7bQ;
                while (true)
                {
                    OpenSaveDialogEventHandler comparand = objA;
                    OpenSaveDialogEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<OpenSaveDialogEventHandler>(ref this.PHa0pEn7bQ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                OpenSaveDialogEventHandler objA = this.PHa0pEn7bQ;
                while (true)
                {
                    OpenSaveDialogEventHandler comparand = objA;
                    OpenSaveDialogEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<OpenSaveDialogEventHandler>(ref this.PHa0pEn7bQ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event OpenSaveReportEventHandler CustomOpenReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                OpenSaveReportEventHandler objA = this.tWn0Ap8G4h;
                while (true)
                {
                    OpenSaveReportEventHandler comparand = objA;
                    OpenSaveReportEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<OpenSaveReportEventHandler>(ref this.tWn0Ap8G4h, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                OpenSaveReportEventHandler objA = this.tWn0Ap8G4h;
                while (true)
                {
                    OpenSaveReportEventHandler comparand = objA;
                    OpenSaveReportEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<OpenSaveReportEventHandler>(ref this.tWn0Ap8G4h, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler CustomPreviewReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.KEO0kwDRCs;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.KEO0kwDRCs, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.KEO0kwDRCs;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.KEO0kwDRCs, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CustomQueryBuilderEventHandler CustomQueryBuilder
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                CustomQueryBuilderEventHandler objA = this.zOY05BPcu7;
                while (true)
                {
                    CustomQueryBuilderEventHandler comparand = objA;
                    CustomQueryBuilderEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<CustomQueryBuilderEventHandler>(ref this.zOY05BPcu7, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                CustomQueryBuilderEventHandler objA = this.zOY05BPcu7;
                while (true)
                {
                    CustomQueryBuilderEventHandler comparand = objA;
                    CustomQueryBuilderEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<CustomQueryBuilderEventHandler>(ref this.zOY05BPcu7, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event OpenSaveDialogEventHandler CustomSaveDialog
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                OpenSaveDialogEventHandler objA = this.a7x0YGJBen;
                while (true)
                {
                    OpenSaveDialogEventHandler comparand = objA;
                    OpenSaveDialogEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<OpenSaveDialogEventHandler>(ref this.a7x0YGJBen, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                OpenSaveDialogEventHandler objA = this.a7x0YGJBen;
                while (true)
                {
                    OpenSaveDialogEventHandler comparand = objA;
                    OpenSaveDialogEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<OpenSaveDialogEventHandler>(ref this.a7x0YGJBen, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event OpenSaveReportEventHandler CustomSaveReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                OpenSaveReportEventHandler objA = this.pcZ0lRMN5n;
                while (true)
                {
                    OpenSaveReportEventHandler comparand = objA;
                    OpenSaveReportEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<OpenSaveReportEventHandler>(ref this.pcZ0lRMN5n, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                OpenSaveReportEventHandler objA = this.pcZ0lRMN5n;
                while (true)
                {
                    OpenSaveReportEventHandler comparand = objA;
                    OpenSaveReportEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<OpenSaveReportEventHandler>(ref this.pcZ0lRMN5n, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler DesignerClosed
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.aTM0ItUclD;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.aTM0ItUclD, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.aTM0ItUclD;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.aTM0ItUclD, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler DesignerLoaded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.D0F02NS3XM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.D0F02NS3XM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.D0F02NS3XM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.D0F02NS3XM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event FilterConnectionTablesEventHandler FilterConnectionTables
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                FilterConnectionTablesEventHandler objA = this.pr708eIFQH;
                while (true)
                {
                    FilterConnectionTablesEventHandler comparand = objA;
                    FilterConnectionTablesEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<FilterConnectionTablesEventHandler>(ref this.pr708eIFQH, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                FilterConnectionTablesEventHandler objA = this.pr708eIFQH;
                while (true)
                {
                    FilterConnectionTablesEventHandler comparand = objA;
                    FilterConnectionTablesEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<FilterConnectionTablesEventHandler>(ref this.pr708eIFQH, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ObjectInsertedEventHandler ObjectInserted
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                ObjectInsertedEventHandler objA = this.IlR0o9iYJ3;
                while (true)
                {
                    ObjectInsertedEventHandler comparand = objA;
                    ObjectInsertedEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<ObjectInsertedEventHandler>(ref this.IlR0o9iYJ3, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                ObjectInsertedEventHandler objA = this.IlR0o9iYJ3;
                while (true)
                {
                    ObjectInsertedEventHandler comparand = objA;
                    ObjectInsertedEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<ObjectInsertedEventHandler>(ref this.IlR0o9iYJ3, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler PageAdded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.eKM0VEj7iK;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.eKM0VEj7iK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.eKM0VEj7iK;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.eKM0VEj7iK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ReportLoadedEventHandler ReportLoaded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                ReportLoadedEventHandler objA = this.Yhp0gn7RAw;
                while (true)
                {
                    ReportLoadedEventHandler comparand = objA;
                    ReportLoadedEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<ReportLoadedEventHandler>(ref this.Yhp0gn7RAw, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                ReportLoadedEventHandler objA = this.Yhp0gn7RAw;
                while (true)
                {
                    ReportLoadedEventHandler comparand = objA;
                    ReportLoadedEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<ReportLoadedEventHandler>(ref this.Yhp0gn7RAw, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddCustomConnection(Type connectionType, string connectionString)
        {
            if (!connectionType.IsSubclassOf(typeof(DataConnectionBase)))
            {
                throw new Exception("The 'connectionType' parameter should be of the 'DataConnectionBase' type.");
            }
            this.LdTmcEKUUb.Add(new L6b0jHH6NHGfbBMTVaZ(connectionType, connectionString));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BEXmDFR1Ph(object  , ObjectInsertedEventArgs  )
        {
            if (this.IlR0o9iYJ3 != null)
            {
                this.IlR0o9iYJ3( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BTlmaXw6E7(object  , OpenSaveReportEventArgs  )
        {
            if (this.tWn0Ap8G4h != null)
            {
                this.tWn0Ap8G4h( ,  );
            }
            else if ( .Data != null)
            {
                ( .Data as ImportPlugin).LoadReport( .Report,  .FileName);
            }
            else
            {
                string str = Path.GetExtension( .FileName).ToLower();
                if ((str == ".rdl") || (str == ".rdlc"))
                {
                    new RDLImportPlugin().LoadReport( .Report,  .FileName);
                }
                else if (str == ".rpt")
                {
                    new ListAndLabelImportPlugin().LoadReport( .Report,  .FileName);
                }
                else if (str == ".repx")
                {
                    new xWT09RdRvk9bZH2VDBE().LoadReport( .Report,  .FileName);
                }
                else
                {
                     .Report.Load( .FileName);
                }
            }
            this.fLsmh00k4b( , new ReportLoadedEventArgs( .Report));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearCustomConnections()
        {
            this.LdTmcEKUUb.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void EpfmFtAfO0(object  , EventArgs  )
        {
            if (this.eKM0VEj7iK != null)
            {
                this.eKM0VEj7iK( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fLsmh00k4b(object  , ReportLoadedEventArgs  )
        {
            if (this.Yhp0gn7RAw != null)
            {
                this.Yhp0gn7RAw( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void gl0mKCZqxM(object  , OpenSaveDialogEventArgs  )
        {
            if (this.a7x0YGJBen != null)
            {
                this.a7x0YGJBen( ,  );
            }
            else
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    string str = Res.Get("FileFilters,Report");
                    str = ( .Designer.ActiveReport.ScriptLanguage != Language.CSharp) ? (str + "|" + Res.Get("FileFilters,VbFile")) : (str + "|" + Res.Get("FileFilters,CsFile"));
                    List<ExportPlugin> list = new List<ExportPlugin>();
                    foreach (IDesignerPlugin plugin in  .Designer.Plugins)
                    {
                        if (plugin is ExportPlugin)
                        {
                            list.Add(plugin as ExportPlugin);
                            str = str + "|" + (plugin as ExportPlugin).Filter;
                        }
                    }
                    dialog.Filter = str;
                    dialog.FileName =  .FileName;
                    dialog.DefaultExt = "frx";
                     .Cancel = dialog.ShowDialog() != DialogResult.OK;
                    string extension = Path.GetExtension(dialog.Filter.Split(new char[] { '|' })[((dialog.FilterIndex - 1) * 2) + 1]);
                     .FileName = Path.ChangeExtension(dialog.FileName, extension);
                    if (dialog.FilterIndex != 1)
                    {
                         .Data = (dialog.FilterIndex <= 2) ? ((object) dialog.FilterIndex) : ((object) list[dialog.FilterIndex - 3]);
                         .E7akzuA5sE(true);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void imnmmDc9CI(object  , OpenSaveReportEventArgs  )
        {
            if (this.pcZ0lRMN5n != null)
            {
                this.pcZ0lRMN5n( ,  );
            }
            else if ( .Data == null)
            {
                 .Report.Save( .FileName);
            }
            else if ( .Data is ExportPlugin)
            {
                ( .Data as ExportPlugin).SaveReport( .Report,  .FileName);
            }
            else
            {
                 .Report.GenerateReportAssembly( .FileName);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void iSOmHQaMdU(object  , CustomQueryBuilderEventArgs  )
        {
            if (this.zOY05BPcu7 != null)
            {
                this.zOY05BPcu7( ,  );
            }
            else
            {
                dcPcHLdCu3uKjnkY2a5 kya = new dcPcHLdCu3uKjnkY2a5( .Connection);
                kya.wubKD0n86d(true);
                if (kya.W3wKwSysU6() == DialogResult.OK)
                {
                     .SQL = kya.kpZKhlqo58();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void iUmmwZDjiH(object  , EventArgs  )
        {
            if (this.aTM0ItUclD != null)
            {
                this.aTM0ItUclD( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kC1m0BGiKR(object  , EventArgs  )
        {
            if (this.KEO0kwDRCs != null)
            {
                this.KEO0kwDRCs( ,  );
            }
            else
            {
                Report report =   as Report;
                PreviewControl preview = report.Preview;
                report.Preview = null;
                try
                {
                    report.ShowPrepared(true, report.Designer.FindForm());
                }
                finally
                {
                    report.Preview = preview;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Type kCxmxPX7B9() => 
            this.XqQmzbZeX1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Lqgmb2nTfK(object  , EventArgs  )
        {
            if (this.D0F02NS3XM != null)
            {
                this.D0F02NS3XM( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void msJmqlWycA(object  , OpenSaveDialogEventArgs  )
        {
            if (this.PHa0pEn7bQ != null)
            {
                this.PHa0pEn7bQ( ,  );
            }
            else
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    List<ImportPlugin> list = new List<ImportPlugin>();
                    string str = Res.Get("FileFilters,Report");
                    foreach (IDesignerPlugin plugin in  .Designer.Plugins)
                    {
                        if (plugin is ImportPlugin)
                        {
                            list.Add(plugin as ImportPlugin);
                            str = str + "|" + (plugin as ImportPlugin).Filter;
                        }
                    }
                    dialog.Filter = str;
                     .Cancel = dialog.ShowDialog() != DialogResult.OK;
                     .FileName = dialog.FileName;
                    if (dialog.FilterIndex != 1)
                    {
                         .Data = list[dialog.FilterIndex - 2];
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void tZJmPri8O8(object  , FilterConnectionTablesEventArgs  )
        {
            if (this.pr708eIFQH != null)
            {
                this.pr708eIFQH( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X3Ome4Xb55()
        {
            this.XqQmzbZeX1 = null;
            if (this.URmmJKQfyG != null)
            {
                List<ObjectInfo> list = new List<ObjectInfo>();
                RegisteredObjects.Objects.EnumItems(list);
                using (List<ObjectInfo>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            ObjectInfo current = enumerator.Current;
                            if ((current.Object == null) || (!current.Object.IsSubclassOf(typeof(DataConnectionBase)) || (current.Object.Name == "MsAccessDataConnection")))
                            {
                                continue;
                            }
                            using (DataConnectionBase base2 = Activator.CreateInstance(current.Object) as DataConnectionBase)
                            {
                                if (base2.GetConnectionType() == this.URmmJKQfyG.GetType())
                                {
                                    this.XqQmzbZeX1 = base2.GetType();
                                    break;
                                }
                            }
                            continue;
                        }
                        throw new Exception(this.URmmJKQfyG.GetType().Name + " connection is not supported.");
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal List<L6b0jHH6NHGfbBMTVaZ> y2MmQiTS7c() => 
            this.LdTmcEKUUb;

        public System.Drawing.Icon Icon
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Y4am6MILNU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Y4am6MILNU = value;
        }

        public Font DefaultFont
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KaEmB5vQQq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KaEmB5vQQq = value;
        }

        [DefaultValue(false)]
        public bool ShowInTaskbar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.F07myNlxdD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.F07myNlxdD = value;
        }

        public DesignerRestrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RkdmrgcqCP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RkdmrgcqCP = value;
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wsbmufEMGA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wsbmufEMGA = value;
        }

        public DbConnection ApplicationConnection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.URmmJKQfyG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                new Report().Dispose();
                this.URmmJKQfyG = value;
                this.X3Ome4Xb55();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.ToolStripRenderer ToolStripRenderer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.RH50ZJcMX3 == null)
                {
                    ProfessionalColorTable professionalColorTable = new ProfessionalColorTable {
                        UseSystemColors = true
                    };
                    this.RH50ZJcMX3 = new ToolStripProfessionalRenderer(professionalColorTable);
                }
                return this.RH50ZJcMX3;
            }
        }
    }
}

