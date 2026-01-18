namespace S0lJRyxBUQN81udyZIB
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    internal class O4Fl82xeBeCr05AGlnq : DataColumnSmartTag
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public O4Fl82xeBeCr05AGlnq(ComponentBase  ) : base( )
        {
            base.DataColumn = (base.Obj as ZipCodeObject).DataColumn;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            (base.Obj as ZipCodeObject).DataColumn = base.DataColumn;
            base.ItemClicked();
        }
    }
}

