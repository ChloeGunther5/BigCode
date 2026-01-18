namespace CkeHYmJCjF0ldaAxpZO
{
    using A8Vv036RDpuGGpRGJEH;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Matrix;
    using FastReport.Utils;
    using fQxjSIWUMjA4tEx2YHw;
    using System;
    using System.Runtime.CompilerServices;

    internal class dReV28Jc8CZoomxUnfi : uNTvJS62tMk1I7lRRCs
    {
        private ButtonItem SfLILBFaStK;
        private ButtonItem QpeILyClbKs;
        private ButtonItem PWTILuc0loE;
        private ButtonItem TgoILrDFAVY;
        private ButtonItem x43ILcclnua;
        private ButtonItem jaVILJgL4Wc;
        private ButtonItem LBVILzqnAfI;
        private ButtonItem sPpITZJ6LkK;
        private ButtonItem WuQIT2E5FKL;
        private ButtonItem QNHITIFj1VV;
        private ButtonItem lb6ITgm4rKN;
        private ButtonItem Je6ITV05OIX;
        private ButtonItem DVlITo3e2So;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public dReV28Jc8CZoomxUnfi(MatrixObject  , vXjD3vWMEpN7nf6G2qJ  , MatrixDescriptor  ) : base( ,  ,  )
        {
            MyRes res = new MyRes("Forms,TotalEditor");
            this.SfLILBFaStK = base.Of728OLOuQA(Res.GetImage(0x84), Res.Get("ComponentMenu,MatrixCell,Function"), null);
            this.QpeILyClbKs = base.Of728OLOuQA(null, Res.Get("Misc,None"), new EventHandler(this.xahILdHbNMn));
            this.QpeILyClbKs.set_AutoCheckOnClick(true);
            this.QpeILyClbKs.set_Tag(MatrixAggregateFunction.None);
            this.PWTILuc0loE = base.Of728OLOuQA(null, res.Get("Sum"), new EventHandler(this.xahILdHbNMn));
            this.PWTILuc0loE.set_AutoCheckOnClick(true);
            this.PWTILuc0loE.set_Tag(MatrixAggregateFunction.Sum);
            this.TgoILrDFAVY = base.Of728OLOuQA(null, res.Get("Min"), new EventHandler(this.xahILdHbNMn));
            this.TgoILrDFAVY.set_AutoCheckOnClick(true);
            this.TgoILrDFAVY.set_Tag(MatrixAggregateFunction.Min);
            this.x43ILcclnua = base.Of728OLOuQA(null, res.Get("Max"), new EventHandler(this.xahILdHbNMn));
            this.x43ILcclnua.set_AutoCheckOnClick(true);
            this.x43ILcclnua.set_Tag(MatrixAggregateFunction.Max);
            this.jaVILJgL4Wc = base.Of728OLOuQA(null, res.Get("Avg"), new EventHandler(this.xahILdHbNMn));
            this.jaVILJgL4Wc.set_AutoCheckOnClick(true);
            this.jaVILJgL4Wc.set_Tag(MatrixAggregateFunction.Avg);
            this.LBVILzqnAfI = base.Of728OLOuQA(null, res.Get("Count"), new EventHandler(this.xahILdHbNMn));
            this.LBVILzqnAfI.set_AutoCheckOnClick(true);
            this.LBVILzqnAfI.set_Tag(MatrixAggregateFunction.Count);
            this.sPpITZJ6LkK = base.Of728OLOuQA(null, res.Get("Custom"), new EventHandler(this.xahILdHbNMn));
            this.sPpITZJ6LkK.set_AutoCheckOnClick(true);
            this.sPpITZJ6LkK.set_Tag(MatrixAggregateFunction.Custom);
            BaseItem[] itemArray = new BaseItem[] { this.QpeILyClbKs, this.PWTILuc0loE, this.TgoILrDFAVY, this.x43ILcclnua, this.jaVILJgL4Wc, this.LBVILzqnAfI, this.sPpITZJ6LkK };
            this.SfLILBFaStK.get_SubItems().AddRange(itemArray);
            res = new MyRes("ComponentMenu,MatrixCell");
            this.WuQIT2E5FKL = base.Of728OLOuQA(null, res.Get("Percent"), null);
            this.QNHITIFj1VV = base.Of728OLOuQA(null, Res.Get("Misc,None"), new EventHandler(this.UiZIL621fuA));
            this.QNHITIFj1VV.set_AutoCheckOnClick(true);
            this.QNHITIFj1VV.set_Tag(MatrixPercent.None);
            this.lb6ITgm4rKN = base.Of728OLOuQA(null, res.Get("PercentColumnTotal"), new EventHandler(this.UiZIL621fuA));
            this.lb6ITgm4rKN.set_AutoCheckOnClick(true);
            this.lb6ITgm4rKN.set_Tag(MatrixPercent.ColumnTotal);
            this.Je6ITV05OIX = base.Of728OLOuQA(null, res.Get("PercentRowTotal"), new EventHandler(this.UiZIL621fuA));
            this.Je6ITV05OIX.set_AutoCheckOnClick(true);
            this.Je6ITV05OIX.set_Tag(MatrixPercent.RowTotal);
            this.DVlITo3e2So = base.Of728OLOuQA(null, res.Get("PercentGrandTotal"), new EventHandler(this.UiZIL621fuA));
            this.DVlITo3e2So.set_AutoCheckOnClick(true);
            this.DVlITo3e2So.set_Tag(MatrixPercent.GrandTotal);
            BaseItem[] itemArray2 = new BaseItem[] { this.QNHITIFj1VV, this.lb6ITgm4rKN, this.Je6ITV05OIX, this.DVlITo3e2So };
            this.WuQIT2E5FKL.get_SubItems().AddRange(itemArray2);
            int index = base.jA528NtORh5().IndexOf(base.fBK2nAWy3Hr);
            base.jA528NtORh5().Insert(index, this.SfLILBFaStK);
            base.jA528NtORh5().Insert(index + 1, this.WuQIT2E5FKL);
            MatrixAggregateFunction function = (base.lCb25zdgWAN() as MatrixCellDescriptor).Function;
            foreach (BaseItem item in this.SfLILBFaStK.get_SubItems())
            {
                if (((MatrixAggregateFunction) item.get_Tag()) == function)
                {
                    (item as ButtonItem).set_Checked(true);
                    break;
                }
            }
            MatrixPercent percent = (base.lCb25zdgWAN() as MatrixCellDescriptor).Percent;
            foreach (BaseItem item2 in this.WuQIT2E5FKL.get_SubItems())
            {
                if (((MatrixPercent) item2.get_Tag()) == percent)
                {
                    (item2 as ButtonItem).set_Checked(true);
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UiZIL621fuA(object  , EventArgs  )
        {
            MatrixPercent percent = (MatrixPercent) (  as ButtonItem).get_Tag();
            (base.lCb25zdgWAN() as MatrixCellDescriptor).Percent = percent;
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xahILdHbNMn(object  , EventArgs  )
        {
            MatrixAggregateFunction function = (MatrixAggregateFunction) (  as ButtonItem).get_Tag();
            (base.lCb25zdgWAN() as MatrixCellDescriptor).Function = function;
            this.Change();
        }
    }
}

