namespace FastReport.Table
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using mEWX3Ja6HnAqYtfZkAZ;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using vo6wovJWAxRBhuXDlQX;
    using vTHKI5d3RbC2JAY2jeI;
    using WnMSTiGdfTrgyYCgi1C;
    using WPBPXjREJVmPlFSaOKP;

    public class TableObject : TableBase
    {
        private string qWMIlY6aLdE = "";
        private AVGxDeRZcuTCNidnaFk a1UIlARqWMu;
        private bool kimIllJh3Yq;
        private bool yc2Ilk9USgp;
        private TableCell XqQIl8xkI0K;
        private bool fLmIl5tSRTo = true;
        private EventHandler XKhIlnIF8wZ;

        public event EventHandler ManualBuild
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.XKhIlnIF8wZ;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XKhIlnIF8wZ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.XKhIlnIF8wZ;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.XKhIlnIF8wZ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool anoIloZoTWc() => 
            !string.IsNullOrEmpty(this.ManualBuildEvent) || !ReferenceEquals(this.XKhIlnIF8wZ, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            TableObject obj2 = source as TableObject;
            this.ManualBuildEvent = obj2.ManualBuildEvent;
            this.ManualBuildAutoSpans = obj2.ManualBuildAutoSpans;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            if (this.XqQIl8xkI0K != null)
            {
                this.XqQIl8xkI0K.DrawDragAcceptFrame(e, Color.Silver);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override ContextMenuBar GetCellContextMenu(TableCell cell) => 
            new tU1YjBJRjkg76Z5AsbR(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SmartTagBase GetCellSmartTag(TableCell cell) => 
            new kvKLytdI5jB0LHNhPeY(cell);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override ContextMenuBar GetColumnContextMenu(TableColumn column) => 
            new LdF8o6Gxv3OGs44Kgyp(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string GetCustomScript()
        {
            string str = "";
            string[] strArray2 = new string[] { "Sum", "Min", "Max", "Avg", "Count" };
            foreach (string str2 in strArray2)
            {
                str = str + this.nbrIlVEgXDI(str2);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!this.anoIloZoTWc())
            {
                int num = 0;
                while (num < base.Rows.Count)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= base.Columns.Count)
                        {
                            num++;
                            break;
                        }
                        base[num2, num].GetData();
                        num2++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override ContextMenuBar GetRowContextMenu(TableRow row) => 
            new eZxSMBaH3GL3mC8Rv4m(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void HandleCellDoubleClick(TableCell cell)
        {
            if (!cell.HasRestriction(Restrictions.DontEdit) && cell.InvokeEditor())
            {
                base.Report.Designer.SetModified(this, "Change");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragDrop(FRMouseEventArgs e)
        {
            this.XqQIl8xkI0K.Text = (e.DragSource as TextObject).Text;
            this.XqQIl8xkI0K = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragOver(FRMouseEventArgs e)
        {
            this.XqQIl8xkI0K = null;
            if (e.DragSource is TextObject)
            {
                int num = 0;
                while (num < base.Rows.Count)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 < base.Columns.Count)
                        {
                            TableCell cell = base[num2, num];
                            if (base.N9128DmGeAF(cell) || !cell.PointInObject(new PointF(e.X, e.Y)))
                            {
                                num2++;
                                continue;
                            }
                            this.XqQIl8xkI0K = cell;
                            e.Handled = true;
                        }
                        num++;
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string nbrIlVEgXDI(string  )
        {
            string str = "";
            switch (base.Report.ScriptLanguage)
            {
                case Language.CSharp:
                {
                    string[] strArray = new string[] { "    private object ",  , "(TableCell cell)\r\n    {\r\n      return cell.Table.",  , "(cell);\r\n    }\r\n\r\n" };
                    str = string.Concat(strArray);
                    break;
                }
                case Language.Vb:
                {
                    string[] strArray2 = new string[] { "    Private Function ",  , "(ByVal cell As TableCell) As Object\r\n      Return cell.Table.",  , "(cell)\r\n    End Function\r\n\r\n" };
                    str = string.Concat(strArray2);
                    break;
                }
                default:
                    break;
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnManualBuild(EventArgs e)
        {
            if (this.XKhIlnIF8wZ != null)
            {
                this.XKhIlnIF8wZ(this, e);
            }
            base.InvokeEvent(this.ManualBuildEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PageBreak()
        {
            if (!this.anoIloZoTWc())
            {
                throw new TableManualBuildException();
            }
            this.a1UIlARqWMu.nbiImCmHtyV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintColumn(int index)
        {
            if (!this.anoIloZoTWc())
            {
                throw new TableManualBuildException();
            }
            this.a1UIlARqWMu.ATaImR2omw4(index);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintColumns()
        {
            for (int i = 0; i < base.Columns.Count; i++)
            {
                this.PrintColumn(i);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintColumns(int[] indices)
        {
            foreach (int num in indices)
            {
                this.PrintColumn(num);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintRow(int index)
        {
            if (!this.anoIloZoTWc())
            {
                throw new TableManualBuildException();
            }
            this.a1UIlARqWMu.c7OImt7auVV(index);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintRows()
        {
            for (int i = 0; i < base.Rows.Count; i++)
            {
                this.PrintRow(i);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintRows(int[] indices)
        {
            foreach (int num in indices)
            {
                this.PrintRow(num);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            BandBase parent = base.Parent as BandBase;
            if (!this.yc2Ilk9USgp)
            {
                if (!this.anoIloZoTWc())
                {
                    base.RestoreState();
                }
                else
                {
                    if (parent != null)
                    {
                        parent.AfterPrint -= new EventHandler(base.ResultTable.IfrgShnUDc4);
                    }
                    this.a1UIlARqWMu = null;
                    base.ResultTable.Dispose();
                    base.Hm528e0K0wD(null);
                    this.Visible = this.kimIllJh3Yq;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            this.kimIllJh3Yq = this.Visible;
            BandBase parent = base.Parent as BandBase;
            this.yc2Ilk9USgp = !this.Visible || ((parent != null) && !parent.Visible);
            if (!this.yc2Ilk9USgp)
            {
                if (!this.anoIloZoTWc())
                {
                    base.SaveState();
                }
                else
                {
                    base.Hm528e0K0wD(new TableResult());
                    base.ResultTable.Assign(this);
                    base.ResultTable.SetReport(base.Report);
                    this.a1UIlARqWMu = new AVGxDeRZcuTCNidnaFk(this, base.ResultTable);
                    this.Visible = false;
                    if (parent != null)
                    {
                        parent.Height = this.Top;
                        parent.CanGrow = false;
                        parent.CanShrink = false;
                        parent.AfterPrint += new EventHandler(base.ResultTable.IfrgShnUDc4);
                    }
                    this.OnManualBuild(EventArgs.Empty);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            TableObject diffObject = writer.DiffObject as TableObject;
            base.Serialize(writer);
            if (this.ManualBuildEvent != diffObject.ManualBuildEvent)
            {
                writer.WriteStr("ManualBuildEvent", this.ManualBuildEvent);
            }
            if (this.ManualBuildAutoSpans != diffObject.ManualBuildAutoSpans)
            {
                writer.WriteBool("ManualBuildAutoSpans", this.ManualBuildAutoSpans);
            }
        }

        [Category("Build")]
        public string ManualBuildEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qWMIlY6aLdE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qWMIlY6aLdE = value;
        }

        [DefaultValue(true), Category("Build")]
        public bool ManualBuildAutoSpans
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fLmIl5tSRTo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fLmIl5tSRTo = value;
        }

        public override int ColumnCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ColumnCount;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.ColumnCount = value;
                base.CreateUniqueNames();
            }
        }

        public override int RowCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.RowCount;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.RowCount = value;
                base.CreateUniqueNames();
            }
        }
    }
}

