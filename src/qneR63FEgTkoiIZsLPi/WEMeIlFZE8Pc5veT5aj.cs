namespace qneR63FEgTkoiIZsLPi
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    internal class WEMeIlFZE8Pc5veT5aj : DataColumnSmartTag
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public WEMeIlFZE8Pc5veT5aj(ComponentBase  ) : base( )
        {
            base.DataColumn = (base.Obj as CheckBoxObject).DataColumn;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            (base.Obj as CheckBoxObject).DataColumn = base.DataColumn;
            base.ItemClicked();
        }
    }
}

