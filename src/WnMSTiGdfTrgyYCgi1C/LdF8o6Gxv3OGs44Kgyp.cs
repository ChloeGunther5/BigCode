namespace WnMSTiGdfTrgyYCgi1C
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Table;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using Rd2JGo6HfZ12LJcaxdF;
    using System;
    using System.Runtime.CompilerServices;

    internal class LdF8o6Gxv3OGs44Kgyp : BXVKn86dbkuXWQQ51oV
    {
        private SelectedObjectCollection VvNIrxHsVb4;
        private TableBase B7QIrfxh7Ft;
        private TableColumn M9WIrQcQde3;
        public ButtonItem B2uIrdJMaYk;
        public ButtonItem eEhIr6CU91a;
        public ButtonItem A6gIrBpORsE;
        public ButtonItem yh9IrybxuXK;
        public ButtonItem DGFIruDIR78;
        public ButtonItem c4KIrrWEvmV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LdF8o6Gxv3OGs44Kgyp(Designer  ) : base( )
        {
            this.VvNIrxHsVb4 = base.Designer.SelectedObjects;
            this.M9WIrQcQde3 = this.VvNIrxHsVb4[0] as TableColumn;
            this.B7QIrfxh7Ft = this.M9WIrQcQde3.Parent as TableBase;
            this.B2uIrdJMaYk = base.Of728OLOuQA(Res.GetImage(220), Res.Get("ComponentMenu,TableColumn,InsertToLeft"), new EventHandler(this.sReIrKIr98U));
            this.eEhIr6CU91a = base.Of728OLOuQA(Res.GetImage(0xdd), Res.Get("ComponentMenu,TableColumn,InsertToRight"), new EventHandler(this.kHsIraPQPm0));
            this.A6gIrBpORsE = base.Of728OLOuQA(null, Res.Get("ComponentMenu,TableRow,AutoSize"), new EventHandler(this.AMqIrm5aT3m));
            this.A6gIrBpORsE.set_BeginGroup(true);
            this.A6gIrBpORsE.set_AutoCheckOnClick(true);
            this.yh9IrybxuXK = base.Of728OLOuQA(Res.GetImage(5), Res.Get("Designer,Menu,Edit,Cut"), new EventHandler(this.URSIr0uY360));
            this.yh9IrybxuXK.set_BeginGroup(true);
            this.DGFIruDIR78 = base.Of728OLOuQA(Res.GetImage(7), Res.Get("Designer,Menu,Edit,Paste"), new EventHandler(this.nWDIrPrKi5q));
            this.c4KIrrWEvmV = base.Of728OLOuQA(Res.GetImage(0x33), Res.Get("Designer,Menu,Edit,Delete"), new EventHandler(this.qswIrHb4IoO));
            this.A6gIrBpORsE.set_Checked(this.M9WIrQcQde3.AutoSize);
            this.yh9IrybxuXK.set_Enabled(this.B7QIrfxh7Ft.Columns.Count > 1);
            this.DGFIruDIR78.set_Enabled(this.B7QIrfxh7Ft.Clipboard.vtuIQkkdPAr());
            this.c4KIrrWEvmV.set_Enabled(this.B7QIrfxh7Ft.Columns.Count > 1);
            BaseItem[] itemArray = new BaseItem[] { this.B2uIrdJMaYk, this.eEhIr6CU91a, this.A6gIrBpORsE, this.yh9IrybxuXK, this.DGFIruDIR78, this.c4KIrrWEvmV };
            base.jA528NtORh5().AddRange(itemArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AMqIrm5aT3m(object  , EventArgs  )
        {
            for (int i = 0; i < this.VvNIrxHsVb4.Count; i++)
            {
                (this.VvNIrxHsVb4[i] as TableColumn).AutoSize = this.A6gIrBpORsE.get_Checked();
            }
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kHsIraPQPm0(object  , EventArgs  )
        {
            TableColumn column = new TableColumn();
            this.B7QIrfxh7Ft.Columns.Insert(this.B7QIrfxh7Ft.Columns.IndexOf(this.M9WIrQcQde3) + 1, column);
            this.B7QIrfxh7Ft.CreateUniqueNames();
            this.VvNIrxHsVb4.Clear();
            this.VvNIrxHsVb4.Add(column);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nWDIrPrKi5q(object  , EventArgs  )
        {
            this.B7QIrfxh7Ft.Clipboard.eINIQVllNio(this.B7QIrfxh7Ft.Columns.IndexOf(this.M9WIrQcQde3));
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qswIrHb4IoO(object  , EventArgs  )
        {
            for (int i = 0; i < this.VvNIrxHsVb4.Count; i++)
            {
                TableColumn column = this.VvNIrxHsVb4[i] as TableColumn;
                if (column != null)
                {
                    if (column.IsAncestor)
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,DeleteAncestor"), column.Name));
                        break;
                    }
                    this.B7QIrfxh7Ft.Columns.Remove(column);
                }
            }
            this.VvNIrxHsVb4.Clear();
            this.VvNIrxHsVb4.Add(this.B7QIrfxh7Ft);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sReIrKIr98U(object  , EventArgs  )
        {
            TableColumn column = new TableColumn();
            this.B7QIrfxh7Ft.Columns.Insert(this.B7QIrfxh7Ft.Columns.IndexOf(this.M9WIrQcQde3), column);
            this.B7QIrfxh7Ft.CreateUniqueNames();
            this.VvNIrxHsVb4.Clear();
            this.VvNIrxHsVb4.Add(column);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void URSIr0uY360(object  , EventArgs  )
        {
            TableColumn[] columnArray = new TableColumn[this.VvNIrxHsVb4.Count];
            for (int i = 0; i < this.VvNIrxHsVb4.Count; i++)
            {
                columnArray[i] = this.VvNIrxHsVb4[i] as TableColumn;
            }
            this.B7QIrfxh7Ft.Clipboard.SR7IQgkotyR(columnArray);
            this.VvNIrxHsVb4.Clear();
            this.VvNIrxHsVb4.Add(this.B7QIrfxh7Ft);
            this.Change();
        }
    }
}

