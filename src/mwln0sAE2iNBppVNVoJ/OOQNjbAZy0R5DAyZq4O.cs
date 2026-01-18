namespace mwln0sAE2iNBppVNVoJ
{
    using FastReport;
    using FastReport.Barcode;
    using System;
    using System.Runtime.CompilerServices;

    internal class OOQNjbAZy0R5DAyZq4O : DataColumnSmartTag
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public OOQNjbAZy0R5DAyZq4O(ComponentBase  ) : base( )
        {
            base.DataColumn = (base.Obj as BarcodeObject).DataColumn;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            (base.Obj as BarcodeObject).DataColumn = base.DataColumn;
            base.ItemClicked();
        }
    }
}

